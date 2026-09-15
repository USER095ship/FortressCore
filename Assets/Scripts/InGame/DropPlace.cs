using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// カードを出せる場所にアタッチするスクリプトです
/// </summary>
public class DropPlace : MonoBehaviour, IDropHandler
{
    private bool isOccupied = false; // このFieldに既にカードが置かれているか

    public void OnDrop(PointerEventData eventData) // ドロップされたときに行う処理
    {
        CardDrag card = eventData.pointerDrag.GetComponent<CardDrag>(); // ドラッグしてきた情報からCardDragを取得
        if (card == null) return;

        if (card.cardType == CardType.Building && isOccupied)
        {
            // 既に何か置かれている場合は、ドロップを受け付けない
            Debug.Log($"[DropPlace] {gameObject.name} は既に使用中のため置けません");
            return; // 置かれてる場合はここで処理を抜けるので、この後の処理は行われない
        }

        Debug.Log($"[DropPlace] Dropped on : {this.gameObject.name}, root : {this.transform.name}");
        card.NotifyDropped(this.transform);

        // 建造物カードのみ置かれたフラグを立てる
        if (card.cardType == CardType.Building)
        {
            isOccupied = true;
        }
    }

    /// <summary>
    /// カードが手札に戻る/破棄されるなど、Fieldが空になった時に呼ぶ処理です
    /// </summary>
    public void ClearOccupied()
    {
        isOccupied = false;
    }
}
