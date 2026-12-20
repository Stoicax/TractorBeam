using System;
using System.Collections.Generic;
using UnityEngine;

public class GalacticMarket : MonoBehaviour
{
    [SerializeField] private int minimumPricePercent = 20;
    [SerializeField]private int saturationPerUnit = 1;
    private readonly Dictionary<SellableItemData, int> saturation = new();

    [SerializeField] private GalacticClock galacticClock;

    [SerializeField, Min(1)]
    private int dailyRecovery = 10;
    public event Action OnMarketChanged;

    public int GetSaturation(SellableItemData item)
    {
        if (item == null)
            return 0;

        if (saturation.TryGetValue(item, out int  satVa))
        {
            return satVa;
        }



        return 0;
    }

     public int GetSellPrice(SellableItemData item)
    {
        if (item == null || item.Value <= 0)
            return 0;

        var satu = GetSaturation(item);

        var percent = 100 - satu;

        percent = Mathf.Clamp(percent,minimumPricePercent,100);

        float multiplier = percent / 100f; 

       return Mathf.CeilToInt(item.Value * multiplier);



    }

    public void RegisterSale(SellableItemData item, int amount)
    {
        if (item == null || item.Value <=0 || amount <=0)
            return ;

        var satu = GetSaturation(item);
        var incre = amount * saturationPerUnit;
        var maxSatu = 100 - minimumPricePercent;

       
        var newSatu = Mathf.Clamp(Mathf.CeilToInt(satu + incre), 0, maxSatu);

        if (newSatu == satu)
            return;

        saturation[item] = newSatu;


        OnMarketChanged?.Invoke();
    }

    public void RecoverMarket()
    {
        Debug.Log("RecoverMarket called");
        if (saturation.Count <= 0)
            return;

        List<SellableItemData> items = new(saturation.Keys);

        foreach (var sellable in items)
        {
            var satu = GetSaturation(sellable);

            var newSatu = Mathf.Max(0,satu - dailyRecovery);

            if(newSatu == 0)
            {
                saturation.Remove(sellable);
            }
            else
            {
                saturation[sellable] = newSatu;
            }
        }
        OnMarketChanged?.Invoke();
    }

    private void OnEnable()
    {
        if (galacticClock != null)
            galacticClock.OnDayChanged += RecoverMarket;
    }

    private void OnDisable()
    {
        if (galacticClock != null)
            galacticClock.OnDayChanged -= RecoverMarket;
    }
}
