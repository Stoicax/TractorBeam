using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryDragController : MonoBehaviour
{
    [SerializeField] private Image dragIcon;
    [SerializeField] private Transform dropPoint;
    [SerializeField] private float dropForce = 2f;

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

        if (data.Prefab == null || dropPoint == null)
            return;

        if (data is not MaterialsItemData && data is not EquipmentData)
            return;

        // El equipamiento no debe ser apilable.
        if (data is EquipmentData && amount != 1)
            return;

        var spawnedItem = Instantiate(
            data.Prefab,
            dropPoint.position,
            Quaternion.identity);

        bool initialized = false;

        if (data is MaterialsItemData materialData)
        {
            if (spawnedItem.TryGetComponent<MaterialItem>(out var material))
            {
                material.Initialize(materialData, amount);
                initialized = true;
            }
        }
        else if (data is EquipmentData equipmentData)
        {
            if (spawnedItem.TryGetComponent<EquipmentWorldItem>(out var equipment))
            {
                equipment.Initialize(equipmentData);
                initialized = true;
            }
        }

        if (!initialized)
        {
            Destroy(spawnedItem);
            Debug.LogWarning($"Invalid world prefab: {data.name}");
            return;
        }

        inventory.RemoveItemAt(slotIndex, amount);

        var rb = spawnedItem.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 direction = Random.insideUnitSphere;
            direction.y = Mathf.Abs(direction.y);

            rb.AddForce(direction * dropForce, ForceMode.Impulse);
        }
    }
}