using UnityEngine;

public class SellableItemData : ItemData
{
    [SerializeField, Min(0)]  private int value;
    public int Value => value;
}
