using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleSceneController : MonoBehaviour
{
    [SerializeField] private string sceneName;
    public void OnClickedNextScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
