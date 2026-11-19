using UnityEngine;

public class TowerProjectile : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float speed = 15f;
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float hitRadius = 0.3f;

    [Header("寿命")]
    [SerializeField] private float lifeTime = 5f;

    private Transform target;
    private int damage;
    private Vector3 lastKnownPosition;

    [Header("effect")]
    [SerializeField]
    private GameObject hitEffectPrefab;
    [SerializeField] 
    private float hitEffectDestroyTime = 2f;
    [Header("SE")]
    [SerializeField] 
    private AudioClip hitSE;
    [SerializeField, Range(0f, 1f)] 
    private float seVolume = 1f;

    // ButtleSEに追加してください、これ以上の追加は不要です
    public SEType type => SEType.Battle;


    /// <summary>
    /// タワー側から呼ばれる初期化処理です。
    /// </summary>
    /// <param name="target">何を狙うか</param>
    /// <param name="damage">当たった対象へどのくらいのダメージを入れるか</param>
    public void Initialize(Transform target, int damage)
    {
        this.target = target;
        this.damage = damage;

        // もしターゲットが不明じゃなければ lastKnownPosition にターゲットの位置を格納する
        if (target != null)
        {
            lastKnownPosition = target.position;
        }

        // 保険用。当たらなければ一定時間後に消える
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            MoveTowards();

            // もし、弾の位置が攻撃範囲内に入ったら弾を消す
            if (Vector3.Distance(transform.position, lastKnownPosition) < hitRadius)
            {
                Destroy(gameObject);
            }
            return;
        }

        lastKnownPosition = target.position;

        // 追尾しながら移動
        RotateTowards(target.position);
        MoveTowards();
    }

    /// <summary>
    /// 弾が相手のほうに向く処理です
    /// </summary>
    private void RotateTowards(Vector3 targetPosition)
    {
        // 向きを決める
        Vector3 direction = targetPosition - transform.position;

        if (direction.sqrMagnitude < 0.001f) return;

        // 向きからどのくらい回転するか計算する
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    /// <summary>
    /// 発射された弾が相手を追う処理です
    /// </summary>
    private void MoveTowards()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }



    /// <summary>
    /// 弾が当たった際の処理です
    /// </summary>
    private void HitTarget()
    {
        Debug.Log("[HitTarget]着弾を確認");

        // 当たった相手から Health を読込んでダメージ処理を呼び出す
        if (target.TryGetComponent<Health>(out var damageable))
        {
            Debug.Log($"[TowerProjectile] Target:{target.name} のHealthを読み取りました");
            damageable.Damage(damage);
        }

        if(hitEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                        hitEffectPrefab,
                        transform.position,
                        Quaternion.LookRotation(-transform.forward) // 飛んできた方向へ向ける
                    );

            foreach (ParticleSystem particle in effect.GetComponentsInChildren<ParticleSystem>())
            {
                particle.Play();
            }

            Destroy(effect, hitEffectDestroyTime);
        }

        if (hitSE != null && SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySE(hitSE, seVolume,type);
        }

        // 一連の処理が終われば弾を消す
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (target == null) return;
        if (other.transform != target) return;

        HitTarget();
    }
}
