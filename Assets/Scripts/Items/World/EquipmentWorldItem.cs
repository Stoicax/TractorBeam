using UnityEngine;

public class EquipmentWorldItem : MonoBehaviour, IInteractable
{
    [SerializeField] private EquipmentData itemData;

    public EquipmentData ItemData => itemData;

    public void Initialize(EquipmentData data)
    {
        itemData = data;
    }

    public void Interact(GameObject player)
    {
        if (player == null || itemData == null)
            return;

        var playerInventory =
            player.GetComponentInParent<PlayerInventory>();

        if (playerInventory == null)
            return;

        int remaining = playerInventory.Inventory.AddItem(itemData, 1);

        if (remaining == 0)
        {
            itemData = null;
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
    }
}