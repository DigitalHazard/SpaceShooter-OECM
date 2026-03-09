using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement instance;

    [Header("Movement Settings")]
    [SerializeField] private float baseMoveSpeed = 5f;
    [SerializeField] private float boostMultiplier = 1.5f;
    [SerializeField] private Vector2 screenBounds = new Vector2(8f, 4.5f);
    
    [SerializeField] private float energy;
    [SerializeField] private float maxEnergy;
    [SerializeField] private float energyRegen;

    [SerializeField] private float health;
    [SerializeField] private float maxHealth;

    [SerializeField] private GameObject destroyEffect;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer sprite;

    private Material defaultMaterial;
    [SerializeField] private Material whiteMaterial;

    private Vector2 inputVector;
    public bool isBoost;

    private bool canBoost = true;
    private InputSystem_Actions inputActions;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
        }
        inputActions = new InputSystem_Actions();
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        sprite = GetComponentInChildren<SpriteRenderer>();
        defaultMaterial = sprite.material;
        energy = maxEnergy;
        health = maxHealth;
        UIController.instance.UpdateEnergySlider(energy, maxEnergy);
        UIController.instance.UpdateHealthSlider(health, maxHealth);
    }


    private void OnEnable() => inputActions.Enable();
    private void OnDisable() => inputActions.Disable();

    private void Update()
    {
        ProcessInput();
        Move();
        ClampPosition();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(1);
        }
    }

    private void TakeDamage(int damage)
    {
        health -= damage;
        UIController.instance.UpdateHealthSlider(health, maxHealth);
        sprite.material = whiteMaterial;
        StartCoroutine("ResetMaterial");
        if (health <= 0)
        {
            canBoost = false;
            gameObject.SetActive(false);
            Instantiate(destroyEffect, transform.position, transform.rotation);
            GameManager.instance.GameOver();
        }
    }

    private void ProcessInput()
    {
        inputVector = inputActions.Player.Move.ReadValue<Vector2>();

        if (energy > 20)
            isBoost = inputActions.Player.Sprint.IsPressed();
    }

    private void Move()
    {
        if(Time.timeScale > 0f)
        {
            if (isBoost && canBoost)
                if (energy > 0.2f) energy -= 0.2f;
                else isBoost = false;
            float currentSpeed = isBoost ? baseMoveSpeed * boostMultiplier : baseMoveSpeed;
            transform.Translate(inputVector.normalized * currentSpeed * Time.deltaTime);


            animator.SetBool("boosting", isBoost);
            animator.SetFloat("moveX", inputVector.x);
            animator.SetFloat("moveY", inputVector.y);

            if (energy < maxEnergy && !isBoost) energy += energyRegen;
            UIController.instance.UpdateEnergySlider(energy, maxEnergy);
        }
    }

    private void ClampPosition()
    {
        Vector3 clampedPosition = transform.position;
        clampedPosition.x = Mathf.Clamp(clampedPosition.x, -screenBounds.x, screenBounds.x);
        clampedPosition.y = Mathf.Clamp(clampedPosition.y, -screenBounds.y, screenBounds.y);
        transform.position = clampedPosition;
    }

    IEnumerator ResetMaterial()
    {
        yield return new WaitForSeconds(0.2f);
        sprite.material = defaultMaterial;
    }
}