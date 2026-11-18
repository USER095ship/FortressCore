using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// オプションシーン内の動作の管理をするクラスです
/// </summary>
public class OptionSceneController : MonoBehaviour
{
    private const string GameSceneName = "GameScene";

    private void Start()
    {

    }
    /// <summary>
    /// タイトル画面へ移動する処理です
    /// </summary>
    public void OnClickedTitle()
    {
        SceneManager.LoadScene("TitleScene", LoadSceneMode.Single);
        Time.timeScale = 1.0f;
    }

    /// <summary>
    /// オプションシーンを閉じてゲームに戻る処理です
    /// </summary>
    public void OnClickedClose()
    {
        GameSceneController gameSceneController =
            FindFirstObjectByType<GameSceneController>();

        if (gameSceneController != null)
        {
            gameSceneController.RemoveOptionScene();
        }
    }
}
