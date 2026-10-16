using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenTutorialButton : MonoBehaviour
{
    [SerializeField] private string returnSceneName;

    public void Open()
    {
        TutorialSceneData.ReturnSceneName = returnSceneName;
        SceneManager.LoadScene("HowToPlay");
    }
}
