using System;
using System.Collections.Generic;
using UnityEngine;

public class ToolUnlockManager : MonoBehaviour
{
    [SerializeField] private List<ToolType> startingTools = new();

    private readonly HashSet<ToolType> unlockedTools = new();

    public event Action OnToolsUnlockedChanged;

    private void Awake()
    {
       

        foreach (var tool in startingTools)
        {
            unlockedTools.Add(tool);

        }
    }

    public bool IsUnlocked(ToolType toolType)
    {
       

        return unlockedTools.Contains(toolType);
    }

    public bool TryUnlock(ToolType toolType)
    {
        if (unlockedTools.Add(toolType))
        {
           
            OnToolsUnlockedChanged?.Invoke();
            return true;
        }
        return false;
    }
}