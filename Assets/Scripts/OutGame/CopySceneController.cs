using UnityEngine;
using UnityEngine.SceneManagement;

public class CopySceneController : MonoBehaviour
{
    [SerializeField] private string sceneName;
    public void OnClickedNextScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
