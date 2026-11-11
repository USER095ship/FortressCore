using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class CardRemovalShop : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Wallet wallet;
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private CardRemovalItemUI itemUIPrefab;
    [SerializeField] private Transform container;                       // カードUIの親
    [SerializeField] private GameObject shopPanel;                      // 開閉する対象

    [Header("表示テキスト")]
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text selectedText;
    [SerializeField] private Button confirmButton;

    [Header("料金")]
    [SerializeField] private int price = 100;                           // 初期回収料金
    [SerializeField] private int priceIncrease = 50;                    // 回収するごとに上がる額
    [Tooltip("レベルが1上がるごとに加算される額(0なら全レベル同額)")]
    [SerializeField] private int extraPricePerLevel = 0;
    [SerializeField] private int minDeckSize = 1;                       // 最小デッキ枚数

    private readonly List<CardRemovalItemUI> itemUIs = new List<CardRemovalItemUI>();
    private int removedCount;                                           // 回収した回数(値上がり計算用)
    private CardKey? selectedCard;

    public bool IsOpen => shopPanel != null && shopPanel.activeSelf;

    private void Start()
    {
        shopPanel.SetActive(false);
        deckManager.OnDeckChanged += HandleDeckChanged;
    }

    private void OnDestroy()
    {
        if(deckManager != null)
        {
            deckManager.OnDeckChanged -= HandleDeckChanged;
        }
    }

    /// <summary>
    /// ショップを開く処理です
    /// </summary>
    public void Open()
    {
        if(IsOpen)
        {
            return;
        }

        shopPanel.SetActive(true);
        selectedCard = null;
        RebuildList();
        UpdateTexts();
    }

    /// <summary>
    /// ショップを閉じる処理です
    /// </summary>
    public void Close()
    {
        if(!IsOpen)
        {
            return;
        }

        shopPanel.SetActive(false);
    }

    /// <summary>
    /// 値上がりを最初に戻す処理です。
    /// </summary>
    public void ResetPrice()
    {
        removedCount = 0;
        if(IsOpen)
        {
            UpdateTexts();
        }
    }

    /// <summary>
    /// カードを選ぶ(カードUIのボタンから呼ばれます)
    /// </summary>
    public void SelectCard(CardCount card)
    {
        if(card == null || card.cardPrefab == null)
        {
            return;
        }

        selectedCard = new CardKey(card.cardPrefab, card.level);
        UpdateTexts();
    }

    /// <summary>
    /// 選んだカードを1枚、お金を払って回収します。
    /// </summary>
    public void ConfirmRemove()
    {
        if(!selectedCard.HasValue)
        {
            Debug.Log("カードが選ばれていません");
            return;
        }

        if(deckManager.DeckCount <= minDeckSize)
        {
            Debug.Log("これ以上デッキを減らせません");
            return;
        }

        CardKey target = selectedCard.Value;
        int currentPrice = GetPrice(target.level);

        if(!wallet.TrySpend(currentPrice))
        {
            Debug.Log("お金が足りません");
            return;
        }

        string removedName = target.prefab.name + "(Lv" + target.level + ")";

        if(!deckManager.RemoveCardFromeDeck(target.prefab, target.level))
        {
            wallet.AddMoney(currentPrice);
            Debug.Log(removedName + " を回収できませんでした");
            return;
        }

        Debug.Log(removedName + " を回収しました");
        removedCount++;
        UpdateTexts();
    }

    /// <summary>
    /// 現在の回収料金です(基本料金 + 値上がり分 + レベル分)
    /// </summary>
    private int GetPrice(int level)
    {
        return price + priceIncrease * removedCount + extraPricePerLevel * Mathf.Max(0, level -1);
    }

    /// <summary>
    /// デッキの中身が変わった時(ショップが開いていれば一覧を更新する)
    /// </summary>
    private void HandleDeckChanged()
    {
        if(!IsOpen)
        {
            return;
        }

        if(selectedCard.HasValue && !DeckContains(selectedCard.Value))
        {
            selectedCard = null;
        }

        RebuildList();
        UpdateTexts();
    }

    private bool DeckContains(CardKey key)
    {
        foreach(CardCount cc in deckManager.GetDeckContents())
        {
            if(cc.cardPrefab == key.prefab && cc.level == key.level)
            {
                return true;
            }
        }

        return false;
    }

    private void RebuildList()
    {
        foreach(CardRemovalItemUI ui in itemUIs)
        {
            Destroy(ui.gameObject);
        }
        itemUIs.Clear();

        foreach(CardCount cc in deckManager.GetDeckContents())
        {
            CardRemovalItemUI ui = Instantiate(itemUIPrefab, container);
            ui.Setup(cc, this);
            itemUIs.Add(ui);
        }
    }

    private void UpdateTexts()
    {
        int shownLevel = selectedCard.HasValue ? selectedCard.Value.level : 1;
        priceText.text = "price:" + GetPrice(shownLevel) + "G";

        if(!selectedCard.HasValue)
        {
            selectedText.text = "Please select a card";
            confirmButton.interactable = false;
        }
        else
        {
            selectedText.text = "Selecting:[Lv" + selectedCard.Value.level + "]" + selectedCard.Value.prefab.name;
            confirmButton.interactable = true;
        }
    }
}
