using UnityEngine;

// MeshFilterとMeshRendererがアタッチされていることを必須にする
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class LowPolyWater : MonoBehaviour
{
    [Header("size")]
    public float size = 20f;                 // 水面の一辺の長さ
    [Range(4, 60)] public int divisions = 24; // 水面の分割数。小さいほど三角形が大きくなり、ローポリになる

    [Header("wave")]
    public float waveHeight = 0.15f;  // 波の高さ
    public float waveScale = 0.3f;    // 波の細かさ。大きいほど細かい波になる
    public float waveSpeed = 0.4f;    // 波が変化する速さ

    Mesh mesh;             // 生成した水面のメッシュを格納する
    Vector3[] baseVerts;   // 波による変形前の頂点座標を保存する
    Vector3[] verts;       // 波によって変形させる頂点座標を格納する

    // ゲームオブジェクトの初期化時に呼び出される
    void Awake()
    {
        Build(); // 水面のメッシュを生成する
    }

    // 水面のメッシュを生成する
    void Build()
    {
        int num = divisions;          // 水面の分割数を取得する
        float step = size / num;      // 1マスあたりの大きさを計算する
        float half = size * 0.5f;   // 水面の中心を原点に合わせるための半分の長さを求める

        // 1マスにつき2つの三角形を作るため、頂点と三角形の数を確保する
        verts = new Vector3[num * num * 6];
        int[] tris = new int[num * num * 6];
        int index = 0; // 頂点配列に格納する位置を管理する

        // Z方向にマスを並べる
        for (int z = 0; z < num; z++)
        {
            // X方向にマスを並べる
            for (int x = 0; x < num; x++)
            {
                // 1マスを構成する4つの頂点を計算する
                Vector3 a = new Vector3(x * step - half, 0, z * step - half);

                Vector3 b = a + new Vector3(0, 0, step);

                Vector3 c = a + new Vector3(step, 0, step);

                Vector3 d = a + new Vector3(step, 0, 0);

                // マスの座標に応じて対角線の向きを交互に変え、三角形の並びに変化を付ける
                if ((x + z) % 2 == 0)
                {
                    // 対角線ACで分割して2つの三角形を作る
                    verts[index] = a;
                    verts[index + 1] = b;
                    verts[index + 2] = c;
                    verts[index + 3] = a;
                    verts[index + 4] = c;
                    verts[index + 5] = d;
                }
                else
                {
                    // 対角線BDで分割して2つの三角形を作る
                    verts[index] = a; 
                    verts[index + 1] = b;
                    verts[index + 2] = d;
                    verts[index + 3] = b; 
                    verts[index + 4] = c;
                    verts[index + 5] = d;
                }

                // 各頂点を三角形のインデックスとして登録する
                for (int k = 0; k < 6; k++)
                    { 
                    tris[index + k] = index + k;
                }

                // 次のマスの頂点を格納する位置へ進める
                index += 6;
            }
        }

        // 波による変形を繰り返す際の基準として、初期状態の頂点座標を複製する
        baseVerts = (Vector3[])verts.Clone();

        // 水面用のメッシュを生成し、名前を設定する
        mesh = new Mesh { name = "LowPolyWater" };

        // 頂点数が多くなった場合にも対応できるよう、インデックス形式を32ビットに設定する
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;

        // 生成した頂点と三角形の情報をメッシュに設定する
        mesh.vertices = verts;
        mesh.triangles = tris;

        // 頂点の法線を再計算し、光の当たり方を正しくする
        mesh.RecalculateNormals();

        // メッシュの境界情報を再計算する
        mesh.RecalculateBounds();

        // MeshFilterに生成したメッシュを設定して、水面を表示できるようにする
        GetComponent<MeshFilter>().sharedMesh = mesh;
    }

   
}