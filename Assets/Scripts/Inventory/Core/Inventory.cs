using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


[Serializable]
public class Inventory
{
    [SerializeField] private int capacity = 10;
    [SerializeField] private List<InventorySlot> slots = new();
    [SerializeField] private bool equipmentOnly;


    public event Action OnInventoryChanged;
    public int Capacity => capacity;
    public IReadOnlyList<InventorySlot> Slots => slots;



    public void Initialize()
    {
        if (slots.Count >= capacity)
            return;

        for (int i = slots.Count; i < capacity; i++)
        {
            slots.Add(new InventorySlot());
        }

        OnInventoryChanged?.Invoke();
    }


    public void IncreaseCapacity(int amount)
    {
        if(amount <= 0)
        {
            return;
        }

        capacity += amount;
        Initialize();
    }

    public bool TransferItem(int fromIndex, Inventory targetInventory, int toIndex)
    {
        if (targetInventory == null)
            return false;

        if (fromIndex < 0 || fromIndex >= Slots.Count ||
            toIndex < 0 || toIndex >= targetInventory.Slots.Count)
            return false;

        var from = slots[fromIndex];
        var to = targetInventory.slots[toIndex];

        if (from.IsEmpty || from == to)
            return false;

        bool sameInventory = this == targetInventory;

        if (!targetInventory.CanAcceptItem(from.ItemData, !sameInventory))
            return false;

        if (!to.IsEmpty && to.ItemData != from.ItemData)
        {
            if (!CanAcceptItem(to.ItemData, !sameInventory))
                return false;
        }

        if (to.IsEmpty)
        {
            to.AddItem(from.ItemData, from.CurrentAmount);
            from.RemoveItem(from.CurrentAmount);
        }
        else if (to.ItemData == from.ItemData)
        {
            var remaining = to.AddItem(from.ItemData, from.CurrentAmount);
            var toRemove = from.CurrentAmount - remaining;

            if (toRemove <= 0)
                return false;

            from.RemoveItem(toRemove);
        }
        else
        {
            var tempData = from.ItemData;
            var tempAmount = from.CurrentAmount;

            from.Clear();
            from.AddItem(to.ItemData, to.CurrentAmount);

            to.Clear();
            to.AddItem(tempData, tempAmount);
        }

        OnInventoryChanged?.Invoke();

        if (this != targetInventory)
            targetInventory.OnInventoryChanged?.Invoke();

        return true;
    }

    public int AddItem(ItemData data, int amount)
    {
        if (amount <= 0)
            return 0;

        if (!CanAcceptItem(data))
            return amount;

        if (equipmentOnly)
        {
            var emptySlot = slots.Find(slot => slot.IsEmpty);

            if (emptySlot == null)
                return amount;

            int remaining = emptySlot.AddItem(data, 1);

            if (remaining == 0)
                OnInventoryChanged?.Invoke();

            return amount - (1 - remaining);
        }

        int remainingAmount = amount;

        foreach (var slot in slots)
        {
            if (slot.IsEmpty)
                continue;

            remainingAmount = slot.AddItem(data, remainingAmount);

            if (remainingAmount <= 0)
            {
                OnInventoryChanged?.Invoke();
                return 0;
            }
        }

        foreach (var slot in slots)
        {
            if (!slot.IsEmpty)
                continue;

            remainingAmount = slot.AddItem(data, remainingAmount);

            if (remainingAmount <= 0)
            {
                OnInventoryChanged?.Invoke();
                return 0;
            }
        }

        if (remainingAmount < amount)
            OnInventoryChanged?.Invoke();

        return remainingAmount;
    }
    public int RemoveItemAt(int slotIndex, int amount)
    {
        if(amount <= 0)
        {
            return 0;
        }

        if(slotIndex < 0 || slotIndex >= slots.Count)
        {
            return amount;


        }

        var resto = slots[slotIndex].RemoveItem(amount);
        
        if(resto < amount)
            OnInventoryChanged?.Invoke();

        return resto;
    }

