using UnityEngine;

/// <summary>
/// カードを掴んでいる間、「実際に効果が出る場所」に円を出し、マウス位置から放物線で繋ぐ
/// </summary>
public class CardPlacementPreview : MonoBehaviour
{
    public static CardPlacementPreview Instance { get; private set; }

    [Header("見た目")]
    [Tooltip("線のマテリアル。空なら Sprites/Defaultを使う")]
    [SerializeField] private Material lineMaterial;
    [SerializeField] private Color validColor = new Color(0.3f, 1f, 0.5f, 0.9f);
    [SerializeField] private Color invalidColor = new Color(1f, 0.3f, 0.3f, 0.9f);
    [SerializeField] private float lineWidth = 0.08f;
    [Tooltip("地面にめり込まないよう、少し浮かせる")]
    [SerializeField] private float heightOffset = 0.05f;
    [SerializeField] private int circleSegments = 48;

    [Header("放物線")]
    [SerializeField] private bool showArc = true;
    [SerializeField] private float arcHeight = 2f;
    [SerializeField] private int arcPoints = 20;

    private LineRenderer circle;
    private LineRenderer arc;
    private CardDrag owner;

    private void Awake()
    {
        Instance = this;
        circle = CreateLine("PreviewCircle", true);
        arc = CreateLine("PreviewArc", false);
    }

    private void OnDestroy()
    {
        if(Instance == this)
        {
            Instance = null;
        }
    }

    /// <summary>
    /// カードを掴んでいる間、動かすたびに呼ぶ
    /// </summary>
    public void UpdatePreview(CardDrag card, Vector2 pointerScreen)
    {
        owner = card;

        DropPlace field = DropPlace.Current;
        DropPlace.PlacementResult result = field.EvaluatePlacement(card, card.ToTargetScreen(pointerScreen), out Vector3 target);

        if (result == DropPlace.PlacementResult.NoGround)
        {
            HideLines();
            return;
        }

        Color color = result == DropPlace.PlacementResult.Valid ? validColor : invalidColor;

        DrawCircle(field, target, card.GetPreviewRadius(), color);

        if(showArc && field.TryScreenToField(pointerScreen, out Vector3 start))
        {
            DrawArc(field, start, target, color);
        }
        else
        {
            arc.enabled = false;
        }
    }

    /// <summary>
    /// カードを離した・取り消した・破棄されたときに呼ぶ処理・
    /// </summary>
    public void Hide(CardDrag card)
    {
        if(owner != card)
        {
            return;
        }

        owner = null;
        HideLines();
    }

    private void HideLines()
    {
        if(circle != null)
        {
            circle.enabled = false;
        }
        if (arc != null)
        {
            arc.enabled = false;
        }
    }

    private void DrawCircle(DropPlace field, Vector3 center, float radius, Color color)
    {
        Transform f = field.transform;
        Vector3 lift = f.up * heightOffset;

        circle.positionCount = circleSegments;
        for(int i = 0; i < circleSegments; i++)
        {
            float angle = (i / (float)circleSegments) * Mathf.PI * 2f;
            Vector3 offset = (f.right * Mathf.Cos(angle) + f.forward * Mathf.Sin(angle)) * radius;
            circle.SetPosition(i, center + offset + lift);
        }

        circle.startColor = circle.endColor = color;
        circle.enabled = true;
    }

    private void DrawArc(DropPlace field, Vector3 start, Vector3 end, Color color)
    {
        Transform f = field.transform;
        Vector3 lift = f.up * heightOffset;

        arc.positionCount = arcPoints;
        for(int i= 0;i<arcPoints;i++)
        {
            float t = i / (float)(arcPoints - 1);
            Vector3 p = Vector3.Lerp(start, end, t) + f.up * (arcHeight * 4f * t * (1f - t));
            arc.SetPosition(i, p + lift);
        }

        arc.startColor = arc.endColor = color;
        arc.enabled = true;
    }

    private LineRenderer CreateLine(string objName, bool loop)
    {
        GameObject obj = new GameObject(objName);
        obj.transform.SetParent(transform, false);

        LineRenderer line = obj.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.loop = loop;
        line.widthMultiplier = lineWidth;
        line.numCornerVertices = 2;
        line.numCapVertices = 2;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;

        if(lineMaterial != null)
        {
            line.material = lineMaterial;
        }
        else
        {
            Shader shader = Shader.Find("Sprites/Default");
            if(shader != null)
            {
                line.material = new Material(shader);
            }
            else
            {
                Debug.LogWarning("[CardPlacementPreview] Sprites/Default が見つかりません");
            }
        }

        line.enabled = false;
        return line;
    }
}
