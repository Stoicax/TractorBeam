using UnityEngine;

public class PlayerItemReceiver : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private PlayerEquipment equipmentInventory;
    [SerializeField] private PlayerItemDropper playerItemDropper;
    
    public int ReceiveItem(ItemData item, int amount)
    {
        if(item == null || amount <=0 )
        {
            return 0;
        }
        var remainingAmount = amount;

        if(item is EquipmentData )
        {
            remainingAmount = equipmentInventory.Inventory.AddItem(item, remainingAmount);

            if (remainingAmount == 0)
                return 0;
        }

        remainingAmount = playerInventory.Inventory.AddItem(item, remainingAmount);

        if (remainingAmount > 0)
        {
            remainingAmount = playerItemDropper.DropItem(item, remainingAmount);
        }

        return remainingAmount;

        
    }


    public bool CanReceiveItem(ItemData item, int amount)
    {
        if (item == null || amount <= 0)
        {
            return false;
        }

        var remainingAmount = amount;


        if(item is EquipmentData)
        {
            remainingAmount = remainingAmount - equipmentInventory.Inventory.GetAvailableCapacity(item);

        }
       
        
            remainingAmount = remainingAmount - playerInventory.Inventory.GetAvailableCapacity(item);
        

        if (remainingAmount <= 0)
            return true;


       

        return playerItemDropper.CanDropItem(item,remainingAmount);

    }


  
}
