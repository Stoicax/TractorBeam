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

    [FoldoutGroup("Inventory")]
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
    [FoldoutGroup("Inventory")]
    [Button]
    private void AddTestItem()
    {
        int remaining = playerInventory.Inventory.AddItem(testItem, amount);

        Debug.Log($"Añadidos: {amount - remaining} | Sobrante: {remaining}");

        inventoryUI.Refresh();
    }
    [FoldoutGroup("Inventory")]
    [Button]
    private void RemoveTestItem()
    {
        int remaining = playerInventory.Inventory.RemoveItem(testItem, amount);

        Debug.Log($"Retirados: {amount - remaining} | Pendientes: {remaining}");

        inventoryUI.Refresh();
    }
    [FoldoutGroup("Inventory")]
    [Button]
    private void RemoveFromSlot()
    {
        int remaining = playerInventory.Inventory.RemoveItemAt(slotIndex, amount);

        Debug.Log($"Retirados del slot {slotIndex}: {amount - remaining}");

        inventoryUI.Refresh();
    }
    [FoldoutGroup("Inventory")]
    [Button]
    private void IncreaseCapacity()
    {
        playerInventory.Inventory.IncreaseCapacity(slotsToAdd);

        Debug.Log($"Capacidad: {playerInventory.Inventory.Capacity}");

        inventoryUI.Refresh();
    }
    [FoldoutGroup("Inventory")]
    [Button]
    private void CheckItemAmount()
    {
        int total = playerInventory.Inventory.GetItemAmount(testItem);

        Debug.Log($"Cantidad total: {total}");
    }


    [Title("Navigation Testing")]
    [SerializeField] private NavigationManager navigationManager;
    [SerializeField] private Vector2Int testCoordinates;
    [FoldoutGroup("Navigation")]
    [Button]
    private void InitializeMap()
    {
        navigationManager.Initialize();
        Debug.Log($"Map initialized: {navigationManager.MapPoint.Count} locations");
    }
    [FoldoutGroup("Navigation")]
    [Button]
    private void TestGetLocation()
    {
        LocationData location = navigationManager.GetLocation(testCoordinates);

        if (location == null)
        {
            Debug.LogWarning("Invalid location");
            return;
        }

        Debug.Log($"Name: {location.LocationName} | " +
                  $"Coordinates: {location.Coordinates} | " +
                  $"Type: {location.LocationType}");
    }
    [FoldoutGroup("Navigation")]
    [Button]
    private void TestCanTravel()
    {
        Debug.Log($"Can travel: {navigationManager.CanTravel(testCoordinates)}");
    }
    [FoldoutGroup("Navigation")]
    [Button]
    private void TestTravel()
    {
        bool success = navigationManager.TryTravel(testCoordinates);

        Debug.Log($"Travel successful: {success} | " +
                  $"Current position: {navigationManager.CurrentPosition}");
    }

   
    [FoldoutGroup("Navigation"), Button]
    private void PrintMap()
    {
        foreach (LocationData location in navigationManager.MapPoint)
        {
            Debug.Log($"{location.Coordinates} | " +
                      $"{location.LocationName} | " +
                      $"{location.LocationType} | " +
                      $"Scrap: {location.Reserve?.GetTotalAmount() ?? 0}");
        }
    }
    [FoldoutGroup("Navigation"), Button]
    private void GenerateInitialLocations()
    {
        navigationManager.GenerateInitialLocations();
    }

    [FoldoutGroup("Navigation"), Button]
    private void TestCurrentReserve()
    {
        var location = navigationManager.GetLocation(
            navigationManager.CurrentPosition);

        if (location == null || location.Reserve == null)
        {
            Debug.LogWarning("No salvage reserve in current location");
            return;
        }

        Debug.Log($"{location.LocationName} | " +
                  $"Position: {location.Coordinates} | " +
                  $"Remaining scrap: {location.Reserve.GetTotalAmount()} | " +
                  $"Depleted: {location.Reserve.IsDepleted}");
    }

    [FoldoutGroup("Navigation"), Button]
    private void TestExtractScrap()
    {
        if (navigationManager.TryExtractScrap(out var scrap, out _))
        {
            Debug.Log($"Extracted: {scrap.name}");
        }
        else
        {
            Debug.LogWarning("Cannot extract scrap");
        }

        TestCurrentReserve();
    }

    [FoldoutGroup("Navigation"), Button]
    private void TestDepleteReserve()
    {
        var location = navigationManager.GetLocation(
            navigationManager.CurrentPosition);

        if (location == null || location.Reserve == null)
            return;

        int initialAmount = location.Reserve.GetTotalAmount();
        int extracted = 0;

        for (int i = 0; i < initialAmount; i++)
        {
            if (!navigationManager.TryExtractScrap(out var scrap,out _))
                break;

            extracted++;
        }

        Debug.Log($"Extracted pieces: {extracted}");

        TestCurrentReserve();
    }

}