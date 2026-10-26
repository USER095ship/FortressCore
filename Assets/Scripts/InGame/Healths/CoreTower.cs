using UnityEngine;

public class CoreTower : Health
{
    public enum Owner
    {
        Player,
        Enemy
    }

    [Header("所属")]
    [SerializeField] private Owner owner;

    [SerializeField] private Transform towerPotision;

    [SerializeField] private GameObject hideTarget;

    private bool isDestroyed = false;

    public override void Damage(int damage)
    {
        if (isDestroyed)
        {
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        // ダメージ分HPを減らす
        currentHP -= damage;

        // currentHPと0を比べて、大きい方を返すので体力が0未満にならない
        currentHP = Mathf.Max(currentHP, 0);

        // HPゲージを更新
        UpdateHPBar();

        Debug.Log("[" + owner + "] コアタワーの残りHP：" + currentHP);

        if (currentHP <= 0)
        {
            currentHP = 0;
            DestroyCore();
        }
    }

    private void DestroyCore()
    {
        if (isDestroyed)
        {
            return;
        }
        isDestroyed = true;

        Debug.Log("[" + owner + "]コアタワーが破壊されました");

        bool playerLost = owner == Owner.Player;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.EndGame(playerLost);
        }

        if (GameEndDirector.Instance != null)
        {
            GameEndDirector.Instance.PlayStart(playerLost);
        }
        else
        {
            Debug.LogError("[CoreTower] GameEndDirector がシーンにありません");
        }
    }

    protected override void PlayDeathEffect()
    {

    }

}
