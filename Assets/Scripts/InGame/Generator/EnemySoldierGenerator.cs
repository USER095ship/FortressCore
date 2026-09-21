using UnityEngine;

public class EnemySoldierGenerator : MonoBehaviour
{
    [Header("Enemy_Soldier_Prefab")]
    [SerializeField]
    private GameObject enemySoldierPrefab;

    [Header("Spawn_Point")]
    [SerializeField]
    private Transform spawnPoint;

    // 生成間隔
    [Header("Spawn_Interval")]
    [SerializeField]
    private float spawnInterval = 5f;

    private float spawnTimer = 0f;


    private void Start()
    {
        // 最初に一体だけ出す
        SpawnEnemySoldier();
    }


    private void Update()
    {
        spawnTimer += Time.deltaTime;

        // 経過時間を足していってインターバルを超えたら生成する方式
        if (spawnTimer < spawnInterval)
            return;

        spawnTimer = 0f;

        SpawnEnemySoldier();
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
}