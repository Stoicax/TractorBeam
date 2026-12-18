using UnityEngine;

[CreateAssetMenu(menuName = "Shop/Product")]
public class ShopProductData : ScriptableObject
{
    [SerializeField] private ItemData item;
    [SerializeField, Min(1)] private int buyPrice = 10;
    [SerializeField, Min(1)] private int minStock = 1;
    [SerializeField, Min(1)] private int maxStock = 10;

    public ItemData Item => item;
    public int BuyPrice => buyPrice;
    public int MinStock => minStock;
    public int MaxStock => maxStock;
}