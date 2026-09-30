using UnityEngine;

public class Search : MonoBehaviour
{
    //[Header("")]...インスペクター上に文字列を表示できる
    //[SerializeField]...privateでありながらインスペクター上で値を更新できる
    //索敵範囲の設定
    [Header("Detection_Range")]
    [SerializeField]
    private float searchRange = 10f;//この時点ではただの数

    //索敵対象の設定
    [Header("Target_Detection_Layer")]
    [SerializeField]
    //レイヤーをプログラムで扱うための型
    private LayerMask searchTargetLayer;

    // 相手のメインタワー
    private Transform mainTower;

    private Transform target;　

    private Movement movement;

    private Attack attack;

    //索敵間隔の設定
    [Header("Search_Interval")]
    [SerializeField]
    private float searchInterval = 0.2f;

    //経過時間
    private float timer = 0f;

    private bool towerTargetLocked = false;

    // Awake
    private void Awake()
    {
        FindMainTower();
    }

   
    //Start
    private void Start()
    {
        //movementにこのGameObjectから取得したMovementスクリプトを入れる
        movement = GetComponent<Movement>();
        //attackにこのGameObjectから取得したAttackスクリプトを入れる
        attack = GetComponent<Attack>();
    }

    //Update
    private void Update()
    {
        // 前フレームからの経過時間をtimerに加算
        timer += Time.deltaTime;

        // 索敵間隔に達していなければ何もしない
        if (timer < searchInterval)
            return;

        // タイマーを0に戻す
        timer = 0f;


        // ターゲットが存在しない場合
        // 新しいターゲットを探す
        if (target == null)
        {
            towerTargetLocked = false;
            SearchTarget();
            return;
        }

        // EnemyTowerを攻撃対象として固定している場合
        // 他の敵を探さない
        if (towerTargetLocked)
        {
            return;
        }


        // 現在のターゲットが敵ユニットなら
        // そのまま攻撃・移動を続ける
        if (target != mainTower)
        {
            return;
        }
   
       SearchEnemy();
        
    }

    // 相手メインタワーを探す
    private void FindMainTower()
    {
        if (gameObject.layer == LayerMask.NameToLayer("Ally"))
        {
            GameObject towerObject =
                GameObject.FindGameObjectWithTag("EnemyTower");

            if (towerObject != null)
            {
                mainTower = towerObject.transform;
                return;
            }
        }

        if (gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            GameObject towerObject =
                GameObject.FindGameObjectWithTag("AllyTower");

            if (towerObject != null)
            {
                mainTower = towerObject.transform;
                return;
            }
        }

        Debug.LogError(
            $"{name} : 相手のMain Towerを自動取得できませんでした。"
        );
    }
    /// <summary>
    /// タワーに移動中敵を探す
    /// </summary>
    private void SearchEnemy()
    {
        Debug.Log("タワーへ移動中。敵を索敵しています。");


        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            searchRange,
            searchTargetLayer);


        Transform nearestTarget = null;

        float nearestDistance = Mathf.Infinity;


        // 見つかったColliderを1つずつ確認
        foreach (Collider hit in hits)
        {
            float distance =
                Vector3.Distance(
                    transform.position,
                    hit.transform.position);


            // 一番近い敵を探す
            if (distance < nearestDistance)
            {
                nearestDistance = distance;

                nearestTarget = hit.transform;
            }
        }


        // 敵を発見した場合
        if (nearestTarget != null)
        {
            // ターゲットを敵に変更
            target = nearestTarget;

            //文字列補間...文字列の中に変数や式を直接埋め込み、実行時にその部分を実際の値に置き換えて1つの文字列にする仕組み
            Debug.Log(
                $"{name} : 敵を発見しました → {target.name}"
            );

            // Movementに敵を設定
            movement.SetTarget(target);

            // Attackに敵を設定
            attack.SetTarget(target);
            //文字列補間...文字列の中に変数や式を直接埋め込み、実行時にその部分を実際の値に置き換えて1つの文字列にする仕組み
            Debug.Log(
      $"{name} : Movementにターゲットを渡しました → {target.name}"
  );
        }

        else
        {
            Debug.Log(
                $"{name} : SearchEnemyで敵を発見できませんでした"
            );
        }
    }

    /// <summary>
    /// 最初のターゲットを探す
    /// </summary>
    private void SearchTarget()
    {
        Debug.Log("索敵中。");


        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            searchRange,
            searchTargetLayer);


        target = null;

        float nearestDistance = Mathf.Infinity;


        // 見つかったColliderを1つずつ確認
        foreach (Collider hit in hits)
        {
            float distance =
                Vector3.Distance(
                    transform.position,
                    hit.transform.position);


            // 一番近い敵を探す
            if (distance < nearestDistance)
            {
                nearestDistance = distance;

                target = hit.transform;
            }
        }


        // 敵を発見した場合
        if (target != null)
        {
         
            // Movementに敵を設定
            movement.SetTarget(target);

            // Attackに敵を設定
            attack.SetTarget(target);

            Debug.Log(
               $"敵を発見しました。 {target.name}" 
               );
        }


        // 敵を発見できなかった場合
        else
        {
            // タワーが設定されているか確認
            if (mainTower == null)
            {
                Debug.LogError(
            $"{name} : 相手のMain Towerを自動取得できませんでした。"
                );

                return;
            }

            // タワーをターゲットにする
            target = mainTower;

            // Movementにタワーを設定
            movement.SetTarget(target);

            // Attackにタワーを設定
            attack.SetTarget(target);

            Debug.Log($"敵がいないため、{target.name}をターゲットにします。");
        }
    }

    // GameObjectが選択されているときに索敵範囲のGizmoを描く
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, searchRange);
    }
}