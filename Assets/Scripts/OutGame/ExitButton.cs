
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class ExitButton : MonoBehaviour
{
    public void ExitGame()
    {
        // ビルドしたアプリの場合
        Application.Quit();

        // Unityエディターの場合は再生モードを停止
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#endif
    }
}
