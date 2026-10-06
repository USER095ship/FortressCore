using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class MageAttack : Attack
{
    [SerializeField]
    private GameObject projectilePrefab;
    protected override void ActualAttack()
    {

        // 攻撃開始時のターゲットが
        // すでに消滅している場合は攻撃しない
        if (attackTarget == null)
            return;
        Debug.Log("たまうった");

        Shooting(target);
    }

    private void Shooting(Transform target)
    {
        if (projectilePrefab != null)
        {
            GameObject projectileGo = Instantiate(projectilePrefab, transform.position, transform.rotation);
            Debug.Log("たまうった2");

            if (projectileGo.TryGetComponent<TowerProjectile>(out var projectile))
            {
                // 弾から TowerProjectile を読み込み、初期設定メソッドを読んで値を渡す
                projectile.Initialize(target, damage);
            }
        }
    }
}
