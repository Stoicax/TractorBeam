using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Upgrades/Upgrade")]
public class UpgradeData : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private string upgradeName;
    [SerializeField, TextArea] private string description;
    [SerializeField] private Sprite icon;
    [SerializeField] private UpgradeCategory category;

    [SerializeField] private List<UpgradeLevelData> levels = new();

    public string ID => id;
    public string UpgradeName => upgradeName;
    public string Description => description;
    public Sprite Icon => icon;
    public UpgradeCategory Category => category;

    public int MaxLevel => levels.Count;

    public UpgradeLevelData GetLevelData(int level)
    {
        if (level < 1 || level > MaxLevel)
            return null;

      



        return levels[level-1];
    }
}