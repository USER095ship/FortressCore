using UnityEngine;
using System.Collections;

/// <summary>
/// 罠カードの効果の処理です。ドロップした位置に罠を設置します
/// </summary>
public class TrapEffect : MonoBehaviour, ICardEffect, ILevelAware
{
    [SerializeField] private GameObject trapPrefab;
    [Tooltip("地面にめり込まないよう、少し浮かせる")]
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 0.05f, 0);

    [Header("レベルごとの強化倍率")]
    [Tooltip("スタン時間の倍率")]
    [SerializeField] private float[] stunMultiplierByLevel = { 1f, 1.5f, 2f };
    [Tooltip("発動範囲の倍率")]
    [SerializeField] private float[] rangeMultiplierByLevel = { 1f, 1.3f, 1.6f };

    private int level = 1;

    public void SetLevel(int newLevel)
    {
        level = Mathf.Max(1, newLevel);
    }

    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        if(trapPrefab == null)
        {
            Debug.LogWarning("[TrapEffect] trapPrefab が設定されていません");
            yield break;
        }

        GameObject trap = Instantiate(trapPrefab, targetPosition + spawnOffset, Quaternion.identity);

        TrapZone zone = trap.GetComponent<TrapZone>();
        if(zone != null)
        {
            zone.SetStunMultiplier(LevelUtil.Pick(stunMultiplierByLevel, level));
            zone.SetRangeMultiplier(LevelUtil.Pick(rangeMultiplierByLevel, level));
        }

        yield break;
    }
}
