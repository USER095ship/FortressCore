using UnityEngine;
using System.Collections.Generic;
using System;

/// <summary>
/// デッキ(山札)と手札を分けて管理するスクリプトです。
/// ・DrawCards(n) でデッキからランダムに n 枚引く
/// ・ResetDeck() で手札をデッキに戻し、デッキをラウンド前の状態に戻す
/// ・StartRound(n) でオートドローを出来るようにし、スタート時の規定枚数引く
/// ・GetDeckContents() で現在のデッキの中身を取得できます
/// ・RemoveCardFromeDeck() でデッキから所持カードごと永久に削除できます
/// </summary>
public class DeckManager : MonoBehaviour
{
    [Header("手札")]
    public Transform playerHand;
    public int maxHandSize = 8;

    [Header("初期の所持カード構成")]
    public List<CardCount> startingCards;

    [Header("自動ドロー")]
    public bool autoDraw = true;
    public float drawInterval = 10f;

    [Header("ラウンド切り替え時の挙動")]
    [Tooltip("ON: 使ったカードも含め、所持カード全体からデッキを作り直す\nOFF: 使ったカードは戻らない(デッキ+手札に残っていたカードだけ戻る)")]
    public bool restoreUsedCards = true;

    /// <summary>
    /// デッキの中身が変わるたびに呼ばれます(UIの更新用)
    /// </summary>
    public event Action OnDeckChanged;

    private List<GameObject> collection = new List<GameObject>();           // 所持カード全体
    private List<GameObject> deck = new List<GameObject>();                 // 現在のデッキ(引くと減る)

    // 手札に出したカード(生成されたインスタンス → 元のPrefab)
    private Dictionary<GameObject, GameObject> handCards = new Dictionary<GameObject, GameObject>();

    private float drawTimer;

    public int DeckCount => deck.Count;

    void Awake()
    {
        foreach(CardCount cc in startingCards)
        {
            AddCard(cc.cardPrefab, cc.count);
        }
    }

    void Update()
    {
        if (!autoDraw) return;

        drawTimer += Time.deltaTime;
        if(drawTimer >= drawInterval)
        {
            drawTimer = 0f;
            DrawCards(1);
        }
    }

    /// <summary>
    /// カードを所持カードとデッキに追加します(ショップで買った時など)。
    /// 手札には出ず、デッキに入ります。
    /// </summary>
    public void AddCard(GameObject cardPrefab, int amount)
    {
        if (cardPrefab == null || amount <= 0) return;

        for(int i= 0; i < amount; i++)
        {
            collection.Add(cardPrefab);
            deck.Add(cardPrefab);
        }

        if(OnDeckChanged != null)
        {
            OnDeckChanged.Invoke();
        }
    }

    /// <summary>
    /// 現在のデッキの中身を、カードの種類ごとの枚数にまとめて返します(名前順)
    /// </summary>
    public List<CardCount> GetDeckContents()
    {
        Dictionary<GameObject, int> counts = new Dictionary<GameObject, int>();
        foreach(GameObject prefab in deck)
        {
            counts[prefab] = counts.TryGetValue(prefab, out int c) ? c + 1 : 1;
        }

        List<CardCount> result = new List<CardCount>();
        foreach(var pair in counts)
        {
            result.Add(new CardCount { cardPrefab = pair.Key, count = pair.Value });
        }

        result.Sort((a, b) => string.Compare(a.cardPrefab.name, b.cardPrefab.name, StringComparison.Ordinal));
        return result;
    }

    /// <summary>
    /// 指定したカードを1枚、デッキから削除します。所持カードからも削除されるので、
    /// 次ラウンド以降もデッキに戻りません。
    /// 今デッキに無いカード(手札に出ているなど)は削除できず、false を返します。
    /// </summary>
    public bool RemoveCardFromeDeck(GameObject cardPrefab)
    {
        if (cardPrefab == null) return false;

        int index = deck.IndexOf(cardPrefab);
        if(index < 0)
        {
            Debug.Log($"[DeckManager] {cardPrefab.name} は今のデッキにありません");
            return false;
        }

        deck.RemoveAt(index);
        collection.Remove(cardPrefab);

        if(OnDeckChanged != null)
        {
            OnDeckChanged.Invoke();
        }

        return true;
    }

