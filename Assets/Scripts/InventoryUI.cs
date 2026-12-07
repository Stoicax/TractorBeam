using System.Collections.Generic;
using UnityEngine;


public class InventoryUI : MonoBehaviour
{
    [SerializeField] private PlayerInventory playerInventory;
    [SerializeField] private Transform slotContainer;
    [SerializeField] private InventorySlotUI slotPrefab;

    private List<InventorySlotUI> slotViews = new();

    public IReadOnlyList<InventorySlotUI> SlotViews => slotViews;


    private void Start()
    {
        GenerateSlots();
    }
    private void GenerateSlots()
    {
        var inventory = playerInventory.Inventory;

        for (int i = slotViews.Count; i < inventory.Slots.Count; i++)
        {
            var slot = Instantiate(slotPrefab,slotContainer);

            slot.Initialize(inventory.Slots[i]);

            slotViews.Add(slot);



        }


    }


    public void Refresh()
    {
        
            GenerateSlots();
        

        foreach(var slot in SlotViews)
        {
            slot.Refresh();
        }

    }



    private void OnEnable()
    {
        playerInventory.Inventory.OnInventoryChanged += Refresh;
        Refresh();
    }


    private void OnDisable()
    {
        playerInventory.Inventory.OnInventoryChanged -= Refresh;
    }
}
