using UnityEngine;

public class InventoryMenu : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private InventoryUI playerInventoryUI;
    [SerializeField] private InventoryUI externalInventoryUI;
    [SerializeField] private GameObject externalInventoryPanel;

    public void OpenPlayerInventory()
    {
        playerInventoryUI.BindInventory(playerInventory.Inventory);
        CloseInventory();
    }

    public void OpenExternalInventory(Inventory externalInventory)
    {
        if (externalInventory == null)
            return;
        playerInventoryUI.BindInventory(playerInventory.Inventory);
        externalInventoryUI.BindInventory(externalInventory);
        externalInventoryPanel.SetActive(true);
    }

    public void CloseInventory()
    {
        externalInventoryUI.BindInventory(null);

        externalInventoryPanel.SetActive(false);
    }
}