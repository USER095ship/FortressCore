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

    private readonly List<Vector3> reservedPositions = new List<Vector3>();

    public void OnDrop(PointerEventData eventData)                      // ドロップされたときに行う処理
    {
        if (eventData.pointerDrag == null) return;
        if (Time.timeScale <= 0f) return;
        CardDrag card = eventData.pointerDrag.GetComponent<CardDrag>(); // ドラッグしてきた情報からCardDragを取得
        if (card == null) return;
        if (!card.IsDragging) return;

        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing) return;
        if (GameManager.Instance != null && !GameManager.Instance.IsNight) return;

        Vector3 dropWorldPos = ScreenPointToFieldPosition(eventData.position);

        if (card.cardType == CardType.Building)
        {
            if(!CanPlaceBuilding(dropWorldPos))
            {
                Debug.Log($"[DropPlace] 周囲に建造物か予約があるため置けません： {dropWorldPos}");
                return;                                                 // 置かれてる場合はここで処理を抜けるので、この後の処理は行われない
            }

            // 置けると決まったので、位置を予約する
            reservedPositions.Add(dropWorldPos);
        }

        Debug.Log($"[DropPlace] Dropped on : {this.gameObject.name}, root : {this.transform.name}");
        card.NotifyDropped(this.transform, dropWorldPos);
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
    /// スクリーン座標を、このField上のワールド座標に変換します
    /// </summary>
    private Vector3 ScreenPointToFieldPosition(Vector2 screenPos)
    {
        // raycastでscreen位置をField位置に変換します
        Ray ray = Camera.main.ScreenPointToRay(screenPos);
        Plane fieldPlane = new Plane(transform.up, transform.position);

        if (fieldPlane.Raycast(ray, out float enter))
        {
            return ray.GetPoint(enter);
        }

        return transform.position;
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
