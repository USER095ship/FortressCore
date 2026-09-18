using UnityEngine;
using System.Collections;

/// <summary>
/// •ºm‚ğ¢Š«‚·‚é–‚–@‚Å‚·
/// </summary>
public class SoldierEffect : MonoBehaviour, ICardEffect
{
    [Header("ŒÄ‚Ño‚·•ºm")]
    public GameObject soldierPrefab;

    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        if(soldierPrefab == null)
        {
            Debug.LogWarning("[SoldierEffect] soldierPrefab‚ªİ’è‚³‚ê‚Ä‚¢‚Ü‚¹‚ñ");
            yield break;
        }

        if(field == null)
        {
            Debug.LogWarning("[SoldierEffect] field‚ª“n‚³‚ê‚Ä‚¢‚Ü‚¹‚ñ");
            yield break;
        }
        // soldierPrefab‚ÌƒNƒ[ƒ“‚ğì‚é
        Instantiate(soldierPrefab, transform.position, Quaternion.identity);
    }

}
