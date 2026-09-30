using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>
/// ゲームシーン内の動作を管理するクラスです
/// </summary>
public class GameSceneController : MonoBehaviour
{
    private bool isLoadingOption = false;

    private void Update()
    {
        if(Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if(!isLoadingOption)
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
        Time.timeScale = 0f;
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("OptionScene",LoadSceneMode.Additive);
    }

    /// <summary>
    /// オプションシーンを非同期アンロードするための処理です
    /// </summary>
    private void RemoveOptionScene()
    {
        isLoadingOption = false;
        Time.timeScale = 1.0f;
        AsyncOperation asyncLoad = SceneManager.UnloadSceneAsync("OptionScene");
    }
}
