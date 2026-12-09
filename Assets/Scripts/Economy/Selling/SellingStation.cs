using UnityEngine;


public class SellingStation : MonoBehaviour, IInteractable
{
    [SerializeField] private Inventory inventory = new();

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


        if (wallet == null)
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
}