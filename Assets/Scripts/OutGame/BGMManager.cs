using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Audio;

public class BGMManager : MonoBehaviour
{
    public static BGMManager Instance { get; private set; }

    [System.Serializable]
    public class SceneBGM
    {
        public string sceneName;   // 例: "TitleScene"
        public AudioClip clip;
    }

    [SerializeField] private SceneBGM[] sceneBgms;
    [SerializeField] private float fadeDuration = 2f;
    [SerializeField, Range(0f, 1f)] private float targetVolume = 0.7f;

    private AudioSource[] sources = new AudioSource[2];
    private int activeIndex = 0;
    private Coroutine fadeRoutine;

    [Header("SE")]
    [SerializeField, Range(0f, 1f)] private float seVolume = 1f;
    [SerializeField] private AudioMixerGroup seMixerGroup; 

    private AudioSource seSource;

    private void Awake()
    {
        // singleton
        // シーンの切り替え時にインスタンスが重複しないようにする
        // 最初のシーンにしか置かないので基本的に使わない
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        // 上記のチェックに用いる
        // BGMManager.Instance.ChangeBGM();という形で呼び出したい
        Instance = this;

        // シーンを跨いでも残す
        DontDestroyOnLoad(gameObject);

        for (int index = 0; index < sources.Length; index++)
        {
            sources[index] = gameObject.AddComponent<AudioSource>();
            sources[index].loop = true;
            sources[index].playOnAwake = false;
            sources[index].volume = 0f;
        }

        // SE専用のAudioSource(2D)
        seSource = gameObject.AddComponent<AudioSource>();
        seSource.loop = false;
        seSource.playOnAwake = false;
        seSource.spatialBlend = 0f; // 2D：カメラの距離・向きに関係なく聞こえる
        seSource.outputAudioMixerGroup = seMixerGroup;

        // シーンの読み込みが確実に終了したときにOnSceneLoadedを登録し、実行する
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    // ここはbootが過ぎたら一個前のBGMが流れている前提となる
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        //foreachで一致したシーンの曲を探す
        foreach (var bgm in sceneBgms)
        {
            if (bgm.sceneName == scene.name)　//クラスのsceneNameと現在のシーンネームを比べる
            {
                ChangeBGM(bgm.clip); //現在のシーンのclipを渡す
                return;
            }
        }
        // 登録のないシーン(bootSceneなど)では何もせず、今のBGMを流し続ける
    }

    public void ChangeBGM(AudioClip clip)
    {
        // すでに同じ曲が流れているなら何もしない
        if (sources[activeIndex].clip == clip && sources[activeIndex].isPlaying)
        {
            return;
        }
        // コルーチン中なら止める
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }
        // コルーチンを始める
        fadeRoutine = StartCoroutine(CrossFade(clip));
    }

    // コルーチン
    private IEnumerator CrossFade(AudioClip newClip)
    {
        // 現在のBGMが[0]に入っていたら次は[1]になる
        // 現在のBGMが[1]に入っていたら次は[0]になる
        AudioSource from = sources[activeIndex];
        activeIndex = 1 - activeIndex;
        AudioSource to = sources[activeIndex];

        to.clip = newClip;
        to.volume = 0f;
        to.Play();

        float startVolume = from.volume;
        float timer = 0f;
        while (timer < fadeDuration)
        {
            timer += Time.unscaledDeltaTime;
            float rate = Mathf.Clamp01(timer / fadeDuration); // 0から始めて1に抑えて経過時間を全体の時間で割る
            from.volume = Mathf.Lerp(startVolume, 0f, rate);
            to.volume = Mathf.Lerp(0f, targetVolume, rate);
            yield return null; // １フレームずつ処理を進める
        }

        from.Stop();
        from.volume = 0f;
        to.volume = targetVolume;
        fadeRoutine = null;
    }

    // フェードアウトして停止
    public void Stop(float duration = 1f)
    {
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }
        fadeRoutine = StartCoroutine(FadeOut(duration));
    }

    private IEnumerator FadeOut(float duration)
    {
        float[] startVolumes = { sources[0].volume, sources[1].volume };
        float timer = 0f;
        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;
            float rate = Mathf.Clamp01(timer / duration);
            for (int index = 0; index < sources.Length; index++)
            {
                sources[index].volume = Mathf.Lerp(startVolumes[index], 0f, rate);
            }
            yield return null;
        }

        foreach (var activeSource in sources)
        {
            activeSource.Stop();
            activeSource.volume = 0f;
        }
        fadeRoutine = null;
    }

    /// <summary>
    /// SEを再生する（2D、同時に何個でも重ねて鳴らせる）
    /// </summary>
    public void PlaySE(AudioClip clip, float volumeScale = 1f)
    {
        if (clip == null)
            return;

        seSource.PlayOneShot(clip, seVolume * volumeScale);
    }

}