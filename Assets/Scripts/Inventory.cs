using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class Inventory
{
    [SerializeField] private int capacity = 10;
    [SerializeField] private List<InventorySlot> slots = new();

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



    public int AddItem(ItemData data, int amount)
    {
        if(amount <= 0)
        {
            return 0;
        }

        if(data == null )
        {
            return amount;
        }

        int remainingAmount = amount;

        foreach(var slot in slots)
        {
            if (slot.IsEmpty)
            {
                continue;
            }

                remainingAmount = slot.AddItem(data, remainingAmount);

                if (remainingAmount <= 0)
            {
                 OnInventoryChanged?.Invoke();
                    return 0;
                }
            
        }


            foreach(var slot in slots)
            {
                if (!slot.IsEmpty)
                {
                    continue;
                }

                remainingAmount = slot.AddItem(data, remainingAmount);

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


    public bool MoveItem(int fromIndex, int toIndex)
    {
        if (fromIndex < 0 || toIndex < 0 || fromIndex >= slots.Count || toIndex >= slots.Count)
            return false;
        if (fromIndex == toIndex)
            return false;

        var from = slots[fromIndex];
        var to = slots[toIndex];

        if (from.IsEmpty)
            return false;

        if (to.IsEmpty)
        {
            
            to.AddItem(from.ItemData, from.CurrentAmount);
            from.RemoveItem(from.CurrentAmount);
            OnInventoryChanged?.Invoke();
            return true;
            
        }


        if(to.ItemData == from.ItemData)
        {
          var resto = to.AddItem(from.ItemData, from.CurrentAmount);
            var toRemove = from.CurrentAmount - resto;
            if(toRemove <= 0)
            {
                return false;
            }

            from.RemoveItem(toRemove);

            OnInventoryChanged?.Invoke();
            return true;
        }
        else
        {

            var tempData = from.ItemData;
            var tempAmount = from.CurrentAmount;
            from.Clear();
            from.AddItem(to.ItemData, to.CurrentAmount);
            to.Clear();
            to.AddItem(tempData, tempAmount);


            OnInventoryChanged?.Invoke();
            return true;
        }

    }

    public int GetItemAmount(ItemData data)
    {

        if (data == null)
            return 0;

      

        return slots.Where(x => x.ItemData == data && !x.IsEmpty).Sum(x=> x.CurrentAmount);
    }

}