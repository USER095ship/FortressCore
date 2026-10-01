using Unity.VisualScripting;
using UnityEngine;

/// <summary>
/// 指定したカードPrefabをPlyerHandに生成するスクリプトです
/// 山札処理・報酬などカードを増やす処理に利用してください
/// </summary>
public class CardSpawner : MonoBehaviour
{
    [Header("生成先の手札")]
    public Transform playerHand;

    [Header("自動生成設定")]
    public bool autoSpawn = true;
    public GameObject[] cardPool;
    public float spawnInterval = 10f;

    [Header("手札の上限")]
    public int maxHandSize = 6;

    void Start()
    {
        if(autoSpawn)
        {
            InvokeRepeating(nameof(AutoSpawnCard), spawnInterval, spawnInterval);
        }
    }

    private void AutoSpawnCard()
    {
        if(cardPool == null || cardPool.Length == 0)
        {
            Debug.LogWarning("[CardSpawner] cardPoolが空です");
            return;
        }

        GameObject chosenPrefab = cardPool[Random.Range(0, cardPool.Length)];
        SpawnCard(chosenPrefab);
    }

    /// <summary>
    /// 指定したカードPrefabを1枚、手札に生成します
    /// </summary>
    /// <param name="cardPrefab">生成するカードのPrefab(CardDrag付きのもの)</param>
    /// <returns>生成されたカードのGameObject(失敗時はnull)</returns>
    public GameObject SpawnCard(GameObject cardPrefab)
    {
        if(cardPrefab == null)
        {
            Debug.LogWarning("[CardSpawner] cardPrefabがnullです");
            return null;
        }
        if(playerHand == null)
        {
            Debug.LogWarning("[CardSpawner] playerHandが設定されていません");
            return null;
        }

        if(playerHand.childCount >= maxHandSize)
        {
            Debug.Log($"[CardSpawner] 手札が上限({maxHandSize}枚)に達しているため生成しませんでした");
            return null;
        }

        // 手札の子として生成する
        GameObject newCard = Instantiate(cardPrefab, playerHand);

        // 生成直後、位置が乱れないようリセットしておく
        RectTransform rect = newCard.GetComponent<RectTransform>();
        if(rect != null)
        {
            rect.anchoredPosition = Vector2.zero;
            rect.localRotation = Quaternion.identity;
        }

        // 手札のレイアウトを再計算して、詰まらないように整列させる
        HandLayout handLayout = playerHand.GetComponent<HandLayout>();
        if(handLayout != null)
        {
            handLayout.ArrangeCards();
        }

        return newCard;
    }

    /// <summary>
    /// オートスポーンを止める処理です
    /// </summary>
    public void StopAutoSpawn()
    {
        CancelInvoke(nameof(AutoSpawnCard));
    }

    /// <summary>
    /// オートスポーンを始める処理です
    /// </summary>
    public void StartAutoSpawn()
    {
        CancelInvoke(nameof(AutoSpawnCard));
        InvokeRepeating(nameof(AutoSpawnCard), spawnInterval, spawnInterval);
    }
}
