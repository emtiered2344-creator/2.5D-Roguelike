using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float speed;
    public float attackRangeVal = 1.2f;
    public float attackSpeed;
    public float damage;
    [SerializeField] public float health = 100f;
    public float healthMultiplier = 1f;
    float baseHealth;
    bool hasInitializedHealth;
    GameObject poolPrefab;
    [SerializeField] float gravity = -9.81f;
    [SerializeField] SpriteRenderer sprite;
    CharacterController controller;
    Transform playerTransform;
    Vector3 enemyVelocity;
    Animator anim;
    Color originalSpriteColor;
    float attackCooldownTimer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        baseHealth = health;
        hasInitializedHealth = true;
        ApplyHealthMultiplier();

        if (sprite == null)
        {
            sprite = GetComponentInChildren<SpriteRenderer>();
        }

        if (sprite != null)
        {
            originalSpriteColor = sprite.color;
        }
    }

    void Start()
    {
        controller = this.GetComponent<CharacterController>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }

        anim = GetComponentInChildren<Animator>();
    }

    public void SetHealthMultiplier(float multiplier)
    {
        healthMultiplier = multiplier;
        if (hasInitializedHealth)
        {
            ApplyHealthMultiplier();
        }
    }

    void ApplyHealthMultiplier()
    {
        health = baseHealth * healthMultiplier;
    }

    internal void SetPoolPrefab(GameObject prefab)
    {
        poolPrefab = prefab;
    }

    internal bool IsFromPrefab(GameObject prefab)
    {
        return poolPrefab == prefab;
    }

    internal void PrepareForSpawn(float multiplier)
    {
        SetHealthMultiplier(multiplier);
        enemyVelocity = Vector3.zero;
        attackCooldownTimer = 0f;
        CancelInvoke(nameof(ResetSpriteColor));
        if (sprite != null)
        {
            sprite.color = originalSpriteColor;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (attackCooldownTimer > 0f)
        {
            attackCooldownTimer -= Time.deltaTime;
        }

        if (playerTransform == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
        }

        Vector3 movement = Vector3.zero;
        bool isInAttackRange = false;
        if (playerTransform != null)
        {
            Vector3 direction = playerTransform.position - transform.position;
            direction.y = 0f;
            if (sprite != null && Mathf.Abs(direction.x) > 0.0001f)
            {
                sprite.flipX = direction.x < 0f;
            }

            float attackRange = Mathf.Max(0f, attackRangeVal);
            if (direction.sqrMagnitude <= attackRange * attackRange)
            {
                isInAttackRange = true;
                if (attackCooldownTimer <= 0f)
                {
                    Character player = playerTransform.GetComponent<Character>();
                    if (player != null)
                    {
                        player.TakeDamage(damage);
                    }

                    attackCooldownTimer = Mathf.Max(attackSpeed, 0.01f);
                }
            }
            else if (direction.sqrMagnitude > 0.0001f)
            {
                movement = direction.normalized * speed;
            }
        }

        if (anim != null)
        {
            anim.SetBool("IsAttack", isInAttackRange);
        }

        enemyVelocity.y += gravity * Time.deltaTime;//gravity
        movement.y = enemyVelocity.y;
        controller.Move(movement * Time.deltaTime);
    }

    public void TakeDamage(float damageAmount)
    {
        if (sprite != null)
        {
            sprite.color = Color.red;
            CancelInvoke(nameof(ResetSpriteColor));
            Invoke(nameof(ResetSpriteColor), 0.5f);
        }

        health -= damageAmount;
        if (health <= 0f)
        {
            gameObject.SetActive(false);
        }
    }

    void ResetSpriteColor()
    {
        if (sprite != null)
        {
            sprite.color = originalSpriteColor;
        }
    }
}
