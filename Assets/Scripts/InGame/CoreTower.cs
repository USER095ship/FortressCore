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

    private bool isDestroyed = false;

    public void Damage(int damage)
    {
        if(isDestroyed)
        {
            return;
        }

        if(GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.Playing)
        {
            return;
        }

        Debug.Log("[" + owner + "] コアタワーの残りHP：" + currentHP);

        if(currentHP <= 0)
        {
            currentHP = 0;
            DestroyCore();
        }
    }

    private void DestroyCore() 
    {
        if(isDestroyed)
        {
            return;
        }
        isDestroyed = true;

        Debug.Log("[" + owner + "]コアタワーが破壊されました");

        if(owner == Owner.Player)
        {
            GameManager.Instance.GameOver();
        }
        else
        {
            GameManager.Instance.GameClear();
        }
    }

}
