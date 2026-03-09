using UnityEngine;

public class Enemy : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private int Score;
    [SerializeField] private GameObject destroyEffect;

    private int currentHealth;
    private ObjectPool myPool;

    public void Initialize(ObjectPool pool)
    {
        myPool = pool;
    }

    private void OnEnable()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        Instantiate(destroyEffect, transform.position, transform.rotation);
        UIController.instance.UpdateScore(Score);
        if (myPool != null) myPool.ReturnObject(gameObject);
        else gameObject.SetActive(false);
    }
}