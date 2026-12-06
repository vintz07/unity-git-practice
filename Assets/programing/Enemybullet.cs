
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public int damage = 5;

    public float moveSpeed = 8f;

    void Update()
    {
        // 아래 방향으로 계속 이동
        transform.Translate(
            Vector3.down * moveSpeed * Time.deltaTime,
            Space.World
        );
    }

    void Start()
    {
        // 5초 후 총알 삭제
        Destroy(gameObject, 5f);
    }
}
