using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Character : MonoBehaviour
{
    public enum WeaponUse
    {
        Sword,
        Bow,
        Staff,
        Katana,
        Pistol
    }

    public WeaponUse use;
    public static WeaponUse? SelectedWeapon { get; set; }

    Camera mainCamera;
    Vector3 cameraFollowOffset;
    [Header("Movement Stat")]
    public float speed;
    public float attackRangeVal;
    public float attackSpeed;
    public float damage;
    public float prjSpeed;
    public float maxHealth = 100f;
    public float health;
    public Item[] inventory;

    bool hasInitialized;
    float attackSpeedTimer;
    bool attackHeld;
    [SerializeField] float maxSpeed = 7f;
    //[SerializeField] float sprintMulti = 0.15f;
    [SerializeField] float jump = 2.5f;
    //[SerializeField] float dashSpeed = 20f;
    //[SerializeField] float dashDuration = 0.1f;
    //[SerializeField] float dashCooldown = 1.5f;
    //[SerializeField] float dashCooldownTimer;
    //[SerializeField] float dashCounts;
    //[SerializeField] float maxDashCounts = 3;
    [SerializeField] float gravity = -9.81f;
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] GameObject[] weapons;
    [SerializeField] GameObject usedWeapon;

    CharacterController controller;
    Vector3 playerVelocity;
    Vector3 moveInp;
    Vector2 mousePos;
    //float dashTimer = 0f;
    //Vector3 dashDirection = Vector3.zero;
    Animator anim;
    [SerializeField] Transform attackRange;
    [SerializeField] Transform attackPoint;
    [SerializeField] Transform weaponPoint;
    Vector3 weaponPointScale;

    [SerializeField] List<GameObject> bulletPool = new List<GameObject>();
    Color originalSpriteColor;
    //public bool isDashing = false;
    [SerializeField] AudioSource hitFx;


    void Start()
    {
        controller = this.GetComponent<CharacterController>();
        //dashCounts = maxDashCounts; 
        speed = maxSpeed;
        health = maxHealth;
        anim = GetComponentInChildren<Animator>();
        if (sprite == null)
        {
            sprite = GetComponentInChildren<SpriteRenderer>();
        }

        if (sprite != null)
        {
            originalSpriteColor = sprite.color;
        }

        if (weaponPoint != null)
        {
            weaponPointScale = weaponPoint.localScale;
        }

        mainCamera = Camera.main;
        if (mainCamera != null)
        {
            cameraFollowOffset = mainCamera.transform.position - transform.position;
        }

        if (SelectedWeapon.HasValue)
        {
            use = SelectedWeapon.Value;
            SelectedWeapon = null;
        }

        WeaponUpdate();

        if (inventory != null)
        {
            foreach (Item item in inventory)
            {
                if (item != null)
                {
                    item.ApplyTo(this);
                    UIManager.instance.AddInventoryItem(item);
                }
            }
        }

        hasInitialized = true;
    }

    void LateUpdate()
    {
        if (mainCamera != null)
        {
            mainCamera.transform.position = transform.position + cameraFollowOffset;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (attackSpeedTimer > 0f)
        {
            attackSpeedTimer -= Time.deltaTime;
        }

        if (attackHeld)
        {
            TryAttack();
        }

        MoveSet();
        playerVelocity.y += gravity * Time.deltaTime;//gravity
        controller.Move(playerVelocity * Time.deltaTime);
        MouseFollow();
        UIManager.instance.UpdateHealth(health,maxHealth);
        

        /*if (isDashing)
        {
            
            controller.Move(dashDirection * dashSpeed * Time.deltaTime);
            dashTimer += Time.deltaTime;
            if (dashTimer >= dashDuration)
            {
                isDashing = false;
            }
        }

        if (dashCounts < maxDashCounts)
        {
            dashCooldownTimer += Time.deltaTime;
            if (dashCooldownTimer >= dashCooldown)
            {
                dashCounts = Mathf.Min(dashCounts + 1f, maxDashCounts);
                dashCooldownTimer = 0f;
            }
        }*/
    }

    void WeaponUpdate()
    {
        Weapon.WeaponType desiredType;
        switch (use)
        {
            case WeaponUse.Sword:
                desiredType = Weapon.WeaponType.Sword;
                attackSpeed = 1f;
                damage = 13f;
                attackRangeVal = 1.25f;
                break;
            case WeaponUse.Bow:
                desiredType = Weapon.WeaponType.Bow;
                damage = 10f;
                prjSpeed = 7f;
                attackSpeed = 1f;
                break;
            case WeaponUse.Staff:
                desiredType = Weapon.WeaponType.Staff;
                damage = 13f;
                prjSpeed = 7f;
                attackSpeed = 1.1f;
                attackRangeVal = 1f;
                break;
            case WeaponUse.Katana:
                desiredType = Weapon.WeaponType.Katana;
                damage = 10f;
                attackSpeed = .5f;
                attackRangeVal = 1.3f;
                break;
            case WeaponUse.Pistol:
                desiredType = Weapon.WeaponType.Pistol;
                damage = 8f;
                prjSpeed = 10f;
                attackSpeed = .4f;
                break;
            default:
                usedWeapon = null;
                for (int x = 0; x < weapons.Length; x++)
                {
                    if (weapons[x] != null)
                    {
                        weapons[x].SetActive(false);
                    }
                }
                Debug.Log("No Weapon");
                return;
        }

        usedWeapon = null;
        for (int x = 0; x < weapons.Length; x++)
        {
            if (weapons[x] == null)
            {
                continue;
            }

            Weapon weapon = weapons[x].GetComponent<Weapon>();
            bool matches = weapon != null && weapon.type == desiredType;
            weapons[x].SetActive(matches);
            if (matches)
            {
                usedWeapon = weapons[x];
            }
        }
    }

    public void AddItem(Item item)
    {
        if (item == null)
        {
            Debug.LogError("Cannot add a missing item to the inventory.", this);
            return;
        }

        int inventoryLength = inventory == null ? 0 : inventory.Length;
        System.Array.Resize(ref inventory, inventoryLength + 1);
        inventory[inventoryLength] = item;

        UIManager.instance.AddInventoryItem(item);

        if (hasInitialized)
        {
            item.ApplyTo(this);
        }
    }

    public void EnableWeaponRange()
    {
        if (usedWeapon == null)
        {
            Debug.LogError("Cannot enable ranged attacks because no weapon is equipped.", this);
            return;
        }

        Weapon weapon = usedWeapon.GetComponent<Weapon>();
        if (weapon == null)
        {
            Debug.LogError("The equipped weapon does not have a Weapon component.", usedWeapon);
            return;
        }

        weapon.isRange = true;
    }

    public void MoveSet()
    {
        /*if (isDashing)
        {
            return;
        }*/

        Vector3 move = transform.right * moveInp.x + transform.forward * moveInp.y;
        controller.Move(move * speed * Time.deltaTime);
    }

    
    public void MouseFollow()
    {
        Ray mouseRay = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane attackPlane = new Plane(Vector3.up, transform.position);
        if (attackPlane.Raycast(mouseRay, out float distance))
        {
            Vector3 direction = mouseRay.GetPoint(distance) - transform.position;
            direction.y = 0f;
            if (direction.sqrMagnitude > 0.0001f)
            {
                attackPoint.rotation = Quaternion.LookRotation(direction) * Quaternion.Euler(0f, -90f, 0f);
                Vector3 weaponRotation = weaponPoint.eulerAngles;
                weaponRotation.z = Mathf.Atan2(direction.z, direction.x) * Mathf.Rad2Deg;
                weaponPoint.eulerAngles = weaponRotation;
                weaponPoint.localScale = new Vector3(
                    weaponPointScale.x,
                    weaponPointScale.y * (direction.x < 0f ? -1f : 1f),
                    weaponPointScale.z);
            }
        }
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        moveInp = context.ReadValue<Vector2>();
        if(moveInp.x <0) sprite.flipX = true;
        else if (moveInp.x > 0)
        {
            sprite.flipX = false;
        }
        Debug.Log($"MoveInp {moveInp}");
        anim.SetBool("IsRunning",context.performed);
    }
    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            attackHeld = true;
            //TryAttack();
        }
        else if (context.canceled)
        {
            attackHeld = false;
        }
    }

    void TryAttack()
    {
        if (attackSpeedTimer > 0f || usedWeapon == null)
        {
            return;
        }

        Weapon weapon = usedWeapon.GetComponent<Weapon>();
        if (weapon == null || weapon.anim == null)
        {
            return;
        }

        if (attackRange == null)
        {
            Debug.LogError("Attack range is not assigned.", this);
            return;
        }

        Debug.Log("Click");
        weapon.weaponSound.Play();
        weapon.anim.SetTrigger("Attack");

        Collider[] hitColliders = Physics.OverlapSphere(attackRange.position, attackRangeVal);
        foreach (Collider hitCollider in hitColliders)
        {
            Enemy enemy = hitCollider.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        if (weapon.isRange)
        {
            if (weapon.projectile == null)
            {
                Debug.LogError("Ranged weapon projectile is not assigned.", weapon);
            }
            else if (attackPoint == null)
            {
                Debug.LogError("Attack point is not assigned.", this);
            }
            else
            {
                FireProjectile(weapon.projectile);
            }
        }

        attackSpeedTimer = attackSpeed;
    }

    void FireProjectile(GameObject projectilePrefab)
    {
        projectilePrefab.GetComponent<Projectile>().SetStatProjectile(damage,prjSpeed);

        for (int i = 0; i < bulletPool.Count; i++)
        {
            GameObject pooledProjectile = bulletPool[i];
            if (pooledProjectile == null || pooledProjectile.activeSelf)
            {
                continue;
            }

            pooledProjectile.transform.SetPositionAndRotation(attackRange.position, attackPoint.rotation);
            pooledProjectile.SetActive(true);
            return;
        }

        GameObject projectile = Instantiate(projectilePrefab, attackRange.position, attackPoint.rotation);
        bulletPool.Add(projectile);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        Debug.Log("Jumped");
        if(context.performed && controller.isGrounded)
        {
            playerVelocity.y = Mathf.Sqrt(jump * -2f *gravity);
        }
    }

    public void TakeDamage(float damageAmount)
    {
        hitFx.Play();

        if (sprite != null)
        {
            sprite.color = Color.red;
            CancelInvoke(nameof(ResetSpriteColor));
            Invoke(nameof(ResetSpriteColor), 0.5f);
        }

        health = Mathf.Max(0f, health - damageAmount);
        if (health <= 0f)
        {
            UIManager.instance.GameOver();
            gameObject.SetActive(false);
        }
    }

    public void Heal(float hpHeal)
    {
        health += hpHeal;
    }

    void ResetSpriteColor()
    {
        if (sprite != null)
        {
            sprite.color = originalSpriteColor;
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Interacted?.Invoke();
        }
    }

    public event System.Action Interacted;

    void OnDrawGizmos()
    {
        if (attackRange != null)
        {
            Gizmos.DrawWireSphere(attackRange.position, attackRangeVal);
        }
    }

    /*public void OnDash(InputAction.CallbackContext context)
    {
        if (!context.performed || isDashing || dashCounts <= 0f)
        {
            return;
        }

        dashDirection = transform.right * moveInp.x + transform.forward * moveInp.y;
        dashDirection.y = 0f;
        if (dashDirection.sqrMagnitude <= 0.0001f)
        {
            dashDirection = transform.forward;
        }

        dashDirection.Normalize();
        dashCounts -= 1f;
        dashTimer = 0f;
        isDashing = true;
    }*/
}
