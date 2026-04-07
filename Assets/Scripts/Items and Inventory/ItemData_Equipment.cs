using System.Collections.Generic;
using UnityEngine;



public enum EquipmentType
{
    Weapon,
    Armor,
    Amulet,
    Flask
}


[CreateAssetMenu(fileName = "New Item Data", menuName = "Data/Equipment")]
public class ItemData_Equipment :ItemData
{
    public EquipmentType equipmentType;

    [Header("Major stats")]
    public int strength;        //力量   每一点增长1攻击和1%暴伤倍率
    public int agility;         //敏捷   每一点增长1%闪避和1%暴击率
    public int intelligence;    //智慧   每一点增长1法术伤害和3法抗
    public int vitality;        //体质   每一点增长3或5点生命值

    [Header("Offensive stats")]
    public int damage;
    public int critChance;      //暴击率
    public int critPower;           //爆伤   默认150%

    [Header("Defensive stats")]
    public int health;
    public int evasion;
    public int armor;           //护甲
    public int magicResistance;

    [Header("Magic stats")]
    public int fireDamage;      //火焰
    public int iceDamage;       //冰
    public int lightningDamage; //电

    [Header("Craft requirements")]
    public List<InventoryItem> craftingMaterials;


    public void AddModifiers()
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerStats.strength.AddModifier(strength);
        playerStats.agility.AddModifier(agility);
        playerStats.intelligence.AddModifier(intelligence);
        playerStats.vitality.AddModifier(vitality);

        playerStats.damage.AddModifier(damage);
        playerStats.critChance.AddModifier(critChance);
        playerStats.critPower.AddModifier(critPower);

        playerStats.maxHealth.AddModifier(health);
        playerStats.armor.AddModifier(armor);
        playerStats.evasion.AddModifier(evasion);
        playerStats.magicResistance.AddModifier(magicResistance);

        playerStats.fireDamage.AddModifier(fireDamage);
        playerStats.iceDamage.AddModifier(iceDamage);
        playerStats.lightningDamage.AddModifier(lightningDamage);
    } 

    public void RemoveModifiers()
    {
        PlayerStats playerStats = PlayerManager.instance.player.GetComponent<PlayerStats>();

        playerStats.strength.RemoveModifier(strength);
        playerStats.agility.RemoveModifier(agility);
        playerStats.intelligence.RemoveModifier(intelligence);
        playerStats.vitality.RemoveModifier(vitality);

        playerStats.damage.RemoveModifier(damage);
        playerStats.critChance.RemoveModifier(critChance);
        playerStats.critPower.RemoveModifier(critPower);

        playerStats.maxHealth.RemoveModifier(health);
        playerStats.armor.RemoveModifier(armor);
        playerStats.evasion.RemoveModifier(evasion);
        playerStats.magicResistance.RemoveModifier(magicResistance);

        playerStats.fireDamage.RemoveModifier(fireDamage);
        playerStats.iceDamage.RemoveModifier(iceDamage);
        playerStats.lightningDamage.RemoveModifier(lightningDamage);
    }


}
