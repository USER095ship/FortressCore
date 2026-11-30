using UnityEngine;

/// <summary>
/// 「カードを置ける範囲」を表すコライダーに付ける
/// </summary>
[RequireComponent(typeof(Collider))]
public class PlacementArea : MonoBehaviour
{
    [Header("種類")]
    [Tooltip("ONなら、禁止ゾーン")]
    public bool isForbidden = false;

    [Header("置けるカードの種類")]
    [Tooltip("ONなら建造物カードを置ける")]
    public bool appliesToBuilding = true;
    [Tooltip("ONなら魔法・召喚カードを置ける")]
    public bool appliesToMagic = true;

    public bool AppliesTo(CardType type)
    {
        return type == CardType.Building ? appliesToBuilding : appliesToMagic;
    }

    private void Reset()
    {
        Collider collider = GetComponent<Collider>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }

        Gizmos.color = isForbidden ? new Color(1f, 0.2f, 0.2f, 0.3f) : new Color(0.2f, 1f, 0.6f, 0.2f);
        Bounds bounds = collider.bounds;
        Gizmos.DrawCube(bounds.center, bounds.size);
    }

    private void OnDrawGizmos()
    {
        Collider collider = GetComponent<Collider>();
        if(collider == null)
        {
            return;
        }

        Gizmos.color = new Color(0.2f, 1f, 0.6f, 0.25f);
        Bounds b = collider.bounds;
        Gizmos.DrawCube(b.center, b.size);
    }
}