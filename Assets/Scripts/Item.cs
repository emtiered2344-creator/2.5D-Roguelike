using UnityEngine;
using UnityEngine.UI;


[CreateAssetMenu(fileName = "New Item", menuName = "Items/Stat Item")]
public class Item : ScriptableObject
{
    [Header("Stat bonuses")]
    public Sprite itemIcon;
    public float speedBonus;
    public float damageBonus;
    public float healthBonus;
    public float attackSpeedBonus;
    public float projectileSpeedBonus;
    public float rangeBonus;

    [Header("Weapon effect")]
    public bool enableWeaponRange;

    public void ApplyTo(Character character)
    {
        if (character == null)
        {
            Debug.LogError("Cannot apply item because the character is missing.", this);
            return;
        }

        character.speed += speedBonus;
        character.damage += damageBonus;
        character.maxHealth += healthBonus;
        character.attackSpeed = Mathf.Max(0.01f, character.attackSpeed - attackSpeedBonus);
        character.prjSpeed += projectileSpeedBonus;
        character.attackRangeVal += rangeBonus;
        

        if (enableWeaponRange)
        {
            character.EnableWeaponRange();
        }
    }
}
