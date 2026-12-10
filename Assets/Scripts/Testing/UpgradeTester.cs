using Sirenix.OdinInspector;
using UnityEngine;

public class UpgradeTester : MonoBehaviour
{
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private UpgradeData testUpgrade;
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private PlayerWallet wallet;

    private void Start()
    {
        if (playerInventory == null ||
    playerInventory.Inventory == null ||
    upgradeManager == null ||
    wallet == null)
        {
            return;
        }

        upgradeManager.Initialize(playerInventory.Inventory, wallet);
    }

    [Button("Add Test Credits")]
    private void AddTestCredits()
    {
        wallet.AddCredits(1000);
    }

    [Button("Check Upgrade")]
    private void CheckUpgrade()
    {
        Debug.Log($"Nivel actual de testUpgrade {upgradeManager.GetCurrentLevel(testUpgrade)}");
        Debug.Log(upgradeManager.CanPurchase(testUpgrade));

        Debug.Log($"Actual inventory capacity {playerInventory.Inventory.Capacity}");
        Debug.Log($"Actual credits {wallet.Credits}");
    }

    [Button("Purchase Upgrade")]
    private void PurchaseUpgrade()
    {
        if (upgradeManager.TryPurchase(testUpgrade))
        {
            Debug.Log("Done");
        }
        else
        {
            Debug.Log("Can´t purchase");
        }


        CheckUpgrade();
    }
}