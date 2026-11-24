using UnityEngine;

[RequireComponent(typeof(UnitController))]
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

    // ターゲットと状態を持つ司令塔
    private UnitController controller;

    //索敵間隔の設定
    [Header("Search_Interval")]
    [SerializeField]
    private float searchInterval = 0.2f;

    //経過時間
    private float timer = 0f;


    // Awake
    private void Awake()
    {
        controller = GetComponent<UnitController>();
        FindMainTower();
    }


    //Update
    private void Update()
    {
        // 前フレームからの経過時間をtimerに加算
        timer += Time.deltaTime;

        // 索敵間隔に達していなければ何もしない
        if (timer < searchInterval)
            { 
            return; 
        }

        // タイマーを0に戻す
        timer = 0f;


        // ターゲットが存在しない場合
        // 新しいターゲットを探す
        if (controller.Target == null)
        {
            SearchTarget();
            return;
        }


        // 現在のターゲットが敵ユニットなら
        // そのまま攻撃・移動を続ける
        if (controller.State != UnitState.MovingToTower)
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
                controller.MainTower = towerObject.transform;
                return;
            }
        }

        if (gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            GameObject towerObject =
                GameObject.FindGameObjectWithTag("AllyTower");

            if (towerObject != null)
            {
                controller.MainTower = towerObject.transform;
                return;
            }
        }

        //Debug.LogError(
        //    $"{name} : 相手のMain Towerを自動取得できませんでした。"
        //);
    }
    /// <summary>
    /// タワーに移動中敵を探す
    /// </summary>
    private void SearchEnemy()
    {
        //Debug.Log("タワーへ移動中。敵を索敵しています。");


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
            // ターゲットを敵に変更(Movement・Attackもこのターゲットを参照する)
            controller.SetTarget(nearestTarget);

            //文字列補間...文字列の中に変数や式を直接埋め込み、実行時にその部分を実際の値に置き換えて1つの文字列にする仕組み
            //Debug.Log(
            //    $"{name} : 敵を発見しました → {nearestTarget.name}"
            //);

            //文字列補間...文字列の中に変数や式を直接埋め込み、実行時にその部分を実際の値に置き換えて1つの文字列にする仕組み
  //          Debug.Log(
  //    $"{name} : Movementにターゲットを渡しました → {nearestTarget.name}"
  //);
        }

        else
        {
            //Debug.Log(
            //    $"{name} : SearchEnemyで敵を発見できませんでした"
            //);
        }
    }

    /// <summary>
    /// 最初のターゲットを探す
    /// </summary>
    private void SearchTarget()
    {
        //Debug.Log("索敵中。");


        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            searchRange,
            searchTargetLayer);


        Transform foundTarget = null;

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

                foundTarget = hit.transform;
            }
        }


        // 敵を発見した場合
        if (foundTarget != null)
        {
            // ターゲットを設定(Movement・Attackもこのターゲットを参照する)
            controller.SetTarget(foundTarget);

            //Debug.Log(
            //   $"敵を発見しました。 {foundTarget.name}"
            //   );
        }


        // 敵を発見できなかった場合
        else
        {
            // タワーが設定されているか確認
            if (controller.MainTower == null)
            {
            //    Debug.LogError(
            //$"{name} : 相手のMain Towerを自動取得できませんでした。"
            //    );

                return;
            }

            // タワーをターゲットにする
            controller.SetTarget(controller.MainTower);

            //Debug.Log($"敵がいないため、{controller.Target.name}をターゲットにします。");


        }
    }

    // GameObjectが選択されているときに索敵範囲のGizmoを描く
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, searchRange);
    }
}