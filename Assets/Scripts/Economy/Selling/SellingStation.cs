using UnityEngine;


public class SellingStation : MonoBehaviour, IInteractable
{
    [SerializeField] private Inventory inventory = new();
    [SerializeField] private NavigationManager navigationManager;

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
        int totalValue = 0;

        foreach (var slot in inventory.Slots)
        {
            if (slot.IsEmpty)
                continue;

            if(slot.ItemData is not SellableItemData sell)
            {
                continue;
            }

            if (sell.Value <= 0)
                continue;

            totalValue += sell.Value * slot.CurrentAmount;
        }

        return totalValue ;
    }

    public int SellAll(PlayerWallet wallet)
    {


        if (wallet == null|| !CanTrade())
            return 0;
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

            if (sell.Value <= 0)
                continue;

            var current = slot.CurrentAmount;
            var unit = sell.Value;

           

            var resto = inventory.RemoveItemAt(i, current);

            var removedAmount = current - resto;

            totalValue += removedAmount * unit;


        }

        wallet.AddCredits(totalValue);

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
        if (navigationManager == null)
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
}