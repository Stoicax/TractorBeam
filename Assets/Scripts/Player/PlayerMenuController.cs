using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMenuController : MonoBehaviour
{
    [SerializeField] private InventoryMenu inventoryMenu;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private InventoryDragController dragController;

    [SerializeField] private SellingUI sellingUI;
    [SerializeField] private PlayerWallet playerWallet;

    [Header("Upgrades")]
    [SerializeField] private GameObject upgradeMenu;
    [SerializeField] private UpgradeUI upgradeUI;

    [Header("Navigation")]
    [SerializeField] private GameObject navigationMenu;
    [SerializeField] private NavigationUI navigationUI;

    private bool isMenuOpen;

    public bool IsMenuOpen => isMenuOpen;

    public void OpenMenu()
    {
        if (isMenuOpen)
            return;

        sellingUI.Unbind();
        sellingUI.gameObject.SetActive(false);

        inventoryMenu.gameObject.SetActive(true);
        inventoryMenu.OpenPlayerInventory();
        

        EnableMenu();
    }

    public void OpenExternalMenu(Inventory externalInventory)
    {
        if (isMenuOpen || externalInventory == null)
            return;

        inventoryMenu.gameObject.SetActive(true);
        inventoryMenu.OpenExternalInventory(externalInventory);
      

        EnableMenu();

    }

    private void EnableMenu()
    {
       
        isMenuOpen = true;
        playerInput.SwitchCurrentActionMap("UI");
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    public void CloseMenu()
    {
        if (!isMenuOpen)
            return;

        sellingUI.Unbind();
        sellingUI.gameObject.SetActive(false);


        inventoryMenu.CloseInventory();

        inventoryMenu.gameObject.SetActive(false);

        upgradeUI.Unbind();
        upgradeMenu.SetActive(false);

        isMenuOpen = false;

        navigationUI.Unbind();
        navigationMenu.SetActive(false);

        dragController.EndDrag();
        playerInput.SwitchCurrentActionMap("Player");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ToggleMenu()
    {
        if (isMenuOpen)
        {
           
            CloseMenu();
        }
        else
        {
           
            OpenMenu();
        }

    }

    public void OnToggleInventory(InputAction.CallbackContext context)
    {
        if (!isActiveAndEnabled) return;
        if (!context.performed)
            return;

        ToggleMenu();

       
    }

    public void OpenSellingMenu(SellingStation station)
    {
        if (station == null || IsMenuOpen)
            return;

        OpenExternalMenu(station.Inventory);

        sellingUI.gameObject.SetActive(true);

        sellingUI.Bind(station, playerWallet);

    }
    public void OpenUpgradeMenu(UpgradeStation station)
    {
        if(station == null ||station.UpgradeManager == null)
        {
            return;
        }

        CloseMenu();

        upgradeMenu.SetActive(true);

        upgradeUI.Bind(station.UpgradeManager, inventoryMenu.PlayerInventory, playerWallet);

        EnableMenu();

    }

    public void OpenNavigationMenu(NavigationTerminal terminal)
    {
        if(terminal == null || navigationMenu == null)
        {
            return;
        }

        CloseMenu();

        navigationMenu.SetActive(true);

        navigationUI.Bind(terminal.NavigationManager);

        EnableMenu();
    }


}