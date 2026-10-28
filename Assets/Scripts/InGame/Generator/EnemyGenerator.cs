using UnityEngine;
using UnityEngine.Rendering;

public class EnemyGenerator : MonoBehaviour
{
    [Header("Enemy_Soldier_Prefab")]
    [SerializeField]
    private GameObject enemySoldierPrefab;

    [Header("Enemy_Giant_Prefab")]
    [SerializeField]
    private GameObject enemyGiantPrefab;

    [Header("Enemy_Mage_Prefab")]
    [SerializeField]
    private GameObject enemyMagePrefab;

    [Header("Spawn_Point")]
    [SerializeField]
    private Transform spawnPoint;

    // ソルジャーの生成間隔
    [Header("Soldier_Spawn_Interval")]
    [SerializeField]
    private float soldierSpawnInterval = 10f;

    private float soldierSpawnTimer = 0f;

    // 巨人の生成間隔
    [Header("Giant_Spawn_Interval")]
    [SerializeField]
    private float giantSpawnInterval = 43f;
    private float giantSpawnTimer = 0f;

    // 魔法使いの生成間隔
    [Header("Mage_Spawn_Interval")]
    [SerializeField]
    private float mageSpawnInterval = 17f;
    private float mageSpawnTimer = 0f;


    // Unityイベント

    private void Start()
    {
        SpawnEnemySoldier();
    }

    private void Update()
    {
        soldierSpawnTimer += Time.deltaTime;
        giantSpawnTimer += Time.deltaTime;
        mageSpawnTimer += Time.deltaTime;


        // 経過時間を足していってインターバルを超えたら生成する方式
        if (soldierSpawnTimer > soldierSpawnInterval)
        {
            soldierSpawnTimer = 0f;

            //SpawnEnemySoldier();
            SpawnEnemyGiant();

        }

        if (giantSpawnTimer > giantSpawnInterval)
        {
            giantSpawnTimer = 0f;

            // 再生成を遅らせる
            giantSpawnInterval = giantSpawnInterval + 10f;

            SpawnEnemyGiant();
        }

        if (mageSpawnTimer > mageSpawnInterval)
        {
            mageSpawnTimer = 0f;

            // 再生成を遅らせる
            mageSpawnInterval = mageSpawnInterval + 5f;

            SpawnEnemyMage();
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
    ///EnemyGiantを生成するメソッド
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


    private void SpawnEnemyMage()
    {
        if (enemyMagePrefab == null)
        {
            Debug.LogError(
                $"{name} : EnemyMageのPrefabが設定されていません。"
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
            enemyMagePrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        Debug.Log(
            $"{name} : EnemyMageを生成しました。"
        );
    }

}