using UnityEngine;

public abstract class UpgradeEffect : ScriptableObject
{
    public abstract bool CanApply(UpgradeContext context);

    public abstract bool Apply(UpgradeContext context);
}