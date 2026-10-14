using UnityEngine;

public class GiantHealth : Health
{
    // 倒れたとき渡す金額
    [SerializeField]
    private int bounty = 150;

    // 倒れたときにドローするカード枚数
    [SerializeField]
    private int dropCard = 1;

    protected override void MoneyDrop()
    {
        wallet.AddMoney(bounty);
        deckManager.DrawCards(dropCard);

        Debug.Log($"プレイヤーは{bounty}ゴールド手に入れた！");
    }
}
