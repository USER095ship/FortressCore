using System.Collections;
using UnityEngine;

/// <summary>
/// 回復魔法。プレイした周辺のモブを回復します
/// </summary>
public class HealEffect : MonoBehaviour, ICardEffect
{
    [Header("回復量設定")]
    public int healPower = 10;

    [Header("回復エフェクト設定")]
    public GameObject healEffectPrefab;
    public float effectDuration = 1.5f;

    [Header("回復範囲設定")]
    public float hitRadius = 0.5f;

    // 当たったかどうか判定するフラグ
    private bool hasHit = false;


    void Update()
    {
        // 当たっていたら処理をせず終える
        if (hasHit) return;
    }

    public IEnumerator Activate(Transform caster, DropPlace field, Vector3 targetPosition)
    {
        // 当たったフラグを入れる
        hasHit = true;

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

        GameObject impact = Instantiate(healEffectPrefab, targetPosition, Quaternion.identity);        // healEffectPrefabのクローンを作る
        Destroy(impact, 2f);                                                                               // 2秒後に消す

        // 着弾地点周辺にいる対象に Health がついていたら Collider型の配列 hits に格納する
        Collider[] hits = Physics.OverlapSphere(targetPosition, hitRadius);
        // hits に格納されている対象に一つずつ処理をする
        foreach (var collider in hits)
        {
            // もし当たったcolliderのタグがAlly以外なら以降の処理をスキップする
            if (!collider.CompareTag("Ally")&& !collider.CompareTag("AllyTower"))
            {
                continue;
            }

            Health health = collider.GetComponent<Health>();     // Healthがついている物を探す
            if (health != null)
            {
                health.Heal(healPower);
                //health.currentHP += healPower;              // health 内の変数 currentHP(現在体力) に healPower を足す(回復する)
                //if(health.currentHP > health.maxHP)         // もし maxHP(最大体力) を越した場合は maxHP と同じ体力にします
                //{
                //    health.currentHP = health.maxHP;
                //    Debug.Log("最大HPを越しての回復になりました");
                //}
                //health.UpdateHPBar();
                //Debug.Log($"[HealEffect]{health.name} HP : {health.currentHP}");
            }
        }

        yield return new WaitForSeconds(effectDuration);    // エフェクト時間分処理を待つ
    }

    // 選択したときに指定した範囲に色を付けるやつ
    // ヒールの範囲を可視化するためのもの
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hitRadius);
    }
}
