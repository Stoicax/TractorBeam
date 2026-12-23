using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerMenuController : MonoBehaviour
{
    [SerializeField] private InventoryMenu inventoryMenu;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private InventoryDragController dragController;
    [SerializeField] private ItemTooltipUI tooltipUI;

    [SerializeField] private SellingUI sellingUI;
    [SerializeField] private PlayerWallet playerWallet;

    [Header("Upgrades")]
    [SerializeField] private GameObject upgradeMenu;
    [SerializeField] private UpgradeUI upgradeUI;

    [Header("Navigation")]
    [SerializeField] private GameObject navigationMenu;
    [SerializeField] private NavigationUI navigationUI;

    [Header("Trade")]
    [SerializeField] private GameObject tradeTabs;
    [SerializeField] private Button sellTabButton;
    [SerializeField] private Button buyTabButton;
    [SerializeField] private ShopUI shopUI;
    [SerializeField] private PlayerItemReceiver itemReceiver;

    private SellingStation currentSellingStation;

    private bool isMenuOpen;

    public bool IsMenuOpen => isMenuOpen;

    private void Awake()
    {
        sellTabButton.onClick.AddListener(ShowSellTab);
        buyTabButton.onClick.AddListener(ShowBuyTab);
    }

    private void OnDestroy()
    {
        sellTabButton.onClick.RemoveListener(ShowSellTab);
        buyTabButton.onClick.RemoveListener(ShowBuyTab);
    }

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
        inventoryMenu.SetHUDVisble(false);
        playerInput.SwitchCurrentActionMap("UI");
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }

    public void CloseMenu()
    {
        if (!isMenuOpen)
            return;

        shopUI.Unbind();
        shopUI.gameObject.SetActive(false);

        tradeTabs.SetActive(false);

        currentSellingStation = null;

        sellingUI.Unbind();
        sellingUI.gameObject.SetActive(false);


        inventoryMenu.CloseInventory();

        inventoryMenu.gameObject.SetActive(false);

        upgradeUI.Unbind();
        upgradeMenu.SetActive(false);

        isMenuOpen = false;

        navigationUI.Unbind();
        navigationMenu.SetActive(false);

        inventoryMenu.SetHUDVisble(true);
        tooltipUI?.Hide();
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

        currentSellingStation = station;

        OpenExternalMenu(station.Inventory);

        tradeTabs.SetActive(true);

        buyTabButton.interactable = currentSellingStation.CanTrade();

        ShowSellTab();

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

    private void ShowSellTab()
    {
        if (currentSellingStation == null)
            return;

        dragController.EndDrag();

        shopUI.Unbind();
        shopUI.gameObject.SetActive(false);

        inventoryMenu.SetExternalInventoryVisible(true);

        sellingUI.gameObject.SetActive(true);
        sellingUI.Bind(currentSellingStation,playerWallet);
        tooltipUI?.Hide();
    }


    private void ShowBuyTab()
    {
        if (currentSellingStation == null)
            return;
        if (!currentSellingStation.CanTrade())
        {
            return;
        }

        dragController.EndDrag();

        sellingUI.Unbind();
        sellingUI.gameObject.SetActive(false);

        inventoryMenu.SetExternalInventoryVisible(false);

        shopUI.gameObject.SetActive(true);
        shopUI.Bind(currentSellingStation, playerWallet,itemReceiver,inventoryMenu.PlayerInventory);
        tooltipUI?.Hide();
    }
}