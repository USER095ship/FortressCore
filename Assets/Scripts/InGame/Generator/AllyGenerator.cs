using System;
using UnityEngine;

/// <summary>
/// 一定間隔で敵を生成するクラス
/// 敵の種類ごとの設定はInspectorのリストで管理する
/// </summary>
public class AllyGenerator : MonoBehaviour
{
    /// <summary>
    /// 敵1種類ぶんの生成設定
    /// </summary>
    [Serializable]
    private class AllySpawnSetting
    {
        //ログ表示用の名前
        public string enemyName = "Ally";

        public GameObject prefab;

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

    [Header("Ally_Spawn_Settings")]
    [SerializeField]
    private AllySpawnSetting[] spawnSettings =
    {
        new AllySpawnSetting { enemyName = "AllySoldier", spawnInterval = 10f, intervalIncrease = 0f,  spawnOnStart = true }
    };

    // Unityイベント

    private void Start()
    {
        foreach (AllySpawnSetting setting in spawnSettings)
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
        foreach (AllySpawnSetting setting in spawnSettings)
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
    private void Spawn(AllySpawnSetting setting)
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

        Debug.Log($"{name} : {setting.enemyName}を生成しました。");
    }
}