using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Effects/Extraction Amount")]
public class ExtractionAmountEffect : UpgradeEffect
{
    [SerializeField, Min(1)] private int bonusAmount = 1;

    public override bool CanApply(UpgradeContext context)
    {
        return context != null &&
               context.ExtractionStatsManager != null &&
               bonusAmount > 0;
    }

    public override bool Apply(UpgradeContext context)
    {
        if (!CanApply(context))
            return false;

        context.ExtractionStatsManager.AddItemsPerExtraction(bonusAmount);

        return true;
    }
}