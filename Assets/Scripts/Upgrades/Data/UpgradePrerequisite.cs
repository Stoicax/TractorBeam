using System;
using UnityEngine;

[Serializable]
public class UpgradePrerequisite
{
    [SerializeField] private UpgradeData upgrade;
    [SerializeField, Min(1)] private int requiredLevel = 1;

    public UpgradeData Upgrade => upgrade;
    public int RequiredLevel => requiredLevel;
}