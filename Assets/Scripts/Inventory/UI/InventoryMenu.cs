using UnityEngine;

public class InventoryMenu : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    public Inventory PlayerInventory => playerInventory.Inventory;
    [SerializeField] private InventoryUI playerInventoryUI;
    [SerializeField] private InventoryUI externalInventoryUI;
    [SerializeField] private GameObject externalInventoryPanel;
    [SerializeField] private PlayerEquipment playerEquipment;
    [SerializeField] private InventoryUI equipmentInventoryUI;
    [SerializeField] private GameObject HUD;


    public void OpenPlayerInventory()
    {
        playerInventoryUI.BindInventory(playerInventory.Inventory);
        equipmentInventoryUI.BindInventory(playerEquipment.Inventory);
        CloseInventory();
    }

    public void OpenExternalInventory(Inventory externalInventory)
    {
        if (externalInventory == null)
            return;
        playerInventoryUI.BindInventory(playerInventory.Inventory);
        externalInventoryUI.BindInventory(externalInventory);
        equipmentInventoryUI.BindInventory(playerEquipment.Inventory);
        externalInventoryPanel.SetActive(true);
    }

    public void CloseInventory()
    {
        externalInventoryUI.BindInventory(null);

        externalInventoryPanel.SetActive(false);


    }

    public Inventory GetOtherInventory(Inventory sourceInventory)
    {
        if (sourceInventory == null)
            return null;

        if (sourceInventory == playerEquipment.Inventory)
            return playerInventory.Inventory;

        if (!externalInventoryPanel.activeInHierarchy)
            return null;

        if (sourceInventory == playerInventory.Inventory)
            return externalInventoryUI.Inventory;

        if (sourceInventory == externalInventoryUI.Inventory)
            return playerInventory.Inventory;

        return null;
    }

    public void SetHUDVisble(bool visible)
    {
        HUD.SetActive(visible);
    }
    public void SetExternalInventoryVisible(bool visible)
    {
        externalInventoryPanel.SetActive(visible);
    }
}