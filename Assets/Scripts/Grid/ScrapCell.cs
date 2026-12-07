using Sirenix.OdinInspector;
using UnityEngine;


public class ScrapCell 
{
    [ShowInInspector, ReadOnly]
    private Vector2Int position;
    public Vector2Int Position => position;

    [ShowInInspector, ReadOnly]
    private int currentScrap;
    public int CurrentScrap => currentScrap;
    [ShowInInspector, ReadOnly]
    private int maxScrap;
    public int MaxScrap => maxScrap;


    public ScrapCell(Vector2Int position, int maxScrap)
    {
        this.position = position;
        this.maxScrap = Mathf.Max(1, maxScrap);
       
    }

    public bool IsFull()
    {

        return currentScrap == maxScrap;
    }

    public bool IsEmpty()
    {
        return currentScrap == 0;
    }

    public int AvaliableSpace()
    {
        return maxScrap - currentScrap;
    }

    public float FillPercentage()
    { 

        return Mathf.InverseLerp(0,maxScrap,currentScrap);
    }

    public void SetMaxScrap(int amount)
    {
        if (amount <= maxScrap)
            return;
        maxScrap = amount;
    }

    public int AddScrap(int amount)
    {//devuelve el sobrante
        if (amount < 0)
            return 0;



       var beforeCount =  currentScrap + amount;
        

        currentScrap = Mathf.Min(maxScrap, beforeCount);

        return beforeCount - currentScrap;

    }


    public int RemoveScrap(int amount)
    {
        if (amount < 0)
            return 0;

        var beforeCount = currentScrap - amount;
        var original = currentScrap;



       currentScrap = Mathf.Max(0, beforeCount);



       
        return original - currentScrap;
    }




}
