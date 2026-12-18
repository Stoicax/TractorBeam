using UnityEngine;

public class MerchantOffer
{
    private readonly ShopProductData product;
    private int currentStock;

    public ShopProductData Product => product;
    public int CurrentStock => currentStock;

    public MerchantOffer(ShopProductData product, int initialStock)
    {
        this.product = product;
        currentStock = Mathf.Max(0, initialStock);

    }


    public bool HasStock(int amount)
    {
        if (amount <= 0)
            return false;

        return currentStock >= amount;
    }

    public bool TryRemoveStock(int amount)
    {
        if (!HasStock(amount))
            return false;

        currentStock -= amount;

        return true;
    }

    public void RestoreStock(int amount)
    {
        if (amount <= 0)
            return ;

        currentStock += amount;

    }

}