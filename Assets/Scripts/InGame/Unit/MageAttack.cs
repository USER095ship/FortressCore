using UnityEngine;

public class MageAttack : Attack
{
    [SerializeField]
    private GameObject projectilePrefab;
    protected override void ActualAttack()
    {
        // 攻撃開始時のターゲットが
        // すでに消滅している場合は攻撃しない
        if (attackTarget == null)
        {
            return;
        }

        // 発射時のエフェクトの処理
        SpawnEffect();

        Shooting(target);

        // 攻撃ログ
        Debug.Log(
            $"{name} が {target.name} を攻撃しました。"
        );

        // 今回の攻撃対象をクリア
        attackTarget = null;
    }



    private void Shooting(Transform target)
    {
        if (projectilePrefab != null)
        {
            GameObject projectileGo = Instantiate(projectilePrefab, transform.position, transform.rotation);

            // 弾から TowerProjectile を読み込み、あったら変数projectileに入れる
            if (projectileGo.TryGetComponent<TowerProjectile>(out var projectile))
            {
                projectile.Initialize(target, damage);
            }
        }
    }



    // エフェクトを指定した位置・向きで出す
    private void SpawnEffect()
    {
        if (attackEffectPrefab == null)
        {
            return;
        }

        if (attackEffectPoint == null)
        {
            return;
        }

        GameObject effect = Instantiate(
            attackEffectPrefab,
            attackEffectPoint.position,
            attackEffectPoint.rotation
        );

        // Particle Systemを再生
        ParticleSystem[] particles =
            effect.GetComponentsInChildren<ParticleSystem>();

        foreach (ParticleSystem particle in particles)
        {
            particle.Play();
        }

        PlaySE(hitSE);

        // 一定時間後に削除
        Destroy(effect, attackEffectDestroyTime);
    }


}
