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
        {
            return;
        }

        //targetがいたら、自身をtargetの座標まで移動させる
        agent.SetDestination(target.position);

        // 攻撃範囲内:停止してターゲットの方を向く
        if (attack.InRange())
        {
            agent.isStopped = true;
            RotateTowards(target.position - transform.position);

        }

        // 攻撃範囲外:移動しながら進行方向を向く
        else
        {
            agent.isStopped = false;
            RotateTowards(agent.desiredVelocity);
        }
    }


    /// <summary>
    /// 指定した方向へ徐々に向く
    /// </summary>
    private void RotateTowards(Vector3 direction)
    {
        // Y方向の高さは無視する
        direction.y = 0f;

        // 方向がほぼ0なら向きを変えない
        if (direction.sqrMagnitude <= 0.001f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

}