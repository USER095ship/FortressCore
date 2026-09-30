using UnityEngine;
using System.Collections;

/// <summary>
/// •ºm‚ğ¢Š«‚·‚é–‚–@‚Å‚·
/// </summary>
public class MageEffect : MonoBehaviour, ICardEffect
{
    [Header("ŒÄ‚Ño‚·•ºm")]
    public GameObject magePrefab;

    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        if (magePrefab == null)
        {
            Debug.LogWarning("[MageEffect] magePrefab‚ªİ’è‚³‚ê‚Ä‚¢‚Ü‚¹‚ñ");
            yield break;
        }

        if (field == null)
        {
            Debug.LogWarning("[MageEffect] field‚ª“n‚³‚ê‚Ä‚¢‚Ü‚¹‚ñ");
            yield break;
        }
        // soldierPrefab‚ÌƒNƒ[ƒ“‚ğì‚é
        Instantiate(magePrefab, targetPosition, Quaternion.identity);
    }

}
