using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// プレイヤーの所持カード(インベントリ)を管理し、
/// ラウンド開始時にその内容で手札をリセットするスクリプトです。
/// ショップ等で買い足したカードは AddCard で在庫と手札の両方に反映されます。
/// </summary>
public class HandInventoryManager : MonoBehaviour
{
    [Header("生成先の手札")]
    public Transform playerHand;

    [Header("初期の所持カード構成")]
    public List<CardCount> startingInventory;

    [Header("手札の上限")]
    public int maxHandSize = 8;

    private Dictionary<GameObject, int> inventory = new Dictionary<GameObject, int>();

    void Awake()
    {
        foreach(CardCount cc in startingInventory)
        {
            // 初期構成は ResetHandToInventory でまとめて静止するので、ここでは在庫に入れるだけ
            AddCard(cc.cardPrefab, cc.count, spawnImmediately: false);
        }
    }

    /// <summary>
    /// 現在の手札に空きがあるか
    /// </summary>
    public bool HasHandSpace()
    {
        return playerHand.childCount <= maxHandSize;
    }

    public bool HasHandSpace(int amount)
    {
        return playerHand.childCount + amount <= maxHandSize;
    }

    /// <summary>
    /// 在庫に追加し、手札にも即座に生成します。
    /// 手札に空きがなければ何もせず false を返します(購入拒否)。
    /// </summary>
    public bool AddCard(GameObject cardPrefab, int amount, bool spawnImmediately = true)
    {
        if (cardPrefab == null || amount <= 0) return false;

        if(spawnImmediately && !HasHandSpace(amount))
        {
            Debug.Log("[HandInventoryManager] 手札に空きがないため、追加できません");
            return false;
        }

        if(inventory.ContainsKey(cardPrefab))
        {
            inventory[cardPrefab] += amount;
        }
        else
        {
            inventory[cardPrefab] = amount;
        }

        if(spawnImmediately)
        {
            for(int i = 0; i < amount; i++)
            {
                SpawnCard(cardPrefab);
            }
        }

        return true;
    }

    /// <summary>
    /// カードを消す処理です。
    /// </summary>
    public void RemoveCard(GameObject cardPrefab, int amount)
    {
        if (cardPrefab == null || !inventory.ContainsKey(cardPrefab)) return;
        inventory[cardPrefab] = Mathf.Max(0, inventory[cardPrefab] - amount);
    }

    /// <summary>
    /// 現在の在庫の内容通りに手札を作り直します。
    /// 上限を超える分は生成されません
    /// </summary>
    public void ResetHandToInventory()
    {
        if(playerHand == null)
        {
            Debug.LogWarning("[HandInventoryManager] playerHandが設定されていません");
            return;
        }

        ClearHand();

        foreach(var pair in inventory)
        {
            GameObject cardPrefab = pair.Key;
            int count = pair.Value;

            for(int i = 0; i < count; i++)
            {
                if(playerHand.childCount >= maxHandSize)
                {
                    Debug.Log($"[HandInventoryManager] 手札が上限({maxHandSize} 枚に)達したため、生成を中止します");
                    return;
                }

                SpawnCard(cardPrefab);
            }
        }
    }

    private void ClearHand()
    {
        for(int i = playerHand.childCount -1; i >= 0; i--)
        {
            Destroy(playerHand.GetChild(i).gameObject);
        }
    }

    private void SpawnCard(GameObject cardPrefab)
    {
        if (cardPrefab == null) return;

        GameObject newCard = Instantiate(cardPrefab, playerHand);

        RectTransform rect = newCard.GetComponent<RectTransform>();
        if(rect != null)
        {
            rect.anchoredPosition = Vector2.zero;
            rect.localRotation = Quaternion.identity;
        }

        HandLayout handLayout = playerHand.GetComponent<HandLayout>();
        if(handLayout != null)
        {
            handLayout.ArrangeCards();
        }
    }
}
