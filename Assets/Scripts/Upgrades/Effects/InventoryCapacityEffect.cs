using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Effects/Inventory Capacity")]
public class InventoryCapacityEffect : UpgradeEffect
{
    [SerializeField, Min(1)] private int extraSlots = 5;

    public override bool CanApply(UpgradeContext context)
    {
        if (context == null || context.PlayerInventory == null || extraSlots <=0 )
            return false;



        return true;
    }

    public override bool Apply(UpgradeContext context)
    {
        if (!CanApply(context))
            return false;


        context.PlayerInventory.IncreaseCapacity(extraSlots);

        return true;

    }
}