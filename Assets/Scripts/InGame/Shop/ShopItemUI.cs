using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// ƒVƒ‡ƒbƒv“à‚ÌUI‚ğŠÇ—‚·‚éˆ—‚Å‚·
/// </summary>
public class ShopItemUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    // [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text priceText;
    [SerializeField] private TMP_Text stockText;
    [SerializeField] private Button buyButton;

    private ShopEntry entry;
    private ShopManager shop;

    public void Setup(ShopEntry shopEntry, ShopManager shopManager)
    {
        entry = shopEntry;
        shop = shopManager;

        iconImage.sprite = entry.data.icon;
        iconImage.enabled = entry.data.icon != null;
        // nameText.text = entry.data.itemName;
        priceText.text = entry.data.price + "G";

        buyButton.onClick.RemoveAllListeners();
        buyButton.onClick.AddListener(OnBuyClicked);

        UpdateStockView();
    }

    private void OnBuyClicked()
    {
        shop.Buy(entry);
        UpdateStockView();
    }

    private void UpdateStockView()
    {
        Debug.Log(entry.data.itemName + " stock: " + entry.stock);

        if(entry.stock > 0)
        {
            stockText.text = "Stock:" + entry.stock;
            buyButton.interactable = true;
        }
        else
        {
            stockText.text = "Sold out";
            buyButton.interactable = false;
        }
    }
}
