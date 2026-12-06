
using UnityEngine;

public class EnemyCounter : MonoBehaviour
{
    private EnemySpawner spawner;
    private int enemyType;

    public void SetSpawner(EnemySpawner owner, int type)
    {
        spawner = owner;
        enemyType = type;
    }

    void OnDestroy()
    {
        if (spawner != null)
        {
            spawner.RemoveEnemy(enemyType);
        }
    }
}
