using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public GameObject BulletPrefab;
    public float BulletSpeed = 100f;
    int[] scores = new int[5];

    // 골드메탈 폭탄(필살기) 변수 - 5스택 조건
    public int boom = 0;
    public int maxBoom = 5;
    public int boomRequiredToCast = 5;
    public bool consumeAllBoomOnCast = true;
    public bool isBoomTime = false;
    public GameObject boomEffect;
    public float boomEffectDuration = 4f;

    // 물리 충돌이 안 탈 때를 대비한 코드 획득 반경
    public float itemPickupRadius = 1.2f;

    // 반동 효과 변수
    public Transform playerSprite;
    public float recoilAmount = 0.2f;
    public float recoilSpeed = 10f;

    // 좌우 이미지 변경 변수
    public Sprite leftSprite;
    public Sprite rightSprite;

    // 좌우 이미지 전용 Sprite Renderer
    public SpriteRenderer directionRenderer;

    // 중앙 애니메이션의 Sprite Renderer
    private SpriteRenderer spriteRenderer;

    // 원래 크기와 위치 저장
    private Vector3 originalScale;
    private Vector3 originalPosition;

    // 효과 중복 실행 방지
    private Coroutine shootCoroutine;
    private Coroutine recoilCoroutine;

    // 같은 프레임 중복 획득 방지용 집합
    private readonly HashSet<EntityId> collectedItemIdsThisFrame = new HashSet<EntityId>();

    void Start()
    {
        if (playerSprite != null)
        {
            spriteRenderer = playerSprite.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
                spriteRenderer.enabled = true;

            originalPosition = playerSprite.localPosition;
        }

        if (directionRenderer != null)
            directionRenderer.enabled = false;

        originalScale = transform.localScale;

        if (boomEffect != null)
            boomEffect.SetActive(false);

        for (int i = 1; i < scores.Length; i++)
            scores[i - 1] = (i + 1) * 10;

        Debug.Log(scores[0]);
        Debug.Log(scores[1]);
        Debug.Log(scores[2]);
        Debug.Log(scores[3]);
        Debug.Log(scores[4]);
    }

    void Update()
    {
        // 매 프레임 시작 시 중복 획득 기록 초기화
        collectedItemIdsThisFrame.Clear();

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(x, y, 0);
        transform.position += direction.normalized * speed * Time.deltaTime;

        if (directionRenderer != null)
        {
            if (x < 0)
            {
                directionRenderer.enabled = true;
                directionRenderer.sprite = leftSprite;
            }
            else if (x > 0)
            {
                directionRenderer.enabled = true;
                directionRenderer.sprite = rightSprite;
            }
            else
            {
                directionRenderer.enabled = false;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (shootCoroutine != null)
            {
                StopCoroutine(shootCoroutine);
                transform.localScale = originalScale;
            }

            if (recoilCoroutine != null && playerSprite != null)
            {
                StopCoroutine(recoilCoroutine);
                playerSprite.localPosition = originalPosition;
            }

            shootCoroutine = StartCoroutine(ShootEffect());
            if (playerSprite != null)
                recoilCoroutine = StartCoroutine(RecoilEffect());

            if (BulletPrefab != null)
            {
                for (int i = 0; i < 3; i++)
                {
                    GameObject Bullet = Instantiate(BulletPrefab);
                    Vector3 bulletPos = transform.position;

                    bulletPos.y += 0.3f * i;
                    Bullet.transform.position = bulletPos;

                    Rigidbody2D bulletRb = Bullet.GetComponent<Rigidbody2D>();
                    if (bulletRb != null)
                        bulletRb.AddForce(Vector2.up * BulletSpeed);
                }
            }
        }

        // B키: 폭탄 스택이 5개 모였을 때만 필살기 발동
        if (Input.GetKeyDown(KeyCode.B))
        {
            Boom();
        }

        // 물리 이벤트가 안 먹힐 때를 대비한 거리 기반 폭탄 아이템 획득
        CheckNearbyBombItems();
    }

    private static GameObject[] FindObjectsWithTagSafe(string tagName)
    {
        if (string.IsNullOrEmpty(tagName))
            return System.Array.Empty<GameObject>();

        try
        {
            return GameObject.FindGameObjectsWithTag(tagName);
        }
        catch (UnityException)
        {
            return System.Array.Empty<GameObject>();
        }
    }

    private void CheckNearbyBombItems()
    {
        float sqrRadius = itemPickupRadius * itemPickupRadius;

        global::Bomb[] bombs = FindObjectsByType<global::Bomb>(FindObjectsSortMode.None);
        for (int i = 0; i < bombs.Length; i++)
        {
            global::Bomb item = bombs[i];
            if (item == null || !item.gameObject.activeSelf)
                continue;

            float sqrDist = (item.transform.position - transform.position).sqrMagnitude;
            if (sqrDist <= sqrRadius)
            {
                CollectBombItem(item.gameObject);
            }
        }

        GameObject[] itemObjects = FindObjectsWithTagSafe("Item");
        for (int i = 0; i < itemObjects.Length; i++)
        {
            GameObject obj = itemObjects[i];
            if (obj == null || !obj.activeSelf)
                continue;

            float sqrDist = (obj.transform.position - transform.position).sqrMagnitude;
            if (sqrDist <= sqrRadius)
            {
                CollectBombItem(obj);
            }
        }
    }

    void Boom()
    {
        if (boom < boomRequiredToCast || isBoomTime)
        {
            Debug.Log($"[Bomb] 스택 부족 ({boom}/{boomRequiredToCast}) 또는 이펙트 진행 중");
            return;
        }

        if (consumeAllBoomOnCast)
            boom = 0;
        else
            boom -= boomRequiredToCast;

        isBoomTime = true;

        if (boomEffect != null)
            boomEffect.SetActive(true);

        // 화면의 적에게 필살기 피해 (enemy.cs의 TakeBoomDamage 호출 -> 전용 폭발 프리팹 사용)
        GameObject[] enemies = FindObjectsWithTagSafe("Enemy");
        for (int i = 0; i < enemies.Length; i++)
        {
            if (enemies[i] == null)
                continue;

            enemy enemyLogic = enemies[i].GetComponent<enemy>();
            if (enemyLogic != null)
                enemyLogic.TakeBoomDamage(1000);
        }

        // 화면의 적 총알 삭제
        GameObject[] bullets = FindObjectsWithTagSafe("EnemyBullet");
        for (int i = 0; i < bullets.Length; i++)
        {
            if (bullets[i] != null)
                Destroy(bullets[i]);
        }

        CancelInvoke(nameof(OffBoomEffect));
        Invoke(nameof(OffBoomEffect), boomEffectDuration);
    }

    void OffBoomEffect()
    {
        if (boomEffect != null)
            boomEffect.SetActive(false);

        isBoomTime = false;
    }

    private void CollectBombItem(GameObject target)
    {
        if (target == null || !target.activeSelf)
            return;

        EntityId id = target.GetEntityId();
        if (!collectedItemIdsThisFrame.Add(id))
            return;

        int effectiveMax = Mathf.Max(maxBoom, boomRequiredToCast);

        global::Bomb item = target.GetComponent<global::Bomb>();
        if (item != null)
        {
            if (string.IsNullOrEmpty(item.type) || item.type == "Boom")
            {
                if (boom < effectiveMax)
                {
                    boom++;
                    Debug.Log($"[Bomb] 스택 획득: {boom}/{effectiveMax}");
                }
            }

            target.SetActive(false);
            Destroy(target);
            return;
        }

        if (target.CompareTag("Item"))
        {
            if (boom < effectiveMax)
            {
                boom++;
                Debug.Log($"[Bomb] 스택 획득: {boom}/{effectiveMax}");
            }

            target.SetActive(false);
            Destroy(target);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        CollectBombItem(collision.gameObject);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CollectBombItem(collision.gameObject);
    }

    IEnumerator ShootEffect()
    {
        transform.localScale = new Vector3(
            originalScale.x * 0.9f,
            originalScale.y * 1.2f,
            originalScale.z
        );

        yield return new WaitForSeconds(0.1f);

        transform.localScale = originalScale;

        shootCoroutine = null;
    }

    IEnumerator RecoilEffect()
    {
        playerSprite.localPosition =
            originalPosition + Vector3.up * recoilAmount;

        yield return new WaitForSeconds(0.1f);

        while (playerSprite != null && Vector3.Distance(
            playerSprite.localPosition,
            originalPosition) > 0.03f)
        {
            playerSprite.localPosition = Vector3.Lerp(
                playerSprite.localPosition,
                originalPosition,
                recoilSpeed * Time.deltaTime
            );

            yield return null;
        }

        if (playerSprite != null)
            playerSprite.localPosition = originalPosition;

        recoilCoroutine = null;
    }
}
//using UnityEngine;
//using System.Collections;

//public class PlayerController : MonoBehaviour
//{
//    public float speed = 10f; //public 외부 공용, private 비공개
//    public GameObject BulletPrefab;
//    public float BulletSpeed = 100f;
//    int[] scores = new int[5];

//    void Start()
//    {
//        for (int i = 1; i < scores.Length; i++)
//            scores[i - 1] = (i + 1) * 10;

//        Debug.Log(scores[0]);
//        Debug.Log(scores[1]);
//        Debug.Log(scores[2]);
//        Debug.Log(scores[3]);
//        Debug.Log(scores[4]);

//        //bool a = true;
//        //bool b = false;
//        //gameObject.SetActive(a || b);
//        //Vector2 newPos = transform.position;
//        //newPos.x = newPos.x + 5;
//        //transform.position = newPos;

//        //transform.position = Vector3.one; //(1, 1, 1)
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        float x = Input.GetAxisRaw("Horizontal");
//        float y = Input.GetAxisRaw("Vertical");

//        Vector3 direction = new Vector3(x, y, 0);
//        transform.position += direction.normalized * speed * Time.deltaTime;

//        if (Input.GetKeyDown(KeyCode.Space)) //y축 수정해서 3발
//        {
//            StartCoroutine(ShootEffect());

//            for (int i = 0; i < 3; i++)
//            {
//                GameObject Bullet = Instantiate(BulletPrefab);
//                Vector3 bulletPos = transform.position;

//                bulletPos.y += 0.3f * i;
//                Bullet.transform.position = bulletPos;
//                Bullet.GetComponent<Rigidbody2D>().
//                                     AddForce(Vector2.up * BulletSpeed);
//            }
//        }
//    }

//    IEnumerator ShootEffect()
//    {
//        Vector3 originalScale = transform.localScale;

//        // 세로로 길어지고 가로로 짧아짐
//        transform.localScale = new Vector3(
//            originalScale.x * 0.9f,
//            originalScale.y * 1.2f,
//            originalScale.z
//        );

//        yield return new WaitForSeconds(0.1f);

//        // 원래 크기로 복구
//        transform.localScale = originalScale;
//    }
//}


//if (Input.GetKeyDown(KeyCode.Space)) //  뭉쳐서 3발
//{
//    GameObject Bullet1 = Instantiate(BulletPrefab); //Instantiate==실체화명령어
//    Bullet1.transform.position = transform.position; //transform.position==플레이어위치, Bullet.transform.position==총알위치
//    Bullet1.GetComponent<Rigidbody2D>().AddForce(Vector2.up * BulletSpeed);

//    GameObject Bullet2 = Instantiate(BulletPrefab); //Instantiate==실체화명령어
//    Bullet2.transform.position = transform.position; //transform.position==플레이어위치, Bullet.transform.position==총알위치
//    Bullet2.GetComponent<Rigidbody2D>().AddForce(Vector2.up * BulletSpeed);

//    GameObject Bullet3 = Instantiate(BulletPrefab); //Instantiate==실체화명령어
//    Bullet3.transform.position = transform.position; //transform.position==플레이어위치, Bullet.transform.position==총알위치
//    Bullet3.GetComponent<Rigidbody2D>().AddForce(Vector2.up * BulletSpeed);
//}


//if (Input.GetKey(KeyCode.UpArrow))
//{
//    this.transform.Translate(0, speed, 0);
//}
//if (Input.GetKey(KeyCode.DownArrow))
//{
//    this.transform.Translate(0, -speed, 0);
//}
//if (Input.GetKey(KeyCode.RightArrow))
//{
//    this.transform.Translate(speed, 0, 0);
//}
//if (Input.GetKey(KeyCode.LeftArrow))
//{
//    this.transform.Translate(-speed, 0, 0);
//}
//    }
//}



