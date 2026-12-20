using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SalvageReserve
{
    private readonly Dictionary<ScrapItemData, int> availableScrap = new();
    public bool IsDepleted => GetTotalAmount() <= 0;

    public void AddScrap(ScrapItemData scrap, int amount)
    {
        if (scrap == null || amount <= 0)
            return;

      
           availableScrap[scrap] = GetScrapAmount(scrap) + amount;
        
      
    }

    public int GetScrapAmount(ScrapItemData scrap)
    {
        if (scrap == null )
            return 0;



        if (availableScrap.TryGetValue(scrap, out int currentAmount))
        {
            return currentAmount;
        }

        return 0;
    }

    public int GetTotalAmount()
    {

        var count = 0;

        foreach (var item in availableScrap)
        {
            count = count + item.Value;

        }


        return count;
    }

    public bool TryExtractScrap(out ScrapItemData scrap, ToolType? requiredTool = null)
    {
        scrap = null;

       var total = 0;
        


      
        foreach (var item in availableScrap)
        {
           if(requiredTool.HasValue && !item.Key.ToolsAllowed.Contains(requiredTool.Value))
            {
                continue;

            }

            total = total + item.Value;
        }

        if (total == 0)
            return false;

        int random = UnityEngine.Random.Range(0, total);


        foreach (var item in availableScrap)
        {
            if (requiredTool.HasValue && !item.Key.ToolsAllowed.Contains(requiredTool.Value))
            {
                continue;

            }

            if(random < item.Value)
            {
                scrap = item.Key;
                break;
            }

            random = random - item.Value;
        }

      if(scrap == null)
        {
            return false;
        }

        availableScrap[scrap] -=   1;

        if (availableScrap[scrap] == 0)
        {
            availableScrap.Remove(scrap);
        }

        return true;
    }


}