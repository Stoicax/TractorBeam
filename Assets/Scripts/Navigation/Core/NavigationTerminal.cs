using UnityEngine;

public class NavigationTerminal : MonoBehaviour, IInteractable
{
    [SerializeField] private NavigationManager navigationManager;

    public NavigationManager NavigationManager => navigationManager;


    public void Interact(GameObject player)
    {
        if(player == null || navigationManager == null)
        {
            Debug.Log(player);
            return;
        }

        var menu = player.GetComponentInParent<PlayerMenuController>();

        if (menu == null)
            return;

       menu.OpenNavigationMenu(this);

    }

}