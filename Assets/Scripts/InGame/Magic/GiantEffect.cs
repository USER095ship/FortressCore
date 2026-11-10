using UnityEngine;

/// <summary>
/// •ºm‚ğ¢Š«‚·‚é–‚–@‚Å‚·
/// </summary>
public class GiantEffect : SummonEffectBase
{
    [Header("ŒÄ‚Ño‚·•ºm")]
    public GameObject giantPrefab;

    protected override GameObject BasePrefab => giantPrefab;
    protected override string EffectName => "GiantEffect";
}
