using UnityEngine;
using System.Collections;

public abstract class SummonEffectBase : MonoBehaviour, ICardEffect, ILevelAware
{
    [Header("レベルごとの強化(Lv1, Lv2, Lv3の順)")]
    [Tooltip("レベルごとに別のPrefabを出したいとき用。空の欄は、基本のPrefabを使う")]
    [SerializeField] private GameObject[] prefabByLevel;
    [Tooltip("最大HPの倍率。別Prefabで強さを変える場合は、1にしてください")]
    [SerializeField] private float[] hpMultiplierByLevel = { 1f, 1.5f, 2f };
    [Tooltip("攻撃力の倍率。別Prefabで強さを変える場合は、1にしてください")]
    [SerializeField] private float[] attackMultiplierByLevel = { 1f, 1.5f, 2f };

    protected int level = 1;

    protected abstract GameObject BasePrefab { get; }
    protected abstract string EffectName { get; }

    public void SetLevel(int newLevel)
    {
        level = Mathf.Max(1, newLevel);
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

        GameObject summoned = Instantiate(prefab, targetPosition, Quaternion.identity);
        LevelUtil.ScaleHealth(summoned, LevelUtil.Pick(hpMultiplierByLevel, level));
        LevelUtil.ScaleAttack(summoned, LevelUtil.Pick(attackMultiplierByLevel, level));
    }
}
