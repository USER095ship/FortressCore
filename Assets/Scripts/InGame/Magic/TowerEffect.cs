using UnityEngine;
using System.Collections;

/// <summary>
/// Œš‘¢•¨‚ğ¢Š«‚·‚éˆ—‚Å‚·
/// –‚–@ƒJ[ƒh‚Æ‚Íˆá‚¢Field‚Ìq‚Æ‚µ‚Ä”z’u‚³‚ê‚Ü‚·
/// ƒŒƒxƒ‹‚ªã‚ª‚é‚ÆAŒš‘¢•¨‚ÌÅ‘åHP‚ª‘‚¦‚Ü‚·
/// </summary>
public class TowerEffect : MonoBehaviour, ICardEffect, ILevelAware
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
}
