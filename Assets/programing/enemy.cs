
using UnityEngine;

public class enemy : MonoBehaviour
{
    public GameObject explosionPrefab;

    // 폭발 애니메이션 재생 시간 (Inspector에서 수정)
    public float explosionDuration = 1.0f;

    // enemy_score 컴포넌트가 없을 때 사용할 기본 점수
    public int scoreValue = 100;

    float health = 50.0f;

    public float speed = 5.0f;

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

    protected virtual int GetKillScore()
    {
        enemy_score scoreComp = GetComponent<enemy_score>();
        if (scoreComp != null)
        {
            return scoreComp.GetKillScore();
        }

        return scoreValue;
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
        if (GameTimer.Instance != null)
        {
            GameTimer.Instance.AddScore(GetKillScore());
        }

        if (explosionPrefab != null)
        {
            GameObject explosion = Instantiate(
                explosionPrefab,
                transform.position,
                Quaternion.identity
            );

            // 폭발 애니메이션이 끝나면 프리팹 삭제
            Destroy(explosion, explosionDuration);
        }

        Destroy(this.gameObject);
    }

    void HitBullet(GameObject bulletObject)
    {
        if (bulletObject == null)
            return;

        if (!bulletObject.CompareTag("Bullet"))
            return;

        Debug.Log("적이 총알에 맞았습니다!");

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        bulletObject.SetActive(false);

        TakeDamge(10);

        Destroy(bulletObject);
    }

    public void OnCollisionEnter2D(Collision2D coll)
    {
        Rigidbody2D bulletRb =
            coll.collider.attachedRigidbody;

        GameObject bulletObject = bulletRb != null
            ? bulletRb.gameObject
            : coll.gameObject;

        HitBullet(bulletObject);
    }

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
        transform.Translate(
            Vector3.down * speed * Time.deltaTime,
            Space.World
        );
    }

    void Update()
    {
        Move();

        Camera cam = Camera.main;

        if (cam != null)
        {
            float distance = -cam.transform.position.z;

            float bottomY = cam.ViewportToWorldPoint(
                new Vector3(0, 0, distance)
            ).y;

            if (transform.position.y < bottomY - 1.0f)
            {
                Destroy(gameObject);
            }
        }
    }
}