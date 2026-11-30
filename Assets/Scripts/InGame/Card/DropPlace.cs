using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;
using UnityEngine.SocialPlatforms.GameCenter;

/// <summary>
/// カードを出せる場所にアタッチするスクリプトです
/// </summary>
public class DropPlace : MonoBehaviour, IDropHandler
{

    public enum PlacementResult
    {
        NoGround,       // 地面に光線が当たらない
        Invalid,        // 地面はあるが置けない
        Valid           // 置ける
    }

    public static DropPlace Instance { get; private set; }

    [Header("地面の判定(Raycast)")]
    [Tooltip("地面のレイヤー")]
    [SerializeField] private LayerMask groundLayers;
    [SerializeField] private float maxRayDistance = 300f;

    [Header("置ける範囲の判定(PlacementArea)")]
    [Tooltip("PlacementArea を付けたコライダーのレイヤー")]
    [SerializeField] private LayerMask placementAreaLayers;
    [Tooltip("地面の点から、上下にどれだけ離れた範囲コライダーまで拾うか")]
    [SerializeField] private float areaVerticalTolerance = 3f;
    [Tooltip("足元の演習を、何点で調べるか")]
    [SerializeField] private int footprintSamples = 8;

    [Header("建造物の設置制限")]
    [SerializeField] private float buildingSpacing = 1.5f;              // 半径内に他の建造物があるか
    [SerializeField] private LayerMask buildingLayer;                   // 建造物のレイヤー

    private readonly List<Vector3> reservedPositions = new List<Vector3>();
    private readonly Collider[] areaBuffer = new Collider[16];


