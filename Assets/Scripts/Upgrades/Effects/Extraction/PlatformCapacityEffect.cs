using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Effects/Platform Capacity")]
public class PlatformCapacityEffect : UpgradeEffect
{
    [SerializeField, Min(1)] private int extraCapacity = 2;

    public override bool CanApply(UpgradeContext context)
    {
        return context != null &&
               context.ExtractionStatsManager != null &&
               extraCapacity > 0;
    }

    public override bool Apply(UpgradeContext context)
    {
        if (!CanApply(context))
            return false;

        context.ExtractionStatsManager.AddPlatformCapacity(extraCapacity);

        return true;
    }
}
