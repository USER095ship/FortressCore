using UnityEngine;

public class EnemySoldierGenerator : MonoBehaviour
{
    [Header("Enemy_Soldier_Prefab")]
    [SerializeField]
    private GameObject enemySoldierPrefab;

    [Header("Enemy_Giant_Prefab")]
    [SerializeField]
    private GameObject enemyGiantPrefab;

    [Header("Spawn_Point")]
    [SerializeField]
    private Transform spawnPoint;

    // ソルジャーの生成間隔
    [Header("soldier_Spawn_Interval")]
    [SerializeField]
    private float soldierSpawnInterval = 10f;

    private float soldierSpawnTimer = 0f;

    // 巨人の生成間隔
    [Header("giant_Spawn_Interval")]
    [SerializeField]
    private float giantSpawnInterval = 35f;

    private float giantSpawnTimer = 0f;

    private void Start()
    {
        SpawnEnemySoldier();
    }

    private void Update()
    {
        soldierSpawnTimer += Time.deltaTime;
        giantSpawnTimer += Time.deltaTime;

        // 経過時間を足していってインターバルを超えたら生成する方式
        if (soldierSpawnTimer > soldierSpawnInterval)
        {
            soldierSpawnTimer = 0f;

            SpawnEnemySoldier();
        }

        if (giantSpawnTimer > giantSpawnInterval)
        {
            giantSpawnTimer = 0f;

            SpawnEnemyGiant();
        }

        return;
    }

    /// <summary>
    /// EnemySoldierを生成するメソッド
    /// </summary>
    private void SpawnEnemySoldier()
    {
        if (enemySoldierPrefab == null)
        {
            Debug.LogError(
                $"{name} : EnemySoldierのPrefabが設定されていません。"
            );

            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogError(
                $"{name} : SpawnPointが設定されていません。"
            );

            return;
        }

        // Unityが用意したPrefabから実際のGameObjectを作るメソッド
        Instantiate(
            enemySoldierPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        Debug.Log(
            $"{name} : EnemySoldierを生成しました。"
        );
    }

    /// <summary>
    ///EnemySoldierを生成するメソッド
    /// </summary>
        private void SpawnEnemyGiant()
    {
        if (enemyGiantPrefab == null)
        {
            Debug.LogError(
                $"{name} : EnemyGiantのPrefabが設定されていません。"
            );

            return;
        }

        if (spawnPoint == null)
        {
            Debug.LogError(
                $"{name} : SpawnPointが設定されていません。"
            );

            return;
        }

        // Unityが用意したPrefabから実際のGameObjectを作るメソッド
        Instantiate(
            enemyGiantPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        Debug.Log(
            $"{name} : EnemyGiantを生成しました。"
        );
    }
}