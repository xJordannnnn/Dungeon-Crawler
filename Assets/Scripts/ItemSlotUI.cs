using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    public Image itemIcon;
    public TMP_Text itemQuantity;
    public Button itemButton;

    private Loot currentItem;
    private ItemUse itemUse;

    //Updates the item, the quantity and the item use system
    public void SetItem(Loot item, int quantity, ItemUse useSystem)
    {
        currentItem = item;
        itemUse = useSystem;
        itemIcon.sprite = item.LootSprite;
        itemQuantity.text = $"x{quantity}";
        itemButton.onClick.RemoveAllListeners();
        itemButton.onClick.AddListener(UseItem);
    }

    //Attempts to use the item when its slot is clicked
    private void UseItem()
    {
        if (itemUse == null)
        {
            Debug.LogWarning("ItemUse reference is missing");
            return;
        }

        if (currentItem == null)
        {
            Debug.LogWarning("Current Loot item is missing");
            return;
        }

        itemUse.UseItem(currentItem);
    }
}