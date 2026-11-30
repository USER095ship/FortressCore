using UnityEngine;

public class TowerController : MonoBehaviour
{
    [Header("攻撃設定")]
    [SerializeField] private float attackRange = 5f;
    [SerializeField] private float fireRate = 1f;
    [SerializeField] private int damage = 10;
    [SerializeField] private LayerMask enemyLayer;

    [SerializeField] private Transform turretHead;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectilePrefab;

    [Header("回転設定")]
    [SerializeField] private float rotationSpeed = 10f;

    [Header("狙わない対象")]
    [Tooltip("ONなら、CoreTower(コアタワー)は狙わない")]
    [SerializeField] private bool ignoreCoreTower = true;

    private Transform currentTarget;    // 現在ターゲット
    private float fireCooldown = 0f;

    /// <summary>
    /// Prefab上の元の値
    /// </summary>
    public int BaseDamage => damage;
    public float BaseRange => attackRange;
    public float BaseFireRate => fireRate;

    /// <summary>
    /// カードのレベルによってダメージを変えます
    /// </summary>
    public void SetDamageMultiplier(float multiplier)
    {
        damage = Mathf.Max(1, Mathf.RoundToInt(damage * multiplier));
    }

    /// <summary>
    /// カードのレベルによって攻撃速度を変えます
    /// </summary>
    public void SetFireRateMultiplier(float multiplier)
    {
        fireRate = Mathf.Max(0.01f, fireRate * multiplier);
    }

    /// <summary>
    /// カードのレベルによって射程を変えます
    /// </summary>
    public void SetRangeMultiplier(float multiplier)
    {
        attackRange = Mathf.Max(0.1f, attackRange * multiplier);
    }

    private void Update()
    {
        FindTarget();

        // もしターゲットが不明なら上に戻る
        if (currentTarget == null) return;

        RotateTowardsTarget();

        fireCooldown -= Time.deltaTime;
        if(fireCooldown <= 0f)
        {
            Fire();
            fireCooldown = 1f / fireRate;
        }
    }

    /// <summary>
    /// 攻撃範囲内の最も近い敵を探す処理です
    /// </summary>
    private void FindTarget()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, attackRange, enemyLayer);

        if(currentTarget != null)
        {
            // タワーの位置と現在ターゲットの位置を計算して distance に渡す
            float distance = Vector3.Distance(transform.position, currentTarget.position);
            // もしターゲットへの距離が attackRange を超えている。または狙っていた相手が Hierarchy から消えた場合はターゲットを不明にする
            if(distance > attackRange || !currentTarget.gameObject.activeInHierarchy)
            {
                currentTarget = null;
            }
        }

        // hits の中にターゲットが誰もいなければ ターゲットを不明にして返す
        if(hits.Length == 0)
        {
            currentTarget = null;
            //Debug.Log("[TowerContoller]ターゲットを見失いました");
            return;
        }

        float nearestDist = Mathf.Infinity;     // 一番近いターゲットの距離
        Transform nearest = null;               // 一番近い座標

        foreach(Collider hit in hits)
        {
            // コアタワーは狙わない
            if(ignoreCoreTower && hit.GetComponentInParent<CoreTower>() != null)
            {
                continue;
            }

            // ターゲット配列内の要素数全部との距離を計算する
            float distance = Vector3.Distance(transform.position, hit.transform.position);
            // もし distance が今一番近いターゲット nearestDist よりも近ければ distance を nearestDist にする
            if(distance < nearestDist)
            {
                nearestDist = distance;
                nearest = hit.transform;
            }
        }
        // 一番近いターゲットを格納する
        currentTarget = nearest;
        //Debug.Log($"[TowerController] 現在のターゲット：{currentTarget.name}");
    }

    /// <summary>
    /// タワーが弾を撃つ方向に向く処理です
    /// </summary>
    private void RotateTowardsTarget()
    {
        if (turretHead == null) return;

        // 砲塔が向く方向を計算する
        Vector3 direction = currentTarget.position - turretHead.position;
        // 縦方向の回転をなくすかどうか。コメントアウトすると縦回転もするようになる
        direction.y = 0f;

        // どこを向けばいいか分からなくなった時のエラーを防ぐため
        if (direction.sqrMagnitude < 0.001f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        turretHead.rotation = Quaternion.Slerp(turretHead.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }

    /// <summary>
    /// タワーの攻撃処理です
    /// </summary>
    private void Fire()
    {
        if(projectilePrefab != null && firePoint != null)
        {
            // 弾のクローンを生み出す
            GameObject projectileGO = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);

            if(projectileGO.TryGetComponent<TowerProjectile>(out var projectile))
            {
                // 弾から TowerProjectile を読み込み、初期設定メソッドを読んで値を渡す
                projectile.Initialize(currentTarget, damage);
            }
        }
    }

    // デバッグ用、シーン上で選択すると指定された範囲に色を付ける。
    // 今回はタワーの攻撃範囲の可視化用
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
