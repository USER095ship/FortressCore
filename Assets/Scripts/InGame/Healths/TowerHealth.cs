using UnityEngine;

public class TowerHealth : Health
{
    // タワーがダメージを受ける間隔
    [Header("AutoBreakTower")]
    [SerializeField]
    private float takeDamageInterval = 20f;
    private float takeDamageTimer = 0f;


    // 一定時間ごとに最大体力の十分の一のダメージを受ける
    protected override void Update()
    {
        takeDamageTimer += Time.deltaTime;

        if (takeDamageTimer > takeDamageInterval)
        {
            takeDamageTimer = 0f;

            Damage(maxHP / 30);
        }
    }

    protected override void PlayDeathEffect()
    {

    }
}
