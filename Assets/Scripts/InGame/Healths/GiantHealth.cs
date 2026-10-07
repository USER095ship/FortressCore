using UnityEngine;

public class GiantHealth : Health
{
    // 倒れたとき渡す金額
    [SerializeField]
    private int bounty = 150;

    protected override void MoneyDrop()
    {
        wallet.AddMoney(bounty);

        Debug.Log($"プレイヤーは{bounty}ゴールド手に入れた！");
    }
}
