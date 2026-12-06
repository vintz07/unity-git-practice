
using UnityEngine;

public class enemy : MonoBehaviour
{
    public GameObject explosionPrefab;

    float health = 50.0f;

    public float speed = 5.0f;

    // 추가: 적 비행기의 Rigidbody2D
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.gravityScale = 0;
            rb.freezeRotation = true;
        }
    }

    public void SetHealth(float value)
    {
        health = value;
    }

    private void TakeDamge(int value)
    {
        health -= value;

        if (health <= 0)
        {
            Die();
        }

        Debug.Log("Enemy Health:" + health);

        if (health <= 0)
            Debug.Log("적이 폭파하였습니다");
    }

    public float GetHealth()
    {
        return health;
    }

    void Die()
    {
        if (explosionPrefab != null)
        {
            Instantiate(
                explosionPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(this.gameObject);
    }

    // 총알 충돌 처리 공통 함수
    void HitBullet(GameObject bulletObject)
    {
        if (bulletObject == null)
            return;

        if (!bulletObject.CompareTag("Bullet"))
            return;

        Debug.Log("적이 총알에 맞았습니다!");

        // 추가: 적 비행기의 물리 속도 초기화
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        // 총알을 즉시 비활성화
        bulletObject.SetActive(false);

        // 적 체력 감소
        TakeDamge(10);

        // 총알 오브젝트 삭제
        Destroy(bulletObject);
    }

    // 일반 충돌 방식
    public void OnCollisionEnter2D(Collision2D coll)
    {
        Rigidbody2D bulletRb =
            coll.collider.attachedRigidbody;

        GameObject bulletObject = bulletRb != null
            ? bulletRb.gameObject
            : coll.gameObject;

        HitBullet(bulletObject);
    }

    // Trigger 충돌 방식
    public void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D bulletRb =
            other.attachedRigidbody;

        GameObject bulletObject = bulletRb != null
            ? bulletRb.gameObject
            : other.gameObject;

        HitBullet(bulletObject);
    }

    public virtual void Move()
    {
        // 아래 방향으로 일정한 속도로 이동
        transform.Translate(
            Vector3.down * speed * Time.deltaTime,
            Space.World
        );
    }

    void Update()
    {
        // 자식 클래스의 Move() 실행
        Move();

        // 카메라 아래쪽 경계 확인
        Camera cam = Camera.main;

        if (cam != null)
        {
            float distance = -cam.transform.position.z;

            float bottomY = cam.ViewportToWorldPoint(
                new Vector3(0, 0, distance)
            ).y;

            // 적기가 화면 아래로 완전히 내려가면 삭제
            if (transform.position.y < bottomY - 1.0f)
            {
                Destroy(gameObject);
            }
        }
    }
}

