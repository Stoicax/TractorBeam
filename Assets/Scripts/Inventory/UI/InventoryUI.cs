using System.Collections.Generic;
using UnityEngine;


public class InventoryUI : MonoBehaviour
{
    private Inventory inventory;

    public Inventory Inventory => inventory;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private InventorySlotUI slotPrefab;
    [SerializeField] private InventoryDragController dragController;
    [SerializeField] private InventoryMenu inventoryMenu;
    [SerializeField] private PlayerEquipment playerEquipment;
    private List<InventorySlotUI> slotViews = new();

    public IReadOnlyList<InventorySlotUI> SlotViews => slotViews;


  
    private void GenerateSlots()
    {
       

        for (int i = slotViews.Count; i < inventory.Slots.Count; i++)
        {
            var slot = Instantiate(slotPrefab,slotContainer);

            slot.Initialize(inventory.Slots[i], this, dragController, i);

            slotViews.Add(slot);



        }


    }
public void Refresh()
{
    if (inventory == null)
        return;

    GenerateSlots();

    foreach (var slot in slotViews)
    {
        slot.Refresh();
    }

    RefreshActiveSlot();
}

private void OnEnable()
{
    if (playerEquipment != null)
    {
        playerEquipment.OnActiveEquipmentChanged += RefreshActiveSlot;
    }

    if (inventory != null)
    {
        inventory.OnInventoryChanged += Refresh;
        Refresh();
    }
}

private void OnDisable()
{
    if (playerEquipment != null)
    {
        playerEquipment.OnActiveEquipmentChanged -= RefreshActiveSlot;
    }

    if (inventory != null)
    {
        inventory.OnInventoryChanged -= Refresh;
    }
}

    private void RefreshActiveSlot()
    {
        bool isEquipmentInventory =
            playerEquipment != null &&
            inventory == playerEquipment.Inventory;

        for (int i = 0; i < slotViews.Count; i++)
        {
            bool isActive = isEquipmentInventory &&
                            i == playerEquipment.ActiveIndex;

            slotViews[i].SetActiveVisual(isActive);
        }
    }
  
    public Inventory GetOtherInventory()
    {
        return inventoryMenu.GetOtherInventory(inventory);
    }
    public void BindInventory(Inventory newInventory)
    {
        if (inventory == newInventory)
            return;

        if (inventory != null)
        {
            Inventory.OnInventoryChanged -= Refresh;
        }
           
       
        foreach(var slot in slotViews)
        {
            Destroy(slot.gameObject);
        }

        slotViews.Clear();

        inventory = newInventory;

        if(inventory!=null && isActiveAndEnabled)
        {
            Inventory.OnInventoryChanged += Refresh;

            Refresh();
        }
      

    }

   
}
