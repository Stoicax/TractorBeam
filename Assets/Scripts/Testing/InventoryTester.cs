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
        CheckFuel();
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

    [SerializeField] private SellingStation sellingStation;
    [SerializeField] private PlayerWallet wallet;
    [SerializeField] private PlayerItemReceiver itemReceiver;
    [SerializeField] private int shopOfferIndex;

    private MerchantOffer testOffer;

    [FoldoutGroup("Merchant"), Button]
    private void PrintMerchantStock()
    {
        var location = navigationManager.GetLocation(
            navigationManager.CurrentPosition);

        if (location == null || location.Stock == null)
        {
            Debug.LogWarning("No merchant in current location");
            return;
        }

        foreach (var offer in location.Stock.Offers)
        {
            Debug.Log($"{offer.Product.Item.name} | " +
                      $"Price: {offer.Product.BuyPrice} CR | " +
                      $"Stock: {offer.CurrentStock}");
        }
    }

    [FoldoutGroup("Merchant"), Button]
    private void TestRemoveMerchantStock()
    {
        var location = navigationManager.GetLocation(
            navigationManager.CurrentPosition);

        if (location?.Stock == null || location.Stock.Offers.Count == 0)
            return;

        var offer = location.Stock.Offers[0];

        int before = offer.CurrentStock;

        bool success = offer.TryRemoveStock(amount);

        Debug.Log($"{offer.Product.Item.name} | " +
                  $"Success: {success} | " +
                  $"Before: {before} | " +
                  $"After: {offer.CurrentStock}");
    }
    [FoldoutGroup("Merchant"), Button]
    private void TestRestoreMerchantStock()
    {
        var location = navigationManager.GetLocation(
            navigationManager.CurrentPosition);

        if (location?.Stock == null || location.Stock.Offers.Count == 0)
            return;

        var offer = location.Stock.Offers[0];

        offer.RestoreStock(amount);

        Debug.Log($"{offer.Product.Item.name} | " +
                  $"Stock: {offer.CurrentStock}");
    }

    [FoldoutGroup("Merchant"), Button]
    private void SelectTestOffer()
    {
        testOffer = null;

        var stock = sellingStation.GetCurrentMerchantStock();

        if (stock == null ||
            shopOfferIndex < 0 ||
            shopOfferIndex >= stock.Offers.Count)
        {
            Debug.LogWarning("Invalid merchant offer");
            return;
        }

        testOffer = stock.Offers[shopOfferIndex];

        Debug.Log($"Selected: {testOffer.Product.Item.name} | " +
                  $"Price: {testOffer.Product.BuyPrice} CR | " +
                  $"Stock: {testOffer.CurrentStock}");
    }

    [FoldoutGroup("Merchant"), Button]
    private void TestPurchase()
    {
        if (testOffer == null)
            return;

        int previousCredits = wallet.Credits;
        int previousStock = testOffer.CurrentStock;

        bool success = sellingStation.TryPurchase(
            testOffer,
            amount,
            wallet,
            itemReceiver,
            out int purchasedAmount);

        Debug.Log($"Success: {success} | " +
                  $"Purchased: {purchasedAmount} | " +
                  $"Credits: {previousCredits} -> {wallet.Credits} | " +
                  $"Stock: {previousStock} -> {testOffer.CurrentStock}");
    }

    [Title("Galactic Market Testing")]
    [SerializeField] private GalacticMarket galacticMarket;
    [SerializeField] private SellableItemData testSellable;
    [SerializeField] private int testSaleAmount = 20;

    [FoldoutGroup("Market"), Button]
    private void CheckMarketPrice()
    {
        Debug.Log($"Material: {testSellable.ItemName} | " +
                  $"Base price: {testSellable.Value} CR | " +
                  $"Current price: {galacticMarket.GetSellPrice(testSellable)} CR | " +
                  $"Saturation: {galacticMarket.GetSaturation(testSellable)}%");
    }

    [FoldoutGroup("Market"), Button]
    private void RegisterTestSale()
    {
        galacticMarket.RegisterSale(testSellable, testSaleAmount);
        CheckMarketPrice();
    }

    [FoldoutGroup("Market"), Button]
    private void RecoverMarket()
    {
        galacticMarket.RecoverMarket();
        CheckMarketPrice();
    }

    [Title("Fuel Testing")]
    [SerializeField] private ShipFuel shipFuel;
    [SerializeField] private int testFuelAmount = 3;

    [FoldoutGroup("Fuel"), Button]
    private void CheckFuel()
    {
        Debug.Log($"Fuel: {shipFuel.CurrentFuel}/{shipFuel.Capacity}");
    }

    [FoldoutGroup("Fuel"), Button]
    private void ConsumeTestFuel()
    {
        Debug.Log($"Consumption successful: {shipFuel.TryConsume(testFuelAmount)}");
        CheckFuel();
    }

    [FoldoutGroup("Fuel"), Button]
    private void AddTestFuel()
    {
        int added = shipFuel.AddFuel(testFuelAmount);

        Debug.Log($"Fuel added: {added}");
        CheckFuel();
    }

    [FoldoutGroup("Fuel"), Button]
    private void CheckTravelCost()
    {
        Debug.Log($"Distance: {navigationManager.GetTravelDistance(testCoordinates)} | " +
                  $"Fuel cost: {navigationManager.GetFuelCost(testCoordinates)} | " +
                  $"Can travel: {navigationManager.CanTravel(testCoordinates)}");
    }
}