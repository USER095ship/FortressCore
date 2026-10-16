using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// デッキ一覧の1マス分(カード画像＋枚数)を表示するスクリプトです
/// 一覧用のEntry Prefab のルートにアタッチしてください
/// </summary>
public class DeckEntryUI : MonoBehaviour
{
    public Image icon;                          // カード画像を表示するImage
    public TMP_Text countText;                  // 枚数を表示するテキスト

    public void Setup(Sprite sprite, int count)
    {
        icon.sprite = sprite;
        icon.enabled = sprite != null;
        countText.text = $"x{count}";
    }
}
