using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// オプションシーン内の動作の管理をするクラスです
/// </summary>
public class OptionSceneController : MonoBehaviour
{

    public void OnClickedTitle()
    {
        SceneManager.LoadScene("TitleScene",LoadSceneMode.Single);
        Time.timeScale = 1.0f;
    }
}
