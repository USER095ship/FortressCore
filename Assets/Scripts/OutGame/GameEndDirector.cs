using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// メインタワー破壊演出を管理するクラス
/// </summary>
public class GameEndDirector : MonoBehaviour
{
    public static GameEndDirector Instance { get; private set; }

    [System.Serializable]
    public class TowerEffects
    {
        public Transform tower;                 // タワー本体
        public Transform focusPoint;            // カメラが中心に捉える位置(タワー上部の水晶など。未設定ならtower)
        public ParticleSystem chargeEffects;         // エネルギーがたまる演出
        public ParticleSystem explosionEffects;      // 爆発演出
        public GameObject[] hideOnExplode;      // 爆発時に消すオブジェクト(タワーモデル、水晶など)
    }

    [Header("Towers")]
    [SerializeField] private TowerEffects playerTower;   // 自分側
    [SerializeField] private TowerEffects enemyTower;    // 敵側

    [Header("Camera")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float cameraMoveDuration = 2.0f;
    [SerializeField] private float focusDistance = 14f;     // タワーからの距離
    [SerializeField] private AnimationCurve cameraEase = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Timing")]
    [SerializeField] private float chargeAfterCameraDuration = 3.0f;  // カメラ移動後のチャージ継続時間
    [SerializeField] private float explosionDuration = 3.0f;          // 爆発演出の長さ
    [SerializeField] private float fadeStartDelayAfterExplosion = 0.8f; // 爆発開始から暗転開始までの遅延(explosionDurationより短くする)
    [SerializeField] private float fadeDuration = 2.0f;

    [Header("UI")]
    [SerializeField] private CanvasGroup fadeOverlay;       // 全画面の黒Image + CanvasGroup(最初はalpha 0)
    [SerializeField, Range(0f, 1f)] private float fadeMaxAlpha = 0.65f;
    [SerializeField] private RectTransform resultPanel;     // 画像とボタンの親(最初は非アクティブ)
    [SerializeField] private GameObject gameClearImage;
    [SerializeField] private GameObject gameOverImage;
    [SerializeField] private Button titleButton;
    [SerializeField] private string titleSceneName = "TitleScene";

    [Header("Camera Shake")]
    [SerializeField] private float shakeDuration = 0.6f;
    [SerializeField] private float shakeMagnitude = 0.4f;

    [Header("Audio")]
    [SerializeField] private AudioSource jingleSource;
    [SerializeField] private AudioClip winJingle;
    [SerializeField] private AudioClip loseJingle;
    [SerializeField] private AudioSource chargeSeSource;  // チャージ中にループ再生するAudioSource
    [SerializeField] private AudioSource explosionSeSource;  // 爆発SE用のAudioSource
    [SerializeField] private AudioClip explosionSe;          // 爆発SEのwav

    private bool isPlaying;

    private void Awake()
    {
        Instance = this;
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (fadeOverlay != null)
        {
            fadeOverlay.alpha = 0f;
            fadeOverlay.blocksRaycasts = false;
            fadeOverlay.interactable = false;
        }

        if (resultPanel != null)
        {
            resultPanel.gameObject.SetActive(false);
        }

        if (titleButton != null)
        {
            titleButton.onClick.AddListener(OnTitleButton);
        }

        if (jingleSource != null)
        {
            jingleSource.playOnAwake = false;
            jingleSource.loop = false;
            jingleSource.ignoreListenerPause = true;  // ポーズ処理でAudioListener.pauseを使っていても鳴らす
        }

        if (chargeSeSource != null)
        {
            chargeSeSource.playOnAwake = false;
            chargeSeSource.loop = true;                  // ループ再生
            chargeSeSource.ignoreListenerPause = true;
        }

        if (explosionSeSource != null)
        {
            explosionSeSource.playOnAwake = false;
            explosionSeSource.loop = false;
            explosionSeSource.ignoreListenerPause = true;
        }

        // タイムスケール0の状態でも演出を動かせるようにする
        SetUnscaled(playerTower);
        SetUnscaled(enemyTower);
    }

    private void SetUnscaled(TowerEffects tower_)
    {
        if (tower_ == null)
            return;

        SetUnscaled(tower_.chargeEffects);

        SetUnscaled(tower_.explosionEffects);
    }

    private void SetUnscaled(ParticleSystem effects)
    {
        if (effects == null)
        {
            return;
        }
        // true を渡すと、非アクティブな子も含めて取得できる
        foreach (var childEffects in effects.GetComponentsInChildren<ParticleSystem>(true))
        {
            var main = childEffects.main;
            main.useUnscaledTime = true;
        }
    }

    /// <summary>HPが0になったタワーを渡して呼ぶ。</summary>
    public void PlayStart(bool playerLost)
    {
        if (isPlaying)
        {
            return;
        }
        isPlaying = true;

        TowerEffects target =
            playerLost
            ? playerTower
            : enemyTower;

        StartCoroutine(Sequence(target, playerLost));
    }

    private IEnumerator Sequence(TowerEffects target, bool playerLost)
    {
        // BGMを止める
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.Stop(3f);
        }

        // 他のゲームロジックを止める
        GamePause.SetEnded(true);

        // チャージ開始、カメラ移動を同時に
        if (target.chargeEffects != null)
        {
            target.chargeEffects.Play();
        }
        if (chargeSeSource != null)
        {
            chargeSeSource.Play();
        }

        yield return MoveCameraTo(target);

        // カメラ移動後、数秒チャージ継続して爆発
        yield return new WaitForSecondsRealtime(chargeAfterCameraDuration);

        if (target.chargeEffects != null)
        {
            target.chargeEffects.Stop();
        }

        if (chargeSeSource != null)
        {
            chargeSeSource.Stop();
        }

        if (explosionSeSource != null && explosionSe != null)
        {
            explosionSeSource.PlayOneShot(explosionSe);
        }

        if (target.explosionEffects != null)
        {
            target.explosionEffects.gameObject.SetActive(true);  // 先に有効化
            target.explosionEffects.Play();                      // そのあと再生
        }
        if (target.hideOnExplode != null)
        {
            // GaneObject型の配列の先頭から1つずつ取り出す
            foreach (var hideTarget in target.hideOnExplode)
            {
                if (hideTarget != null)
                {
                    hideTarget.SetActive(false);
                }
            }
        }

        StartCoroutine(Shake());

        // 暗転とリザルト表示
        float delay = Mathf.Min(fadeStartDelayAfterExplosion, explosionDuration - 0.1f);

        yield return new WaitForSecondsRealtime(Mathf.Max(0f, delay));

        yield return FadeBackground();

        ShowResult(playerLost);
    }

