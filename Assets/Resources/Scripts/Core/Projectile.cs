using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifeTime = 3f;
    [SerializeField] private bool isPlayerProjectile = true;

    private ObjectPool myPool;
    private float timer;

    public void Initialize(ObjectPool pool)
    {
        myPool = pool;
    }

    private void OnEnable()
    {
        timer = lifeTime;
    }

    private void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        timer -= Time.deltaTime;
        if (timer <= 0) Deactivate();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        IDamageable damageable = collision.GetComponent<IDamageable>();
        if (damageable != null)
        {
            // Lógica simple: si es bala del jugador y choca con enemigo, hace daño.
            if (isPlayerProjectile && collision.CompareTag("Enemy"))
            {
                damageable.TakeDamage(damage);
                Deactivate();
            }
            else if (!isPlayerProjectile && collision.CompareTag("Player"))
            {
                damageable.TakeDamage(damage);
                Deactivate();
            }
        }
    }

    private void Deactivate()
    {
        if (myPool != null) myPool.ReturnObject(gameObject);
        else gameObject.SetActive(false);
    }
}