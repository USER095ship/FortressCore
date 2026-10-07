using UnityEngine;

public class SoldierHealth : Health
{
    // 倒れたとき渡す金額
    [SerializeField]
    private int bounty = 50;

    protected override void MoneyDrop()
    {
        wallet.AddMoney(bounty);

        Debug.Log ($"プレイヤーは{bounty}ゴールド手に入れた！");
    }
}
