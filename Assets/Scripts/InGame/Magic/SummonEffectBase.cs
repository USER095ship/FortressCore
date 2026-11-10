using UnityEngine;
using System.Collections;

public abstract class SummonEffectBase : MonoBehaviour, ICardEffect, ILevelAware
{
    [Header("レベルごとの強化(Lv1, Lv2, Lv3の順)")]
    [Tooltip("レベルごとに別のPrefabを出したいとき用。空の欄は、基本のPrefabを使う")]
    [SerializeField] private GameObject[] prefabByLevel;
    [Tooltip("最大HPの倍率。別Prefabで強さを変える場合は、1にしておく")]
    [SerializeField] private float[] hpMultiplierByLevel = { 1f, 2f, 4f };

    protected int level = 1;

    protected abstract GameObject BasePrefab { get; }
    protected abstract string EffectName { get; }

    public void SetLevel(int newLevel)
    {

    }
    
    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        yield return null;
    }
}
