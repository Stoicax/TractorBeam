using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeSlotUI : MonoBehaviour
{
    [Header("Information")]
    [SerializeField] private Image upgradeIcon;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text descriptionText;

    [Header("Requirements")]
    [SerializeField] private Transform requirementsContainer;
    [SerializeField] private UpgradeRequirementUI requirementPrefab;
    [SerializeField] private TMP_Text prerequisitesText;

    [Header("Purchase")]
    [SerializeField] private TMP_Text creditCostText;
    [SerializeField] private Button upgradeButton;
    [SerializeField] private TMP_Text buttonText;

    [Header("Colors")]
    [SerializeField] private Color availableColor = Color.green;
    [SerializeField] private Color unavailableColor = Color.red;

    private UpgradeData currentUpgrade;
    private UpgradeManager upgradeManager;
    private Inventory inventory;
    private PlayerWallet wallet;

    private readonly List<UpgradeRequirementUI> requirementSlots = new();

    private void Awake()
    {
        upgradeButton.onClick.AddListener(Purchase);
    }

    private void OnDestroy()
    {
        upgradeButton.onClick.RemoveListener(Purchase);
    }

    public void Bind(
        UpgradeData upgrade,
        UpgradeManager manager,
        Inventory inventory,
        PlayerWallet wallet)
    {
        if (upgrade == null || manager == null || inventory == null || wallet == null)
            return;

        currentUpgrade = upgrade;
        upgradeManager = manager;
        this.inventory = inventory;
        this.wallet = wallet;

        upgradeIcon.sprite = upgrade.Icon;

        nameText.text= upgrade.UpgradeName;
        descriptionText.text = upgrade.Description;

        Refresh();

    }

    public void Refresh()
    {
        if (currentUpgrade == null || upgradeManager == null ||
            wallet == null || inventory == null)
            return;



        int current = upgradeManager.GetCurrentLevel(currentUpgrade);

        var maxLvl = currentUpgrade.MaxLevel;

        levelText.text = $"{current}/{maxLvl}";

        if (upgradeManager.IsMaxLevel(currentUpgrade))
        {
            creditCostText.text = "MAX";
            creditCostText.color = Color.white;
            buttonText.text = "MAX LEVEL";
            upgradeButton.interactable = false;

            ClearRequirements();

            prerequisitesText.text = "";
            return;
        }


       var next =  upgradeManager.GetNextLevelData(currentUpgrade);

        if (next == null)
        {
            upgradeButton.interactable = false;
            ClearRequirements();
            return;
        }

        RefreshRequirements(next);
        RefreshPrerequisites(next);

        creditCostText.text = $"{next.CreditCost} CR";

        buttonText.text = "UPGRADE";

        creditCostText.color = wallet.CanAfford(next.CreditCost)
            ? availableColor
            : unavailableColor;

        upgradeButton.interactable = upgradeManager.CanPurchase(currentUpgrade);






    }

    private void RefreshRequirements(UpgradeLevelData levelData)
    {
        ClearRequirements();

        if (levelData == null)
            return;

        Dictionary<ItemData, int> groupedRequirements = new();

        foreach (var requirement in levelData.Requirements)
        {
            if (requirement == null || requirement.Item == null || requirement.Amount <= 0)
                continue;

            if (groupedRequirements.TryGetValue(requirement.Item,out int value))
            {
                groupedRequirements[requirement.Item] = value + requirement.Amount;

            }
            else
            {
                groupedRequirements.Add(requirement.Item, requirement.Amount);
            }

        }

        foreach (var item in groupedRequirements)
        {
          var slot =  Instantiate(requirementPrefab, requirementsContainer);

            slot.Bind(item.Key,item.Value,inventory);

            requirementSlots.Add(slot);
        }

    }

    private void RefreshPrerequisites(UpgradeLevelData levelData)
    {
        prerequisitesText.text = "";

        if (levelData == null || levelData.Prerequisites.Count == 0)
        {
            prerequisitesText.text = "Requires: None";
            return;
        }

        foreach (var prerequisite in levelData.Prerequisites)
        {
            if (prerequisite == null ||
                 prerequisite.Upgrade == null ||
                 prerequisite.RequiredLevel <= 0 ||
                 prerequisite.RequiredLevel > prerequisite.Upgrade.MaxLevel)
            {
                continue;
            }

            int currentLevel = upgradeManager.GetCurrentLevel(prerequisite.Upgrade);

            bool isMet = currentLevel >= prerequisite.RequiredLevel;

            Color color = isMet ? availableColor : unavailableColor;

            string hex = ColorUtility.ToHtmlStringRGB(color);

            prerequisitesText.text +=
                $"<color=#{hex}>{prerequisite.Upgrade.UpgradeName} " +
                $"{currentLevel}/{prerequisite.RequiredLevel}</color>\n";
        }
    }

    private void ClearRequirements()
    {
        foreach (var slot in requirementSlots)
        {
            if(slot != null)
            {
                slot.gameObject.SetActive(false);
                Destroy(slot.gameObject);
            }
        }

        requirementSlots.Clear();
    }

    private void Purchase()
    {
        if (currentUpgrade == null || upgradeManager == null)
            return;


        upgradeManager.TryPurchase(currentUpgrade);
    }
}