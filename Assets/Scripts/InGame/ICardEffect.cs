using System.Collections;
using UnityEngine;

/// <summary>
/// 魔法カードの効果を実装する時使用するインターフェースです
/// 新しい魔法を作るときは、これを実装した効果専用スクリプトを作成してください。
/// </summary>
public interface ICardEffect
{
    /// <summary>
    /// 効果を実行します。処理が終わるまでyieldで待機してください
    /// </summary>
    /// <param name="caster">この魔法を発動したカード(発動元)のTransform</param>
    /// <param name="field">魔法が発動されたField(DropPlace)</param>
    /// <param name="targetPosition">効果を発生させたいワールド座標</param>
    IEnumerator Activate(Transform caster, DropPlace Field, Vector3 targetPosition);
}
