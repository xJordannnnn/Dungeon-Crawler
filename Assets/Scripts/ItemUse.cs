using UnityEngine;

public class ItemUse : MonoBehaviour
{
    private Inventory inventory;
    private PlayerHealth playerHealth;
    private SpeedBoost speedBoost;

    private void Awake()
    {
        inventory = GetComponent<Inventory>();
        playerHealth = GetComponent<PlayerHealth>();
        speedBoost = GetComponent<SpeedBoost>();
    }

    //Attempts to use an item in the inventory
    public bool UseItem(Loot item)
    {
        if (item == null || inventory == null)
        {
            return false;
        }

        //The player must have the item before it can be used
        if (inventory.GetItemCount(item) <= 0)
        {
            return false;
        }

        bool successful = false;

        //Chooses which effect to apply based on the Loot asset
        switch (item.lootType)
        {
            case LootType.Health:
                if (playerHealth != null)
                {
                    successful = playerHealth.Heal();
                }
                break;
            case LootType.Armour:
                if (playerHealth != null)
                {
                    successful = playerHealth.AddArmour();
                }
                break;
            case LootType.SpeedPotion:
                if (speedBoost != null && playerHealth != null && playerHealth.currentHealth > 0)
                {
                    successful = speedBoost.ActivateBoost();
                }
                break;
        }

        //Only consume the item if the effects were applied
        if (successful)
        {
            inventory.RemoveItem(item);
        }

        return successful;
    }
}
