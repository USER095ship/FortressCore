using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseSceneController : MonoBehaviour
{
    [SerializeField] 
    protected string sceneName;
    public void OnClickedNextScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
