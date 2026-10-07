using TMPro;
using UnityEngine;

/// <summary>
/// 現在の所持金を TextMeshPro に表示し、所持金の管理をするスクリプトです
/// </summary>
public class Wallet : MonoBehaviour
{
    // ゲーム開始時の所持金
    [SerializeField]
    private int money = 1000;

    [SerializeField]
    private TMP_Text moneyText;         // inspector側でお金のTMPをアタッチ

    // 現在の所持金
    public int Money => money;          // 読み取り専用にする

    private void Awake()
    {
        if(moneyText == null)
        {
            moneyText = GetComponent<TMP_Text>();
        }

    }

    private void Start()
    {
        UpdateText();
    }

    /// <summary>
    /// お金を増やす(負の値で減らす)処理です。0未満にはなりません
    /// </summary>
    public void AddMoney(int amount)
    {
        SetMoney(money + amount);
    }

    /// <summary>
    /// お金を直接設定する処理です。
    /// </summary>
    public void SetMoney(int value)
    {
        // 0とvalueで比べて大きいほうに設定する
        money = Mathf.Max(0, value);
        UpdateText();

        Debug.Log($"現在{money}ゴールド");
    }

    /// <summary>
    /// お金が足りているか確認する処理です。支払いの処理に使用する際はこちらを使用してください
    /// </summary>
    /// <returns>お金が足りれば支払ってtrue, 足りなければ何もせず false を返します。</returns>
    public bool TrySpend(int amount)
    {
        if(money < amount)
        {
            return false;
        }
        SetMoney(money - amount);
        return true;
    }

    // ここに現在の所持金を表示するメソッドを書く
    private void UpdateText()
    {
        if (moneyText != null)
        {
            moneyText.text = money + "G";
        }
    }
}
