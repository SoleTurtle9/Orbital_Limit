using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float acceleration = 8f;
    [SerializeField] private float maxSpeed = 8f;
    [SerializeField] private float drag = 1.5f;
    [SerializeField] private float rotationSpeed = 180f;

    [Header("Boundaries")]
    [SerializeField] private float minX = -8f;
    [SerializeField] private float maxX = 8f;
    [SerializeField] private float minY = -4.5f;
    [SerializeField] private float maxY = 4.5f;

    [Header("Shooting")]
    [SerializeField] private GameObject laserPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float shootInterval = 0.35f;
    [SerializeField] private float boostedShootInterval = 0.12f;

    [Header("Health")]
    [SerializeField] private int maxHealth = 100;

    private Rigidbody2D rb;
    private float rotationInput;
    private float thrustInput;
    private float shootTimer;
    private float currentShootInterval;
    private float fireRateBoostEndTime;
    private int currentHealth;
    private bool isDead;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    private bool CanShoot => !isDead && Time.timeScale > 0f &&
        (GameManager.Instance == null || !GameManager.Instance.IsGameOver);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentHealth = maxHealth;
        currentShootInterval = shootInterval;
    }

    private void Update()
    {
        if (isDead)
            return;

        thrustInput = Input.GetAxisRaw("Vertical");
        rotationInput = Input.GetAxisRaw("Horizontal");

        UpdateFireRateBoost();
        UpdateShooting();
    }

    private void UpdateShooting()
    {
        if (!CanShoot)
            return;

        shootTimer -= Time.deltaTime;

        bool fireRequested = Input.GetKey(KeyCode.Space) ||
            (!Application.isMobilePlatform && Input.GetMouseButton(0) &&
             (UnityEngine.EventSystems.EventSystem.current == null ||
              !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()));

        if (fireRequested && shootTimer <= 0f)
        {
            Shoot();
            shootTimer = currentShootInterval;
        }
    }

    private void FixedUpdate()
    {
        if (isDead)
            return;

        HandleRotation();
        HandleMovement();
        KeepInsideBounds();
    }

    private void HandleRotation()
    {
        float rotation = -rotationInput * rotationSpeed * Time.fixedDeltaTime;
        rb.MoveRotation(rb.rotation + rotation);
    }

    private void HandleMovement()
    {
        Vector2 forward = transform.up;

        if (thrustInput > 0)
        {
            rb.AddForce(forward * thrustInput * acceleration);
        }
        else if (thrustInput < 0)
        {
            rb.AddForce(forward * thrustInput * acceleration);
        }

        rb.linearDamping = drag;

        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    private void KeepInsideBounds()
    {
        Vector2 position = rb.position;
        Vector2 velocity = rb.linearVelocity;

        if (position.x < minX)
        {
            position.x = minX;
            velocity.x = 0;
        }
        else if (position.x > maxX)
        {
            position.x = maxX;
            velocity.x = 0;
        }

        if (position.y < minY)
        {
            position.y = minY;
            velocity.y = 0;
        }
        else if (position.y > maxY)
        {
            position.y = maxY;
            velocity.y = 0;
        }

        rb.position = position;
        rb.linearVelocity = velocity;
    }

    private void Shoot()
    {
        if (!CanShoot)
            return;

        GameObject laser = Instantiate(
            laserPrefab,
            firePoint.position,
            firePoint.rotation
        );

        Bullet bullet = laser.GetComponent<Bullet>();
        if (bullet != null)
        {
            bullet.IgnoreOwnerCollisions(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        currentHealth = Mathf.Max(currentHealth - damage, 0);
        Debug.Log("Player HP: " + currentHealth + "/" + maxHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public bool RestoreHealth(int amount)
    {
        if (isDead || currentHealth >= maxHealth)
            return false;

        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        Debug.Log("Player HP restored: " + currentHealth + "/" + maxHealth);

        return true;
    }

    public void ActivateFireRateBoost(float duration)
    {
        if (isDead)
            return;

        currentShootInterval = boostedShootInterval;
        fireRateBoostEndTime = Time.time + duration;

        Debug.Log("Fire rate boost activated for " + duration + " seconds");
    }

    private void UpdateFireRateBoost()
    {
        if (currentShootInterval == shootInterval)
            return;

        if (Time.time < fireRateBoostEndTime)
            return;

        currentShootInterval = shootInterval;
        Debug.Log("Fire rate boost ended");
    }

    private void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.GameOver();
        }
    }
}
