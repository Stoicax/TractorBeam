public class UpgradeContext
{
    public Inventory PlayerInventory { get; }
    public ToolStatsManager ToolStatsManager { get; }
    public ToolUnlockManager ToolUnlockManager { get; }
    public PlayerItemReceiver PlayerItemReceiver { get; }
    public UpgradeContext(
     Inventory playerInventory,
     ToolStatsManager toolStatsManager,
     ToolUnlockManager toolUnlockManager,
     PlayerItemReceiver playerItemReceiver)
    {
        PlayerInventory = playerInventory;
        ToolStatsManager = toolStatsManager;
        ToolUnlockManager = toolUnlockManager;
        PlayerItemReceiver = playerItemReceiver;
    }
}