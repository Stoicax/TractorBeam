using UnityEngine;

[CreateAssetMenu(
    fileName = "ToolUnlockEffect",
    menuName = "Upgrades/Effects/Tool Unlock")]
public class ToolUnlockEffect : UpgradeEffect
{
    [SerializeField] private ToolData toolData;

    public override bool CanApply(UpgradeContext context)
    {

        if (context == null || context.ToolUnlockManager == null || toolData == null || context.ToolUnlockManager.IsUnlocked(toolData.ToolType)
            || context.PlayerItemReceiver == null|| !context.PlayerItemReceiver.CanReceiveItem(toolData, 1))
            return false;

        return true;
    }

    public override bool Apply(UpgradeContext context)
    {
       

        if (!CanApply(context))
        {
            return false;
        }

        int remaining = context.PlayerItemReceiver.ReceiveItem(toolData, 1);

        if(remaining == 0)
        {
            context.ToolUnlockManager.TryUnlock(toolData.ToolType);
            return true;
        }


        return false;


    }
}