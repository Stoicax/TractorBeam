using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryDragController : MonoBehaviour
{
    [SerializeField] private Image dragIcon;
    [SerializeField] private PlayerItemDropper playerItemDropper;

    private InventoryUI sourceInventory;
    private int sourceIndex = -1;
    private bool isDragging;

    public bool IsDragging => isDragging;

    public void BeginDrag(InventoryUI inventoryUI, int slotIndex)
    {
        if (isDragging)
            return;

        if (inventoryUI == null || slotIndex < 0 || slotIndex >= inventoryUI.SlotViews.Count || inventoryUI.Inventory == null)
            return;

        var slot = inventoryUI.SlotViews[slotIndex];

        if (slot == null || slot.Slot == null || slot.Slot.IsEmpty)
            return;
        sourceInventory = inventoryUI;
        sourceIndex = slotIndex;

        dragIcon.sprite = slot.Slot.ItemData.Icon;
        dragIcon.gameObject.SetActive(true);
        slot.SetDraggingVisual(true);
        isDragging = true;

    }

    public void UpdateDrag(Vector2 screenPosition)
    {
        if (!isDragging)
            return;

       

        dragIcon.rectTransform.position = screenPosition;

    }

    public void EndDrag()
    {
        dragIcon.gameObject.SetActive(false);
        dragIcon.sprite = null;

        if(sourceInventory != null && sourceIndex != -1)
        {
            var slot = sourceInventory.SlotViews[sourceIndex];

            if(slot !=null)
            slot.SetDraggingVisual(false);
        }
       
          
      

        sourceIndex = -1;
        sourceInventory = null;
        isDragging = false;


    }

   
       public void Drop(InventoryUI targetInventory, int targetIndex)
    {
        if (!isDragging)
            return;

        if (sourceInventory == null || targetInventory == null ||
            sourceInventory.Inventory == null ||
            targetInventory.Inventory == null)
        {


            EndDrag();
            return;
        }

        bool result = sourceInventory.Inventory.TransferItem(
            sourceIndex,
            targetInventory.Inventory,
            targetIndex);

        EndDrag();
    }


    public void FinishDrag(bool outsideInventory)
    {
        if (!isDragging)
            return;

        if (outsideInventory && sourceInventory != null)
        {
            DropToWorld(sourceInventory.Inventory, sourceIndex);
        }

        EndDrag();
    }

    public void DropToWorld(Inventory inventory, int slotIndex)
    {
        if (inventory == null || slotIndex < 0 ||
            slotIndex >= inventory.Slots.Count)
            return;

        var slot = inventory.Slots[slotIndex];

        if (slot == null || slot.IsEmpty)
            return;

        var data = slot.ItemData;
        int amount = slot.CurrentAmount;

        int remaining = playerItemDropper.DropItem(data, amount);
        int droppedAmount = amount - remaining;

        if (droppedAmount > 0)
        {
            inventory.RemoveItemAt(slotIndex, droppedAmount);
        }

    }
}