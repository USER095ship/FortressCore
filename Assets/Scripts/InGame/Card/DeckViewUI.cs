using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 現在のデッキの中身を、カード画像×枚数の一覧でUI表示するスクリプトです
/// 各行(DeckEntryMergeUIが付いていれば)にレベルと合成ボタンを出します
/// ※ パネル自体ではなく、常に有効なオブジェクト(Canvasなど)にアタッチしてください
/// </summary>
public class DeckViewUI : MonoBehaviour
{
    [Header("参照")]
    public DeckManager deckManager;                             // 一覧を表示するパネル
    public GameObject deckPanel;                                // 一覧のマスを並べる親(Grid Layout Group付き推奨)
    public Transform listParent;                                // 1マス分のPrefab(DeckEntryUIが付いたもの)
    public DeckEntryUI entryPrefab;                             // 1行分のPrefab(TMP_Textが付いたもの)
    public TMP_Text deckCountText;                              // 「デッキ： 〇枚」の表示

    void OnEnable()
    {
        if (deckManager != null)
        {
            deckManager.OnDeckChanged += Refresh;
        }
    }

    void OnDisable()
    {
        if (deckManager != null)
        {
            deckManager.OnDeckChanged -= Refresh;
        }
    }

    void Start()
    {
        deckPanel.SetActive(false);
    }

    /// <summary>
    /// デッキ一覧を開きます
    /// </summary>
    public void Open()
    {
        if (deckPanel.activeSelf) return;

        deckPanel.SetActive(true);
        Refresh();
    }

    /// <summary>
    /// デッキ一覧を閉じます。
    /// </summary>
    public void Close()
    {
        if (!deckPanel.activeSelf) return;

        deckPanel.SetActive(false);
    }

    /// <summary>
    /// 合成ボタンから呼ばれます。成功するとデッキが変わるので一覧を自動で作り直します
    /// </summary>
    public void RequestMerge(CardCount cc)
    {
        deckManager.TryMerge(cc.cardPrefab, cc.level);
    }

    /// <summary>
    /// 一覧を最新のデッキの内容で作り直します
    /// </summary>
    public void Refresh()
    {
        if (!deckPanel.activeSelf) return;

        for (int i = listParent.childCount - 1; i >= 0; i--)
        {
            Transform child = listParent.GetChild(i);
            child.SetParent(null);
            Destroy(child.gameObject);
        }

        foreach (CardCount cc in deckManager.GetDeckContents())
        {
            DeckEntryUI entryUI = Instantiate(entryPrefab, listParent);
            entryUI.Setup(GetCardSprite(cc.cardPrefab), cc.count);

            // レベル表示と合成ボタン
            DeckEntryMergeUI mergeUI = entryUI.GetComponent<DeckEntryMergeUI>();
            if (mergeUI != null)
            {
                mergeUI.Setup(cc, this, deckManager.CanMerge(cc.cardPrefab, cc.level),
                                        deckManager.MergeCount,
                                        deckManager.MaxLevel);
            }
        }

        if (deckCountText != null)
        {
            deckCountText.text = $"デッキ：{deckManager.DeckCount}枚";
        }
    }

    /// <summary>
    /// カードPrefabから、表示するスプライトを取得します
    /// ルートのImageを優先し、無ければ子オブジェクトのImageを探します
    /// </summary>
    private Sprite GetCardSprite(GameObject cardPrefab)
    {
        Image image = cardPrefab.GetComponent<Image>();
        if (image == null)
        {
            image = cardPrefab.GetComponentInChildren<Image>(true);
        }

        return image != null ? image.sprite : null;
    }
}
