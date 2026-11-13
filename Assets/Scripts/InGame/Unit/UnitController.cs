using UnityEngine;

/// <summary>
/// ユニットの状態
/// </summary>
public enum UnitState
{
    // ターゲットがまだ決まっていない
    Searching,

    // 相手メインタワーをターゲットにして移動中(途中で敵を索敵する)
    MovingToTower,

    // 敵ユニットをターゲットにして追跡・攻撃中
    ChasingEnemy
}

/// <summary>
/// ターゲットと状態を1か所で持つ司令塔スクリプト
/// Search / Movement / Attack がここからターゲットを読み取るのがメインの役割
/// ステイトマシーンとしての役割は無く、ただ状態を切り替えているだけ
/// </summary>
public class UnitController : MonoBehaviour
{
    // 現在のターゲット
    public Transform Target { get; private set; }

    // 相手のメインタワー
    public Transform MainTower { get; set; }

    // 現在の状態
    public UnitState State { get; private set; } = UnitState.Searching;

    /// <summary>
    /// ターゲットを設定し、状態も同時に更新する
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        Target = newTarget;

        // ターゲットがメインタワーならタワー移動中、それ以外は敵追跡中
        State = (newTarget == MainTower)
            ? UnitState.MovingToTower
            : UnitState.ChasingEnemy;
    }
}