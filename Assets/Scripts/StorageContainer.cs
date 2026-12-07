using UnityEngine;

public class StorageContainer : MonoBehaviour, IInteractable
{
    [SerializeField] private Inventory inventory = new();

    public Inventory Inventory => inventory;

    private void Awake()
    {
        inventory.Initialize();
    }

    public void Interact(GameObject player)
    {
        if(player == null)
        {
            return;
        }

        var menuController = player.gameObject.GetComponentInParent<PlayerMenuController>();

        if (menuController == null)
            return;


        menuController.OpenExternalMenu(inventory);


    }




}