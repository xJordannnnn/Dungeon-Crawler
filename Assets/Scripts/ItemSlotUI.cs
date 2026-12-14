using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ItemSlotUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image itemIcon;
    public TMP_Text itemQuantity;
    public Button itemButton;
    private Loot currentItem;
    private ItemUse itemUse;
    private InventoryUI inventoryUI;

    //Updates the item, the quantity and the item use system
    public void SetItem(Loot item, int quantity, ItemUse useSystem, InventoryUI ui)
    {
        currentItem = item;
        itemUse = useSystem;
        inventoryUI = ui;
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

    //Shows the items description when the mouse enters the slot
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (inventoryUI != null)
        {
            inventoryUI.ShowItemDescription(currentItem);
        }
    }

    //Clears the description when the mouse leaves the slo
    public void OnPointerExit(PointerEventData eventData)
    {
        if (inventoryUI != null)
        {
            inventoryUI.ShowItemDescription(null);
        }
    }
}