/*
 * Reference
 * Adapted from: "Add an Interaction System to your Game - Top Down Unity 2D #16" by Game Code Library (YouTube)
 * URL: https://youtu.be/MPP9GLp44Pc
 * 
 * Modifications: Added a loot table to the chest, and a random drop chance is calculated when the chest is opened. The chest will drop a random item from the loot table, and ensure it has components to pick up the item.
 */

using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;

public class ChestScript : MonoBehaviour, Interactable
{
    public bool isOpen { get; private set; }
    public string ChestID { get; private set; }

    [Header("Loot Settings")]
    public GameObject droppedItemPrefab;
    public List<Loot> lootTable = new List<Loot>();
    public Sprite openedSprite;

    public bool CanInteract()
    {
        return !isOpen;
    }

    public void Interact()
    {
        if (!CanInteract()) return;
        OpenChest();
    }

    private void OpenChest()
    {
        SetOpen(true);
        Loot chosenLoot = RollLoot();
        if (chosenLoot != null && droppedItemPrefab != null)
        {
            GameObject droppedItem = Instantiate(droppedItemPrefab, transform.position + Vector3.down, Quaternion.identity);

            // this stuff was a pain to get working, but this ensures the dropped item has the correct name and sprite!
            droppedItem.name = chosenLoot.lootName;

            //Added in by Jordan.
            //Allows the pickup system to identify the loot item and add it to the inventory.
            //Logs a warning if the dropped item does not have an ItemPickup component.
            ItemPickup pickup = droppedItem.GetComponent<ItemPickup>();

            if (pickup != null)
            {
                pickup.item = chosenLoot;
            }
            else
            {
                Debug.LogWarning("Dropped item prefab is missing ItemPickup");
            }

            Debug.Log($"Dropped item: {droppedItem.name}");
            SpriteRenderer sr = droppedItem.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = chosenLoot.LootSprite;
            }

            // added by konrad
            // this section checks if the dropped item has a ParticleSystem component and sets its color based on the type of item dropped
            // it ensures the effect is played when dropped, so if it was accidentally disabled beforehand, it prompts it to start when the droppeditem is instantiated.

            ParticleSystem particleSystem = droppedItem.GetComponent<ParticleSystem>();
            if (particleSystem != null && sr != null)
            {
                var main = particleSystem.main;
                
                if (droppedItem.name.Contains("Health"))
                {
                    main.startColor = Color.red;
                }
                else if (droppedItem.name.Contains("Shield"))
                {
                    main.startColor = Color.blue;
                }
                else if (droppedItem.name.Contains("Potion"))
                {
                    main.startColor = Color.white;
                }
                particleSystem.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                particleSystem.Play();
            }
        }
    }

    private Loot RollLoot()
    {
        // if you add the drop chances of all the items in the loot table, it sums the total weight, this makes it easier
        // to not have the hassle to make the loot table sum up to 100, any assignment of number can be added and it will work regardless
        int totalWeight = 0;
        foreach (Loot item in lootTable)
        {
            totalWeight += item.dropChance;
        }
        
        // this function generates the random number between the total weight, and looks
        // through the loot table i have set. it drops the item for private void openchest()
        int roll = Random.Range(0, totalWeight);
        int cumulative = 0;

        Debug.Log("Roll: " + roll);
        foreach (Loot item in lootTable)
        {
            cumulative += item.dropChance;
            if (roll < cumulative)
            {
                return item;
            }
        }

        return null;
    }

    public void SetOpen(bool opened)
    {
        if (isOpen = opened)
        {
            GetComponent<SpriteRenderer>().sprite = openedSprite;
        }
    }

    public void Update()
    {
        
    }
}