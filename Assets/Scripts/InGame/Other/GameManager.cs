using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public enum GameState
    {
        Playing,
        GameOver,
        Clear
    }

    [Header("参照")]
    [SerializeField] private TimeManager timeManager;
    [SerializeField] private ShopManager shopManager;
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private CardRemovalShop removeShopManager;
    [SerializeField] private DeckViewUI deckUI;

    [Header("表示設定")]
    [SerializeField] private GameObject startNightButton;
    [SerializeField] private GameObject playerHand;
    [SerializeField] private GameObject dropPlace;
    [SerializeField] private GameObject enemyGenerator;
    [SerializeField] private GameObject moneyUI;

    [Header("状態")]
    [SerializeField] private GameState currentState = GameState.Playing;

    [Header("カメラ")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Vector3 dayCameraPosition = new Vector3(5f, 15f, 205f);
    [SerializeField] private Vector3 dayCameraRotation = new Vector3(30f, -85f, 0f);
    [SerializeField] private Vector3 nightCameraPosition = new Vector3(2f, 22f, 47f);
    [SerializeField] private Vector3 nightCameraRotation = new Vector3(27f, -175f, 0f);
    [SerializeField] private float cameraMoveDuration = 0f;

    private Coroutine cameraMoveCoroutine;

    [Header("ラウンド開始設定")]
    [SerializeField] private int startDrawCount = 5;

    public GameState CurrentState => currentState;

    public bool IsDay => timeManager != null && timeManager.CurrentPhase == TimeManager.Phase.Day;
    public bool IsNight => timeManager != null && timeManager.CurrentPhase == TimeManager.Phase.Night;

    public static event Action OnGameOver;
    public static event Action OnGameClear;

    private string GameClearScene = "ResultScene";
    private string GameOverScene = "ResultScene";

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // デバッグ用？
        shopManager.ResetShop();
        playerHand.SetActive(false);
        startNightButton.SetActive(true);
        dropPlace.SetActive(false);
        enemyGenerator.SetActive(false);

        // 必要分
        currentState = GameState.Playing;
        Time.timeScale = 1f;

        SnapCamera(dayCameraPosition, dayCameraRotation);
    }

    private void OnEnable()
    {
        if (Instance != this || timeManager == null) return;

        timeManager.OnDayStarted += HandleDayStarted;
        timeManager.OnNightStarted += HandleNightStarted;
        timeManager.OnNightEnded += HandleNightEnded;
    }

    private void OnDisable()
    {
        if (Instance != this || timeManager == null) return;

        timeManager.OnDayStarted -= HandleDayStarted;
        timeManager.OnNightStarted -= HandleNightStarted;
        timeManager.OnNightEnded -= HandleNightEnded;
    }

    // ===== 昼夜の処理 =====

    private void HandleDayStarted(int day)
    {
        if (currentState != GameState.Playing) return;
        EnterDay(day);
    }

    private void HandleNightStarted(int day)
    {
        if (currentState != GameState.Playing) return;
        EnterNight(day);
    }

    private void HandleNightEnded(int day, TimeManager.NightEndReason reason)
    {
        if (currentState != GameState.Playing) return;
        ExitNight(day, reason);
    }

    /// <summary>
    /// 昼が始まった時の処理です。
    /// </summary>
    private void EnterDay(int day)
    {
        dropPlace.SetActive(false);

        shopManager.ResetShop();
        startNightButton.SetActive(true);
        moneyUI.SetActive(true);
        playerHand.SetActive(false);
        deckManager.ResetDeck();

        MoveCamera(dayCameraPosition, dayCameraRotation);
    }

    /// <summary>
    /// 夜が始まった時の処理です。
    /// </summary>
    private void EnterNight(int day)
    {
        startNightButton.SetActive(false);
        moneyUI.SetActive(false);
        playerHand.SetActive(true);
        dropPlace.SetActive(true);
        deckManager.StartRound(startDrawCount);

        shopManager.Close();
        removeShopManager.Close();
        deckUI.Close();

        enemyGenerator.SetActive(true);

        MoveCamera(nightCameraPosition, nightCameraRotation);
    }

    /// <summary>
    /// 夜が終わった時の処理です。
    /// </summary>
    private void ExitNight(int day, TimeManager.NightEndReason reason)
    {
        deckManager.ReturnHandToDeck();
        enemyGenerator.SetActive(false);

        EnemyDestroy();
        AllyDestroy();
    }

    // ===== 外部から呼ぶAPI =====

    /// <summary>
    /// 昼から夜に遷移する処理です
    /// </summary>
    public void RequestStartNight()
    {
        if (currentState != GameState.Playing || !IsDay) return;
        timeManager.StartNight();
    }

    /// <summary>
    /// 夜を終わらせる側のタワーが壊れたとき
    /// </summary>
    public void NotifyNightTowerDestroyed()
    {
        if (currentState != GameState.Playing || !IsNight) return;
        // timeManager.NotifyTowerDestroyed();
    }

    // ===== ゲームの勝敗処理 =====

    public void GameOver()
    {
        if (currentState != GameState.Playing)
        {
            return;
        }

        currentState = GameState.GameOver;
        Debug.Log("GameOver：自軍のコアタワーが破壊されました");

        Time.timeScale = 0f;

        if (OnGameOver != null)
        {
            OnGameOver.Invoke();
        }

        SceneManager.LoadScene(GameOverScene);
    }

    public void GameClear()
    {
        if (currentState != GameState.Playing)
        {
            return;
        }

        currentState = GameState.Clear;
        Debug.Log("GameClear：敵軍のコアタワーを破壊しました");

        Time.timeScale = 0f;

        if (OnGameClear != null)
        {
            OnGameClear.Invoke();
        }

        SceneManager.LoadScene(GameClearScene);
    }

    /// <summary>
    /// コアタワー破壊時に呼ぶ。状態だけ確定し、演出とリザルトは GameEndDirector に任せる
    /// </summary>
    /// <param name="playerLost"></param>
    public void EndGame(bool playerLost)
    {
        if (currentState != GameState.Playing) return;

        currentState = playerLost ? GameState.GameOver : GameState.Clear;
        Time.timeScale = 0f;

        if(playerLost) OnGameOver?.Invoke();
        else OnGameClear?.Invoke();
    }

    //  ===== 内部処理 =====

    /// <summary>
    /// カメラを指定の位置・角度へなめらかに移動する
    /// </summary>
    private void MoveCamera(Vector3 position, Vector3 eulerRotation)
    {
        if (cameraTransform == null) return;

        if(cameraMoveCoroutine != null)
        {
            StopCoroutine(cameraMoveCoroutine);
            cameraMoveCoroutine = null;
        }

        if(cameraMoveDuration <= 0f)
        {
            SnapCamera(position, eulerRotation);
            return;
        }

        cameraMoveCoroutine = StartCoroutine(MoveCameraRoutine(position, Quaternion.Euler(eulerRotation)));
    }

    /// <summary>
    /// カメラを指定の位置・角度へ即座に置く。
    /// </summary>
    private void SnapCamera(Vector3 position, Vector3 eulerRotation)
    {
        if (cameraTransform == null) return;

        if(cameraMoveCoroutine != null)
        {
            StopCoroutine(cameraMoveCoroutine);
            cameraMoveCoroutine = null;
        }

        cameraTransform.localPosition = position;
        cameraTransform.localRotation = Quaternion.Euler(eulerRotation);
    }

    private IEnumerator MoveCameraRoutine(Vector3 targetPosition, Quaternion targetRotation)
    {
        Vector3 startPosition = cameraTransform.localPosition;
        Quaternion startRotation = cameraTransform.localRotation;
        float elapsed = 0f;

        while(elapsed < cameraMoveDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / cameraMoveDuration));

            cameraTransform.localPosition = Vector3.Lerp(startPosition, targetPosition, t);
            cameraTransform.localRotation = Quaternion.Slerp(startRotation, targetRotation, t);
            yield return null;
        }

        cameraTransform.localPosition = targetPosition;
        cameraTransform.localRotation = targetRotation;
        cameraMoveCoroutine = null;
    }

    /// <summary>
    /// 敵を全て消す処理です。
    /// </summary>
    private void EnemyDestroy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject enemy in enemies)
        {
            if (enemy.TryGetComponent<Health>(out var health))
            {
                health.DestroyMob();
            }
        }
    }

    /// <summary>
    /// 味方を全て消す処理です。
    /// </summary>
    private void AllyDestroy()
    {
        GameObject[] allies = GameObject.FindGameObjectsWithTag("Ally");

        foreach (GameObject ally in allies)
        {
            if (ally.TryGetComponent<Health>(out var health))
            {
                health.DestroyMob();
            }
        }
    }
}
