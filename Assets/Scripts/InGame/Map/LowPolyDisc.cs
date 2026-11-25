using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class LowPolyDisc : MonoBehaviour
{
    public float radius = 10f;                // 湖の半径
    [Range(1, 30)] public int rings = 8;      // 同心円の数(波の細かさ)
    [Range(6, 64)] public int segments = 24;  // 円周の分割数(小さいほど角張る)

    Mesh mesh;

    void OnEnable()
    {
        Build();
    }

    [ContextMenu("Rebuild")]
    public void Build()
    {
        if (mesh == null)
        {
            mesh = new Mesh { name = "LowPolyDisc" };
            mesh.hideFlags = HideFlags.HideAndDontSave;
        }
        mesh.Clear();

        // 頂点: 0番が中心、その後に外側へ向かって各リングの頂点
        Vector3[] verts = new Vector3[1 + rings * segments];
        verts[0] = Vector3.zero;

        for (int r = 1; r <= rings; r++)
        {
            float rad = radius * r / rings;
            for (int s = 0; s < segments; s++)
            {
                float angle = s * Mathf.PI * 2f / segments;
                verts[1 + (r - 1) * segments + s] =
                    new Vector3(Mathf.Cos(angle) * rad, 0f, Mathf.Sin(angle) * rad);
            }
        }

        var tris = new System.Collections.Generic.List<int>();

        // 中心の三角形(扇状)
        for (int s = 0; s < segments; s++)
        {
            int next = (s + 1) % segments;
            tris.Add(0);
            tris.Add(1 + next);
            tris.Add(1 + s);
        }

        // リング間の四角形(2つの三角形に分ける)
        for (int r = 2; r <= rings; r++)
        {
            int inner = 1 + (r - 2) * segments;
            int outer = 1 + (r - 1) * segments;
            for (int s = 0; s < segments; s++)
            {
                int next = (s + 1) % segments;
                int a = inner + s;
                int b = inner + next;
                int c = outer + next;
                int d = outer + s;

                tris.Add(a); tris.Add(b); tris.Add(c);
                tris.Add(a); tris.Add(c); tris.Add(d);
            }
        }

        mesh.vertices = verts;
        mesh.triangles = tris.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }
}