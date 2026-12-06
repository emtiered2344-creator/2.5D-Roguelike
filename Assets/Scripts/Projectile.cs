using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float projectileDmg;
    public float projectileSpeed;
    public Transform projectileSprite;

    public float timerDecay;

   

    void OnEnable()
    {
        timerDecay = 0f;
    }

    void Update()
    {
        transform.position += transform.right * projectileSpeed * Time.deltaTime;

        Vector3 rightDirection = transform.right;
        float angle = Mathf.Atan2(rightDirection.z, rightDirection.x) * Mathf.Rad2Deg;
        projectileSprite.eulerAngles = new Vector3(0f, 0f, angle);

        timerDecay += Time.deltaTime;
        if(timerDecay>=5f){
            gameObject.SetActive(false);
            timerDecay = 0f;
            }
    }

    public void SetStatProjectile(float dmg, float speed)
    {
        projectileDmg = dmg;
        projectileSpeed = speed;
    }

    void OnTriggerEnter(Collider other)
    {
        Enemy enemy = other.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(projectileDmg);
                gameObject.SetActive(false);
            }
        

        /*if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponentInParent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(projectileDmg);
                gameObject.SetActive(false);
            }
        }
        else
        {
            gameObject.SetActive(false);
        }*/
        
    }
}
