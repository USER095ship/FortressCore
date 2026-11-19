using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ボタンにスタート音をつけるスクリプト
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonStartSE : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<Button>().onClick.AddListener(PlaySE);
    }

    private void PlaySE()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayStartSE();
        }
    }
}