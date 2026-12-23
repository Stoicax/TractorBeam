using System;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    private readonly Dictionary<UpgradeData, int> acquiredLevels = new();

    private UpgradeContext context;
    private PlayerWallet wallet;

    public event Action OnUpgradesChanged;

    [Header("Player References")]
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private PlayerWallet playerWallet;
    [SerializeField] private ToolStatsManager toolStatsManager;
    [SerializeField] private ToolUnlockManager toolUnlockManager;
    [SerializeField] private PlayerItemReceiver playerItemReceiver;
    [SerializeField] private ExtractionStatsManager extractionStatsManager;
    [SerializeField] private TractorBeamUnlockManager tractorBeamUnlockManager;
    private void Start()
    {
        if (playerInventory == null || playerWallet == null)
            return;

        Initialize(playerInventory.Inventory, playerWallet);
    }

    public void Initialize(Inventory playerInventory, PlayerWallet playerWallet)
    {
        context = new UpgradeContext(playerInventory, toolStatsManager, toolUnlockManager,playerItemReceiver,
            extractionStatsManager, tractorBeamUnlockManager);
        wallet = playerWallet;
    }

    public int GetCurrentLevel(UpgradeData upgrade)
    {
        if (upgrade == null)
            return 0;

        if (acquiredLevels.TryGetValue(upgrade, out int level))
        {
            return level;
        }

        return 0;
    }

    public UpgradeLevelData GetNextLevelData(UpgradeData upgrade)
    {

        if(upgrade == null)
        return null;

        int current = GetCurrentLevel(upgrade);

        return upgrade.GetLevelData(current + 1);

    }

    public bool IsMaxLevel(UpgradeData upgrade)
    {
        if (upgrade == null)
            return false;

        int current = GetCurrentLevel(upgrade);


        return current >= upgrade.MaxLevel;
    }


    private bool HasRequiredCredits(UpgradeLevelData levelData)
    {
        if(levelData == null || wallet == null)
        return false;

        return wallet.CanAfford(levelData.CreditCost);
    }

    private bool HasRequiredMaterials(UpgradeLevelData levelData)
    {
        if(levelData == null || context == null ||context.PlayerInventory == null)
        return false;


        Dictionary<ItemData, int> requis = new();


        foreach (var req in levelData.Requirements)
        {
            if (req == null ||
                  req.Item == null ||
                    req.Amount <= 0)
            {
                return false;
            }

            
            if( requis.TryGetValue(req.Item ,out int value)){

                requis[req.Item] = value + req.Amount;
            }
            else
            {
                requis.Add(req.Item, req.Amount);
            }
            

        }

        foreach (var item in requis)
        {
            if (context.PlayerInventory.GetItemAmount(item.Key) < item.Value)
                return false;


        }

        return true;
    }

    private bool HasRequiredPrerequisites(UpgradeLevelData levelData)
    {
        if (levelData == null)
            return false;

        foreach (var prere in levelData.Prerequisites)
        {
            if (prere == null ||
                  prere.Upgrade == null ||
                    prere.RequiredLevel < 1|| prere.RequiredLevel>prere.Upgrade.MaxLevel  )
            {
                return false;
            }


            int actualLvl = GetCurrentLevel(prere.Upgrade); 

            if(actualLvl < prere.RequiredLevel)
            {
                return false;
            }

        }


        return true;
    }

    private bool CanApplyEffects(UpgradeLevelData levelData)
    {
        if(levelData == null ||context == null)
        return false;

        foreach (var effect in levelData.Effects)
        {

            if (effect == null)
                return false;

            if (!effect.CanApply(context))
            {
                return false;
            }

        }

        return true;

    }

    public bool CanPurchase(UpgradeData upgrade)
    {
        if (upgrade == null)
            return false;

        if (IsMaxLevel(upgrade))
        {
            return false;
        }

        var next = GetNextLevelData(upgrade);
        if (next == null)
            return false;



        if (!HasRequiredCredits(next) ||
            !HasRequiredMaterials(next) ||
            !HasRequiredPrerequisites(next) ||
            !CanApplyEffects(next))
        {
            return false;
        }


        return true;
    }

    private void RefundPurchase(UpgradeLevelData level)
    {
        wallet.AddCredits(level.CreditCost);
        foreach (var req in level.Requirements)
        {
           
           var remaining = context.PlayerInventory.AddItem(req.Item, req.Amount);

            if(remaining > 0)
            {
                Debug.LogError($"Could not refund {remaining} units of {req.Item.name}");

            }
        }
       
    }

    public bool TryPurchase(UpgradeData upgrade)
    {

        if (!CanPurchase(upgrade))
        {
            return false;
        }

        var next = GetNextLevelData(upgrade);
        var current = GetCurrentLevel(upgrade);



        if (!wallet.TrySpendCredits(next.CreditCost))
        {
            return false;
        }



        foreach (var item in next.Requirements)
        {
            context.PlayerInventory.RemoveItem(item.Item, item.Amount);

        }

        foreach (var effect in next.Effects )
        {

            if (!effect.Apply(context))
            {
                RefundPurchase(next);
                return false;
            }
        }

        acquiredLevels[upgrade] = current + 1;

        OnUpgradesChanged?.Invoke();

        return true;
    }

}