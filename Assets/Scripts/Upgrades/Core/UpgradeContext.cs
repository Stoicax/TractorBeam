public class UpgradeContext
{
    public Inventory PlayerInventory { get; }

    public UpgradeContext(Inventory playerInventory)
    {
        PlayerInventory = playerInventory;
    }
}