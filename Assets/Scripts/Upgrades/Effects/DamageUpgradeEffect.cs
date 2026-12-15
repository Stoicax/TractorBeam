using UnityEngine;

[CreateAssetMenu(
    fileName = "DamageUpgradeEffect",
    menuName = "Upgrades/Effects/Tool Damage")]
public class DamageUpgradeEffect : UpgradeEffect
{
    [SerializeField] private ToolType toolType;
    [SerializeField] private int bonusDamage;

    public override bool CanApply(UpgradeContext context)
    {
        if (context == null || context.ToolStatsManager == null || bonusDamage <=0)
            return false;

        return true;


    }

    public override bool Apply(UpgradeContext context)
    {
        if (CanApply(context))
        {
            var tool = context.ToolStatsManager;

            tool.AddDamage(toolType, bonusDamage);

            return true;
        }

        return false;
    }
}