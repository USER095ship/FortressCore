using UnityEngine;
using System;

/// <summary>
/// 「このカードを何枚持つか」を表すデータです
/// </summary>
[Serializable]               // クラス版SerializeField この中身を Serialize 化する
public class CardCount
{
    public GameObject cardPrefab;
    public int count = 1;
    public int level = 1;
}


public readonly struct CardKey : IEquatable<CardKey>
{
    public readonly GameObject prefab;
    public readonly int level;

    public CardKey(GameObject prefab, int level)
    {
        this.prefab = prefab;
        this.level = level;
    }

    public bool Equals(CardKey other) => prefab == other.prefab && level == other.level;
    public override bool Equals(object obj) => obj is CardKey other && Equals(other);
    public override int GetHashCode() => ((prefab != null ? prefab.GetInstanceID() : 0) * 397) ^ level;
}
