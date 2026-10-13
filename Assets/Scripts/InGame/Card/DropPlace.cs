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

    public void OnDrop(PointerEventData eventData) // ドロップされたときに行う処理
    {
        CardDrag card = eventData.pointerDrag.GetComponent<CardDrag>(); // ドラッグしてきた情報からCardDragを取得
        if (card == null) return;

        if (card.cardType == CardType.Building)
        {
            Vector3 dropWorldPos = ScreenPointToFieldPosition(eventData.position);
            // 既に何か置かれている場合は、ドロップを受け付けない
            Debug.Log($"[DropPlace] {gameObject.name} は既に使用中のため置けません");
            return; // 置かれてる場合はここで処理を抜けるので、この後の処理は行われない
        }

        Debug.Log($"[DropPlace] Dropped on : {this.gameObject.name}, root : {this.transform.name}");
        card.NotifyDropped(this.transform);

        // 建造物カードのみ置かれたフラグを立てる
        //if (card.cardType == CardType.Building)
        //{
        //    isOccupied = true;
        //}
    }

    /// <summary>
    /// 指定位置の周囲に建造物がなければ true を返します。
    /// </summary>
    private bool CanPlaceBuilding(Vector3 position)
    {
        return true;
    }

    /// <summary>
    /// スクリーン座標を、このField上のワールド座標に変換します
    /// </summary>
    private Vector3 ScreenPointToFieldPosition(Vector2 screenPos)
    {
        return transform.position;
    }

    /// <summary>
    /// 予約を解除します。
    /// </summary>
    public void ReleaseReservation(Vector3 position)
    {

    }
}
