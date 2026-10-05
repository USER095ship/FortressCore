using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Wallet : MonoBehaviour
{
    // ゲーム開始時の所持金
    [SerializeField]
    private int playerMoney = 1000;

    [SerializeField]
    private TMP_Text moneyText;

    // 現在の所持金
    private int currentMoney;

    // カードの最安値を設定
    // private int minPrice = 0;



    private void Awake()
    {
        currentMoney = playerMoney;

        if(moneyText == null)
        {
            moneyText = GetComponent<TMP_Text>();
        }
        // ここに現在の所持金を表示するメソッドを呼び出す

    }

    private void Start()
    {
        UpdateText();
    }

    private void Update()
    {
        // IncreaceMoney(1);
    }

    // moneyが増える場合はこちらを呼んでください
    public void IncreaceMoney(int money)
    {
        currentMoney += money;

        // ここに現在の所持金を表示するメソッドを呼び出す
        UpdateText();

        Debug.Log($"所持金は {currentMoney} です。");
    }

    // moneyが減る場合はこちらを呼んでください
    public void DecreaseMoney(int money)
    {
        if ((currentMoney - money) <= 0)
        {

            Debug.LogError($"所持金が足りない状況です。");

            return;

        }

        currentMoney -= money;

        // ここに現在の所持金を表示するメソッドを呼び出す
        UpdateText();

        Debug.Log($"所持金は {currentMoney} です。");

    }

    // ここに現在の所持金を表示するメソッドを書く
    private void UpdateText()
    {
        if(moneyText != null)
        {
            moneyText.text = currentMoney + "G";
        }
    }

}
