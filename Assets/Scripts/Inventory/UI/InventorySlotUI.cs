using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
public class InventorySlotUI : MonoBehaviour ,IBeginDragHandler,
    IDragHandler,
    IEndDragHandler,
    IDropHandler, 
    IPointerClickHandler, 
    IPointerEnterHandler,
    IPointerExitHandler
{
    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image itemIconImage;
    [SerializeField] private TextMeshProUGUI amountText;
    [SerializeField] private GameObject activeHighlight;
    [SerializeField] private ItemTooltipUI tooltipUI;


    private InventoryUI ownerInventory;
    private InventoryDragController dragController;
    private int slotIndex;

    private bool isHovered;

    private InventorySlot slot;

    public InventorySlot Slot => slot;

    private void Awake()
    {
        tooltipUI = FindAnyObjectByType<ItemTooltipUI>();
    }
    public void Initialize(
      InventorySlot slot,
      InventoryUI ownerInventory,
      InventoryDragController dragController,
      int slotIndex)
    {
        if (slot == null)
            return;

        this.slot = slot;
        this.ownerInventory = ownerInventory;
        this.dragController = dragController;
        this.slotIndex = slotIndex;

        Refresh();
    }
    public void SetActiveVisual(bool active)
    {
        if (activeHighlight != null)
            activeHighlight.SetActive(active);
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        dragController.BeginDrag(ownerInventory, slotIndex);
        dragController.UpdateDrag(eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        dragController.UpdateDrag(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {

        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        if (!dragController.IsDragging)
            return;

        var target = eventData.pointerCurrentRaycast.gameObject;

        bool outsideInventory = target == null ||
            target.GetComponentInParent<InventoryUI>() == null;

        dragController.FinishDrag(outsideInventory);
    
}
    public void SetDraggingVisual(bool isDragging)
    {
        var imageColor = itemIconImage.color;

        if (isDragging)
        {
            imageColor.a = 0.35f;
        }
        else
        {
            imageColor.a = 1f;
        }
        itemIconImage.color = imageColor;

    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        dragController.Drop(ownerInventory, slotIndex);
    }

    public void OnPointerClick(PointerEventData eventData)
    {

        if (slot == null || slot.IsEmpty)
            return;


        if (eventData.button == PointerEventData.InputButton.Right)
        {

            var half = slot.CurrentAmount / 2;

            ownerInventory.Inventory.SplitStack(slotIndex, half);
        }


        if (eventData.button == PointerEventData.InputButton.Left)
        {

            if (Keyboard.current == null)
                return;

            var otherInve =  ownerInventory.GetOtherInventory();

            if (otherInve == null)
                return;

            if (Keyboard.current.altKey.isPressed)
            {
                ownerInventory.Inventory.TransferAllOfType(slot.ItemData,otherInve);
            } 
            else if (Keyboard.current.ctrlKey.isPressed)
            {
                ownerInventory.Inventory.QuickTransfer(slotIndex,otherInve,1);
            }
            else if (Keyboard.current.shiftKey.isPressed)
            {
                ownerInventory.Inventory.QuickTransfer(slotIndex, otherInve, slot.CurrentAmount);
            }

        }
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

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;
        if (tooltipUI == null || slot == null|| dragController.IsDragging)
            return;

        tooltipUI.Show(slot.ItemData);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        if(tooltipUI !=null)
        tooltipUI.Hide();
      
    }


    private void Update()
    {
      
        if (!isHovered)
            return;

        if (slot == null || slot.IsEmpty)
            return;

        if (dragController.IsDragging)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            dragController.DropToWorld(ownerInventory.Inventory, slotIndex);
        }

    }

    private void OnDisable()
    {
        isHovered = false;
    }
}