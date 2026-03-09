using UnityEngine;

public class ChaserEnemy : MonoBehaviour
{
    [Header("Chase Settings")]
    [SerializeField] private float chaseSpeed = 2.5f;

    private Transform playerTransform;

    private void OnEnable()
    {
        FindPlayer();
    }

    private void Start()
    {
        FindPlayer();
    }
    private void FindPlayer()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    private void Update()
    {
        float scrollY = GameManager.instance.currentSpeed * Time.deltaTime;
        Vector3 scrollMovement = new Vector3(0, -scrollY, 0);

        Vector3 chaseMovement = Vector3.zero;
        if (playerTransform != null)
        {
            Vector3 direction = (playerTransform.position - transform.position).normalized;
            chaseMovement = direction * chaseSpeed * Time.deltaTime;
        }

        transform.position += scrollMovement + chaseMovement;

        if (transform.position.y < -11)
        {
            gameObject.GetComponent<Enemy>().Die();
        }
    }
}