using UnityEngine;
/// <summary>
/// 商品1種類分のデータ。Projectビューで右クリック→ Create → Shop → Item Data
/// </summary>
[CreateAssetMenu(fileName = "NewItem", menuName = "Shop/Item Data")]
public class ShopItemData : ScriptableObject
{
    public string itemName = "Item";    // アイテム名
    public int price = 100;                 // 価格
    public int stock = 2;                   // 入荷時の在庫数
}
