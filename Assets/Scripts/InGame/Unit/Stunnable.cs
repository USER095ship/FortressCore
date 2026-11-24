using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// キャラを一定時間止める。NavMeshAgent とアニメーションは自動で止める。
/// 独自の移動・攻撃スクリプトがある場合は、Inspector の disableWhileStunned に入れる。
/// スタン用エフェクトを渡すと、スタン中だけ敵の子として表示する(渡さなければ何もしない)。
/// </summary>
public class Stunnable : MonoBehaviour
{
    [Header("スタン中に止めるスクリプト")]
    [Tooltip("ONなら、この敵に付いている他のスクリプトを全て無効にする(Health系とこのスクリプトは除く)")]
    [SerializeField] private bool disableAllOtherScripts = true;
    [Tooltip("ONのとき、止めたくないスクリプト")]
    [SerializeField] private MonoBehaviour[] keepEnabled;
    [Tooltip("OFFのとき、止めたいスクリプトを手動で指定する")]
    [SerializeField] private MonoBehaviour[] disableWhileStunned;


    private NavMeshAgent agent;
    private Animator animator;

    private float animatorSpeedBefore = 1f;
    private float agentSpeedBefore;

    private float remaining;
    private bool isStunned;
    private GameObject currentEffect;
    private readonly List<MonoBehaviour> disabledByStun = new List<MonoBehaviour>();

    public bool IsStunned => isStunned;

    // 11/18追加
    [Header("SE")]
    [SerializeField]
    protected AudioClip hitSE;     // 当たった音

    [SerializeField, Range(0f, 1f)]
    protected float seVolume = 1f;

    // ButtleSEに追加してください、これ以上の追加は不要です
    public SEType type => SEType.Battle;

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
        if (duration <= 0f) 
            return;

        remaining = Mathf.Max(remaining, duration);

        if (!isStunned) BeginStun();

        // 既にエフェクトが出ている場合は、重ねて出さない
        if (effectPrefab != null && currentEffect == null)
        {
            SpawnEffect(effectPrefab, effectOffset);
        }

        // SEを流す
        PlaySE(hitSE);

    }

    private void Update()
    {
        if (!isStunned) 
            return;

        // Time.deltaTime なので、止まっている間は時間が進まない
        remaining -= Time.deltaTime;
        if (remaining <= 0f) EndStun();
    }

    private void OnDestroy()
    {
        // スタン中に破棄されたらエフェクトも破棄
        RemoveEffect();
    }

    private void BeginStun()
    {
        isStunned = true;

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agentSpeedBefore = agent.speed;
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            agent.speed = 0f;
        }

        if (animator != null)
        {
            animatorSpeedBefore = animator.speed;
            animator.speed = 0f;
        }

        DisableScripts();
    }

    private void EndStun()
    {
        isStunned = false;

        if (agent != null && agent.enabled && agent.isOnNavMesh)
        {
            agent.speed = agentSpeedBefore;
            agent.isStopped = false;
        }
        if (animator != null) animator.speed = animatorSpeedBefore;

        EnableScripts();
        RemoveEffect();
    }

    //  ===== スクリプトの停止/再開 =====

    private void DisableScripts()
    {
        disabledByStun.Clear();

        if (disableAllOtherScripts)
        {
            foreach (MonoBehaviour script in GetComponents<MonoBehaviour>())
            {
                if (script == null || script == this) continue;
                if (script is Health) continue;
                if (!script.enabled) continue;
                if (keepEnabled != null && System.Array.IndexOf(keepEnabled, script) >= 0) continue;

                script.enabled = false;
                disabledByStun.Add(script);
            }
        }

        // 手動で指定されたもの
        if (disableWhileStunned != null)
        {
            foreach (MonoBehaviour script in disableWhileStunned)
            {
                if (script == null || !script.enabled) continue;

                script.enabled = false;
                disabledByStun.Add(script);
            }
        }
    }

    private void EnableScripts()
    {
        foreach (MonoBehaviour script in disabledByStun)
        {
            if (script != null) script.enabled = true;
        }
        disabledByStun.Clear();
    }

    // ===== エフェクト =====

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


    /// <summary>
    /// バトルSE用
    /// プロパティでバトルタイプを持たせる
    /// SEを出すためのメソッド、BGMMangerの同名のメソッドを使用する
    /// </summary>
    /// <param name="clip">使用するSE</param>
    protected void PlaySE(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        if (SoundManager.Instance == null)
        {
            return;
        }

        SoundManager.Instance.PlaySE(clip, seVolume, type);
    }
}