    public static DropPlace Current => Instance;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogWarning("[DropPlace] シーンに複数あります");
        }
        Instance = this;

        if (groundLayers.value == 0)
        {
            Debug.LogWarning("[DropPlace] GroundLayers が設定されていません");
        }
        if (placementAreaLayers.value == 0)
        {
            Debug.LogWarning("[DropPlace] PlacementAreaLayers が設定されていません");
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void OnDrop(PointerEventData eventData)                      // ドロップされたときに行う処理
    {
        if (eventData.pointerDrag == null)
        {
            return;
        }
        CardDrag card = eventData.pointerDrag.GetComponent<CardDrag>(); // ドラッグしてきた情報からCardDragを取得
        if (card == null)
        {
            return;
        }

        TryDropCard(card, eventData.position);
    }

    /// <summary>
    /// カードをずらした地点に置けるか試して、置けるなら置く
    /// </summary>
    public bool TryDropCard(CardDrag card, Vector2 pointerScreen)
    {
        if (card == null || !card.IsDragging)
        {
            return false;
        }
        if (Time.timeScale <= 0f)
        {
            return false;
        }
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return false;
        }

        Vector2 targetScreen = card.ToTargetScreen(pointerScreen);

        if (EvaluatePlacement(card, targetScreen, out Vector3 dropWorldPos) != PlacementResult.Valid)
        {
            return false;
        }

        if (card.cardType == CardType.Building)
        {
            reservedPositions.Add(dropWorldPos);
        }

        Debug.Log($"[DropPlace] Dropped on : {this.gameObject.name} / {dropWorldPos}");
        card.NotifyDropped(this.transform, dropWorldPos);
        return true;
    }

    /// <summary>
    /// その場所にカードを出せるか
    /// </summary>
    public bool CanPlaceAt(CardDrag card, Vector3 worldPos)
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsNight)
        {
            return false;
        }

        if (!IsInsideField(worldPos))
        {
            return false;
        }

        if (card.cardType == CardType.Building && !CanPlaceBuilding(worldPos))
        {
            return false;
        }

        return true;
    }

    /// <summary>
    /// フィールドのコライダーの範囲内か
    /// </summary>
    private bool IsInsideField(Vector3 pos)
    {
        Collider collider = GetComponent<Collider>();
        if (collider == null)
        {
            return true;
        }

        Bounds bounds = collider.bounds;
        return pos.x >= bounds.min.x && pos.x <= bounds.max.x && pos.z >= bounds.min.z && pos.z <= bounds.max.z;
    }

    /// <summary>
    /// その画面位置に、カードを置けるか調べます
    /// </summary>
    public PlacementResult EvaluatePlacement(CardDrag card, Vector2 targetScreen, out Vector3 position)
    {
        position = transform.position;

        if (!TryScreenToField(targetScreen, out Vector3 ground))
        {
            Debug.Log("[Place] 地面に当たりませんでした");
            return PlacementResult.NoGround;
        }
        position = ground;

        if (GameManager.Instance != null && !GameManager.Instance.IsNight)
        {
            Debug.Log("[Place] 夜ではありません");
            return PlacementResult.Invalid;
        }

        bool groundCheck = IsFootprintPlaceable(ground, card.cardType, card.footprintRadius);
        Debug.Log($"[Place] 判定：ゾーン内={groundCheck} / 位置 = {ground}");

        if (!groundCheck)
        {
            return PlacementResult.Invalid;
        }

        if (card.cardType == CardType.Building && !CanPlaceBuilding(position))
        {
            return PlacementResult.Invalid;
        }

        return PlacementResult.Valid;
    }

    /// <summary>
    /// スクリーン座標を、ワールド座標に変換します
    /// </summary>
    public bool TryScreenToField(Vector2 screenPos, out Vector3 worldPos)
    {
        worldPos = transform.position;

        Camera cam = Camera.main;
        if (cam == null)
        {
            return false;
        }

        // raycastでscreen位置をField位置に変換します
        Ray ray = cam.ScreenPointToRay(screenPos);
        if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, groundLayers, QueryTriggerInteraction.Ignore))
        {
            worldPos = hit.point;
            return true;
        }
        return false;
    }


    public float GetGroundY(Vector3 p, float fallbackY)
    {
        Vector3 origin = new Vector3(p.x, p.y + 10f, p.z);
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 40f, groundLayers, QueryTriggerInteraction.Ignore))
        {
            return hit.point.y;
        }
        return fallbackY;
    }


    private bool IsFootprintPlaceable(Vector3 center, CardType type, float radius)
    {
        if (!IsPointPlaceable(center, type))
        {
            return false;
        }
        if (radius <= 0.01f)
        {
            return true;
        }

        int samples = Mathf.Max(4, footprintSamples);
        for (int i = 0; i < samples; i++)
        {
            float angle = (i / (float)samples) * Mathf.PI * 2f;
            Vector3 p = center + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;

            p.y = GetGroundY(p, center.y);

            if (!IsPointPlaceable(p, type))
            {
                return false;
            }
        }

        return true;
    }


    private bool IsPointPlaceable(Vector3 point, CardType type)
    {
        int count = Physics.OverlapCapsuleNonAlloc(
            point + Vector3.down * areaVerticalTolerance,
            point + Vector3.up * areaVerticalTolerance,
            0.02f,
            areaBuffer,
            placementAreaLayers,
            QueryTriggerInteraction.Collide);

        Debug.Log($"[Zone] 拾ったコライダー数 = {count} / 位置 = {point}");

        bool insideAllowed = false;

        for (int i = 0; i < count; i++)
        {
            PlacementArea area = areaBuffer[i].GetComponentInParent<PlacementArea>();
            if (area == null || !area.AppliesTo(type))
            {
                continue;
            }

            if (area.isForbidden)
            {
                return false;
            }

            insideAllowed = true;
        }

        return insideAllowed;
    }

    /// <summary>
    /// 指定位置の周囲に建造物がなければ true を返します。
    /// </summary>
    private bool CanPlaceBuilding(Vector3 position)
    {
        // 指定位置を中心の弾の中に指定レイヤーのコライダーが1つでもあればtrue
        if (Physics.CheckSphere(position, buildingSpacing, buildingLayer))
        {
            return false;
        }
        // 近くに予約されているかの確認
        float sqrSpacing = buildingSpacing * buildingSpacing;
        foreach (Vector3 reserved in reservedPositions)
        {
            if ((reserved - position).sqrMagnitude < sqrSpacing)
            {
                return false;
            }
        }
        // 全部を抜けれれば置ける
        return true;
    }

    /// <summary>
    /// 予約を解除します。
    /// </summary>
    public void ReleaseReservation(Vector3 position)
    {
        // 条件が成立するものを全部削除。 position との距離の2乗が0.01未満の予約を削除　微妙に座標ずれしていた時の対策
        reservedPositions.RemoveAll(p => (p - position).sqrMagnitude < 0.01f);
    }
}
