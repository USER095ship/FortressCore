using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// クリックできる建物。
/// ・カーソルを合わせると名前を表示し、点滅を止めます。
/// ・通常時は色がゆっくりと点滅します
/// ・昼夜などで営業時間を切り替えたいときはSetAvailableを呼んでください。
/// </summary>
public class ShopBuilding : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [Header("ホバー表示")]
    [SerializeField] private string shopName = "Shop";      // カーソルを合わせた時に表示する文字
    [SerializeField] private TMP_Text hoverLabel;           // 名前を表示するテキスト

    [Header("ハイライト点滅")]
    [SerializeField] private bool blinkEnabled = true;      // 点滅するか
    [ColorUsage(true, true)]
    [SerializeField] private Color highlightColor = new Color(1f, 0.5f, 0.1f, 1f);
    [SerializeField] private float blinkSpeed = 4f;         // 大きいほど速く点滅する
    [Tooltip("空なら、自分と子の MeshRenderer / SkinnedMeshRenderer / SpriteRenderer を自動で探す")]
    [SerializeField] private Renderer[] targetRenderers;

    [Header("クリック時の処理")]
    [SerializeField] private UnityEvent onClicked;

    private static readonly string[] ColorPropertyNames = { "_GlowColor", "_BaseColor", "_Color", "_MainColor", "_Tint" };

    private class MaterialTarget
    {
        public Material material;
        public int propertyId;
        public Color baseColor;
    }

    private readonly List<MaterialTarget> materialTargets = new List<MaterialTarget>();
    private readonly List<SpriteRenderer> sprites = new List<SpriteRenderer>();
    private readonly List<Color> spriteBaseColors = new List<Color>();
    private readonly List<Renderer> visibilityRenderers = new List<Renderer>();

    private Graphic uiGraphic;
    private Color uiBaseColor = Color.white;
    private bool isHovered;

    private bool ShouldBlink => blinkEnabled && !isHovered;

    private void Awake()
    {
        //spriteRenderer = GetComponent<SpriteRenderer>();
        //if(spriteRenderer == null)
        //{
        //    uiGraphic = GetComponent<Graphic>();
        //}
        //if(spriteRenderer == null && uiGraphic == null)
        //{
        //    meshRenderer = GetComponent<Renderer>();
        //}

        //visibilityRenderer = GetComponent<Renderer>();
        //baseColor = GetColor();

        CollectTargets();
    }

    private void Start()
    {
        RefreshVisual();
    }

    private void OnDisable()
    {
        // 非表示になったときに、色と表示を元に戻す
        isHovered = false;
        ApplyColor(0f);
        if (hoverLabel != null)
        {
            hoverLabel.gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        // 複製したマテリアルを片付ける
        foreach (MaterialTarget target in materialTargets)
        {
            if (target.material != null)
            {
                Destroy(target.material);
            }
        }
    }

    private void Update()
    {
        // 映っていない間は点滅せず、ホバー状態も解除する
        if (!IsOnScreen())
        {
            if (isHovered)
            {
                isHovered = false;
                RefreshVisual();
            }
            return;
        }

        if (!ShouldBlink)
        {
            return;
        }

        // 0～1を往復する値で、元の色とハイライト色の間を行き来する
        // timeScale が 0 でも点滅が止まらないよう unscaledTime を使う
        float t = (Mathf.Sin(Time.unscaledTime * blinkSpeed) + 1f) * 0.5f;
        ApplyColor(t);
    }

    ///// <summary>
    ///// カメラに映らなくなったとき(Renderer がある建物のみ呼ばれる。)
    ///// </summary>
    //private void OnBecameInvisible()
    //{
    //    // 映らなくなった時点でホバー状態を解除し、名前を消す
    //    if(isHovered)
    //    {
    //        isHovered = false;
    //        RefreshVisual();
    //    }
    //}

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        RefreshVisual();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        RefreshVisual();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        onClicked.Invoke();
    }

    /// <summary>
    /// ホバー状態に合わせて、色・名前を更新する
    /// </summary>
    private void RefreshVisual()
    {
        // 点滅していないときは元の色に戻す(点滅中は Update が色を決める)
        if (!ShouldBlink)
        {
            ApplyColor(0f);
        }

        if (hoverLabel != null)
        {
            hoverLabel.gameObject.SetActive(isHovered);
            hoverLabel.text = shopName;
        }
    }

    // ====== 点滅対象の収集 ======

    private void CollectTargets()
    {
        List<Renderer> found = new List<Renderer>();

        if (targetRenderers != null && targetRenderers.Length > 0)
        {
            found.AddRange(targetRenderers);
        }
        else
        {
            foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
            {
                bool isTarget = r is MeshRenderer || r is SkinnedMeshRenderer || r is SpriteRenderer;
                if (!isTarget) continue;

                // 名前表示用のワールド空間TMPテキストは点滅させない
                if (hoverLabel != null && r.transform.IsChildOf(hoverLabel.transform)) continue;

                found.Add(r);
            }
        }

        foreach (Renderer r in found)
        {
            if (r == null) continue;
            visibilityRenderers.Add(r);

            if (r is SpriteRenderer sr)
            {
                sprites.Add(sr);
                spriteBaseColors.Add(sr.color);
                continue;
            }

            // r.materials で、この建物専用のマテリアルを複製して使う
            foreach (Material m in r.materials)
            {
                int propertyId = FindColorProperty(m);
                if (propertyId == -1)
                {
                    Debug.LogWarning(name + "： " + r.name + " のマテリアル「" + m.name + "」(シェーダー：)" + m.shader.name + ")には、色を変えられるプロパティがありません", this);
                    continue;
                }

                MaterialTarget target = new MaterialTarget();
                target.material = m;
                target.propertyId = propertyId;
                target.baseColor = m.GetColor(propertyId);
                materialTargets.Add(target);
            }
        }

        // Renderer が1つもない場合は、UIのImageなどを探す
        if (visibilityRenderers.Count == 0)
        {
            uiGraphic = GetComponent<Graphic>();
            if (uiGraphic != null)
            {
                uiBaseColor = uiGraphic.color;
            }
        }

        if (materialTargets.Count == 0 && sprites.Count == 0 && uiGraphic == null)
        {
            Debug.LogWarning(name + ": 点滅させる対象が見つかりません。Target Renderers を確認してください", this);
        }
        else
        {
            Debug.Log(name + ": 点滅対象 マテリアル" + materialTargets.Count + " 個 / スプライト" + sprites.Count + " 個", this);
        }
    }

    /// <summary>
    /// マテリアルが持っている色プロパティのIDを返す。なければ -1。
    /// </summary>
    private int FindColorProperty(Material m)
    {
        foreach(string propertyName in ColorPropertyNames)
        {
            if (m.HasProperty(propertyName))
            {
                return Shader.PropertyToID(propertyName);
            }
        }
        return -1;
    }

    // ====== 色の反映 ======

    /// <summary>
    /// t = 0 で元の色、1 でハイライト色
    /// </summary>
    private void ApplyColor(float t)
    {
        foreach(MaterialTarget target in materialTargets)
        {
            if (target.material == null) continue;
            target.material.SetColor(target.propertyId, Color.Lerp(target.baseColor, highlightColor, t));
        }

        for(int i = 0; i < sprites.Count; i++)
        {
            if (sprites[i] == null) continue;
            sprites[i].color = Color.Lerp(spriteBaseColors[i], highlightColor, t);
        }

        if(uiGraphic != null)
        {
            uiGraphic.color = Color.Lerp(uiBaseColor, highlightColor, t);
        }
    }

    // ====== 画面内判定 ======

    private bool IsOnScreen()
    {
        // Renderer がない(UIなど)場合は、常に映っている扱いにする
        if (visibilityRenderers.Count == 0)
        {
            return true;
        }

        foreach (Renderer r in visibilityRenderers)
        {
            if (r != null && r.isVisible)
            {
                return true;
            }
        }
        return false;
    }
}
