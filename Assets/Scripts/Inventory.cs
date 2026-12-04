using System.Collections.Generic;
using UnityEngine;
using System;

public class Inventory : MonoBehaviour
{
    private Dictionary<Loot, int> items = new Dictionary<Loot, int>();
    //Notifies other scripts whnever an item is added or removed
    public event Action OnInventoryChanged;

    //Add an item to the inventory.
    //Prevents a null item from being added to the inventory. Checks whether the item already exists within
    //The dictionary if so add one to the value. Else add the item to the dictionary with the value of 1.
    public void AddItem(Loot item)
    {
        if (item == null) return;

        if (items.ContainsKey(item))
        {
            items[item] += 1;
        }
        else
        {
            items[item] = 1;
        }

        Debug.Log($"Added {item.lootName}. Quantity: {items[item]}");

        OnInventoryChanged?.Invoke();
    }

    //Remove one item from inventory
    //Returns false if the item is null or is not currently held.
    //Decreases the items quantity by 1. If the item reaches zero or below it removes the loot
    //entry compltely. Returns true when the item is removed.
    public bool RemoveItem(Loot item)
    {
        if (item == null || !items.ContainsKey(item))
        {
            return false;
        }

        items[item] -= 1;

        if (items[item] <= 0)
        {
            items.Remove(item);
        }

        Debug.Log($"Removed {item.lootName}");

        OnInventoryChanged?.Invoke();

        return true;
    }

    //Return the quantity of a specific item.
    //Returns 0 if the items is null. Attempts to find the item in the inventory
    //If found it returns the stored value. If it is not found returns 0.
    public int GetItemCount(Loot item)
    {
        if (item == null) return 0;

        if (items.TryGetValue(item, out int quantity))
        {
            return quantity;
        }

        return 0;
    }

    //Returns a read only view of the inventory. Allows other scripts to access inventory contents.
    public IReadOnlyDictionary<Loot, int> GetItems()
    {
        return items;
    }
}