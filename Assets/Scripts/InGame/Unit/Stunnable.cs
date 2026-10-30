using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// キャラを一定時間止める。NavMeshAgent とアニメーションは自動で止める。
/// 独自の移動・攻撃スクリプトがある場合は、Inspector の disableWhileStunned に入れる。
/// スタン用エフェクトを渡すと、スタン中だけ敵の子として表示する(渡さなければ何もしない)。
/// </summary>
public class Stunnable : MonoBehaviour
{
    [Tooltip("スタン中に無効にするスクリプト(独自の移動処理、攻撃処理など)")]
    [SerializeField] private MonoBehaviour[] disableWhileStunned;

    private NavMeshAgent agent;
    private Animator animator;
    private float animatorSpeedBefore = 1f;
    private float remaining;
    private bool isStunned;
    private GameObject currentEffect;

    public bool IsStunned => isStunned;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    /// <summary>
    /// スタンさせる。すでにスタン中なら、残り時間の長いほうを採用する
    /// </summary>
    /// <param name="duration">スタン時間(秒)</param>
    /// <param name="effectPrefab">スタン中に出すエフェクト(null なら何も出さない)</param>
    /// <param name="effectOffset">敵の位置からのずらし量(頭上に出すなど)</param>
    public void Stun(float duration, GameObject effectPrefab = null, Vector3 effectOffset = default)
    {
        if (duration <= 0f) return;

        remaining = Mathf.Max(remaining, duration);

        if (!isStunned) BeginStun();

        // 既にエフェクトが出ている場合は、重ねて出さない
        if(effectPrefab != null && currentEffect == null)
        {
            SpawnEffect(effectPrefab, effectOffset);
        }
    }

    private void Update()
    {
        if (!isStunned) return;

        // Time.deltaTime なので、止まっている間は時間が進まない
        remaining -= Time.deltaTime;
        if (remaining <= 0f) EndStun();
    }

    private void BeginStun()
    {
        isStunned = true;

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity  = Vector3.zero;
        }

        if(animator != null)
        {
            animatorSpeedBefore = animator.speed;
            animator.speed = 0f;
        }

        SetScripts(false);
    }

    private void EndStun()
    {
        isStunned = false;

        if (agent != null && agent.enabled && agent.isOnNavMesh) agent.isStopped = false;
        if (animator != null) animator.speed = animatorSpeedBefore;

        SetScripts(true);
        RemoveEffect();
    }

    private void SpawnEffect(GameObject prefab, Vector3 offset)
    {
        currentEffect = Instantiate(prefab, transform);
        currentEffect.transform.localPosition = offset;
        currentEffect.transform.localRotation = Quaternion.identity;
    }

    private void RemoveEffect()
    {
        if (currentEffect != null) Destroy(currentEffect);
        currentEffect = null;
    }

    private void SetScripts(bool enable)
    {
        if (disableWhileStunned == null) return;

        foreach(MonoBehaviour script in disableWhileStunned)
        {
            if (script != null) script.enabled = enable;
        }
    }
}
