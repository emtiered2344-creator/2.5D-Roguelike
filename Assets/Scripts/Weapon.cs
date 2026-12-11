using UnityEngine;

public class Weapon : MonoBehaviour
{
    public enum WeaponType
    {
        Sword,
        Bow,
        Staff,
        Katana,
        Pistol
    }

    public GameObject projectile;

    public WeaponType type;

    public bool isRange;

    public Animator anim;

    public AudioSource weaponSound;
    
    
}
