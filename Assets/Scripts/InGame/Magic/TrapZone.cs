using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 設置された罠の処理です。敵が範囲に入るとスタンさせて、罠を消します
/// </summary>
public class TrapZone : MonoBehaviour
{
    [Header("発動条件")]
    [SerializeField] private float triggerRadius = 1.5f;
    [SerializeField] private float checkInterval = 0.1f;
    [SerializeField] private string enemyTag = "Enemy";

    [Header("効果")]
    [SerializeField] private float stunDuration = 5f;
    [Tooltip("0なら踏んだ敵だけ。triggerRadiusより大きくすると周囲の敵も巻き込む")]
    [SerializeField] private float stunRadius = 0f;

    [Header("レベル強化")]
    [Tooltip("ONなら、範囲を広げたとき、罠の見た目も同じ倍率で大きくする")]
    [SerializeField] private bool scaleVisualWithRange = true;

    [Header("スタンエフェクト(未設定なら何も出さない)")]
    [SerializeField] private GameObject stunEffectPrefab;
    [Tooltip("敵の足元からのずらし量。頭上に出したいなら Y を大きくする")]
    [SerializeField] private Vector3 stunEffectOffset = new Vector3(0f, 2f, 0f);

    [Header("演出")]
    [Tooltip("発動した瞬間に出すエフェクト(罠自身は消える)")]
    [SerializeField] private GameObject triggerEffectPrefab;
    [SerializeField] private float triggerEffectLifetime = 3f;

    // 設置中の罠の一覧(夜明けにまとめて消す用)
    private static readonly List<TrapZone> activeTraps = new List<TrapZone>();

    private readonly Collider[] buffer = new Collider[32];
    private readonly HashSet<Health> found = new HashSet<Health>();
    private float timer;

    /// <summary>
    /// Prefab上の元の値
    /// </summary>
    public float BaseStunDuration => stunDuration;
    public float BaseTriggerRadius => triggerRadius;


    private void OnEnable() { activeTraps.Add(this); }
    private void OnDisable() { activeTraps.Remove(this); }

    /// <summary>
    /// カードのレベルを読み取ってスタン時間をレベルごとに変えます
    /// </summary>
    public void SetStunMultiplier(float multiplier)
    {
        stunDuration *= multiplier;
    }

    /// <summary>
    /// カードのレベルによって、発動範囲を変えます。
    /// stunRadiusのみ 0 の場合は 0 のままです
    /// </summary>
    public void SetRangeMultiplier(float multiplier)
    {
        if(Mathf.Approximately(multiplier, 1f))
        {
            return;
        }

        triggerRadius *= multiplier;
        stunRadius *= multiplier;

        if(scaleVisualWithRange)
        {
            transform.localScale *= multiplier;
        }
    }

    /// <summary>
    /// 設置されている罠を全て消します。夜明けに呼んでください。
    /// </summary>
    public static void DestroyAll()
    {
        for(int i = activeTraps.Count -1; i>= 0; i--)
        {
            if (activeTraps[i] != null) Destroy(activeTraps[i].gameObject);
        }
        activeTraps.Clear();
    }

    private void Update()
    {
        // ゲームが止まっている間は判定しない
        if (Time.timeScale <= 0f) return;

        timer += Time.deltaTime;
        if (timer < checkInterval) return;
        timer = 0f;

        CollectEnemies(triggerRadius);
        if (found.Count == 0) return;

        if (stunRadius > 0f) CollectEnemies(Mathf.Max(stunRadius, triggerRadius));

        Trigger();
    }

    private void CollectEnemies(float radius)
    {
        found.Clear();
        int count = Physics.OverlapSphereNonAlloc(transform.position, radius, buffer);

        for(int i = 0; i < count; i++)
        {
            // 敵の判定は GameManager の EnemyDestroy と同じ(タグ Enemy + Health)
            Health health = buffer[i].GetComponentInParent<Health>();
            if (health != null && health.CompareTag(enemyTag)) found.Add(health);
        }
    }

    private void Trigger()
    {
        foreach(Health enemy in found)
        {
            Stunnable stunnable = enemy.GetComponent<Stunnable>();
            if (stunnable == null) stunnable = enemy.gameObject.AddComponent<Stunnable>();
            stunnable.Stun(stunDuration, stunEffectPrefab, stunEffectOffset);
        }

        if(triggerEffectPrefab != null)
        {
            GameObject fx = Instantiate(triggerEffectPrefab, transform.position, transform.rotation);
            Destroy(fx, triggerEffectLifetime);
        }

        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, triggerRadius);

        if(stunRadius > 0f)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, Mathf.Max(stunRadius, triggerRadius));
        }
    }
}
