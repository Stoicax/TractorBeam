using UnityEngine;

public abstract class UpgradeEffect : ScriptableObject
{
    public abstract bool CanApply(UpgradeContext context);

    public abstract void Apply(UpgradeContext context);
}