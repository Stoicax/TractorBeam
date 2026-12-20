using UnityEngine;

public class TractorBeamUnlockEffect : UpgradeEffect
{
    [SerializeField, Min(1)] private int unlockCount = 1;

    public override bool CanApply(UpgradeContext context)
    {
        if (context == null|| context.TractorBeamUnlockManager == null)
            return false;

        return context.TractorBeamUnlockManager.CanUnlock(unlockCount);
    }

    public override bool Apply(UpgradeContext context)
    {
        if (!CanApply(context))
        {
            return false;
        }

        return context.TractorBeamUnlockManager.TryUnlock(unlockCount);
    }
}
