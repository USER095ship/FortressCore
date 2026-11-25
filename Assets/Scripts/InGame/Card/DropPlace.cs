using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

/// <summary>
/// カードを出せる場所にアタッチするスクリプトです
/// </summary>
public class DropPlace : MonoBehaviour, IDropHandler
{
    [Header("建造物の設置制限")]
    [SerializeField] private float buildingSpacing = 1.5f;              // 半径内に他の建造物があるか
    [SerializeField] private LayerMask buildingLayer;                   // 建造物のレイヤー

    private static readonly List<DropPlace> activePlaces = new List<DropPlace>();
    public static DropPlace Current => activePlaces.Count > 0 ? activePlaces[0] : null;
    private readonly List<Vector3> reservedPositions = new List<Vector3>();

    private void OnEnable() { activePlaces.Add(this); }
    private void OnDisable() { activePlaces.Remove(this); }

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
        if (GameManager.Instance != null && !GameManager.Instance.IsNight)
        {
            return false;
        }

        Vector3 targetScreen = card.ToTargetScreen(pointerScreen);

        if (!TryScreenToField(targetScreen, out Vector3 dropWorldPos))
        {
            return false;
        }

        if (!CanPlaceAt(card, dropWorldPos))
        {
            Debug.Log($"[DropPlace] ここには置けません：{dropWorldPos}");
            return false;
        }

        if (card.cardType == CardType.Building)
        {
            reservedPositions.Add(dropWorldPos);
        }

        Debug.Log($"[DropPlace] Dropped on : {this.gameObject.name}, root : {this.transform.name}");
        card.NotifyDropped(this.transform, dropWorldPos);
        return true;
    }

    /// <summary>
    /// その場所にカードを出せるか
    /// </summary>
    public bool CanPlaceAt(CardDrag card, Vector3 worldPos)
    {
        if(GameManager.Instance != null && !GameManager.Instance.IsNight)
        {
            return false;
        }

        if(!IsInsideField(worldPos))
        {
            return false;
        }

        if(card.cardType == CardType.Building && !CanPlaceBuilding(worldPos))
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
        if(collider == null)
        {
            return true;
        }

        Bounds bounds = collider.bounds;
        return pos.x >= bounds.min.x && pos.x <= bounds.max.x && pos.z >= bounds.min.z && pos.z <= bounds.max.z;
    }

    /// <summary>
    /// 指定位置の周囲に建造物がなければ true を返します。
    /// </summary>
    private bool CanPlaceBuilding(Vector3 position)
    {
        // 指定位置を中心の弾の中に指定レイヤーのコライダーが1つでもあればtrue
        if(Physics.CheckSphere(position, buildingSpacing, buildingLayer))
        {
            return false;
        }
        // 近くに予約されているかの確認
        float sqrSpacing = buildingSpacing * buildingSpacing;
        foreach(Vector3 reserved in reservedPositions)
        {
            if((reserved - position).sqrMagnitude < sqrSpacing)
            {
                return false;
            }
        }
        // 全部を抜けれれば置ける
        return true;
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
        Plane fieldPlane = new Plane(transform.up, transform.position);

        if (fieldPlane.Raycast(ray, out float enter))
        {
            worldPos = ray.GetPoint(enter);
            return true;
        }

        return false;
    }

    /// <summary>
    /// 予約を解除します。
    /// </summary>
    public void ReleaseReservation(Vector3 position)
    {
        // 条件が成立するものを全部削除。 position との距離の2乗が0.01未満の予約を削除　微妙に座標ずれしていた時の対策
        reservedPositions.RemoveAll(p => (p-position).sqrMagnitude < 0.01f);
    }
}
