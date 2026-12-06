//using UnityEngine;

//public class Player : MonoBehaviour
//{
//    // Start is called once before the first execution of Update after the MonoBehaviour is created

//    float health = 100.0f;

//    private void TakeDamge(int value)
//    {
//        health -= value;
//        if (health <= 0)
//        {
//            Die();
//        }

//        Debug.Log("Player Health:" + health);
//    }

//    void Die()
//    {
//        Destroy(this.gameObject);
//    }

//    public void OnCollisionEnter2D(Collision2D coll)
//    {
//        TakeDamge(20);
//        Destroy(coll.gameObject);
//    }



//    void Start()
//    {

//    }

//    // Update is called once per frame
//    void Update()
//    {

//    }
//}



using UnityEngine;

public class Player : MonoBehaviour
{
    float health = 100.0f;

    private void TakeDamge(int value)
    {
        health -= value;

        if (health <= 0)
        {
            Die();
        }

        Debug.Log("Player Health:" + health);
    }

    void Die()
    {
        Destroy(this.gameObject);
    }

    // 일반 적 및 자폭기와 충돌
    public void OnCollisionEnter2D(Collision2D coll)
    {
        // 자폭기 Enemy B와 충돌
        if (coll.gameObject.GetComponent<EnemyB>() != null)
        {
            health = 0;
            Debug.Log("자폭기와 충돌! 플레이어 사망!");
            Die();
            Destroy(coll.gameObject);
            return;
        }

        // 일반 적과 충돌
        TakeDamge(20);
        Destroy(coll.gameObject);
    }

    // Enemy C의 총알과 충돌
    public void OnTriggerEnter2D(Collider2D other)
    {
        EnemyBullet bullet = other.GetComponent<EnemyBullet>();

        if (bullet != null)
        {
            Debug.Log("Enemy C 총알에 피격!");

            TakeDamge(bullet.damage);

            Destroy(other.gameObject);
            return;
        }
    }
}
