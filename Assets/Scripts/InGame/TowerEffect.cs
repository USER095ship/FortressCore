using UnityEngine;
using System.Collections;
using Unity.VisualScripting;

/// <summary>
/// 建造物を召喚する処理です
/// 魔法カードとは違いFieldの子として配置されます
/// </summary>
public class TowerEffect : MonoBehaviour, ICardEffect
{
    [Header("生成する建造物")]
    public GameObject towerPrefab;

    [Header("向きの調整")]
    public Vector3 rotationOffset = Vector3.zero;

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

        GameObject tower = Instantiate(towerPrefab, field.transform.position, field.transform.rotation, field.transform);

        tower.transform.localRotation = Quaternion.Euler(rotationOffset);
    }
}
