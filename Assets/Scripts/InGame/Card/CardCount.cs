using UnityEngine;

/// <summary>
/// 「このカードを何枚持つか」を表すデータです
/// </summary>
[System.Serializable]               // クラス版SerializeField この中身を Serialize 化する
public class CardCount
{
    public GameObject cardPrefab;
    public int count = 1;
}
