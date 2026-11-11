using UnityEngine;
using UnityEngine.AI;
//NavMeshAgentがついていない場合付与する属性
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(UnitController))]
public class Movement : MonoBehaviour
{
    //NavMeshAgentを入れるための変数を用意する
    private NavMeshAgent agent;
    //Attackを入れるための変数を用意する
    private Attack attack;

    // ターゲットと状態を持つ司令塔
    private UnitController controller;

    // 現在のターゲット(UnitControllerが持っている)
    private Transform target => controller.Target;

    // ターゲットの方向を向く速さ
    [Header("Rotation")]
    [SerializeField]
    private float rotationSpeed = 10f;

    //Awake
    private void Awake()
    {
        //このGameObjectに付いているNavMeshAgentコンポーネントを取得して、agentに入れる
        agent = GetComponent<NavMeshAgent>();

        controller = GetComponent<UnitController>();

        // NavMeshAgent自身による自動回転をOFFにする
        // これによって、Unitの向きはMovement.csだけが管理する
        agent.updateRotation = false;
    }

    //Start
    private void Start()
    {
        //このGameObjectに付いているAttackスクリプトのコンポーネントを取得して、attackに入れる
        attack = GetComponent<Attack>();
    }

    private void Update()
    {
        //もしtargetがいなかったら終了
        if (target == null)
            return;

        // ターゲットの方向を向く
        RotateToTarget();

        //targetがいたら、自身をtargetの座標まで移動させる
        agent.SetDestination(target.position); 

        //もし攻撃範囲内なら移動を止める
        if (attack.InRange())
        {
            agent.isStopped = true;

       //     Debug.Log(
       //    $"{name} : 攻撃範囲内なので停止"
       //);
        }
        //もし攻撃範囲外なら移動させる
        else
        {
            agent.isStopped = false;

            bool result =
      agent.SetDestination(target.position);


            //Debug.Log(
            //    $"{name} : " +
            //    $"target={target.name}, " +
            //    $"SetDestination={result}, "
            //);
        }
    }


    /// <summary>
    /// ターゲットの方向を向く
    /// </summary>
    private void RotateToTarget()
    {
        // ターゲットまでの方向を計算
        Vector3 direction = target.position - transform.position;

        // Y方向の高さは無視する
        // これによってUnitが上下に傾かない
        direction.y = 0f;

        // ターゲットが真横・真下などで方向が0なら終了
        if (direction.sqrMagnitude <= 0.001f)
            return;

        // ターゲットの方向を向くための回転情報をtargetRotationに保存する
        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        // Quaternion.Slerpで徐々にターゲットの方向を向く
        transform.rotation = Quaternion.Slerp(
            transform.rotation, //現在の回転
            targetRotation, //ターゲット方向を向くための回転
            rotationSpeed * Time.deltaTime // ターゲットの方向を向く速さ
        );
    }

}