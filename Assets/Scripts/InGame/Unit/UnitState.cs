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