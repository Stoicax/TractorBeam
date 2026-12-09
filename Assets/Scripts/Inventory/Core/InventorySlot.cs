using UnityEngine;

using System;



[Serializable]
public class InventorySlot
{
    [SerializeField] private ItemData itemData;
    [SerializeField] private int currentAmount;

    public ItemData ItemData => itemData;
    public int CurrentAmount => currentAmount;



    public bool IsEmpty => itemData == null || currentAmount <= 0;

    public bool IsFull => itemData != null && currentAmount >= itemData.MaxStack;

    public int AvailableSpace => itemData == null ? 0 : Mathf.Max(0, itemData.MaxStack - currentAmount);




    public bool CanAdd(ItemData data)
    {
        return data != null && (IsEmpty || (!IsFull && itemData == data));
    }

    public int AddItem(ItemData data, int amount)
    {
        if ( amount <= 0)
            return 0;

        if (!CanAdd(data))
        {
            return amount;
        }

        if(IsEmpty)
        {
            itemData = data;
            currentAmount = 0;
        }


        int amountToAdd = Mathf.Min(amount, AvailableSpace);

        currentAmount += amountToAdd;

        return amount-amountToAdd;
     
    }

    public int RemoveItem(int amount)
    {


        if (amount <= 0)
            return 0;

        if (IsEmpty)
            return amount;

        int amountToRemove = Mathf.Min(currentAmount, amount);

        currentAmount -= amountToRemove;

        if(currentAmount <= 0)
        {
            Clear();

        }

        return amount-amountToRemove;
    }

    public void Clear()
    {
        itemData = null;
        currentAmount = 0;
    }

}
