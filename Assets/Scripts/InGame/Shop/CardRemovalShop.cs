using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.Rendering.Universal;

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
    [SerializeField] private int minDeckSize = 1;                       // 最小デッキ枚数

    private readonly List<CardRemovalItemUI> itemUIs = new List<CardRemovalItemUI>();
    private int removedCount;                                           // 回収した回数(値上がり計算用)
    private GameObject selectedPrefab;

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
        selectedPrefab = null;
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
    public void SelectCard(GameObject cardPrefab)
    {
        selectedPrefab = cardPrefab;
        UpdateTexts();
    }

    /// <summary>
    /// 選んだカードを1枚、お金を払って回収します。
    /// </summary>
    public void ConfirmRemove()
    {
        if(selectedPrefab == null)
        {
            Debug.Log("カードが選ばれていません");
            return;
        }

        if(deckManager.DeckCount <= minDeckSize)
        {
            Debug.Log("これ以上デッキを減らせません");
            return;
        }

        int currentPrice = GetPrice();

        if(!wallet.TrySpend(currentPrice))
        {
            Debug.Log("お金が足りません");
            return;
        }

        string removedName = selectedPrefab.name;

        if(!deckManager.RemoveCardFromeDeck(selectedPrefab))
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
    /// 現在の回収料金です(基本料金 + 値上がり分)
    /// </summary>
    private int GetPrice()
    {
        return price + priceIncrease * removedCount;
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

        if(selectedPrefab != null && !DeckContains(selectedPrefab))
        {
            selectedPrefab = null;
        }

        RebuildList();
        UpdateTexts();
    }

    private bool DeckContains(GameObject cardPrefab)
    {
        foreach(CardCount cc in deckManager.GetDeckContents())
        {
            if(cc.cardPrefab == cardPrefab)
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
        priceText.text = "price:" + GetPrice() + "G";

        if(selectedPrefab == null)
        {
            selectedText.text = "Please select a card";
            confirmButton.interactable = false;
        }
        else
        {
            selectedText.text = "Selecting:" + selectedPrefab.name;
            confirmButton.interactable = true;
        }
    }
}
