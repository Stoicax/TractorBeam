using UnityEngine;
using Sirenix.OdinInspector;

public class InventoryTester : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private InventoryUI inventoryUI;
    [SerializeField] private ItemData testItem;
    [SerializeField] private ToolData testTool;

    [SerializeField] private int amount = 30;
    [SerializeField] private int slotsToAdd = 4;
    [SerializeField] private int slotIndex;


    [Button("Add Test Tool")]
    private void AddTestTool()
    {
        if (playerInventory == null || testTool == null)
            return;

        int remaining = playerInventory.Inventory.AddItem(testTool, 1);

        if (remaining == 0)
            Debug.Log("Tool added successfully");
        else
            Debug.LogWarning("Inventory is full");
    }
    [Button]
    private void AddTestItem()
    {
        int remaining = playerInventory.Inventory.AddItem(testItem, amount);

        Debug.Log($"Añadidos: {amount - remaining} | Sobrante: {remaining}");

        inventoryUI.Refresh();
    }

    [Button]
    private void RemoveTestItem()
    {
        int remaining = playerInventory.Inventory.RemoveItem(testItem, amount);

        Debug.Log($"Retirados: {amount - remaining} | Pendientes: {remaining}");

        inventoryUI.Refresh();
    }

    [Button]
    private void RemoveFromSlot()
    {
        int remaining = playerInventory.Inventory.RemoveItemAt(slotIndex, amount);

        Debug.Log($"Retirados del slot {slotIndex}: {amount - remaining}");

        inventoryUI.Refresh();
    }

    [Button]
    private void IncreaseCapacity()
    {
        playerInventory.Inventory.IncreaseCapacity(slotsToAdd);

        Debug.Log($"Capacidad: {playerInventory.Inventory.Capacity}");

        inventoryUI.Refresh();
    }

    [Button]
    private void CheckItemAmount()
    {
        int total = playerInventory.Inventory.GetItemAmount(testItem);

        Debug.Log($"Cantidad total: {total}");
    }
}