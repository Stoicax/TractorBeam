using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class UpgradeLevelData
{
    [SerializeField, Min(0)] private int creditCost;
    [SerializeField] private List<UpgradeRequirement> requirements = new();
    [SerializeField] private List<UpgradePrerequisite> prerequisites = new();

    public int CreditCost => creditCost;

    public IReadOnlyList<UpgradeRequirement> Requirements => requirements;

    public IReadOnlyList<UpgradePrerequisite> Prerequisites => prerequisites;

    [SerializeField] private List<UpgradeEffect> effects = new();

    public IReadOnlyList<UpgradeEffect> Effects => effects;



}