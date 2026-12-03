using UnityEngine;

/// <summary>
/// Fireballの弾本体。指定地点に着くか当たると爆発して周囲にダメージを与える
/// </summary>
public class FireballProjectile : MonoBehaviour
{
    public float speed = 10f;               // Fireballの着弾地点までの速度
    public float hitRadius = 0.5f;          // ダメージを与える半径

    [Header("着弾時に出すエフェクト")]
    public GameObject impactEffectPrefab;   // 着弾時に生成するパーティクル
    [SerializeField] private Vector3 impactEffectOffsetY = new Vector3(0f, 0.3f, 0f);

    private int damage;                     // ダメージを格納する変数
    private Vector3 targetPosition;         // 着弾地点
    private Vector3 direction;              // 方向
    private bool hasHit = false;            // 当たったかどうかの判定

    private float baseHitRadius;            // 元の半径
    private float effectScale = 1f;         // 着弾エフェクトの大きさの倍率


    private void Awake()
    {
        baseHitRadius = hitRadius;
    }


    /// <summary>
    /// 発射時に呼び出す。狙う対象と与えるダメージを設定する
    /// </summary>
    public void Launch(Vector3 targetPos, int damageAmount)
    {
        // 着弾地点・ダメージ・方向の初期設定
        targetPosition = targetPos;
        damage = damageAmount;
        direction = (targetPosition - transform.position).normalized;

        // 弾自体を目標方向に向かせる
        if(direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    /// <summary>
    /// カードのレベルによって爆発の範囲を変えます
    /// </summary>
    /// <param name="multiplier"></param>
    public void SetRadiusMultiplier(float multiplier)
    {
        hitRadius = baseHitRadius * multiplier;
        effectScale = multiplier;
    }

    void Update()
    {
        // もし当たっていたら処理を終える
        if (hasHit) return;

        // 弾を向いている方向に進ませる
        transform.position += direction * speed * Time.deltaTime;

        // 当たり判定を逃したときの保険：目標に十分近づいたら強制的にヒット判定
        if(Vector3.Distance(transform.position, targetPosition) < 0.1f )
        {
            Explode();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // もし当たっていたら処理をせず終える
        if (hasHit) return;
        Explode();
    }

    /// <summary>
    /// Fireball が着弾したときの処理です
    /// 周囲の Enemy にダメージを与えます
    /// </summary>
    private void Explode()
    {
        hasHit = true;                      // 当たったフラグを立てる

        if (impactEffectPrefab != null)
        {
            GameObject impact = Instantiate(impactEffectPrefab, transform.position + impactEffectOffsetY, Quaternion.identity);     // 着弾時のエフェクトを出す
            LevelUtil.StyleEffect(impact, effectScale);
            Destroy(impact, 2f);        // 2秒立ったら消す
        }

        // 着弾地点周辺にいる対象に Health がついていたら Collider型の配列 hits に格納する
        Collider[] hits = Physics.OverlapSphere(transform.position, hitRadius);
        // hits に格納されている対象に一つずつ処理をする
        foreach (var collider in hits)
        {
            // もし当たったcolliderのタグが指定した以外なら以降の処理をスキップする
            if(!collider.CompareTag("Enemy"))   
            {
                continue;
            }

            Health health = collider.GetComponent<Health>();     // Healthがついている物を探す
            if(health != null)
            {
                health.Damage(damage);                      // もしついていればダメージを与える
                Debug.Log($"[FireballProjectile] {damage}ダメージを与えました");
            }
        }

        Destroy(gameObject);                                // 終わったらこの弾を削除する
    }
}
