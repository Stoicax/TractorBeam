using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image itemIconImage;
    [SerializeField] private TextMeshProUGUI amountText;

    private InventorySlot slot;

    public InventorySlot Slot => slot;

    public void Initialize(InventorySlot slot)
    {
        if (slot == null)
            return;
        this.slot = slot;

       

        Refresh();
       

    }

    public void Refresh()
    {
        if(Slot == null || slot.IsEmpty)
        {
            itemIconImage.enabled = false;
            amountText.text = "";
            return;
        }



        itemIconImage.enabled = true;
        itemIconImage.sprite = slot.ItemData.Icon;
        amountText.text = slot.CurrentAmount.ToString();

    }

}