    public bool CanAcceptItem(ItemData data, bool checkDuplicate = true)
    {
     
        if (data == null)
            return false;

        if (equipmentOnly)
        {
            if (data is not EquipmentData)
                return false;

            if (checkDuplicate && GetItemAmount(data) > 0)
                return false;
        }

        return true;

    }

    public int RemoveItem(ItemData data, int amount)
    {
        if(amount <= 0)
        {
            return 0;
        }

        if(data == null)
        {
            return amount;
        }

        int remainingAmount = amount;


        foreach (var slot in slots)
        {
            if (slot.IsEmpty || slot.ItemData != data)
            {
                continue;
            }

            remainingAmount = slot.RemoveItem(remainingAmount);

            if (remainingAmount <= 0)
            {
                OnInventoryChanged?.Invoke();
                return 0;
            }


        }
        if(remainingAmount <amount)
        OnInventoryChanged?.Invoke();

        return remainingAmount;
    }

    public bool SplitStack(int fromIndex, int toIndex, int amount)
    {
        if (fromIndex < 0 || fromIndex >= Slots.Count || toIndex < 0 || toIndex >= Slots.Count)
            return false;


        var from = slots[fromIndex];
        var to = slots[toIndex];

        if (from.IsEmpty || !to.IsEmpty)
            return false;

        if (amount <= 0 || amount >= from.CurrentAmount){
            return false;
        }

        to.AddItem(from.ItemData, amount);

        from.RemoveItem(amount);

        OnInventoryChanged?.Invoke();

        return true;
    }

    public bool SplitStack(int fromIndex, int amount)
    {


        int emptyIndex = slots.FindIndex(slot => slot.IsEmpty);


        if (emptyIndex == -1)
            return false;


        return SplitStack(fromIndex, emptyIndex, amount);


    }

    public bool QuickTransfer(int fromIndex, Inventory targetInventory, int amount)
    {
        if (targetInventory == null || targetInventory == this)
            return false;


        if (fromIndex < 0 || fromIndex >= Slots.Count )
            return false;


        var from = slots[fromIndex];

        if(from == null || from.IsEmpty || amount <=0)
        {
            return false;
        }

        amount = Mathf.Min(from.CurrentAmount, amount);

        var remaining = targetInventory.AddItem(from.ItemData, amount);

        if(remaining == amount)
        {
            return false;
        }

        RemoveItemAt(fromIndex, amount - remaining);

        return true;
    }

  
    public bool TransferAllOfType(ItemData data, Inventory targetInventory)
    {
        if (data == null || targetInventory == null || targetInventory == this)
            return false;

        var total = GetItemAmount(data);

        if (total == 0)
            return false;


        var remaining = targetInventory.AddItem(data, total);

        if (remaining == total)
        {
            return false;
        }

        RemoveItem(data, total - remaining);
       
        return true;
    }


    public int GetIndex(InventorySlot slot)
    {
        if (slot == null)
            return -1;


        return slots.FindIndex(indexSlot => indexSlot == slot); 

    }

    public bool MoveItem(int fromIndex, int toIndex)
    {
        return TransferItem(fromIndex, this, toIndex);
    }

    public int GetItemAmount(ItemData data)
    {

        if (data == null)
            return 0;

      

        return slots.Where(x => x.ItemData == data && !x.IsEmpty).Sum(x=> x.CurrentAmount);
    }
    public int GetAvailableCapacity(ItemData item)
    {

        if (!CanAcceptItem(item))
        {
            return 0;
        }

        var availableCapacity = 0;

       

        foreach (var slot in Slots)
        {
            if (slot.IsEmpty)
            {
                availableCapacity += item.MaxStack;

                continue;
            }
            else if (slot.ItemData == item)
            {
                availableCapacity = availableCapacity + (item.MaxStack - slot.CurrentAmount);

            }

        }
        if (equipmentOnly)
        {
            return Mathf.Min(availableCapacity, 1);
        }

        return availableCapacity;
    }
}