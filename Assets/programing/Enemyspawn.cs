


using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public GameObject enemyA;
    public GameObject enemyB;
    public GameObject enemyC;

    [Header("Spawn Settings")]
    public float spawnInterval = 2.0f;
    public float firstSpawnDelay = 1.0f;
    public float spawnY = 1.1f;
    public float spawnMargin = 0.5f;

    // 종류별 최대 생성 수
    private int maxA = 5;
    private int maxB = 3;
    private int maxC = 1;

    // 종류별 현재 생성된 적 수
    private int countA = 0;
    private int countB = 0;
    private int countC = 0;

    void Start()
    {
        if (enemyA == null || enemyB == null || enemyC == null)
        {
            Debug.LogError("Enemy Prefab을 모두 연결해주세요!");
            return;
        }

        if (spawnInterval <= 0)
        {
            Debug.LogError("Spawn Interval은 0보다 커야 합니다!");
            return;
        }

        InvokeRepeating(
            nameof(SpawnEnemy),
            firstSpawnDelay,
            spawnInterval
        );
    }

    void SpawnEnemy()
    {
        Camera cam = Camera.main;

        if (cam == null)
        {
            Debug.LogError("Main Camera를 찾을 수 없습니다!");
            return;
        }

        // 화면 좌우 생성 범위
        float distance = -cam.transform.position.z;

        float leftX = cam.ViewportToWorldPoint(
            new Vector3(0, 0, distance)
        ).x + spawnMargin;

        float rightX = cam.ViewportToWorldPoint(
            new Vector3(1, 0, distance)
        ).x - spawnMargin;

        if (leftX >= rightX)
        {
            Debug.LogWarning("생성 범위가 너무 좁습니다!");
            return;
        }

        // 생성 위치 계산
        float randomX = Random.Range(leftX, rightX);

        float spawnPositionY = cam.ViewportToWorldPoint(
            new Vector3(0, spawnY, distance)
        ).y;

        Vector3 spawnPosition = new Vector3(
            randomX,
            spawnPositionY,
            0
        );

        // 적 종류 무작위 선택
        int randomEnemy = Random.Range(0, 3);

        switch (randomEnemy)
        {
            case 0:
                if (countA == 0)
                    SpawnGroup(enemyA, Random.Range(2, 4), maxA, 0, spawnPosition);
                break;

            case 1:
                if (countB == 0)
                    SpawnGroup(enemyB, Random.Range(2, 4), maxB, 1, spawnPosition);
                break;

            case 2:
                if (countC == 0)
                    SpawnGroup(enemyC, 1, maxC, 2, spawnPosition);
                break;
        }
    }

    void SpawnGroup(
        GameObject prefab,
        int amount,
        int maxCount,
        int enemyType,
        Vector3 position
    )
    {
        int currentCount = GetCount(enemyType);

        // 최대 생성 수를 넘지 않도록 제한
        amount = Mathf.Min(amount, maxCount - currentCount);

        for (int i = 0; i < amount; i++)
        {
            float randomX = position.x + Random.Range(-1f, 1f);

            Vector3 spawnPosition = new Vector3(
                randomX,
                position.y,
                position.z
            );

            GameObject enemy = Instantiate(
                prefab,
                spawnPosition,
                Quaternion.identity
            );

            // 생성된 적이 사라지면 숫자 감소
            EnemyCounter counter = enemy.AddComponent<EnemyCounter>();
            counter.SetSpawner(this, enemyType);

            AddCount(enemyType, 1);
        }
    }

    int GetCount(int type)
    {
        if (type == 0) return countA;
        if (type == 1) return countB;
        return countC;
    }

    void AddCount(int type, int amount)
    {
        if (type == 0) countA += amount;
        if (type == 1) countB += amount;
        if (type == 2) countC += amount;
    }

    public void RemoveEnemy(int type)
    {
        AddCount(type, -1);
    }
}
