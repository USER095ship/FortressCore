using UnityEngine;
using System.Collections;

public abstract class SummonEffectBase : MonoBehaviour, ICardEffect, ILevelAware, ICardStats
{
    [Header("レベルごとの強化(Lv1, Lv2, Lv3の順)")]
    [Tooltip("レベルごとに別のPrefabを出したいとき用。空の欄は、基本のPrefabを使う")]
    [SerializeField] private GameObject[] prefabByLevel;
    [Tooltip("最大HPの倍率。別Prefabで強さを変える場合は、1にしてください")]
    [SerializeField] private float[] hpMultiplierByLevel = { 1f, 1.5f, 2f };
    [Tooltip("攻撃力の倍率。別Prefabで強さを変える場合は、1にしてください")]
    [SerializeField] private float[] attackMultiplierByLevel = { 1f, 1.5f, 2f };

    [Header("召喚時の向き")]
    [SerializeField] private Vector3 spawnRotation = new Vector3(0f, 180f, 0f);

    protected int level = 1;

    protected abstract GameObject BasePrefab { get; }
    protected abstract string EffectName { get; }

    public void SetLevel(int newLevel)
    {
        level = Mathf.Max(1, newLevel);
    }

    /// <summary>
    /// 説明文に出せる数値。{hp}:最大HP {attack}:攻撃力
    /// </summary>
    public System.Collections.Generic.Dictionary<string, string> GetStats(int lv)
    {
        var stats = new System.Collections.Generic.Dictionary<string, string>();

        GameObject prefab = LevelUtil.Pick(prefabByLevel, lv, BasePrefab);
        if(prefab == null)
        {
            return stats;
        }

        Health health = prefab.GetComponentInChildren<Health>(true);
        if(health != null)
        {
            stats["hp"] = Mathf.RoundToInt(health.maxHP * LevelUtil.Pick(hpMultiplierByLevel, lv)).ToString();
        }

        float attackMultiplier = LevelUtil.Pick(attackMultiplierByLevel, lv);
        Attack attack = prefab.GetComponentInChildren<Attack>(true);
        if(attack != null)
        {
            stats["attack"] = Mathf.RoundToInt(attack.BaseDamage * attackMultiplier).ToString();
        }

        return stats;
    }
    
    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        GameObject prefab = LevelUtil.Pick(prefabByLevel, level, BasePrefab);

        if(prefab == null)
        {
            Debug.LogWarning($"[{EffectName}] 召喚するPrefabが設定されていません");
            yield break;
        }

        if(field == null)
        {
            Debug.LogWarning($"[{EffectName}] fieldが渡されていません");
            yield break;
        }

        GameObject summoned = Instantiate(prefab, targetPosition, Quaternion.Euler(spawnRotation));
        LevelUtil.ScaleHealth(summoned, LevelUtil.Pick(hpMultiplierByLevel, level));
        LevelUtil.ScaleAttack(summoned, LevelUtil.Pick(attackMultiplierByLevel, level));
    }
}
