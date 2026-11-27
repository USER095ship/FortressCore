using System;
using UnityEngine;

/// <summary>
/// 一定間隔で敵を生成するクラス
/// 敵の種類ごとの設定はInspectorのリストで管理する
/// </summary>
public class EnemyGenerator : MonoBehaviour
{
    /// <summary>
    /// 敵1種類ぶんの生成設定
    /// </summary>
    [Serializable]
    private class EnemySpawnSetting
    {
        //ログ表示用の名前
        public string enemyName = "Enemy";

        public GameObject prefab;

        [Tooltip("生成時に出すエフェクトのPrefab(空なら出さない)")]
        public GameObject spawnEffectPrefab;

        //生成間隔(秒)
        public float spawnInterval = 10f;

        //生成するたびに間隔へ加算する秒数(再生成を遅らせる)
        public float intervalIncrease = 0f;

        //Start時に1体生成するか
        public bool spawnOnStart = false;

        //経過時間(Inspectorには出さない)
        [NonSerialized]
        public float timer = 0f;
    }

    [Header("Spawn_Point")]
    [SerializeField]
    private Transform spawnPoint;

    // エフェクトを残しておく時間(この秒数後に自動で消す)
    [Header("Spawn_Effect_Lifetime")]
    [SerializeField]
    private float spawnEffectLifetime = 3f;

    [Header("Enemy_Spawn_Settings")]
    [SerializeField]
    private EnemySpawnSetting[] spawnSettings =
    {
        new EnemySpawnSetting { enemyName = "EnemySoldier", spawnInterval = 10f, intervalIncrease = 0f,  spawnOnStart = true },
        new EnemySpawnSetting { enemyName = "EnemyGiant",   spawnInterval = 43f, intervalIncrease = 10f },
        new EnemySpawnSetting { enemyName = "EnemyMage",    spawnInterval = 17f, intervalIncrease = 5f },
    };

    // Unityイベント

    private void Start()
    {
        foreach (EnemySpawnSetting setting in spawnSettings)
        {
            if (setting.spawnOnStart)
            {
                Spawn(setting);
            }
        }
    }

    private void Update()
    {
        // 経過時間を足していってインターバルを超えたら生成する方式
        foreach (EnemySpawnSetting setting in spawnSettings)
        {
            setting.timer += Time.deltaTime;

            if (setting.timer <= setting.spawnInterval)
            {
                continue;
            }

            setting.timer = 0f;
            setting.spawnInterval += setting.intervalIncrease;

            Spawn(setting);
        }
    }

    /// <summary>
    /// 設定に従って敵を1体生成するメソッド
    /// </summary>
    private void Spawn(EnemySpawnSetting setting)
    {
        if (setting.prefab == null)
        {
            Debug.LogError($"{name} : {setting.enemyName}のPrefabが設定されていません。");
            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogError($"{name} : SpawnPointが設定されていません。");
            return;
        }

        // Unityが用意したPrefabから実際のGameObjectを作るメソッド
        Instantiate(setting.prefab, spawnPoint.position, spawnPoint.rotation);

        PlaySpawnEffect(setting);

        Debug.Log($"{name} : {setting.enemyName}を生成しました。");
    }


    /// <summary>
    /// 生成位置にエフェクトを出すメソッド(設定されている場合のみ)
    /// </summary>
    private void PlaySpawnEffect(EnemySpawnSetting setting)
    {
        if (setting.spawnEffectPrefab == null)
        {
            return;
        }

        GameObject effect = Instantiate(
            setting.spawnEffectPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        // 再生が終わったころに消して、シーンにゴミを残さない
        Destroy(effect, spawnEffectLifetime);
    }
}