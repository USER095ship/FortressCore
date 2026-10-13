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

    [Header("状態")]
    [SerializeField] private GameState currentState = GameState.Playing;
    public GameState CurrentState => currentState;

    public static event Action OnGameOver;
    public static event Action OnGameClear;

    //private string GameClearScene = "ResultScene";
    //private string GameOverScene = "ResultScene";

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
        currentState = GameState.Playing;
        Time.timeScale = 1f;
    }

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

        SceneManager.LoadScene("GameOverScene");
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

        SceneManager.LoadScene("GameClearScene");
    }
}
