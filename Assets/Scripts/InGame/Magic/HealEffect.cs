using System.Collections;
using UnityEngine;

/// <summary>
/// 回復魔法。プレイした周辺のモブを回復します
/// レベルが上がると、回復量と範囲が増えます
/// </summary>
public class HealEffect : MonoBehaviour, ICardEffect, ILevelAware, ICardStats, IPreviewRadius
{

    [Header("回復量設定")]
    public int healPower = 10;
    [Tooltip("レベルごとの回復倍率")]
    [SerializeField] private float[] healMultiplierByLevel = { 1f, 1.5f, 2f };

    [Header("回復エフェクト設定")]
    public GameObject healEffectPrefab;
    public float effectDuration = 1.5f;
    [SerializeField] private Vector3 healEffectOffsetY = new Vector3(0f, 1f, 0f);

    [Header("回復範囲設定")]
    public float hitRadius = 0.5f;
    [Header("レベルごとの範囲の倍率")]
    [SerializeField] private float[] radiusMultiplierByLevel = { 1f, 1.2f, 1.5f };
    [Header("SE")]
    [SerializeField] private AudioClip hitSE;
    [SerializeField, Range(0f, 1f)] private float seVolume = 1f;

    private int level = 1;

    // 11/18追加
    // ButtleSEに追加してください、これ以上の追加は不要です
    public SEType type => SEType.Battle;


    public void SetLevel(int newLevel)
    {
        level = Mathf.Max(1, newLevel);
    }

    /// <summary>
    /// 説明文に出せる数値 {heal}:回復量 {radius}:範囲
    /// </summary>
    public System.Collections.Generic.Dictionary<string, string> GetStats(int lv)
    {
        return new System.Collections.Generic.Dictionary<string, string>
        {
            {"heal", Mathf.RoundToInt(healPower * LevelUtil.Pick(healMultiplierByLevel, lv)).ToString() },
            {"radius", "x" + LevelUtil.Pick(radiusMultiplierByLevel, lv).ToString("0.#") }
        };
    }

    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        if (healEffectPrefab == null)
        {
            Debug.LogWarning("[HealEffect] healEffectPrefabが設定されていません");
            yield break;
        }

        if (field == null)
        {
            Debug.LogWarning("[FireballEffect] fieldが渡されていません");
            yield break;
        }

        float radiusMultiplier = LevelUtil.Pick(radiusMultiplierByLevel, level);
        int power = Mathf.RoundToInt(healPower * LevelUtil.Pick(healMultiplierByLevel, level));
        float radius = hitRadius * radiusMultiplier;

        GameObject impact = Instantiate(healEffectPrefab, targetPosition + healEffectOffsetY, Quaternion.identity);        // healEffectPrefabのクローンを作る

        // 11/18追加
        // SE追加
        PlaySE(hitSE);

        LevelUtil.StyleEffect(impact, radiusMultiplier);
        Destroy(impact, 2f);                                                                           // 2秒後に消す


        // 着弾地点周辺にいる対象に Health がついていたら Collider型の配列 hits に格納する
        Collider[] hits = Physics.OverlapSphere(targetPosition, radius);
        // hits に格納されている対象に一つずつ処理をする
        foreach (var collider in hits)
        {
            // もし当たったcolliderのタグがAlly以外なら以降の処理をスキップする
            if (!collider.CompareTag("Ally"))
            {
                continue;
            }

            Health health = collider.GetComponent<Health>();     // Healthがついている物を探す
            if (health != null)
            {
                health.Heal(power);
            }
        }

        yield return new WaitForSeconds(effectDuration);    // エフェクト時間分処理を待つ
    }

    /// <summary>
    /// 配置プレビューの円の半径(回復範囲)
    /// </summary>
    public float GetPreviewRadius(int lv)
    {
        return hitRadius * LevelUtil.Pick(radiusMultiplierByLevel, lv);
    }

    // 11/18追加
    /// <summary>
    /// バトルSE用
    /// プロパティでバトルタイプを持たせる
    /// SEを出すためのメソッド、BGMMangerの同名のメソッドを使用する 
    /// </summary>
    /// <param name="clip">使用するSE</param>
    private void PlaySE(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (SoundManager.Instance == null)
        {
            return;
        }

        SoundManager.Instance.PlaySE(clip, seVolume, type);
    }

    // 選択したときに指定した範囲に色を付けるやつ
    // ヒールの範囲を可視化するためのもの
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}
