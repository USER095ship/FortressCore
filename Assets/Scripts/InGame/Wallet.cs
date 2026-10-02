using UnityEngine;
using UnityEngine.Rendering;

public class Wallet : MonoBehaviour
{
    // ゲーム開始時の所持金
    [SerializeField]
    private int playerMoney = 1000;

    // 現在の所持金
    private int currentMoney;

    // カードの最安値を設定
    private int minPrice = 0;



    private void Awake()
    {
        currentMoney = playerMoney;

        // ここに現在の所持金を表示するメソッドを呼び出す

    }

    private void Update()
    {
        currentMoney++;

        // ここに現在の所持金を表示するメソッドを呼び出す

    }

    // moneyが増える場合はこちらを呼んでください
    public void IncreaceMoney(int money)
    {
        currentMoney += money;

        // ここに現在の所持金を表示するメソッドを呼び出す


        Debug.Log($"所持金は {money} です。");
    }

    // moneyが減る場合はこちらを呼んでください
    public void DecreaseMoney(int money)
    {
        if (currentMoney < minPrice)
        {

            Debug.LogError($"所持金が足りない状況です。");

            return;

        }

        currentMoney -= money;

        if (currentMoney < 0)
        {

            Debug.LogError($"所持金が足りない状況です。");

            return;

        }


        // ここに現在の所持金を表示するメソッドを呼び出す


        Debug.Log($"所持金は {money} です。");

    }

    // ここに現在の所持金を表示するメソッドを書く


}
