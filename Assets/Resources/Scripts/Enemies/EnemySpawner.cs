using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private ObjectPool enemyPool;
    [SerializeField] private float spawnInterval = 1.5f;
    [SerializeField] private float spawnWidth = 8f;

    public float timer;

    private void Update()
    {
        timer += Time.deltaTime * GameManager.instance.currentSpeed;
        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0;
        }
    }

    private void SpawnEnemy()
    {
        float randomX = Random.Range(-spawnWidth, spawnWidth);
        Vector3 spawnPosition = new Vector3(randomX, transform.position.y, 0);

        GameObject enemyObj = enemyPool.GetObject(spawnPosition, Quaternion.identity);
        Enemy enemy = enemyObj.GetComponent<Enemy>();
        if (enemy != null)
        {
            enemy.Initialize(enemyPool);
        }
    }
}