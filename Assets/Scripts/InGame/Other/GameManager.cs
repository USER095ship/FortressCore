using UnityEngine;
using UnityEngine.SceneManagement;
using System;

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

    [Header("表示設定")]
    [SerializeField] private GameObject shopButton;
    [SerializeField] private GameObject removeShopButton;
    [SerializeField] private GameObject deckButton;
    [SerializeField] private GameObject startButton;
    [SerializeField] private GameObject dropPlace;
    [SerializeField] private GameObject enemyGenerator;

    [Header("状態")]
    [SerializeField] private GameState currentState = GameState.Playing;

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
        shopButton.SetActive(true);
        removeShopButton.SetActive(true);
        deckButton.SetActive(true);
        startButton.SetActive(true);
        dropPlace.SetActive(false);
        enemyGenerator.SetActive(false);

        // 必要分
        currentState = GameState.Playing;
        Time.timeScale = 1f;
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
        shopManager.ResetShop();
        shopButton.SetActive(true);
        removeShopButton.SetActive(true);
        startButton.SetActive(true);
        deckButton.SetActive(true);
        dropPlace.SetActive(false);
        deckManager.ResetDeck();
    }

    /// <summary>
    /// 夜が始まった時の処理です。
    /// </summary>
    private void EnterNight(int day)
    {
        shopButton.SetActive(false);
        removeShopButton.SetActive(false);
        deckButton.SetActive(false);
        startButton.SetActive(false);
        dropPlace.SetActive(true);
        deckManager.StartRound(startDrawCount);

        enemyGenerator.SetActive(true);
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
        timeManager.NotifyTowerDestroyed();
    }

    // ===== ゲームの勝敗処理 =====

    public void GameOver()
    {
        if(currentState != GameState.Playing)
        {
            return;
        }

        currentState = GameState.GameOver;
        Debug.Log("GameOver：自軍のコアタワーが破壊されました");

        Time.timeScale = 0f;

        if(OnGameOver != null)
        {
            OnGameOver.Invoke();
        }

        SceneManager.LoadScene(GameOverScene);
    }

    public void GameClear()
    {
        if(currentState != GameState.Playing)
        {
            return;
        }

        currentState = GameState.Clear;
        Debug.Log("GameClear：敵軍のコアタワーを破壊しました");

        Time.timeScale = 0f;

        if(OnGameClear != null)
        {
            OnGameClear.Invoke();
        }

        SceneManager.LoadScene(GameClearScene);
    }

    //  ===== 内部処理 =====

    /// <summary>
    /// 敵を全て消す処理です。
    /// </summary>
    private void EnemyDestroy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach(GameObject enemy in enemies)
        {
            if(enemy.TryGetComponent<Health>(out var health))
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

        foreach(GameObject ally in allies)
        {
            if(ally.TryGetComponent<Health>(out var health))
            {
                health.DestroyMob();
            }
        }
    }

}