    /// <summary>
    /// デッキからランダムに1枚削除します(所持カードからも永久に削除)
    /// </summary>
    /// <returns>削除したカードのPrefab(デッキが空なら null )/returns>
    public GameObject RemoveRandomCardFromeDeck()
    {
        if (deck.Count == 0) return null;

        GameObject prefab = deck[UnityEngine.Random.Range(0, deck.Count)];
        RemoveCardFromeDeck(prefab);
        return prefab;
    }

    /// <summary>
    /// デッキからランダムに count 枚引いて手札に加えます。
    /// デッキが空、または手札が上限なら、そこで止まります。
    /// </summary>
    /// <returns>実際に引けた枚数</returns>
    public int DrawCards(int count)
    {
        int drawn = 0;

        for(int i= 0; i < count; i++)
        {
            if(deck.Count == 0)
            {
                Debug.Log("[DeckManager] デッキが空です");
                break;
            }

            if(!HasHandSpace())
            {
                Debug.Log($"[DeckManager] 手札が上限({maxHandSize}枚)です");
                break;
            }

            int index = UnityEngine.Random.Range(0, deck.Count);
            GameObject prefab = deck[index];
            deck.RemoveAt(index);

            SpawnCard(prefab);
            drawn++;
        }

        if(drawn > 0)
        {
            if(OnDeckChanged != null)
            {
                OnDeckChanged.Invoke();
            }
        }

        return drawn;
    }

    /// <summary>
    /// 手札に空きがあるかの確認処理です
    /// </summary>
    public bool HasHandSpace()
    {
        return playerHand.childCount < maxHandSize;
    }

    /// <summary>
    /// 手札に残っているカード(ドラッグ中を含む)をデッキに戻し、手札を空にします。
    /// 発動中・発動済みのカードは戻しません。
    /// </summary>
    public void ReturnHandToDeck()
    {
        foreach(var pair in handCards)
        {
            GameObject instance = pair.Key;
            if (instance == null) continue;         // 使用済みですでに破棄されたカード

            CardDrag drag = instance.GetComponent<CardDrag>();
            if (drag != null && drag.IsConsumed) continue;

            // 手札に残っているカード、またはドラッグ中のカード
            deck.Add(pair.Value);

            instance.transform.SetParent(null);     // Destroyは次フレームまで反映されないので先に切り離す
            Destroy(instance);
        }

        handCards.Clear();
        Clearhand();

        if(OnDeckChanged != null)
        {
            OnDeckChanged.Invoke();
        }
    }

    /// <summary>
    /// 準備ラウンド開始時に呼びます。
    /// 手札をデッキに戻し、デッキをラウンド前の状態に戻します
    /// </summary>
    public void ResetDeck()
    {
        ReturnHandToDeck();

        if(restoreUsedCards)
        {
            // 使ったカードも含めて、所持カード全体からデッキを作り直す
            deck = new List<GameObject>(collection);
        }

        autoDraw = false;

        if(OnDeckChanged != null)
        {
            OnDeckChanged.Invoke();
        }
    }

    /// <summary>
    /// ラウンド開始時に呼びます。
    /// initialDrawCount 枚引いて、AutoDrawを始めます。
    /// </summary>
    public void StartRound(int initialDrawCount)
    {
        drawTimer = 0f;
        autoDraw = true;

        DrawCards(initialDrawCount);
    }

    private void Clearhand()
    {
        for(int i= playerHand.childCount - 1; i >= 0; i--)
        {
            Transform child = playerHand.GetChild(i);
            child.SetParent(null);                  // Destroyは次フレームまで反映されないので先に切り離す
            Destroy(child.gameObject);
        }
    }

    private void SpawnCard(GameObject cardPrefab)
    {
        GameObject newCard = Instantiate(cardPrefab, playerHand);
        handCards[newCard] = cardPrefab; // デッキに戻すときのために元Prefabを記録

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
