using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class MageAttack : Attack
{
    [SerializeField]
    private GameObject projectile;
    protected override void ActualAttack()
    {

        // 攻撃開始時のターゲットが
        // すでに消滅している場合は攻撃しない
        if (attackTarget == null)
            return;


    }
    private void Shooting(Transform target)
    {
        GameObject projectileGo=Instantiate(projectile,localposition,this.rotation)

             if (projectileGO.TryGetComponent<TowerProjectile>(out var projectile))
        {
            // 弾から TowerProjectile を読み込み、初期設定メソッドを読んで値を渡す
            projectile.Initialize(currentTarget, damage);
        }
    }
}
