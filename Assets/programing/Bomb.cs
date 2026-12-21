using UnityEngine;

public class Bomb : MonoBehaviour
{
    public string type; // "Boom" 등으로 지정
    public float speed = 3f;
    public float bottomPadding = 1.0f; // 화면 아래에서 얼마나 더 내려가면 지울지

    private Rigidbody2D rigid;
    private Camera mainCam;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
    }

    void Start()
    {
        if (rigid != null)
            rigid.linearVelocity = Vector2.down * speed;
    }

    void Update()
    {
        if (mainCam == null)
            mainCam = Camera.main;

        if (mainCam == null)
            return;

        float distance = -mainCam.transform.position.z;
        Vector3 minBounds = mainCam.ViewportToWorldPoint(new Vector3(0f, 0f, distance));
        Vector3 maxBounds = mainCam.ViewportToWorldPoint(new Vector3(1f, 1f, distance));

        if (transform.position.y < minBounds.y - bottomPadding ||
            transform.position.y > maxBounds.y + bottomPadding ||
            transform.position.x < minBounds.x - bottomPadding ||
            transform.position.x > maxBounds.x + bottomPadding)
        {
            Destroy(gameObject);
        }
    }
}