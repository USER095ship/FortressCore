using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 効果がレベルを受け取るためのインターフェース
/// 効果Prefab(ICardEffectを付けたもの)に実装すると、発動前にレベルが渡される
/// </summary>
public interface ILevelAware
{
    void SetLevel(int level);
}

/// <summary>
/// 効果が「説明文に出せる数値」を返すためのインターフェース
/// </summary>
public interface ICardStats
{
    /// <summary>
    /// 指定したレベルでの数値の一覧(名前 → 表示する文字列)
    /// </summary>
    System.Collections.Generic.Dictionary<string, string> GetStats(int level);
}

/// <summary>
/// 効果が配置プレビューを返すためのインターフェース
/// </summary>
public interface IPreviewRadius
{
    float GetPreviewRadius(int level);
}

/// <summary>
/// 手札のカードを持つレベル。DeckManager がカードを生成するときに設定する。
/// 付け忘れていても、DeckManager が自動で付ける。
/// </summary>
public class CardLevel : MonoBehaviour
{
    [Tooltip("カード上に表示するテキスト(任意)。カード本体とは別の子オブジェクトに置くこと")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private bool hideTextAtLevel1 = true;

    [Header("外枠(任意)")]
    [Tooltip("カード画像の枠用のImage")]
    [SerializeField] private Image frameImage;
    [Tooltip("Lv1, Lv2, Lv3 の順の枠の色。アルファ0なら、枠なし")]
    [SerializeField]
    private Color[] frameColorByLevel =
    {
        new Color(1f, 1f, 1f, 0f),                      // Lv1:枠なし
        new Color(0.78f, 0.82f, 0.9f, 1f),              // Lv2:銀色
        new Color(1f, 0.82f, 0.2f, 1f)                  // Lv3:金色
    };

    public int Level { get; private set; } = 1;

    public void SetLevel(int level)
    {
        Level = Mathf.Max(1, level);

        UpdateText();
        UpdateFrame();
    }

    private void UpdateText()
    {
        if (levelText == null)
        {
            return;
        }
        levelText.text = "Lv" + Level;
        levelText.enabled = !(hideTextAtLevel1 && Level <= 1);
    }

    private void UpdateFrame()
    {
        if(frameImage == null)
        {
            return;
        }

        Color color = LevelUtil.PickColor(frameColorByLevel, Level);
        frameImage.color = color;
        frameImage.enabled = color.a > 0f;
    }
}

/// <summary>
/// レベルごとの数値表(Lv1, Lv2, Lv3の順)から、値を取り出す補助
/// </summary>
public static class LevelUtil
{
    /// <summary>
    /// 表からレベルに合う値を取る。表が空ならfallback。レベルが表より多ければ最後の値
    /// </summary>
    public static float Pick(float[] table, int level, float fallback = 1f)
    {
        if (table == null || table.Length == 0)
        {
            return fallback;
        }
        return table[Mathf.Clamp(level, 1, table.Length) - 1];
    }

    /// <summary>
    /// 表からレベルに合うPrefabを取る。表が空、またはその欄が空ならfallback
    /// </summary>
    public static GameObject Pick(GameObject[] table, int level, GameObject fallback)
    {
        if (table == null || table.Length == 0)
        {
            return fallback;
        }
        GameObject picked = table[Mathf.Clamp(level, 1, table.Length) - 1];
        return table[Mathf.Clamp(level, 1, table.Length) - 1];
    }

    /// <summary>
    /// 色の表から、レベルに合う色を取ります。表が空なら白(変えない)
    /// </summary>
    public static Color PickColor(Color[] table, int level)
    {
        if (table == null || table.Length == 0)
        {
            return Color.white;
        }
        return table[Mathf.Clamp(level, 1, table.Length) - 1];
    }

    /// <summary>
    /// 生成した物の最大HPを倍率で変える。Healthがなければ何もしない
    /// </summary>
    public static void ScaleHealth(GameObject obj, float multiplier)
    {
        if (obj == null || Mathf.Approximately(multiplier, 1f))
        {
            return;
        }

        Health health = obj.GetComponent<Health>();
        if (health == null)
        {
            health = obj.GetComponentInChildren<Health>();
        }
        if (health == null)
        {
            return;
        }

        health.maxHP = Mathf.Max(1, Mathf.RoundToInt(health.maxHP * multiplier));
        health.currentHP = health.maxHP;
        health.UpdateHPBar();
    }

    /// <summary>
    /// 生成した物の攻撃力をレベルごとの倍率によって変えます
    /// </summary>
    public static void ScaleAttack(GameObject obj, float multiplier)
    {
        if(obj == null || Mathf.Approximately(multiplier, 1f))
        {
            return;
        }

        foreach(Attack attack in obj.GetComponentsInChildren<Attack>())
        {
            attack.SetDamageMultiplier(multiplier);
        }

        foreach (TowerController tower in obj.GetComponentsInChildren<TowerController>())
        {
            tower.SetDamageMultiplier(multiplier);
        }
    }

    /// <summary>
    /// 生成したエフェクトの大きさを、レベルに合わせて変えます。
    /// </summary>
    public static void StyleEffect(GameObject obj, float scale)
    {
        if (obj == null)
        {
            return;
        }

        if (!Mathf.Approximately(scale, 1f))
        {
            obj.transform.localScale *= scale;
        }
    }
}
