using UnityEngine;

// ”ÍˆÍ“à‚Ìˆê”Ô‹ß‚¢“G‚ğ’T‚µ‚Ä•Ô‚·‚¾‚¯(ƒ^[ƒQƒbƒg‚ÍŒˆ‚ß‚È‚¢)
public class Search : MonoBehaviour
{
    //õ“G”ÍˆÍ‚Ìİ’è
    [Header("Detection_Range")]
    [SerializeField]
    private float searchRange = 10f;

    //õ“G‘ÎÛ‚Ìİ’è
    [Header("Target_Detection_Layer")]
    [SerializeField]
    //ƒŒƒCƒ„[‚ğƒvƒƒOƒ‰ƒ€‚Åˆµ‚¤‚½‚ß‚ÌŒ^
    private LayerMask searchTargetLayer;

    /// <summary>
    /// õ“G”ÍˆÍ“à‚Åˆê”Ô‹ß‚¢“G‚ğ•Ô‚·B‚¢‚È‚¯‚ê‚Înull
    /// </summary>
    public Transform FindNearest()
    {
        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            searchRange,
            searchTargetLayer);

        Transform nearestTarget = null;

        float nearestDistance = Mathf.Infinity;

        // Œ©‚Â‚©‚Á‚½Collider‚ğ1‚Â‚¸‚ÂŠm”F
        foreach (Collider hit in hits)
        {
            float distance =
                Vector3.Distance(
                    transform.position,
                    hit.transform.position);

            // ˆê”Ô‹ß‚¢“G‚ğ’T‚·
            if (distance < nearestDistance)
            {
                nearestDistance = distance;

                nearestTarget = hit.transform;
            }
        }

        return nearestTarget;
    }

    // GameObject‚ª‘I‘ğ‚³‚ê‚Ä‚¢‚é‚Æ‚«‚Éõ“G”ÍˆÍ‚ÌGizmo‚ğ•`‚­
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, searchRange);
    }
}