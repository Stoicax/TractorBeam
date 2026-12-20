using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Effects/Extraction Speed")]
public class ExtractionSpeedEffect : UpgradeEffect
{
    [SerializeField, Min(0.01f)] private float bonusSpeed = 0.2f;
    public override bool CanApply(UpgradeContext context)
    {
        if(context == null|| context.ExtractionStatsManager == null || bonusSpeed < 0)
        {
            return false;
        }
        return true;
    }

        public override bool Apply(UpgradeContext context)
    {
        if (!CanApply(context))
        {
            return false;
        }


        context.ExtractionStatsManager.AddExtractionSpeed(bonusSpeed);
        return true; 
    }
}