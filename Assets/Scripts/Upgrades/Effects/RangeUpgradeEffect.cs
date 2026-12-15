using UnityEngine;

[CreateAssetMenu(
    fileName = "RangeUpgradeEffect",
    menuName = "Upgrades/Effects/Tool Range")]
public class RangeUpgradeEffect : UpgradeEffect
{
    [SerializeField] private ToolType toolType;
    [SerializeField] private float bonusRange;
    public override bool CanApply(UpgradeContext context)
    {
        if (context == null || context.ToolStatsManager == null || bonusRange <= 0)
            return false;

        return true;


    }

    public override bool Apply(UpgradeContext context)
    {
        if (CanApply(context))
        {
            var tool = context.ToolStatsManager;

            tool.AddRange(toolType, bonusRange);
            return true;
        }

        return false;
    }
}