using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultSceneController : MonoBehaviour
{
    [SerializeField] private string sceneName;
    public void OnClickedNextScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
