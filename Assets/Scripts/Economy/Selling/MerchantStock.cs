using System.Collections.Generic;
using UnityEngine;

public class MerchantStock
{
    private readonly List<MerchantOffer> offers = new();

    public IReadOnlyList<MerchantOffer> Offers => offers;



    public void GenerateOffers( IReadOnlyList<ShopProductData> catalog, int maxOffers)
    {
        if (catalog == null || maxOffers <= 0)
            return;

        offers.Clear();

        List<ShopProductData> tempOffersList = new();

        foreach (var item in catalog)
        {

            if (item == null || item.Item == null || item.BuyPrice <= 0 || item.MinStock < 1 || item.MaxStock < item.MinStock)
                continue;

            tempOffersList.Add(item);

        }

        var maxOff = Mathf.Min(maxOffers, tempOffersList.Count);



        for (int i = 0; i < maxOff; i++)
        {
            int rand = Random.Range(0,tempOffersList.Count);

            var product = tempOffersList[rand];

            var stockToAdd = Random.Range(product.MinStock, product.MaxStock + 1);

            var merchant = new MerchantOffer(product,stockToAdd);

            offers.Add(merchant);

            tempOffersList.RemoveAt(rand);
        }


    }
    public bool ContainsOffer(MerchantOffer offer)
    {
        return offer != null && offers.Contains(offer);
    }

}