using UnityEngine;
using System.Collections;

/// <summary>
/// 罠カードの効果の処理です。ドロップした位置に罠を設置します
/// </summary>
public class TrapEffect : MonoBehaviour, ICardEffect
{
    [SerializeField] private GameObject trapPrefab;
    [Tooltip("地面にめり込まないよう、少し浮かせる")]
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 0.05f, 0);

    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        if(trapPrefab == null)
        {
            Debug.LogWarning("[TrapEffect] trapPrefab が設定されていません");
            yield break;
        }

        Instantiate(trapPrefab, targetPosition + spawnOffset, Quaternion.identity);
        yield break;
    }
}
