using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 味方/敵のキャラクターに付ける。壁などの裏に隠れた部分を、味方は青・敵は赤で表示します
/// タグ Ally / Enemy で判別します
/// </summary>
public class OccludedHighlight : MonoBehaviour
{
    [SerializeField] private Color allyColor = new Color(0.2f, 0.5f, 1.0f, 0.6f);
    [SerializeField] private Color enemyColor = new Color(1.0f, 0.25f, 0.25f, 0.6f);

    [Header("隠れ判定")]
    [Tooltip("Raycastの対象にするレイヤー(基本は Everything のままでよい。)　障害物の判定は ObstacleMarker で行います")]
    [SerializeField] private LayerMask raycastLayers = ~0;
    [Tooltip("キャラクターの原点から、判定に使う点までの高さ(胴体の中心辺り)")]
    [SerializeField] private float checkHeight = 1f;
    [Tooltip("判定の間隔(秒)。大きいほど軽い")]
    [SerializeField] private float checkInterval = 0.1f;

    [Header("除外")]
    [Tooltip("ONなら、タワー(TowerContoller / CoreTower が付いているもの)にはハイライトを付けない")]
    [SerializeField] private bool skipTowers = true;
    [Tooltip("ハイライトを付けたくないRenderer")]
    [SerializeField] private Renderer[] excludeRenderers;

    private Material material;
    private readonly List<Renderer> highlightRenderers = new List<Renderer>();
    private Camera cam;
    private float timer;
    private bool visible;

    private void Start()
    {
        if (skipTowers &&
           (GetComponentInChildren<TowerController>() != null ||
            GetComponentInChildren<CoreTower>() != null))
        {
            return;
        }

        Color color;
        if (CompareTag("Ally"))
        {
            color = allyColor;
        }
        else if (CompareTag("Enemy"))
        {
            color = enemyColor;
        }
        else
        {
            return;
        }

        Shader shader = Shader.Find("Custom/OccludedHighlight");
        if (shader == null)
        {
            Debug.LogWarning("[OccludedHighlight] シェーダー Custom/OccludedHighlight が見つかりません");
            return;
        }

        material = new Material(shader);
        material.SetColor("_Color", color);

        // 先に一覧を取る(あとから足すハイライト用のRendererを、巻き込まないため)
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (excludeRenderers != null && System.Array.IndexOf(excludeRenderers, r) >= 0)
            {
                continue;
            }

            if (r is SkinnedMeshRenderer skinned)
            {
                CreateForSkinned(skinned);
            }
            else if (r is MeshRenderer meshRenderer)
            {
                CreateForStatic(meshRenderer);
            }
        }

        SetVisible(false);
    }

    private void Update()
    {
        if (highlightRenderers.Count == 0)
        {
            return;
        }

        timer += Time.deltaTime;
        if (timer < checkInterval)
        {
            return;
        }
        timer = 0f;

        if (cam == null)
        {
            cam = Camera.main;
        }
        if (cam == null)
        {
            return;
        }

        SetVisible(IsHiddenBehindObstacle());
    }

    /// <summary>
    /// カメラから、キャラクターの胴体へ線を引いて、途中に障害物があるか調べます
    /// </summary>
    private bool IsHiddenBehindObstacle()
    {
        Vector3 target = transform.position + Vector3.up * checkHeight;
        Vector3 origin = cam.transform.position;
        Vector3 toTarget = target - origin;
        float distance = toTarget.magnitude;
        if (distance < 0.2f)
        {
            return false;
        }

        RaycastHit[] hits = Physics.RaycastAll(origin, toTarget / distance, distance - 0.1f,
                                               raycastLayers, QueryTriggerInteraction.Ignore);

        foreach(RaycastHit hit in hits)
        {
            if(hit.collider.GetComponentInParent<ObstacleMarker>() != null)
            {
                return true;
            }
        }
        return false;
    }

    private void SetVisible(bool value)
    {
        visible = value;
        foreach(Renderer r in highlightRenderers)
        {
            if(r != null)
            {
                r.enabled = value;
            }
        }
    }

    private void OnDestroy()
    {
        if (material != null)
        {
            Destroy(material);
        }
    }

    private void CreateForSkinned(SkinnedMeshRenderer src)
    {
        if (src.sharedMesh == null)
        {
            return;
        }

        GameObject go = new GameObject("OccludedHighlight");
        go.transform.SetParent(src.transform, false);
        go.layer = src.gameObject.layer;

        SkinnedMeshRenderer r = go.AddComponent<SkinnedMeshRenderer>();
        r.sharedMesh = src.sharedMesh;
        r.bones = src.bones;
        r.rootBone = src.rootBone;
        r.localBounds = src.localBounds;
        r.updateWhenOffscreen = src.updateWhenOffscreen;

        SetupRenderer(r, src.sharedMesh.subMeshCount);
    }

    private void CreateForStatic(MeshRenderer src)
    {
        MeshFilter srcFilter = src.GetComponent<MeshFilter>();
        if (srcFilter == null || srcFilter.sharedMesh == null)
        {
            return;
        }

        GameObject go = new GameObject("OccludedHighlight");
        go.transform.SetParent(src.transform, false);
        go.layer = src.gameObject.layer;

        go.AddComponent<MeshFilter>().sharedMesh = srcFilter.sharedMesh;
        MeshRenderer r = go.AddComponent<MeshRenderer>();

        SetupRenderer(r, srcFilter.sharedMesh.subMeshCount);
    }

    private void SetupRenderer(Renderer r, int subMeshCount)
    {
        // サブメッシュごとに同じマテリアルを入れて、全体にハイライトがかかるようにする
        Material[] mats = new Material[Mathf.Max(1, subMeshCount)];
        for (int i = 0; i < mats.Length; i++)
        {
            mats[i] = material;
        }
        r.sharedMaterials = mats;

        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows = false;
        r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off;
        r.reflectionProbeUsage = UnityEngine.Rendering.ReflectionProbeUsage.Off;

        highlightRenderers.Add(r);
    }

    // シーンビューでカメラからの判定線を確認できる
    private void OnDrawGizmosSelected()
    {
        if(cam == null)
        {
            return;
        }

        Gizmos.color = visible ? Color.red : Color.green;
        Gizmos.DrawLine(cam.transform.position, transform.position + Vector3.up * checkHeight);
    }
}
