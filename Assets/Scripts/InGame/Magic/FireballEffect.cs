using System.Collections;
using UnityEngine;

/// <summary>
/// 攻撃魔法。弾を発射し命中した周囲にダメージを与えます
/// </summary>
public class FireballEffect : MonoBehaviour, ICardEffect, ILevelAware, ICardStats, IPreviewRadius
{
    [Header("ダメージ設定")]
    [SerializeField] private int fireDamage = 10;
    [Header("レベルごとのダメージ倍率")]
    [Tooltip("ダメージの倍率")]
    [SerializeField] private float[] damageMultiplierByLevel = { 1f, 1.5f, 2f };
    [Tooltip("爆発範囲の倍率")]
    [SerializeField] private float[] radiusMultiplierByLevel = { 1f, 1.3f, 1.7f };

    [Header("発射する弾のPrefab")]
    public GameObject projectilePrefab;

    [Header("狙う座標")]
    public Vector3 targetPosition; // 発動前に外部から設定する想定

    [Header("発射位置の調整")]
    public Vector3 spawnOffset = new Vector3(-1f, 2f, -1f);

    [Header("タイムアウト設定")]
    public float maxWaitTime = 3f; // 当たらなかったときの保険

    public ParticleSystem fireParticle;
    public float effectDuration = 1.5f;
    private int level = 1;

    [Header("SE")]
    [SerializeField]
    private AudioClip hitSE;
    [SerializeField, Range(0f, 1f)]
    private float seVolume = 1f;
    // ButtleSEに追加してください、これ以上の追加は不要です
    public SEType type => SEType.Battle;

    public void SetLevel(int newLevel)
    {
        level = Mathf.Max(1, newLevel);
    }

    /// <summary>
    /// 説明文に出せる数値 {damage}:ダメージ {radius}:範囲
    /// </summary>
    public System.Collections.Generic.Dictionary<string, string> GetStats(int lv)
    {
        return new System.Collections.Generic.Dictionary<string, string>
        {
            {"damage", Mathf.RoundToInt(fireDamage * LevelUtil.Pick(damageMultiplierByLevel, lv)).ToString() },
            {"radius", "x" + LevelUtil.Pick(radiusMultiplierByLevel, lv).ToString("0.#") }
        };
    }

    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning("[FireballEffect] projectilePrefabが設定されていません");
            yield break;
        }

        if (field == null)
        {
            Debug.LogWarning("[FireballEffect] fieldが渡されていません");
            yield break;
        }

        Vector3 spawnPos = targetPosition + spawnOffset;
        GameObject projectileObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);        // projectilePrefabのクローンを生成する
        FireballProjectile projectile = projectileObj.GetComponent<FireballProjectile>();               // projectileObj から FireballProjectile を取得し projectile に格納する


        // 11/18追加
        // SE追加
        PlaySE(hitSE);

        if (projectile == null)
        {
            Debug.LogWarning("[FireballEffect] projectilePrefab に FireballProjectile がついていません");
            Destroy(projectileObj);
            yield break;
        }

        // レベルに応じた範囲を設定して、ダメージを渡して発射する
        projectile.SetRadiusMultiplier(LevelUtil.Pick(radiusMultiplierByLevel, level));

        int damage = Mathf.RoundToInt(fireDamage * LevelUtil.Pick(damageMultiplierByLevel, level));
        projectile.Launch(targetPosition, damage);

        // 弾が存在している間は処理を待つ
        float elapsed = 0f;
        while (projectileObj != null && elapsed < maxWaitTime)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    /// <summary>
    /// 配置プレビューの円の半径(爆発範囲)
    /// </summary>
    public float GetPreviewRadius(int lv)
    {
        float baseRadius = 0.5f;
        if(projectilePrefab != null)
        {
            FireballProjectile projectile = projectilePrefab.GetComponent<FireballProjectile>();
            if(projectile != null)
            {
                baseRadius = projectile.hitRadius;
            }
        }
        return baseRadius * LevelUtil.Pick(radiusMultiplierByLevel, lv);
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
}
