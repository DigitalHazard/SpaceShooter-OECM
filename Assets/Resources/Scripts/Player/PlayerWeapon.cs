using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerWeapon : MonoBehaviour
{
    [SerializeField] private ObjectPool projectilePool;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.2f;

    private float nextFireTime;
    private InputSystem_Actions fireAction;

    private void Awake()
    {
        fireAction = new InputSystem_Actions();
    }

    private void OnEnable() => fireAction.Enable();
    private void OnDisable() => fireAction.Disable();

    private void Update()
    {
        if (fireAction.Player.Attack.IsPressed() && Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + fireRate;
        }
    }

    private void Fire()
    {
        GameObject projectileObj = projectilePool.GetObject(firePoint.position, firePoint.rotation);
        Projectile projectile = projectileObj.GetComponent<Projectile>();
        if (projectile != null)
        {
            projectile.Initialize(projectilePool);
        }
    }
}