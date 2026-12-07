using Sirenix.OdinInspector;
using System;
using UnityEngine;

[Serializable]
public class MaterialDrop
{
    [SerializeField,MinValue(0)]
    private int minAmount = 0;
    public int MinAmount => minAmount;

    [SerializeField,MinValue(nameof(minAmount))]
    private int maxAmount = 5;
    public int MaxAmount => maxAmount;
    
    [SerializeField]private MaterialsItemData material;
    public MaterialsItemData Material => material;

    public void ValidateAmounts()
    {
        minAmount = Mathf.Max(0, minAmount);

        maxAmount = Mathf.Max(minAmount, maxAmount);
    }
    public int GetRandomAmount()
    {

        return UnityEngine.Random.Range(minAmount,maxAmount+1);

    }
}