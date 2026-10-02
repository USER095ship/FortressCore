using UnityEngine;
using System.Collections;

/// <summary>
/// •ºm‚ğ¢Š«‚·‚é–‚–@‚Å‚·
/// </summary>
public class GiantEffect : MonoBehaviour, ICardEffect
{
    [Header("ŒÄ‚Ño‚·•ºm")]
    public GameObject giantPrefab;

    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        if (giantPrefab == null)
        {
            Debug.LogWarning("[GiantEffect] giantPrefab‚ªİ’è‚³‚ê‚Ä‚¢‚Ü‚¹‚ñ");
            yield break;
        }

        if (field == null)
        {
            Debug.LogWarning("[giantEffect] field‚ª“n‚³‚ê‚Ä‚¢‚Ü‚¹‚ñ");
            yield break;
        }
        // soldierPrefab‚ÌƒNƒ[ƒ“‚ğì‚é
        Instantiate(giantPrefab, targetPosition, Quaternion.identity);
    }

}
