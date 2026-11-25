using UnityEngine;
using System.Collections;

/// <summary>
/// 罠カードの効果の処理です。ドロップした位置に罠を設置します
/// </summary>
public class TrapEffect : MonoBehaviour, ICardEffect, ILevelAware, ICardStats, IPreviewRadius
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

    /// <summary>
    /// 説明文に出せる数値 {stun}:スタン時間 {radius}:発動範囲
    /// </summary>
    public System.Collections.Generic.Dictionary<string, string> GetStats(int lv)
    {
        var stats = new System.Collections.Generic.Dictionary<string, string>();
        if (trapPrefab == null)
        {
            return stats;
        }

        TrapZone zone = trapPrefab.GetComponent<TrapZone>();
        if (zone != null)
        {
            stats["stun"] = (zone.BaseStunDuration * LevelUtil.Pick(stunMultiplierByLevel, lv)).ToString("0.#");
            stats["radius"] = (zone.BaseTriggerRadius * LevelUtil.Pick(rangeMultiplierByLevel, lv)).ToString("0.#");
        }

        return stats;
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

    /// <summary>
    /// 配置プレビューの円の半径(発動範囲)
    /// </summary>
    public float GetPreviewRadius(int lv)
    {
        if(trapPrefab == null)
        {
            return 1f;
        }

        TrapZone zone = trapPrefab.GetComponent<TrapZone>();
        return zone != null ? zone.BaseTriggerRadius * LevelUtil.Pick(rangeMultiplierByLevel, lv) : 1f;
    }
}
