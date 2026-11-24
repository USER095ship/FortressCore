using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleSceneController : BaseSceneController
{
    [Header("SE")]
    [SerializeField]
    private AudioClip hitSE; // 使用するSE
    [SerializeField, Range(0f, 1f)]
    private float seVolume = 1f;　// 音量の割合


    public override void OnClickedNextScene()
    {
        PlaySE(hitSE);

        SceneManager.LoadScene(sceneName);
    }

    /// <summary>
    /// システムSE用
    /// typeを省いている
    /// SEを出すためのメソッド、BGMMangerの同名のメソッドを使用する
    /// </summary>
    /// <param name="clip">使用するSE</param>
    private void PlaySE(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (SoundManager.Instance == null)
        {
            return;
        }

        SoundManager.Instance.PlaySE(clip, seVolume);
    }
}
