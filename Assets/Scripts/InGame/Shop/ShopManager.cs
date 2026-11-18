using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// ショップ内の1商品の「今の在庫」を保持します
/// </summary>
public class ShopEntry
{
    public ShopItemData data;
    public int stock;
}

/// <summary>
/// ショップの管理をする処理です
/// </summary>
public class ShopManager : MonoBehaviour
{
    [Header("参照")]
    [SerializeField] private Wallet moneyText;
    [SerializeField] private ShopItemUI itemUIPrefab;
    [SerializeField] private Transform container;           // 商品UIの親
    // [SerializeField] private Transform purchasedParent;     // 購入した見本品を置く親
    // [SerializeField] private HandLayout handLayout;         // 購入したカードを並び変える用
    [SerializeField] private DeckManager deckManager;       // 購入したカードをデッキに入れるため

    [Header("商品リスト")]
    [SerializeField] private List<ShopItemData> items = new List<ShopItemData>();
    [SerializeField] private int displayCount = 5;          // 一度に並べる数

    [Header("表示")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private bool pauseGameWhileOpen = false;

    private bool isInitialized = false;

    public bool IsOpen => shopPanel != null && shopPanel.activeSelf;

    private readonly List<ShopItemUI> itemUIs = new List<ShopItemUI>();

    /// <summary>購入が成功したときに呼ばれる(インベントリ連携用)</summary>
    public event Action<ShopItemData> OnItemPurchased;

    private void Start()
    {
        shopPanel.SetActive(false);
    }

    private void Update()
    {
        if(Mouse.current.rightButton.wasPressedThisFrame)
        {
            Close();
        }
    }

    public void Open()
    {
        if(IsOpen)
        {
            return;
        }

        shopPanel.SetActive(true);

        if(!isInitialized)
        {
            RefreshShop();
        }

        if(pauseGameWhileOpen)
        {
            Time.timeScale = 0f;
        }
    }

    public void Close()
    {
        if(!IsOpen)
        {
            return;
        }

        shopPanel.SetActive(false);

        if(pauseGameWhileOpen)
        {
            Time.timeScale = 1f;
        }
    }

    /// <summary>
    /// 品揃えを再抽選して並べ直します。在庫も初期値に戻します。
    /// </summary>
    private void RefreshShop()
    {
        isInitialized = true;

        foreach (ShopItemUI ui in itemUIs)
        {
            Destroy(ui.gameObject);
        }
        itemUIs.Clear();

        // リストをコピーしてシャッフル
        List<ShopItemData> pool = new List<ShopItemData>(items);
        for(int i = pool.Count -1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            ShopItemData temp = pool[i];
            pool[i] = pool[j];
            pool[j] = temp;
        }

        // 先頭から displayCount 個だけ並べる
        int count = Math.Min(displayCount, pool.Count);
        for (int i = 0; i < count; i++)
        {
            ShopEntry entry = new ShopEntry();
            entry.data = pool[i];
            entry.stock = pool[i].stock;

            ShopItemUI ui = Instantiate(itemUIPrefab, container);
            ui.Setup(entry, this);
            itemUIs.Add(ui);
        }
    }

    /// <summary>
    /// 購入処理。成功すれば true で返します。
    /// </summary>
    public bool Buy(ShopEntry entry)
    {
        if(entry.stock <= 0)
        {
            Debug.Log(entry.data.itemName + " は売り切れです");
            return false;
        }

        if(!moneyText.TrySpend(entry.data.price))
        {
            Debug.Log("お金が足りません");
            return false;
        }

        entry.stock--;
        SpawnPurchasedItem(entry.data);
        // handLayout.ArrangeCards();

        Debug.Log(entry.data.itemName + " を購入しました");
        if(OnItemPurchased != null)
        {
            OnItemPurchased.Invoke(entry.data);
        }
        return true;
    }

    /// <summary>
    /// 購入した見本品を purchasedParent の子として生成する。
    /// </summary>
    private void SpawnPurchasedItem(ShopItemData data)
    {
        if(data.itemPrefab == null)
        {
            Debug.LogWarning(data.itemName + " に ItemPrefabが設定されていません");
            return;
        }
        
        if(deckManager == null)
        {
            Debug.LogWarning("deckManager が設定されていません");
            return;
        }

        deckManager.AddCard(data.itemPrefab, 1);
        // Instantiate(data.itemPrefab, purchasedParent);
    }

    /// <summary>
    /// 品揃えと在庫をリセットできます。リセットしたいタイミングでこれを呼んでください。
    /// </summary>
    public void ResetShop()
    {
        RefreshShop();
    }
}
