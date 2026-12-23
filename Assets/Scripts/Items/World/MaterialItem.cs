
using UnityEngine;

public class MaterialItem : MonoBehaviour,IInteractable,IHighlightable
{
    private MaterialsItemData itemData;
    [SerializeField]private int amount;
    private Outline outline;
    public void Initialize(MaterialsItemData data, int amount)
    {
        
            if (data == null)
            {
                Debug.LogError("Ckeck Data and Platform ");
                return;
            }


            itemData = data;
        this.amount = amount;
        
    }

    public void Interact(GameObject player)
    {
        if (player == null)
            return;

        var inventory = player.GetComponentInParent<PlayerInventory>();

        if (inventory == null)
            return;

        amount = inventory.Inventory.AddItem(itemData,amount);

        if(amount <= 0)
        {
            Destroy(gameObject);
        }
    }
    private void Awake()
    {
        outline = GetComponentInParent<Outline>();
    }

    private void Update()
    {

    }

    public void SetHighlighted(bool highlighted)
    {
        if (outline == null)
            return;

        outline.enabled = highlighted;
    }

}
