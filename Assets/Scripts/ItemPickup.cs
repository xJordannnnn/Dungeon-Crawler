using UnityEngine;

public class ItemPickup : MonoBehaviour, Interactable
{
    //Stores the loot associated with the pickup
    public Loot item;

    //Checks whether the dropped item has valid loot data. Returns true if the
    //item exists otherwise returns false
    public bool CanInteract()
    {
        return item != null;
    }

    //Handles collecting the dropped item. exits if the item is null.
    // If no inventory is found it logs a warning and stops.
    //Adds the item to the players inventory and removes the dropped item from the world after collection.
    public void Interact()
    {
        if (!CanInteract())
        {
            return;
        }
        
        Inventory inventory = FindAnyObjectByType<Inventory>();

        if (inventory == null)
        {
            Debug.LogWarning("No inventory found");
            return;
        }

        inventory.AddItem(item);

        Destroy(gameObject);
    }
}
