using System.Runtime.CompilerServices;
using UnityEngine;

public class ParallaxBackground : MonoBehaviour
{
    [SerializeField] private float baseSpeed;
    [SerializeField] private float boostSpeed;
    [SerializeField] private float currentSpeed;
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
        float currentSpeed = PlayerMovement.instance.isBoost ? baseSpeed * boostSpeed : baseSpeed;
        float moveY = currentSpeed * Time.deltaTime;
        transform.position += new Vector3(0, moveY);
        if (Mathf.Abs(transform.position.y) - backgroundImageWidth > 11.9f)
        {
            transform.position = new Vector3(transform.position.x, 0f);
        }
    }
}
