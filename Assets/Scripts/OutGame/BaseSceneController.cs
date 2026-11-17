using UnityEngine;
using UnityEngine.SceneManagement;

public class BaseSceneController : MonoBehaviour
{
    [SerializeField] 
    protected string sceneName;

    protected virtual void Update()
    {

    }
    public virtual void OnClickedNextScene()
    {
        SceneManager.LoadScene(sceneName);
    }
}
