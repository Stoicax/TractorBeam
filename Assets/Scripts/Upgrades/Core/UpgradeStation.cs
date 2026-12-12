using UnityEngine;

public class UpgradeStation : MonoBehaviour, IInteractable
{
    [SerializeField] private UpgradeManager upgradeManager;

    public UpgradeManager UpgradeManager => upgradeManager;

    public void Interact(GameObject player)
    {
        if (player == null || upgradeManager == null)
            return;


        var pMC = player.GetComponentInParent<PlayerMenuController>();

        if (pMC == null)
            return;

        pMC.OpenUpgradeMenu(this);

    }
}