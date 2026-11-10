using UnityEngine;
using System.Collections;

/// <summary>
/// 建造物を召喚する処理です
/// 魔法カードとは違いFieldの子として配置されます
/// レベルが上がると、建造物の最大HPが増えます
/// </summary>
public class TowerEffect : MonoBehaviour, ICardEffect, ILevelAware
{
    [Header("生成する建造物")]
    public GameObject towerPrefab;

    [Header("向きの調整")]
    public Vector3 rotationOffset = Vector3.zero;

    [Header("レベルごとの強化")]
    [Tooltip("最大HPの倍率")]
    [SerializeField] private float[] hpMultiplierByLevel = { 1f, 1.5f, 2f };
    [Tooltip("攻撃力の倍率")]
    [SerializeField] private float[] attackMultiplierByLevel = { 1f, 1.5f, 2f };
    [Tooltip("攻撃速度の倍率")]
    [SerializeField] private float[] fireRateMultiplierByLevel = { 1f, 1f, 1f };
    [Tooltip("攻撃力の倍率")]
    [SerializeField] private float[] rangeMultiplierByLevel = { 1f, 1f, 1f };


    private int level = 1;

    public void SetLevel(int newLevel)
    {
        level = Mathf.Max(1, newLevel);
    }

    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        if(towerPrefab == null)
        {
            Debug.LogWarning("[TowerEffect] towerPrefabが設定されていません");
            yield break;
        }

        if(field == null)
        {
            Debug.LogWarning("[TowerEffect] fieldが渡されていません");
            yield break;
        }

        GameObject tower = Instantiate(towerPrefab, targetPosition, field.transform.rotation, field.transform);

        tower.transform.localRotation = Quaternion.Euler(rotationOffset);
        LevelUtil.ScaleHealth(tower, LevelUtil.Pick(hpMultiplierByLevel, level));
        LevelUtil.ScaleAttack(tower, LevelUtil.Pick(attackMultiplierByLevel, level));

        foreach(TowerController controller in tower.GetComponentsInChildren<TowerController>())
        {
            
        }
    }
}
