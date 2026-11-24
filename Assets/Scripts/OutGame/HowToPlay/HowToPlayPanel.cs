using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 遊び方パネル本体。プレハブのルートにアタッチ
/// 画像(Sprite)を前へ/次へでめくり、閉じるボタンでパネルを破棄
/// </summary>
public class HowToPlayPanel : MonoBehaviour
{
    [Header("Display")]
    [SerializeField]
    private Image pageImage;      // 説明画像を表示するImage
    [SerializeField]
    private TMP_Text pageText;    // 「1 / 5」表示

    [Header("Button")]
    [SerializeField]
    private Button prevButton;
    [SerializeField]
    private Button nextButton;
    [SerializeField]
    private Button closeButton;

    [Header("Coach")]
    [SerializeField]
    private Sprite[] pages;

    [Header("SE")]
    [SerializeField]
    private AudioClip hitSE;
    [SerializeField, Range(0f, 1f)]
    private float seVolume = 1f;

    private int index;

    private void Awake()
    {
        if (prevButton != null)
        {
            prevButton.onClick.AddListener(Prev);
        }
        if (nextButton != null)
        {
            nextButton.onClick.AddListener(Next);
        }
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Close);
        }
    }

    private void OnEnable()
    {
        index = 0;

        // ページを実際に出す
        Refresh();
    }

    private void Prev()
    {
        if (index <= 0)
            return;

        PlaySE(hitSE);

        index--;

        Refresh();
    }

    private void Next()
    {
        if (pages == null || index >= pages.Length - 1)
            return;

        PlaySE(hitSE);

        index++;

        Refresh();
    }

    private void Close()
    {
        Destroy(gameObject);
    }

    /// <summary>
    /// ページの表示、何ページ目か、範囲以上のページにいかないようにする役割のメソッド
    /// </summary>
    private void Refresh()
    {
        if (pages == null || pages.Length == 0)
        {
            return;
        }

        index = Mathf.Clamp(index, 0, pages.Length - 1);
        pageImage.sprite = pages[index];

        if (pageText != null)
        {
            pageText.text = $"{index + 1} / {pages.Length}";
        }
        if (prevButton != null)
        {
            prevButton.interactable = index > 0;
        }
        if (nextButton != null)
        {
            nextButton.interactable = index < pages.Length - 1;
        }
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
