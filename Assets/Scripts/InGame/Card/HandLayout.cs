using UnityEngine;
using System.Collections;

/// <summary>
/// 手札内のカードを、枚数に応じて自動的に間隔調整しながら並べるスクリプトです
/// PlayerHand(手札の親オブジェクト)にアタッチしてください
/// </summary>
public class HandLayout : MonoBehaviour
{
    [Header("レイアウト設定")]
    public float maxHandWidth = 800f;       // 手札全体が使える最大の横幅
    public float maxCardSpacing = 120f;     // カードが少ない時の、カード間隔の最大値
    public float minCardSpacing = 20f;      // カードが多い時の、カード間隔の最小値(これ以上は縮まない時、被らない保証)

    [Header("アニメーション設定")]
    public float layoutMoveTime = 0.2f;     // 再配置時の移動にかける時間

    /// <summary>
    /// 手札内の全カードを、現在の枚数に応じて再配置します
    /// カードの追加/削除があった直後に呼んでください
    /// </summary>
    public void ArrangeCards()
    {
        int count = transform.childCount;
        if (count == 0) return;

        RectTransform firstCard = transform.GetChild(0) as RectTransform;
        float cardWidth = firstCard != null ? firstCard.rect.width : 100f;

        float spacing;
        if(count <= 1)
        {
            spacing = maxCardSpacing;
        }
        else
        {
            // 「全カードを並べたときにmaxHandWidthに収まる間隔」を逆算する
            spacing = (maxHandWidth - cardWidth) / (count - 1);
            // 間隔が広すぎ/狭すぎにならないようにクランプ(minCardSpacingが被らない下限)
            spacing = Mathf.Clamp(spacing, minCardSpacing, maxCardSpacing);
        }

        float totalWidth = cardWidth + spacing * (count - 1);
        float startX = -totalWidth / 2f + cardWidth / 2f;

        for(int i = 0; i < count; i++)
        {
            RectTransform card = transform.GetChild(i) as RectTransform;
            if (card == null) continue;

            Vector2 targetPos = new Vector2(startX + spacing * i, 0f);
            StartCoroutine(MoveCardTo(card, targetPos));
        }
    }

    private IEnumerator MoveCardTo(RectTransform card, Vector2 targetAnchoredPos)
    {
        Vector2 startPos = card.anchoredPosition;
        float t = 0f;

        while(t < layoutMoveTime)
        {
            // 途中でカードが手札から抜かれた場合(ドラッグ開始等)は追跡を中断する
            if (card == null || card.parent != transform) yield break;

            t += Time.deltaTime;
            float ratio = Mathf.Clamp01(t / layoutMoveTime);
            card.anchoredPosition = Vector2.Lerp(startPos, targetAnchoredPos, ratio);
            yield return null;
        }

        if(card != null && card.parent == transform)
        {
            card.anchoredPosition = targetAnchoredPos;
        }
    }
}
