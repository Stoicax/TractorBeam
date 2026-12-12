using Sirenix.OdinInspector;
using System.Collections.Generic;

using UnityEngine;

public class ToolStatsManager : MonoBehaviour
{
    [ShowInInspector, ReadOnly]
    private readonly Dictionary<ToolType, ToolModifiers> modifiers = new();

    private ToolModifiers GetOrCreateModifiers(ToolType toolType)
    {
        if (modifiers.TryGetValue(toolType, out ToolModifiers toolModi))
        {
            return toolModi;

        }
        else
        {
            ToolModifiers newModifier = new();

            modifiers.Add(toolType, newModifier);

            return newModifier;
        }


    }

    public int GetDamage(ToolData data)
    {
        if(data == null)
        {
            return 0;
        }

        var modi = GetOrCreateModifiers(data.ToolType);
       
            
          return Mathf.Max( data.Damage,data.Damage + modi.BonusDamage);

        

       
    }

    public float GetUseInterval(ToolData data)
    {
        if (data == null)
        {
            return 0;
        }
        var modi = GetOrCreateModifiers(data.ToolType);
        

            return Mathf.Max(data.UseInterval, data.UseInterval - modi.IntervalReduction);

        

        
    }

    public float GetRange(ToolData data)
    {
        if (data == null)
        {
            return 0;
        }

        var modi = GetOrCreateModifiers(data.ToolType);
        
        
            return Mathf.Max(data.Range, data.Range + modi.BonusRange);

       

        
    }

    public void AddDamage(ToolType toolType, int amount)
    {
        if (amount <= 0)
            return;

        var modi = GetOrCreateModifiers(toolType);

        modi.BonusDamage += amount;

    }

    public void ReduceUseInterval(ToolType toolType, float amount)
    {
        if (amount <= 0)
            return;

        var modi = GetOrCreateModifiers(toolType);

        modi.IntervalReduction += amount;
    }

    public void AddRange(ToolType toolType, float amount)
    {
        if (amount <= 0)
            return;

        var modi = GetOrCreateModifiers(toolType);

        modi.BonusRange += amount;
    }
}