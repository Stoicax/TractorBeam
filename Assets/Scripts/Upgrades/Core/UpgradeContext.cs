public class UpgradeContext
{
    public Inventory PlayerInventory { get; }
    public ToolStatsManager ToolStatsManager { get; }
    public UpgradeContext(
     Inventory playerInventory,
     ToolStatsManager toolStatsManager)
    { 
        PlayerInventory = playerInventory;
        ToolStatsManager = toolStatsManager;
    }
}