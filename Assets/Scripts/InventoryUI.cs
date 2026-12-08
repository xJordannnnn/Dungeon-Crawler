using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryUI : MonoBehaviour
{
    public Inventory inventory;
    public GameObject inventoryPanel;
    public TMP_Text inventoryText;
    public ItemSlotUI itemSlotPrefab;
    public Transform itemSlotContainer;
    public ItemUse itemUse;

    //Finds the players inventory when the scene starts
    private void Awake()
    {
        if (inventory == null)
        {
            inventory = FindAnyObjectByType<Inventory>();
        }

        if (itemUse == null)
        {
            itemUse = FindAnyObjectByType<ItemUse>();
        }

        if (inventory == null)
        {
            Debug.LogWarning("InventoryUI could not find an Inventory component");
        }

        if (itemUse == null)
        {
            Debug.LogWarning("InventoryUI could not find an ItemUse component");
        }
    }
    //Hides inventory when the game starts
    private void Start()
    {
        inventoryPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged += RefreshInventory;
        }
    }

    //Stops RefreshInventory from being called when this component is disabled
    private void OnDisable()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= RefreshInventory;
        }
    }

    //Updates the displayed inventory when an item is added or removed.
    private void RefreshInventory()
    {
        if (inventoryPanel.activeSelf)
        {
            UpdateInventoryDisplay();
        }
    }

    //Opens or closes the inventory when I is pressed
    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.iKey.wasPressedThisFrame)
        {
            bool isOpen = !inventoryPanel.activeSelf;
            inventoryPanel.SetActive(isOpen);

            if (isOpen)
            {
                UpdateInventoryDisplay();
            }

        }
    }

    //Updates the inventory display using the items currently held
    //Removed previously generated slots before refreshing.
    //Displays a message if the inventory contains no items.
    //Creates a slot for each item and assigns its sprite and quantity.
    private void UpdateInventoryDisplay()
    {
        foreach (Transform child in itemSlotContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        if (inventory.GetItems().Count == 0)
        {
            inventoryText.text = "Inventory is empty";
            return;
        }

        inventoryText.text = "";

        foreach (var entry in inventory.GetItems())
        {
            ItemSlotUI slot = Instantiate(itemSlotPrefab, itemSlotContainer);
            slot.SetItem(entry.Key, entry.Value, itemUse);
        }
    }
}