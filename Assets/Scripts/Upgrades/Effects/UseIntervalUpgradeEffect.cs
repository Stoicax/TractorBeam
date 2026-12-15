using UnityEngine;

[CreateAssetMenu(
    fileName = "UseIntervalUpgradeEffect",
    menuName = "Upgrades/Effects/Tool Use Interval")]
public class UseIntervalUpgradeEffect : UpgradeEffect
{
    [SerializeField] private ToolType toolType;
    [SerializeField] private float intervalReduction;

    public override bool CanApply(UpgradeContext context)
    {
        if (context == null || context.ToolStatsManager == null || intervalReduction <= 0)
            return false;

        return true;


    }

    public override bool Apply(UpgradeContext context)
    {
        if (CanApply(context))
        {
            var tool = context.ToolStatsManager;

            tool.ReduceUseInterval(toolType, intervalReduction);
            return true;
        }

        return false;
    }
}