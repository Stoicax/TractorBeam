using System.Collections.Generic;
using UnityEngine;


public class SellingStation : MonoBehaviour, IInteractable
{
    [SerializeField] private Inventory inventory = new();
    [SerializeField] private NavigationManager navigationManager;
    [SerializeField] private GalacticMarket galacticMarket;

    [SerializeField, Min(1)] private int fuelUnitPrice = 10;

    public int FuelUnitPrice => fuelUnitPrice;

    public ShipFuel Fuel => navigationManager != null
        ? navigationManager.Fuel
        : null;
    public GalacticMarket Market => galacticMarket;
    public Inventory Inventory => inventory;

    private void Awake()
    {
        inventory.Initialize();
    }

    public void Interact(GameObject player)
    {
        if(player == null)
            return;


        var pMenu = player.GetComponentInParent<PlayerMenuController>();

        if (pMenu == null)
            return;

        pMenu.OpenSellingMenu(this);
    }

    public int GetTotalValue()
    {
        if (galacticMarket == null)
            return 0;

        int totalValue = 0;

        foreach (var slot in inventory.Slots)
        {
            if (slot.IsEmpty)
                continue;

            if(slot.ItemData is not SellableItemData sell)
            {
                continue;
            }



            totalValue += galacticMarket.GetSellPrice(sell) * slot.CurrentAmount;
        }

        return totalValue ;
    }

    public int SellAll(PlayerWallet wallet)
    {


        if (wallet == null|| galacticMarket == null || !CanTrade())
            return 0;

        Dictionary<SellableItemData, int> soldItems = new();

        int totalValue = 0;

        for (int i = 0; i < inventory.Slots.Count; i++)
        {
            var slot = inventory.Slots[i];

            if (slot.IsEmpty)
                continue;
            if (slot.ItemData is not SellableItemData sell)
            {
                continue;
            }


            var current = slot.CurrentAmount;
            var unit = galacticMarket.GetSellPrice(sell);

            if (unit <= 0)
                continue;

            var resto = inventory.RemoveItemAt(i, current);

            var removedAmount = current - resto;

            if (removedAmount <= 0)
                continue;

            if(soldItems.TryGetValue(sell,out int itemAmount))
            {
                soldItems[sell] += removedAmount;
            }
            else
            {
                soldItems.Add(sell, removedAmount);
            }

            totalValue += removedAmount * unit;




        }

        wallet.AddCredits(totalValue);

        foreach (var item in soldItems)
        {
            galacticMarket.RegisterSale(item.Key, item.Value);
        }
        return totalValue;
    }

    public bool CanPurchase(MerchantOffer offer,int amount, PlayerWallet wallet, PlayerItemReceiver receiver)
    {
        if (offer == null || wallet == null || receiver == null|| amount <=0 
            || offer.Product == null || offer.Product.Item == null|| offer.Product.BuyPrice <=0)
            return false;

        var stock = GetCurrentMerchantStock();

        if (stock == null|| !stock.ContainsOffer(offer) || !offer.HasStock(amount))
            return false;

        var total = offer.Product.BuyPrice * amount;

        if (!wallet.CanAfford(total))
            return false;

        return receiver.CanReceiveItem(offer.Product.Item, amount);

    }

    public bool TryPurchase( MerchantOffer offer, int amount, PlayerWallet wallet, PlayerItemReceiver receiver,out int purchasedAmount)
    {
        purchasedAmount = 0;

        if (!CanPurchase(offer, amount, wallet, receiver))
            return false;

        var unitPrice = offer.Product.BuyPrice;
        var totalPrice = unitPrice * amount; ;

       if(!offer.TryRemoveStock(amount))
        {
            return false;
        }

        if (!wallet.TrySpendCredits(totalPrice))
        {

            offer.RestoreStock(amount);
            return false;
        }


       var rest = receiver.ReceiveItem(offer.Product.Item, amount);

        purchasedAmount = amount - rest;

        if (rest > 0)
        {
            offer.RestoreStock(rest);
            wallet.AddCredits(unitPrice * rest);
        }

        return purchasedAmount > 0;
    }

    public bool CanTrade()
    {
        if (navigationManager == null || navigationManager.IsTravelling)
        {
            return false;
        }

        var locat = navigationManager.GetLocation(navigationManager.CurrentPosition);
        if (locat == null)
            return false;

        return locat.LocationType == LocationType.Merchant;
    }

    public MerchantStock GetCurrentMerchantStock()
    {
        if (!CanTrade())
            return null;

        return navigationManager.GetLocation(navigationManager.CurrentPosition).Stock;
    }

    public bool CanBuyFuel(int amount, PlayerWallet wallet)
    {
        if (wallet == null || Fuel == null || amount <= 0 || !CanTrade() || fuelUnitPrice <= 0)
            return false;

        var remaining = Fuel.Capacity - Fuel.CurrentFuel;


        if (amount > remaining)
            return false;

        int total = amount * fuelUnitPrice;

        return wallet.CanAfford(total);
        


    }


    public bool TryBuyFuel(int amount, PlayerWallet wallet)
    {
        if (!CanBuyFuel(amount,wallet))
            return false;

        int total = amount * fuelUnitPrice;

        if (!wallet.TrySpendCredits(total))
        {
            return false;
        }

        var rest = amount - Fuel.AddFuel(amount);

        if(rest > 0)
        {
            wallet.AddCredits(rest * FuelUnitPrice);
        }

        return rest < amount;

    }
}