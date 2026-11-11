using UnityEngine;
using System.Collections.Generic;
using System;

/// <summary>
/// デッキ(山札)と手札を分けて管理するスクリプトです。
/// カード1枚は「Prefab + レベル」(CardKey)で管理します。
/// ・DrawCards(n) でデッキからランダムに n 枚引く
/// ・ResetDeck() で手札をデッキに戻し、デッキをラウンド前の状態に戻す
/// ・StartRound(n) でオートドローを出来るようにし、スタート時の規定枚数引く
/// ・GetDeckContents() で現在のデッキの中身を取得できます
/// ・RemoveCardFromeDeck() でデッキから所持カードごと永久に削除できます
/// ・TryMerge() で同じカード(同じレベル)を合成してレベルアップできます(昼のみ)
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

    [Header("合成(レベルアップ)")]
    [Tooltip("同じカード(同じレベル)が何枚そろうと合成できるか(2以上)")]
    [SerializeField] private int mergeCount = 3;
    [Tooltip("これ以上は上がらない最大レベル")]
    [SerializeField] private int maxLevel = 3;

    /// <summary>
    /// デッキの中身が変わるたびに呼ばれます(UIの更新用)
    /// </summary>
    public event Action OnDeckChanged;

    private List<CardKey> collection = new List<CardKey>();           // 所持カード全体
    private List<CardKey> deck = new List<CardKey>();                 // 現在のデッキ(引くと減る)

    // 手札に出したカード(生成されたインスタンス → 元のPrefab + レベル)
    private Dictionary<GameObject, CardKey> handCards = new Dictionary<GameObject, CardKey>();

    private float drawTimer;

    public int DeckCount => deck.Count;
    public int MergeCount => Mathf.Max(2, mergeCount);
    public int MaxLevel => Mathf.Max(1, maxLevel);

    void Awake()
    {
        foreach (CardCount cc in startingCards)
        {
            AddCard(cc.cardPrefab, cc.count, cc.level);
        }
    }

    void Update()
    {
        if (!autoDraw) return;

        drawTimer += Time.deltaTime;
        if (drawTimer >= drawInterval)
        {
            drawTimer = 0f;
            DrawCards(1);
        }
    }

    /// <summary>
    /// カードを所持カードとデッキに追加します(ショップで買った時など)。
    /// 手札には出ず、デッキに入ります。
    /// </summary>
    public void AddCard(GameObject cardPrefab, int amount, int level = 1)
    {
        if (cardPrefab == null || amount <= 0)
        {
            return;
        }

        CardKey key = new CardKey(cardPrefab, Mathf.Clamp(level, 1, MaxLevel));

        for (int i = 0; i < amount; i++)
        {
            collection.Add(key);
            deck.Add(key);
        }

        if (OnDeckChanged != null)
        {
            OnDeckChanged.Invoke();
        }
    }

    /// <summary>
    /// 現在のデッキの中身を、カードの種類ごとの枚数にまとめて返します(名前順)
    /// </summary>
    public List<CardCount> GetDeckContents()
    {
        Dictionary<CardKey, int> counts = new Dictionary<CardKey, int>();
        foreach (CardKey key in deck)
        {
            counts[key] = counts.TryGetValue(key, out int c) ? c + 1 : 1;
        }

        List<CardCount> result = new List<CardCount>();
        foreach (var pair in counts)
        {
            result.Add(new CardCount { cardPrefab = pair.Key.prefab, level = pair.Key.level, count = pair.Value });
        }

        result.Sort((a, b) =>
        {
            int byName = string.Compare(a.cardPrefab.name, b.cardPrefab.name, StringComparison.Ordinal);
            return byName != 0 ? byName : a.level.CompareTo(b.level);

        });
        return result;
    }

    /// <summary>
    /// 指定したカードを1枚、デッキから削除します。所持カードからも削除されるので、
    /// 次ラウンド以降もデッキに戻りません。
    /// 今デッキに無いカード(手札に出ているなど)は削除できず、false を返します。
    /// </summary>
    public bool RemoveCardFromeDeck(GameObject cardPrefab, int level)
    {
        if (cardPrefab == null) 
        { 
            return false;
        }

        CardKey key = new CardKey(cardPrefab, level);

        int index = deck.IndexOf(key);
        if (index < 0)
        {
            Debug.Log($"[DeckManager] {cardPrefab.name} (Lv{level})は今のデッキにありません");
            return false;
        }

        deck.RemoveAt(index);
        collection.Remove(key);

        if (OnDeckChanged != null)
        {
            OnDeckChanged.Invoke();
        }

        return true;
    }

    /// <summary>
    /// デッキからランダムに1枚削除します(所持カードからも永久に削除)
    /// </summary>
    /// <returns>削除したカードのPrefab(デッキが空なら null )/returns>
    public GameObject RemoveRandomCardFromeDeck(int levelLimit = int.MaxValue)
    {
        List<CardKey> candidates = deck.FindAll(k => k.level <= levelLimit);
        if (candidates.Count == 0)
        {
            return null;
        }

        CardKey key = deck[UnityEngine.Random.Range(0, candidates.Count)];
        RemoveCardFromeDeck(key.prefab, key.level);
        return key.prefab;
    }

    // ===== 合成 =====

    /// <summary>
    /// デッキにある、そのカード(Prefab + レベル)の枚数です
    /// </summary>
    public int CountInDeck(GameObject cardPrefab, int level)
    {
        CardKey key = new CardKey(cardPrefab, level);
        int n = 0;
        foreach(CardKey k in deck)
        {
            if (k.Equals(key)) n++;
        }
        return n;
    }

    /// <summary>
    /// 合成できるかのチェック処理です。
    /// 昼のみ。最大レベル未満・必要枚数が揃っているの3つを満たすと true です。
    /// </summary>
    public bool CanMerge(GameObject cardPrefab, int level)
    {
        if(cardPrefab == null)
        {
            return false;
        }
        if(level >= MaxLevel)
        {
            return false;
        }

        if(GameManager.Instance != null && !GameManager.Instance.IsDay)
        {
            return false;
        }

        return CountInDeck(cardPrefab, level) >= MergeCount;
    }

    /// <summary>
    /// 同じカード(同じレベル)を MergeCount 枚消して、レベルが1つ上のカードを1枚足します。
    /// デッキと所持カードの両方に反映されるので、次ラウンド以降も残ります。
    /// </summary>
    public bool TryMerge(GameObject cardPrefab, int level)
    {
        if(!CanMerge(cardPrefab, level))
        {
            return false;
        }

        CardKey source = new CardKey(cardPrefab, level);
        for(int i = 0; i< MergeCount; i++)
        {
            deck.Remove(source);
            collection.Remove(source);
        }

        CardKey result = new CardKey(cardPrefab, level + 1);
        deck.Add(result);
        collection.Add(result);

        Debug.Log($"[DeckManager] {cardPrefab.name}を合成しました(Lv{level} x {MergeCount} →Lv{level + 1})");

        if(OnDeckChanged != null)
        {
            OnDeckChanged.Invoke();
        }

        return true;
    }

    // ===== ドロー・手札 =====

    /// <summary>
    /// デッキからランダムに count 枚引いて手札に加えます。
    /// デッキが空、または手札が上限なら、そこで止まります。
    /// </summary>
    /// <returns>実際に引けた枚数</returns>
    public int DrawCards(int count)
    {
        int drawn = 0;

        for (int i = 0; i < count; i++)
        {
            if (deck.Count == 0)
            {
                Debug.Log("[DeckManager] デッキが空です");
                break;
            }

            if (!HasHandSpace())
            {
                Debug.Log($"[DeckManager] 手札が上限({maxHandSize}枚)です");
                break;
            }

            int index = UnityEngine.Random.Range(0, deck.Count);
            CardKey key = deck[index];
            deck.RemoveAt(index);

            SpawnCard(key);
            drawn++;
        }

        if (drawn > 0)
        {
            if (OnDeckChanged != null)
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
        foreach (var pair in handCards)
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

        if (OnDeckChanged != null)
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

        if (restoreUsedCards)
        {
            // 使ったカードも含めて、所持カード全体からデッキを作り直す
            deck = new List<CardKey>(collection);
        }

        autoDraw = false;

        if (OnDeckChanged != null)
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
        for (int i = playerHand.childCount - 1; i >= 0; i--)
        {
            Transform child = playerHand.GetChild(i);
            child.SetParent(null);                  // Destroyは次フレームまで反映されないので先に切り離す
            Destroy(child.gameObject);
        }
    }

    private void SpawnCard(CardKey key)
    {
        GameObject newCard = Instantiate(key.prefab, playerHand);
        handCards[newCard] = key; // デッキに戻すときのために元Prefabを記録

        CardLevel cardLevel = newCard.GetComponent<CardLevel>();
        if(cardLevel == null)
        {
            cardLevel = newCard.AddComponent<CardLevel>();
        }
        cardLevel.SetLevel(key.level);

        RectTransform rect = newCard.GetComponent<RectTransform>();
        if (rect != null)
        {
            rect.anchoredPosition = Vector2.zero;
            rect.localRotation = Quaternion.identity;
        }

        HandLayout handLayout = playerHand.GetComponent<HandLayout>();
        if (handLayout != null)
        {
            handLayout.ArrangeCards();
        }
    }
}