    private IEnumerator MoveCameraTo(TowerEffects target)
    {
        Transform focus = target.focusPoint != null ? target.focusPoint : target.tower;
        Transform camera = mainCamera.transform;

        Vector3 startPosition = camera.position;
        // 現在のカメラの向きを保ったまま、タワーが画面中央に来る位置へ
        Vector3 endPosition = focus.position - camera.forward * focusDistance;

        float timer = 0f;
        while (timer < 1f)
        {
            timer += Time.unscaledDeltaTime / cameraMoveDuration;
            // timeをカーブに通して、開始位置から終了位置の間の位置を計算し、カメラに設定する
            camera.position =
                Vector3.LerpUnclamped(startPosition, endPosition, cameraEase.Evaluate(Mathf.Clamp01(timer)));
            yield return null;
        }
        camera.position = endPosition;
    }

    private IEnumerator Shake()
    {
        Transform camera = mainCamera.transform;
        Vector3 basePosition = camera.position;
        float elapsed = 0f; // タイマー
        while (elapsed < shakeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float damper = 1f - elapsed / shakeDuration;
            //Random.insideUnitSphere が、長さ1以内のランダムな方向のずれを返す
            //shakeMagnitude を掛けて、揺れの大きさを決める
            //damper を掛けて、時間経過で弱める
            //basePosition に足した位置を、カメラに設定
            camera.position = basePosition + Random.insideUnitSphere * shakeMagnitude * damper;
            yield return null;
        }
        camera.position = basePosition;
    }

    private IEnumerator FadeBackground()
    {
        if (fadeOverlay == null)
        {
            yield break;
        }

        fadeOverlay.blocksRaycasts = true;   // ShopやStartボタンを押せなくする

        float timer = 0f;

        while (timer < 1f)
        {
            timer += Time.unscaledDeltaTime / fadeDuration;
            fadeOverlay.alpha = Mathf.Lerp(0f, fadeMaxAlpha, timer);
            yield return null; //1f刻み
        }
        fadeOverlay.alpha = fadeMaxAlpha;
    }

    private void ShowResult(bool playerLost)
    {
        PlayJingle(playerLost);

        if (gameClearImage != null)
        {
            gameClearImage.SetActive(!playerLost);
        }
        if (gameOverImage != null)
        {
            gameOverImage.SetActive(playerLost);
        }

        resultPanel.gameObject.SetActive(true);
        StartCoroutine(PopIn(resultPanel));
    }
    // 拡大
    private IEnumerator PopIn(RectTransform resultPanel)
    {
        float timer = 0f;
        const float duration = 0.35f;
        while (timer < 1f)
        {
            timer += Time.unscaledDeltaTime / duration;
            float scale = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(timer)); // 0から1へ、始めと終わりがゆっくり、中間が速いなめらかな曲線で補間
            resultPanel.localScale = Vector3.one * scale;
            yield return null;
        }
        resultPanel.localScale = Vector3.one;

        //PlayJingle(playerLost);
    }

    // ジングルの処理
    private void PlayJingle(bool playerLost)
    {
        AudioClip clip =
            playerLost
            ? loseJingle
            : winJingle;

        if (jingleSource == null || clip == null)
        {
            return;
        }

        jingleSource.PlayOneShot(clip);
    }

    private void OnTitleButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }

}