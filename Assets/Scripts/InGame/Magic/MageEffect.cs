using UnityEngine;

/// <summary>
/// 魔法使いを召喚する魔法です
/// </summary>
public class MageEffect : SummonEffectBase
{
    [Header("呼び出す兵士")]
    public GameObject magePrefab;

    protected override GameObject BasePrefab => magePrefab;
    protected override string EffectName => "MageEffect";
}
