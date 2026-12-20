
using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    public float speed = 10f;
    public GameObject BulletPrefab;
    public float BulletSpeed = 100f;
    int[] scores = new int[5];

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

    void Start()
    {
        // 플레이어 이미지 가져오기
        spriteRenderer = playerSprite.GetComponent<SpriteRenderer>();

        // 중앙 애니메이션은 그대로 유지
        spriteRenderer.enabled = true;

        // 좌우 이미지는 처음에 숨김
        directionRenderer.enabled = false;

        // 원래 크기와 위치 저장
        originalScale = transform.localScale;
        originalPosition = playerSprite.localPosition;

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
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        Vector3 direction = new Vector3(x, y, 0);
        transform.position += direction.normalized * speed * Time.deltaTime;

        // 좌우 방향에 따라서만 이미지 변경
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

        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 기존 효과가 실행 중이면 중단하고 원래 상태로 복구
            if (shootCoroutine != null)
            {
                StopCoroutine(shootCoroutine);
                transform.localScale = originalScale;
            }

            if (recoilCoroutine != null)
            {
                StopCoroutine(recoilCoroutine);
                playerSprite.localPosition = originalPosition;
            }

            // 효과 다시 실행
            shootCoroutine = StartCoroutine(ShootEffect());
            recoilCoroutine = StartCoroutine(RecoilEffect());

            // 총알 3발 발사
            for (int i = 0; i < 3; i++)
            {
                GameObject Bullet = Instantiate(BulletPrefab);
                Vector3 bulletPos = transform.position;

                bulletPos.y += 0.3f * i;
                Bullet.transform.position = bulletPos;

                Bullet.GetComponent<Rigidbody2D>()
                    .AddForce(Vector2.up * BulletSpeed);
            }
        }
    }

    IEnumerator ShootEffect()
    {
        // 항상 원래 크기를 기준으로 변경
        transform.localScale = new Vector3(
            originalScale.x * 0.9f,
            originalScale.y * 1.2f,
            originalScale.z
        );

        yield return new WaitForSeconds(0.1f);

        // 원래 크기로 복구
        transform.localScale = originalScale;

        shootCoroutine = null;
    }

    IEnumerator RecoilEffect()
    {
        // 원래 위치를 기준으로 반동
        playerSprite.localPosition =
            originalPosition + Vector3.up * recoilAmount;

        yield return new WaitForSeconds(0.1f);

        while (Vector3.Distance(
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

        // 원래 위치로 복구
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



