using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeRequirementUI : MonoBehaviour
{
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text amountText;

    [Header("Colors")]
    [SerializeField] private Color availableColor = Color.green;
    [SerializeField] private Color unavailableColor = Color.red;

    private ItemData item;
    private int requiredAmount;
    private Inventory inventory;

    public void Bind(ItemData item, int amount, Inventory inventory)
    {
        if (item == null || inventory == null || amount <=0)
            return;


        this.item = item;
        requiredAmount = amount;
        this.inventory = inventory;

        itemIcon.sprite = item.Icon;

        Refresh();
    }

    public void Refresh()
    {

        if (item == null || inventory == null )
            return;

        int current = inventory.GetItemAmount(item);

        amountText.text = $"{current}/{requiredAmount}";


        if (current >= requiredAmount)
        {
            amountText.color = availableColor;
        }
        else
        {
            amountText.color = unavailableColor;
        }

    }
}