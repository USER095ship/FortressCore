using UnityEngine;
using System.Collections;

/// <summary>
/// Œš‘¢•¨‚ğ¢Š«‚·‚éˆ—‚Å‚·
/// –‚–@ƒJ[ƒh‚Æ‚Íˆá‚¢Field‚Ìq‚Æ‚µ‚Ä”z’u‚³‚ê‚Ü‚·
/// ƒŒƒxƒ‹‚ªã‚ª‚é‚ÆAŒš‘¢•¨‚ÌÅ‘åHP‚ª‘‚¦‚Ü‚·
/// </summary>
public class TowerEffect : MonoBehaviour, ICardEffect, ILevelAware, ICardStats, IPreviewRadius
{
    [Header("¶¬‚·‚éŒš‘¢•¨")]
    public GameObject towerPrefab;

    [Header("Œü‚«‚Ì’²®")]
    public Vector3 rotationOffset = Vector3.zero;

    [Header("ƒŒƒxƒ‹‚²‚Æ‚Ì‹­‰»")]
    [Tooltip("Å‘åHP‚Ì”{—¦")]
    [SerializeField] private float[] hpMultiplierByLevel = { 1f, 1.5f, 2f };
    [Tooltip("UŒ‚—Í‚Ì”{—¦")]
    [SerializeField] private float[] attackMultiplierByLevel = { 1f, 1.5f, 2f };
    [Tooltip("UŒ‚‘¬“x‚Ì”{—¦")]
    [SerializeField] private float[] fireRateMultiplierByLevel = { 1f, 1f, 1f };
    [Tooltip("UŒ‚—Í‚Ì”{—¦")]
    [SerializeField] private float[] rangeMultiplierByLevel = { 1f, 1f, 1f };


    private int level = 1;

    public void SetLevel(int newLevel)
    {
        level = Mathf.Max(1, newLevel);
    }

    /// <summary>
    /// à–¾•¶‚Éo‚¹‚é”’l {hp}:Å‘åHP {attack}:UŒ‚—Í {range}:Ë’ö {rate}:UŒ‚‘¬“x
    /// </summary>
    public System.Collections.Generic.Dictionary<string, string> GetStats(int lv)
    {
        var stats = new System.Collections.Generic.Dictionary<string, string>();
        if(towerPrefab == null)
        {
            return stats;
        }

        Health health = towerPrefab.GetComponentInChildren<Health>(true);
        if(health != null)
        {
            stats["hp"] = Mathf.RoundToInt(health.maxHP * LevelUtil.Pick(hpMultiplierByLevel, lv)).ToString();
        }

        TowerController tower = towerPrefab.GetComponentInChildren<TowerController>(true);
        if(tower != null)
        {
            stats["attack"] = Mathf.RoundToInt(tower.BaseDamage * LevelUtil.Pick(attackMultiplierByLevel, lv)).ToString();
            stats["range"] = (tower.BaseRange * LevelUtil.Pick(rangeMultiplierByLevel, lv)).ToString("0.#");
            stats["rate"] = (tower.BaseFireRate * LevelUtil.Pick(fireRateMultiplierByLevel, lv)).ToString("0.#");
        }

        return stats;
    }

    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        if(towerPrefab == null)
        {
            Debug.LogWarning("[TowerEffect] towerPrefab‚ªİ’è‚³‚ê‚Ä‚¢‚Ü‚¹‚ñ");
            yield break;
        }

        if(field == null)
        {
            Debug.LogWarning("[TowerEffect] field‚ª“n‚³‚ê‚Ä‚¢‚Ü‚¹‚ñ");
            yield break;
        }

        GameObject tower = Instantiate(towerPrefab, targetPosition, field.transform.rotation, field.transform);

        tower.transform.localRotation = Quaternion.Euler(rotationOffset);
        LevelUtil.ScaleHealth(tower, LevelUtil.Pick(hpMultiplierByLevel, level));
        LevelUtil.ScaleAttack(tower, LevelUtil.Pick(attackMultiplierByLevel, level));

        foreach(TowerController controller in tower.GetComponentsInChildren<TowerController>())
        {
            controller.SetFireRateMultiplier(LevelUtil.Pick(fireRateMultiplierByLevel, level));
            controller.SetRangeMultiplier(LevelUtil.Pick(rangeMultiplierByLevel, level));
        }
    }

    /// <summary>
    /// ”z’uƒvƒŒƒrƒ…[‚Ì‰~‚Ì”¼Œa(UŒ‚”ÍˆÍ)
    /// </summary>
    public float GetPreviewRadius(int lv)
    {
        float baseRange = 0.5f;
        if(towerPrefab != null)
        {
            TowerController controller = towerPrefab.GetComponent<TowerController>();
            if(controller != null)
            {
                baseRange = controller.BaseRange;
            }
        }
        return  baseRange * LevelUtil.Pick(rangeMultiplierByLevel, lv);
    }
}
