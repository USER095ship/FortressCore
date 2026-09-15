using System.Collections;
using UnityEngine;

/// <summary>
/// 攻撃魔法。弾を発射し命中した周囲にダメージを与えます
/// </summary>
public class FireballEffect : MonoBehaviour, ICardEffect
{
    [Header("ダメージ設定")]
    [SerializeField] private int fireDamage = 10;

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

    public IEnumerator Activate(Transform caster, DropPlace field)
    {
        if(projectilePrefab == null)
        {
            Debug.LogWarning("[FireballEffect] projectilePrefabが設定されていません");
            yield break;
        }

        if(field == null)
        {
            Debug.LogWarning("[FireballEffect] fieldが渡されていません");
            yield break;
        }

        targetPosition = field.transform.position;              // 着弾地点をfieldの位置に設定する
        Vector3 spawnPos = targetPosition + spawnOffset;        // 弾が湧く位置を着弾地点の斜め上の位置にする

        GameObject projectileObj = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);        // projectilePrefabのクローンを生成する
        FireballProjectile projectile = projectileObj.GetComponent<FireballProjectile>();               // projectileObj から FireballProjectile を取得し projectile に格納する

        if (projectile == null)
        {
            Debug.LogWarning("[FireballEffect] projectilePrefab に FireballProjectile がついていません");
            Destroy(projectileObj);
            yield break;
        }

        // projectileが null じゃなければ着弾地点に向けて発射する
        projectile.Launch(targetPosition, fireDamage);

        // 弾が存在している間は処理を待つ
        float elapsed = 0f;
        while(projectileObj != null && elapsed < maxWaitTime)
        {
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
