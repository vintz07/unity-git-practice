


using UnityEngine;

public class EnemyC : MonoBehaviour
{
    public GameObject bulletPrefab;

    public float fireInterval = 0.5f;
    public float bulletSpeed = 8f;

    void Start()
    {
        InvokeRepeating(
            nameof(Shoot),
            0.5f,
            fireInterval
        );
    }

    void Shoot()
    {
        if (bulletPrefab == null)
        {
            Debug.LogError("총알 Prefab이 연결되지 않았습니다!");
            return;
        }

        Vector3 spawnPosition = transform.position;
        spawnPosition.y -= 0.5f;

        GameObject bullet = Instantiate(
            bulletPrefab,
            spawnPosition,
            Quaternion.identity
        );

        // 총알 스크립트에 이동 속도 전달
        EnemyBullet bulletScript =
            bullet.GetComponent<EnemyBullet>();

        if (bulletScript != null)
        {
            bulletScript.moveSpeed = bulletSpeed;
        }
        else
        {
            Debug.LogError("EnemyBullet 스크립트가 없습니다!");
        }
    }
}
