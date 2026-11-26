using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    public Image itemIcon;
    public TMP_Text itemQuantity;

    //Updates the slot with the items sprite and quantity
    public void SetItem(Loot item, int quantity)
    {
        itemIcon.sprite = item.LootSprite;
        itemQuantity.text = $"x{quantity}";
    }
}
