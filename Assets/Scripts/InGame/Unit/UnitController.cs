using UnityEngine;

// 状態とターゲットを1か所で管理する司令塔
// Search・Movement・Attackは、ここから渡された指示に従うだけ
[RequireComponent(typeof(Search))]
[RequireComponent(typeof(Movement))]
[RequireComponent(typeof(Attack))]
public class UnitController : MonoBehaviour
{
    // ユニットの状態
    private enum State
    {
        MoveToTower, // タワーへ移動中(敵を探している)
        Combat       // 敵ユニットと交戦中
    }

    // Inspectorで現在の状態を確認できるようにする
    [Header("Current_State")]
    [SerializeField]
    private State state = State.MoveToTower;

    //索敵間隔の設定
    [Header("Search_Interval")]
    [SerializeField]
    private float searchInterval = 0.2f;

    //経過時間
    private float timer = 0f;

    private Search search;
    private Movement movement;
    private Attack attack;

    // 相手のメインタワー
    private Transform mainTower;

    // 現在のターゲット(ターゲットはここだけが持つ)
    private Transform target;


    private void Awake()
    {
        search = GetComponent<Search>();
        movement = GetComponent<Movement>();
        attack = GetComponent<Attack>();

        FindMainTower();
    }

    private void Update()
    {
        // 前フレームからの経過時間をtimerに加算
        timer += Time.deltaTime;

        // 索敵間隔に達していなければ何もしない
        if (timer < searchInterval)
            return;

        // タイマーを0に戻す
        timer = 0f;

        switch (state)
        {
            case State.MoveToTower:
                UpdateMoveToTower();
                break;

            case State.Combat:
                UpdateCombat();
                break;
        }
    }

    /// <summary>
    /// タワーへ移動中。敵が見つかったら交戦状態へ
    /// </summary>
    private void UpdateMoveToTower()
    {
        // 範囲内の一番近い敵を探す
        Transform enemy = search.FindNearest();

        // 敵を発見した場合
        if (enemy != null)
        {
            state = State.Combat;
            SetTarget(enemy);

            Debug.Log($"{name} : 敵を発見しました → {enemy.name}");
            return;
        }

        // 敵がいない場合はタワーをターゲットにする
        if (target != mainTower)
        {
            SetTarget(mainTower);

            Debug.Log($"{name} : 敵がいないためタワーをターゲットにします。");
        }
    }

    /// <summary>
    /// 交戦中。ターゲットが倒れたらタワーへ戻る
    /// </summary>
    private void UpdateCombat()
    {
        // ターゲットが存在する場合
        if (target != null)
        {
            // メインタワーを狙っている間は、より近い相手が現れたら切り替える
            // (元のSearchが target == mainTower のとき再索敵していた動きを再現)
            if (target == mainTower)
            {
                Transform nearest = search.FindNearest();

                if (nearest != null && nearest != target)
                {
                    SetTarget(nearest);

                    Debug.Log($"{name} : 近くの相手に切り替えます → {nearest.name}");
                }
            }

            return;
        }

        // ターゲットが倒れたのでタワーへ向かう
        state = State.MoveToTower;
        SetTarget(mainTower);

        // すぐ次の敵を探す
        UpdateMoveToTower();
    }

    /// <summary>
    /// ターゲットを設定する(Movement・Attackへの通知はここだけ)
    /// </summary>
    private void SetTarget(Transform newTarget)
    {
        target = newTarget;
        movement.SetTarget(newTarget);
        attack.SetTarget(newTarget);
    }

    // 相手メインタワーを探す
    private void FindMainTower()
    {
        string towerTag = null;

        if (gameObject.layer == LayerMask.NameToLayer("Ally"))
        {
            towerTag = "EnemyTower";
        }
        else if (gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            towerTag = "AllyTower";
        }

        if (towerTag != null)
        {
            GameObject towerObject =
                GameObject.FindGameObjectWithTag(towerTag);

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
}