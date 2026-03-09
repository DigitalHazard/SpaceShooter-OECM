using UnityEngine;

public class MenuParallax : MonoBehaviour
{
    [SerializeField] private float baseSpeed;
    float backgroundImageWidth;

    void Start()
    {
        Sprite sprite = GetComponent<SpriteRenderer>().sprite;
        backgroundImageWidth = sprite.texture.width / sprite.pixelsPerUnit;
    }


    void Update()
    {
        Move();
    }

    private void Move()
    {
        float moveY = baseSpeed * Time.deltaTime;
        transform.position += new Vector3(0, moveY);
        if (Mathf.Abs(transform.position.y) - backgroundImageWidth > 11.9f)
        {
            transform.position = new Vector3(transform.position.x, 0f);
        }
    }
}
