using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMenuController : MonoBehaviour
{
    [SerializeField] private InventoryMenu inventoryMenu;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private InventoryDragController dragController;

    [SerializeField] private SellingUI sellingUI;
    [SerializeField] private PlayerWallet playerWallet;

    private bool isMenuOpen;

    public bool IsMenuOpen => isMenuOpen;

    public void OpenMenu()
    {
        if (isMenuOpen)
            return;

        sellingUI.Unbind();
        sellingUI.gameObject.SetActive(false);

        inventoryMenu.OpenPlayerInventory();

        EnableMenu();
    }

    public void OpenExternalMenu(Inventory externalInventory)
    {
        if (isMenuOpen || externalInventory == null)
            return;


        inventoryMenu.OpenExternalInventory(externalInventory);

        EnableMenu();

    }

    private void EnableMenu()
    {
        inventoryMenu.gameObject.SetActive(true);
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
        isMenuOpen = false;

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
        if (station == null)
            return;

        OpenExternalMenu(station.Inventory);

        sellingUI.gameObject.SetActive(true);

        sellingUI.Bind(station, playerWallet);

    }

}