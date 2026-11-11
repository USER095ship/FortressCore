using UnityEngine;

/// <summary>
/// •ºm‚ğ¢Š«‚·‚é–‚–@‚Å‚·
/// </summary>
public class SoldierEffect : SummonEffectBase
{
    [Header("ŒÄ‚Ño‚·•ºm")]
    public GameObject soldierPrefab;

    protected override GameObject BasePrefab => soldierPrefab;
    protected override string EffectName => "SoldierEffect";
}
