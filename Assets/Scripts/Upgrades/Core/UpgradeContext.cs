public class UpgradeContext
{
    public Inventory PlayerInventory { get; }
    public ToolStatsManager ToolStatsManager { get; }
    public ToolUnlockManager ToolUnlockManager { get; }
    public PlayerItemReceiver PlayerItemReceiver { get; }
    public ExtractionStatsManager ExtractionStatsManager { get; }
    public TractorBeamUnlockManager TractorBeamUnlockManager { get; }
    public UpgradeContext(
     Inventory playerInventory,
     ToolStatsManager toolStatsManager,
     ToolUnlockManager toolUnlockManager,
     PlayerItemReceiver playerItemReceiver,
     ExtractionStatsManager extractionStatsManager,
     TractorBeamUnlockManager tractorBeamUnlockManager)
    {
        PlayerInventory = playerInventory;
        ToolStatsManager = toolStatsManager;
        ToolUnlockManager = toolUnlockManager;
        PlayerItemReceiver = playerItemReceiver;
        ExtractionStatsManager = extractionStatsManager;
        TractorBeamUnlockManager = tractorBeamUnlockManager;
    }
}