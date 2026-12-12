using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUI : MonoBehaviour
{
    [Header("Upgrades")]
    [SerializeField] private List<UpgradeData> availableUpgrades;
    [SerializeField] private UpgradeSlotUI upgradeSlotPrefab;
    [SerializeField] private Transform upgradeContainer;

    [Header("Tabs")]
    [SerializeField] private Button toolsButton;
    [SerializeField] private Button tractorBeamsButton;
    [SerializeField] private Button storageButton;
    [SerializeField] private Button automationButton;
    [SerializeField] private Button facilitiesButton;

    [Header("Information")]
    [SerializeField] private TMP_Text creditsText;

    private UpgradeManager upgradeManager;
    private Inventory inventory;
    private PlayerWallet wallet;

    private UpgradeCategory currentCategory = UpgradeCategory.Tools;

    private readonly List<UpgradeSlotUI> upgradeSlots = new();
    
    private void Awake()
    {
        toolsButton.onClick.AddListener(() => SelectCategory(UpgradeCategory.Tools));
        tractorBeamsButton.onClick.AddListener(() => SelectCategory(UpgradeCategory.TractorBeams));
        storageButton.onClick.AddListener(() => SelectCategory(UpgradeCategory.Storage));
        automationButton.onClick.AddListener(() => SelectCategory(UpgradeCategory.Automation));
        facilitiesButton.onClick.AddListener(() => SelectCategory(UpgradeCategory.Facilities));
    }

    private void OnDestroy()
    {
        Unbind();
        toolsButton.onClick.RemoveAllListeners();
    }

    public void Bind(
        UpgradeManager manager,
        Inventory inventory,
        PlayerWallet wallet)
    {
        if (manager == null || wallet == null || inventory == null)
            return;
        
        Unbind();

        upgradeManager = manager;
        this.wallet = wallet;
        this.inventory = inventory;

        inventory.OnInventoryChanged += Refresh;

        upgradeManager.OnUpgradesChanged += Refresh;

        wallet.OnCreditsChanged += Refresh;

        GenerateSlots();
        RefreshCredits();
    }

    public void Unbind()
    {
        if (inventory != null)
        {
            inventory.OnInventoryChanged -= Refresh;
        }

        if (wallet != null)
            wallet.OnCreditsChanged -= Refresh;

        if (upgradeManager != null)
        {
            upgradeManager.OnUpgradesChanged -= Refresh;
        }

        ClearSlots();

        inventory = null;
        wallet = null;
        upgradeManager = null;
    }

    public void SelectCategory(UpgradeCategory category)
    {
        if (currentCategory == category)
            return;

        currentCategory = category;

        GenerateSlots();

    }

    private void GenerateSlots()
    {
        ClearSlots();

        if (upgradeManager == null || wallet == null || inventory == null)
            return;

        foreach (var upgrade in availableUpgrades)
        {
            if (upgrade == null|| upgrade.Category != currentCategory)
                continue;

           var upgradeItem =  Instantiate(upgradeSlotPrefab, upgradeContainer);

            upgradeItem.Bind(upgrade,upgradeManager,inventory,wallet);
            upgradeSlots.Add(upgradeItem);
        }

        
    }

    private void ClearSlots()
    {
        foreach (var slot in upgradeSlots)
        {
            if (slot == null)
                continue;

            slot.gameObject.SetActive(false);
            Destroy(slot.gameObject);
        }

        upgradeSlots.Clear();
    }

    private void Refresh()
    {
        RefreshCredits();

        foreach (var slot in upgradeSlots)
        {

            if(slot == null)
            {
                continue;
            }

            slot.Refresh();

        }
    }

    private void RefreshCredits()
    {

        if (wallet == null)
        {
            return;
        }

        int currentCredit = wallet.Credits;

        creditsText.text = $"{currentCredit:N0} CR";

    }
}