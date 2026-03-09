using UnityEngine;

public class Asteroid : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;

    [SerializeField] private Sprite[] sprites;

    private void OnEnable()
    {
        rb = GetComponent<Rigidbody2D>();
        Push();
    }
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer.sprite = sprites[Random.Range(0, sprites.Length)];
        Push();
    }

    void Update()
    {
        float moveY = GameManager.instance.currentSpeed * Time.deltaTime;
        transform.position += new Vector3(0, -moveY);
        if(transform.position.y < -11 )
        {
            gameObject.GetComponent<Enemy>().Die();
        }
    }

    private void Push()
    {
        float pushX = Random.Range(-2f, 0);
        float pushY = Random.Range(-2f, 1f);
        rb.linearVelocity = new Vector2(pushX, pushY);
    }
}
