using System.Collections.Generic;
using UnityEngine;


public class InventoryUI : MonoBehaviour
{
    private Inventory inventory;

    public Inventory Inventory => inventory;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private InventorySlotUI slotPrefab;

    private List<InventorySlotUI> slotViews = new();

    public IReadOnlyList<InventorySlotUI> SlotViews => slotViews;


  
    private void GenerateSlots()
    {
       

        for (int i = slotViews.Count; i < inventory.Slots.Count; i++)
        {
            var slot = Instantiate(slotPrefab,slotContainer);

            slot.Initialize(inventory.Slots[i]);

            slotViews.Add(slot);



        }


    }

    public void Refresh()
    {
        if (inventory == null)
            return;

        GenerateSlots();
        

        foreach(var slot in SlotViews)
        {
            slot.Refresh();
        }

    }


    private void OnEnable()
    {
        if(inventory != null)
        {
            Inventory.OnInventoryChanged += Refresh;
            Refresh();
        }
       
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

    private void OnDisable()
    {
        if (inventory != null)
        {
            Inventory.OnInventoryChanged -= Refresh;
        }
    }
}
