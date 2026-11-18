using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// ゲームシーン内の動作を管理するクラスです
/// </summary>
public class GameSceneController : MonoBehaviour
{
    // 11/18変更
    private const string OptionSceneName = "OptionScene";
    private const string TitleSceneName = "TitleScene";

    private static GameSceneController instance;
    //


    private bool isLoadingOption = false;
    private bool isBusy = false;

    // 11/18追加
    private void Awake()
    {
        // GameScene側のGameSceneControllerを保持する
        if (SceneManager.GetActiveScene().name != OptionSceneName)
        {
            instance = this;
        }
    }
    //
    private void Update()
    {
        // 11/18追加

        if (Keyboard.current == null) 
            return;
        if (isBusy) 
            return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (!isLoadingOption)
            {
                AdditiveOptionScene();
            }
            else
            {
                RemoveOptionScene();
            }
        }
    }

    /// <summary>
    /// オプションシーンを非同期ロードするための処理です
    /// </summary>
    private void AdditiveOptionScene()
    {
        isLoadingOption = true;
        isBusy = true;
        GamePause.SetOptions(true);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(OptionSceneName, LoadSceneMode.Additive);
        if (asyncLoad == null) { isBusy = false; return; }
        asyncLoad.completed += _ => isBusy = false;
    }

    /// <summary>
    /// オプションシーンを非同期アンロードするための処理です
    /// </summary>
    public void RemoveOptionScene()
    {
        isLoadingOption = false;
        isBusy = true;
        GamePause.SetOptions(false);

        AsyncOperation asyncLoad = SceneManager.UnloadSceneAsync(OptionSceneName);
        if (asyncLoad == null) { isBusy = false; return; }
        asyncLoad.completed += _ => isBusy = false;
    }
}
