using UnityEngine;

//ADDED BY JORDAN
//Added LootType to identify what effect each item should have when used.
//This allows the inventory system to tell the difference between health, armour
//and speed potions without relying on the items name (in case of misspelling).
public enum LootType
{
    Health,
    Armour,
    SpeedPotion
}

[CreateAssetMenu] 
public class Loot : ScriptableObject
{
    public Sprite LootSprite;
    public string lootName;
    public int dropChance;

    //ADDED BY JORDAN
    //Added for the item use system. Each loot asset can now be assigned an effect
    //type in the Unity inspector.
    //Existing loot spawning and drop chance are unchanged.
    public LootType lootType;

    public Loot(string lootName, int dropChance)
    {
        this.lootName = lootName;
        this.dropChance = dropChance;
    }
}
