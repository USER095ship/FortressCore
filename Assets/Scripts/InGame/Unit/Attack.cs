using UnityEngine;

public class Attack : MonoBehaviour
{
    //================================
    // 攻撃対象
    //================================

    [Header("Attack_Target_Layer")]
    [SerializeField]
    private LayerMask attackTargetLayer;

    // 現在攻撃するターゲット
    private Transform target;


    //=========================
    // 攻撃範囲
    //=========================

    [Header("Attack_Range")]
    // Boxのサイズを定義するための中心から各面までの距離（半径）
    // 長方形の半分の大きさ
    // 例：
    // X = 1
    // Y = 1
    // Z = 2

    // 実際の大きさは
    // X = 2
    // Y = 2
    // Z = 4
    [SerializeField]
    private Vector3 boxHalfExtents = new Vector3(1f, 1f, 2f);


    // Boxの中心を前方にずらす距離,正面方向へどれくらい離すか
    [SerializeField]
    private float attackRangeOffset = 2f;


    //========================================
    // 攻撃設定
    //========================================

    [Header("Attack_Settings")]

    // 1回の攻撃で与えるダメージ
    [SerializeField]
    private int damage = 20;

    // 攻撃間隔
    [SerializeField]
    private float attackInterval = 1f;

    // 攻撃用タイマー
    private float attackTimer = 0f;

    // 攻撃アニメーションを再生するAnimator
    private Animator animator;

    //============================
    // 初期化
    //============================

    private void Awake()
    {
        // 子オブジェクトを含めてAnimatorを取得
        animator = GetComponentInChildren<Animator>();

        // Animatorが見つからなかった場合
        if (animator == null)
        {
            Debug.LogError(
                $"{name} の子オブジェクトにAnimatorがありません。"
            );
        }
    }



    //============================
    // ターゲット設定
    //============================

    /// <summary>
    /// 攻撃するターゲットを設定
    /// </summary>
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    // Animation Eventから呼び出す
    // 実際の攻撃タイミング
    public void AnimationAttack()
    {
        ActualAttack();
    }

    //========================================
    // 攻撃処理
    //========================================

    private void Update()
    {
        // ターゲットがいなければ何もしない
        if (target == null)
            return;


        // 攻撃タイマーを進める
        attackTimer += Time.deltaTime;


        // 攻撃範囲外なら何もしない
        if (!InRange())
            return;


        // 攻撃間隔に達していなければ何もしない
        if (attackTimer < attackInterval)
            return;


        // タイマーをリセット
        attackTimer = 0f;

        // 攻撃アニメーションを再生
        PlayAttackAnimation();

        // 攻撃する
        //ActualAttack();
    }



    //==================
    // 攻撃範囲判定
    //==================
    /// <summary>
    /// 現在のターゲットが攻撃範囲内にいるか確認
    /// </summary>
    public bool InRange()
    {
        // ターゲットがいなければ攻撃範囲外
        if (target == null)
            return false;


        //========================================
        // 攻撃範囲の中心を計算
        //========================================

        // Unitの前方にBoxを作る

        Vector3 boxCenter = //Boxの中心位置を入れる変数
            transform.position //Unit自身の現在位置
            + transform.forward * attackRangeOffset; //Unitが向いている正面方向*正面方向へどれくらい離すか


        //========================================
        // 長方形の中にあるColliderを取得
        //========================================

        Collider[] hits = Physics.OverlapBox(
            boxCenter, //Boxの中心位置を入れる変数
            boxHalfExtents, //Physics.OverlapBoxはBoxの半分の大きさを渡す
            transform.rotation, //Unitの回転
            attackTargetLayer //攻撃対象のレイヤー
        );


        //========================================
        // ターゲットが範囲内にいるか確認
        //========================================

        foreach (Collider hit in hits)
        {
            // 見つかったColliderが
            // 現在のターゲットなら攻撃範囲内
            if (hit.transform == target)
            {
                return true;
            }
        }


        // ターゲットが見つからなかった
        return false;
    }



    /// <summary>
    /// 攻撃アニメーションを再生
    /// </summary>
    private void PlayAttackAnimation()
    {
        // Animatorがなければ何もしない
        if (animator == null)
            return;

        // AttackというTriggerをONにする
        animator.SetTrigger("Attack");
    }



    /// <summary>
    /// ターゲットに攻撃する
    /// </summary>
    private void ActualAttack()
    {
        // ターゲットからHealthを取得
        Health health = target.GetComponent<Health>();


        // Healthがなければ攻撃できない
        if (health == null)
        {
            Debug.LogWarning(
                $"{target.name} にHealth.csがありません。"
            );

            return;
        }


        // HealthのDamage()を呼び出してダメージを与える
        health.Damage(damage);


        // 攻撃ログ
        Debug.Log(
            $"{name} が {target.name} を攻撃しました。"
        );
    }


    //========================================
    // 攻撃範囲の可視化
    //========================================

    /// <summary>
    /// GameObjectが選択されているとき
    /// 攻撃範囲をSceneビューに表示
    /// </summary>
    private void OnDrawGizmosSelected()
    {
        // 攻撃範囲の中心
        Vector3 boxCenter =
            transform.position
            + transform.forward * attackRangeOffset;


        // Boxの位置・回転・大きさを設定
        Gizmos.matrix = //「座標変換行列」を設定するためのプロパティ
            Matrix4x4.TRS( //Translation,Rotation,Scaleの頭文字
                boxCenter,
                transform.rotation,
                Vector3.one //(1, 1, 1)、X・Y・Z方向の大きさを1倍にする
            );

        Gizmos.color = Color.red;

        // Boxを表示
        Gizmos.DrawWireCube(
            Vector3.zero, // Gizmos.matrixの原点
            boxHalfExtents * 2f　//Gizmos.DrawWireCubeは2倍してBox全体の大きさを渡す
        );
    }
}