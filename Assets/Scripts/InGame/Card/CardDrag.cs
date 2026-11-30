using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public enum CardType
{
    Building,   // 建造物生成カードの際に選ぶ
    Magic       // 魔法カードの際に選ぶ
}

/// <summary>
/// カードの基礎スクリプトです
/// Inspector上で建造物カードか魔法カードか選んで使用してください
/// </summary>
public class CardDrag : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    [Header("カード種別")]
    public CardType cardType = CardType.Building;

    public Transform cardParent;                        // ドロップ先
    private Transform originalParent;                   // このカードの元の親
    private Vector3 originalPosition;                   // このカードの元の位置
    private bool isDropped;                             // ドロップ成功フラグ
    private CanvasGroup canvasGroup;

    [Header("参照（未設定ならタグから自動取得）")]
    public Transform playerCanvas;
    public Transform zoomPoint;

    [Header("ズーム演出設定")]
    public float zoomScale = 1.5f;                      // 拡大率
    public float zoomMoveTime = 0.3f;                   // 中央へ移動する時間
    public float zoomHoldTime = 0.5f;                   // 中央で止めておく時間
    [Header("掴んだ時の表示")]
    [Tooltip("掴んでいる間のカードの大きさ")]
    public float dragScale = 0.6f;

    [Header("足元の大きさ")]
    [Tooltip("置いた時の足元の半径")]
    public float footprintRadius = 0f;
    [Header("配置位置(掴んだ位置からのずれ)")]
    [Tooltip("実際に出る場所を、マウス位置から画面の上方向へ、画面の高さの何割ずらすか")]
    public float placementOffsetRatio = 0.2f;
    [Tooltip("範囲を持たない効果(召喚・タワー)の円の半径")]
    public float previewRadius = 1f;

    [Header("発動効果")]
    public GameObject magicEffectPrefab;                // ICardEffectを実装したコンポーネント付きのPrefab

    private bool isPlayingnow = false;
    private Vector3 originalScale;

    private Vector3 dropWorldPos;                       // ドロップ時に確定したワールド上座標
    private bool effectStarted;                         // 発動が確定したか

    /// <summary>
    /// 今ドラッグ中のカードの一覧
    /// </summary>
    public static readonly System.Collections.Generic.HashSet<CardDrag> DraggingCards = new System.Collections.Generic.HashSet<CardDrag>();

    private bool isDragging;
    public bool IsDragging 
    {
        get { return isDragging; }
        private set
        {
            isDragging = value;
            if(value)
            {
                DraggingCards.Add(this);
            }
            else
            {
                DraggingCards.Remove(this);
            }
        }
    }
    public bool IsConsumed { get; private set; }        // 発動に使われたか

    // 11/18追加
    [Header("Appear_SE")]
    [SerializeField]
    protected AudioClip AppearSE;     // 当たった音

    [SerializeField, Range(0f, 1f)]
    protected float seVolume = 1f;

    // ButtleSEに追加してください、これ以上の追加は不要です
    public SEType type => SEType.Battle;


    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        originalScale = transform.localScale;           // 最初に今の大きさを記録する

        if (zoomPoint == null)
        {
            GameObject zoomObj = GameObject.FindWithTag("ZoomPoint");
            if (zoomObj != null)
            {
                zoomPoint = zoomObj.transform;
            }
            else
            {
                Debug.LogWarning("[CardDrag] Tag 'ZoomPoint' が付いたオブジェクトが見つかりませんでした。");
            }

        }

        if (playerCanvas == null)
        {
            GameObject handObj = GameObject.FindWithTag("PlayerCanvas");
            if (handObj != null)
            {
                playerCanvas = handObj.transform;
            }
            else
            {
                Debug.LogWarning("[CardDrag] Tag 'PlayerCanvas' が付いたオブジェクトが見つかりませんでした。");
            }
        }
    }

    void OnEnable()
    {
        GameManager.OnGameOver += HandleGameEnd;
        GameManager.OnGameClear += HandleGameEnd;
    }

    void OnDisable()
    {
        GameManager.OnGameOver -= HandleGameEnd;
        GameManager.OnGameClear -= HandleGameEnd;
    }

    void OnDestroy()
    {
        if (CardInfoPanel.Instance != null)
        {
            CardInfoPanel.Instance.Hide(this);
        }

        if (CardPlacementPreview.Instance != null)
        {
            CardPlacementPreview.Instance.Hide(this);
        }

        DraggingCards.Remove(this);

        if (isDropped && !effectStarted && cardParent != null)
        {
            DropPlace field = cardParent.GetComponent<DropPlace>();
            if (field != null) field.ReleaseReservation(dropWorldPos);
        }
    }

    void Update()
    {
        if(IsDragging && Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelDrag();
        }
    }

    /// <summary>
    /// ドラッグを取り消して、カードを元の位置に戻す
    /// </summary>
    private void CancelDrag()
    {
        IsDragging = false;
        if (CardInfoPanel.Instance != null)
        {
            CardInfoPanel.Instance.Hide(this);
        }

        if (CardPlacementPreview.Instance != null)
        {
            CardPlacementPreview.Instance.Hide(this);
        }

        canvasGroup.blocksRaycasts = true;
        ReturnToOriginalPosition();
    }

    /// <summary>
    /// ドラッグされ始めたときの処理です
    /// </summary>
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isPlayingnow) return;

        if (Time.timeScale <= 0f) return;

        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;

        IsDragging = true;

        originalPosition = transform.position;                  // 今の位置を元の位置にする
        originalParent = transform.parent;                      // 今の親を元の親にする
        isDropped = false;

        transform.SetParent(playerCanvas, true);                // カードの親をキャンバスに変更する
        transform.localScale = originalScale * dragScale;
        if(CardInfoPanel.Instance != null)
        {
            CardInfoPanel.Instance.Show(this);
        }
        canvasGroup.blocksRaycasts = false;                     // 当たり判定を消す

        if(CardPlacementPreview.Instance != null)
        {
            CardPlacementPreview.Instance.UpdatePreview(this, eventData.position);
        }

        // 手札から抜けた時、残ったカードを詰め直す
        HandLayout handLayout = originalParent.GetComponent<HandLayout>();
        if (handLayout != null)
        {
            handLayout.ArrangeCards();
        }
    }

    /// <summary>
    /// ドラッグ中の処理です
    /// </summary>
    public void OnDrag(PointerEventData eventData)
    {
        if (isPlayingnow || !IsDragging) return;
        transform.position = eventData.position;                // 今のマウスの位置をカードの位置にする
        if (CardPlacementPreview.Instance != null)
        {
            CardPlacementPreview.Instance.UpdatePreview(this, eventData.position);
        }
    }

    /// <summary>
    /// ドラッグを終えたときの処理です
    /// </summary>
    public void OnEndDrag(PointerEventData eventData)
    {
        if (!IsDragging) return;

        if(!isDropped && DropPlace.Current != null)
        {
            DropPlace.Current.TryDropCard(this, eventData.position);
        }

        IsDragging = false;
        if (CardInfoPanel.Instance != null)
        {
            CardInfoPanel.Instance.Hide(this);
        }

        if(CardPlacementPreview.Instance != null)
        {
            CardPlacementPreview.Instance.Hide(this);
        }

        if (isDropped)
        {
            Debug.Log($"[Card] OnEndDrag isDropped = {isDropped}");
            StartCoroutine(PlayMagicEffect());

            // SEを流す
            PlaySE(AppearSE);

        }
        else
        {
            canvasGroup.blocksRaycasts = true;                      // 当たり判定を入れる
            ReturnToOriginalPosition();
        }
    }

    /// <summary>
    /// 段々と移動していくための処理です
    /// </summary>
    /// <param name="fromePos">最初の位置</param>
    /// <param name="toPos">目標の位置</param>
    /// <param name="fromScale">最初の拡大値</param>
    /// <param name="toScale">目標の拡大値</param>
    /// <param name="duration">何秒かけるか</param>
    /// <returns></returns>
    private IEnumerator MoveAndScale(Vector3 fromePos, Vector3 toPos, Vector3 fromScale, Vector3 toScale, float duration)
    {
        // frome から to へと移動していく
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float ratio = Mathf.Clamp01(t / duration);
            transform.position = Vector3.Lerp(fromePos, toPos, ratio);
            transform.localScale = Vector3.Lerp(fromScale, toScale, ratio);
            yield return null;
        }
        transform.position = toPos;
        transform.localScale = toScale;
    }

    /// <summary>
    /// カードを置く場所がなかったときに元の場所に戻す処理です
    /// </summary>
    private void ReturnToOriginalPosition()
    {
        transform.SetParent(originalParent, false);             // カードの親を元の親に戻す
        transform.position = originalPosition;                  // カードの位置を元の位置に戻す
        transform.localScale = originalScale;

        // 手札に戻ったとき、再配置する
        HandLayout handLayout = originalParent.GetComponent<HandLayout>();
        if (handLayout != null)
        {
            handLayout.ArrangeCards();
        }
    }

    /// <summary>
    /// 置く場所があったとき、置かれた処理をするためのものです
    /// 必ず置く場所側でこの処理を呼び出してください
    /// </summary>
    /// <param name="dropParent">置く場所の親</param>
    public void NotifyDropped(Transform dropParent, Vector3 worldPos)
    {
        cardParent = dropParent;
        dropWorldPos = worldPos;
        isDropped = true;
    }

    /// <summary>
    /// 夜かどうかの判定処理
    /// </summary>
    private bool IsNightNow()
    {
        return GameManager.Instance == null || GameManager.Instance.IsNight;
    }

    /// <summary>
    /// 発動せずにカードを手札へ戻す
    /// </summary>
    private void CancelPlay()
    {
        DropPlace field;
        if(cardParent != null)
        {
            field  = cardParent.GetComponent<DropPlace>();
        }
        else
        {
            field = null;
        }

        if (field != null) field.ReleaseReservation(dropWorldPos);

        transform.localScale = originalScale;
        canvasGroup.blocksRaycasts = true;
        isDropped = false;
        IsConsumed = false;
        isPlayingnow = false;

        ReturnToOriginalPosition();
    }


    /// <summary>
    /// 魔法カードの演出と発動処理をする為のものです
    /// </summary>
    private IEnumerator PlayMagicEffect()
    {
        isPlayingnow = true;

        Debug.Log($"[CardDrag] PlayMagicEffect開始 cardParent={cardParent.name}, position={cardParent.position}");
        // 最初にズームして見せる
        yield return StartCoroutine(MoveAndScale(transform.position, zoomPoint.position, transform.localScale,
                                                 originalScale * zoomScale, zoomMoveTime));

        yield return new WaitForSeconds(zoomHoldTime);

        if(!IsNightNow())
        {
            CancelPlay();
            yield break;
        }

        IsConsumed = true;
        effectStarted = true;

        DropPlace field = cardParent.GetComponent<DropPlace>();     // 置いたところからDropPlaceを読み取り、fieldに格納する

        Vector3 effectSpawnPos = cardParent.position;               // エフェクトを始める地点・回転を設定する
        Quaternion effectSpawnRot = cardParent.rotation;
        Debug.Log($"[CardDrag] effectSpawnPos={effectSpawnPos}");

        GameObject effectObj = null;                                // エラー防止のためnullで初期設定
        ICardEffect effect = null;

        if (magicEffectPrefab != null)
        {
            effectObj = Instantiate(magicEffectPrefab, effectSpawnPos, effectSpawnRot);     // nullのままでなければ、effectObjのクローンを作る
            effect = effectObj.GetComponent<ICardEffect>();

            // カードのレベルを、効果に渡す(ILevelAwareを実装していれば)
            CardLevel cardLevelComponent = GetComponent<CardLevel>();
            int cardLevel;
            if(cardLevelComponent != null)
            {
                cardLevel = cardLevelComponent.Level;
            }
            else
            {
                cardLevel = 1;
            }
            foreach(ILevelAware aware in effectObj.GetComponentsInChildren<ILevelAware>())
            {
                aware.SetLevel(cardLevel);
            }
            
        }

        GameObject cardObj = gameObject;
        Transform casterTransform = transform;

        if (effect != null)
        {
            MonoBehaviour effectRunner = effect as MonoBehaviour;                           // 変数 effect を MonoBehaviour として effectRunner に格納する
            if (effectRunner != null)
            {
                effectRunner.StartCoroutine(RunEffectAndCleanup(effect, effectObj, cardObj, casterTransform, field, dropWorldPos));
            }
            else
            {
                Debug.LogWarning("[CardDrag] effect が MonoBehaviour を継承していません");
                if (field != null) field.ReleaseReservation(dropWorldPos);
                if (effectObj != null)
                {
                    Destroy(effectObj);
                }
                Destroy(cardObj);
            }
        }
        else
        {
            if (magicEffectPrefab != null)
            {
                Debug.LogWarning($"[CardDrag]{magicEffectPrefab.name} に ICardEffect を実装したコンポーネントがありません");
            }
            if (field != null) field.ReleaseReservation(dropWorldPos);
            if (effectObj != null)
            {
                Destroy(effectObj);
            }
            Destroy(cardObj);
        }

        isPlayingnow = false;
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 魔法の発動・破棄を行う
    /// 効果の完了を待ってから演出オブジェクトとカード本体をまとめて破棄する処理です
    /// 必ず「生きているオブジェクト(effectRunner)」側で実行させること
    /// </summary>
    private IEnumerator RunEffectAndCleanup(ICardEffect effect, GameObject effectObj, GameObject cardObj, Transform caster, DropPlace field, Vector3 targetPosition)
    {
        // 魔法の効果を発動する
        yield return effect.Activate(caster, field, targetPosition);

        yield return null;
        if (field != null) field.ReleaseReservation(targetPosition);


        // 発動後にエフェクトとカードを破棄する
        if (effectObj != null)
        {
            Destroy(effectObj);
        }
        if (cardObj != null)
        {
            Destroy(cardObj);
        }
    }

    /// <summary>
    /// ゲーム終了時、ドラッグ中・演出中のカードを片付ける。
    /// すでに発動したカード(effectStarted)は、魔法側に任せる
    /// </summary>
    private void HandleGameEnd()
    {
        if (effectStarted) return;
        if (!IsDragging && !isPlayingnow) return;

        Destroy(gameObject);
    }

    /// <summary>
    /// マウスのスクリーン座標を、実際に出る場所のスクリーン座標にずらす
    /// </summary>
    public Vector2 ToTargetScreen(Vector2 pointerScreen)
    {
        return pointerScreen + new Vector2(0f, Screen.height * placementOffsetRatio);
    }

    /// <summary>
    /// 配置プレビューの円の半径
    /// </summary>
    public float GetPreviewRadius()
    {
        CardLevel cardLevel = GetComponent<CardLevel>();
        int level = cardLevel != null ? cardLevel.Level : 1;

        if(magicEffectPrefab != null)
        {
            foreach(IPreviewRadius provider in magicEffectPrefab.GetComponentsInChildren<IPreviewRadius>(true))
            {
                return provider.GetPreviewRadius(level);
            }
        }
        return previewRadius;
    }


    /// <summary>
    /// バトルSE用
    /// プロパティでバトルタイプを持たせる
    /// SEを出すためのメソッド、BGMMangerの同名のメソッドを使用する
    /// </summary>
    /// <param name="clip">使用するSE</param>
    protected void PlaySE(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (SoundManager.Instance == null)
        {
            return;
        }

        SoundManager.Instance.PlaySE(clip, seVolume, type);
    }
}