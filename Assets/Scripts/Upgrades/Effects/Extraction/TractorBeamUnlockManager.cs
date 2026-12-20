using System.Collections.Generic;
using UnityEngine;

public class TractorBeamUnlockManager : MonoBehaviour
{

    [SerializeField] private List<TractorBeam> tractorBeams = new();

    public int GetLockedCount()
    {
        int count = 0;

        foreach (var tractor in tractorBeams)
        {
            if (tractor == null)
                continue;

            if (!tractor.gameObject.activeSelf)
            {
                count++;
            }
        }

        return count;
    }


    public bool CanUnlock(int amount)
    {
        if (amount <= 0)
            return false;

        return GetLockedCount() >= amount;
    }

    public bool TryUnlock(int amount)
    {
        if (!CanUnlock(amount))
            return false;

        foreach (var tractor in tractorBeams)
        {

            if (tractor == null || tractor.gameObject.activeSelf)
                continue;

            tractor.gameObject.SetActive(true);
            amount--;

            if (amount == 0)
                return true;
        }
        return false;
    }
}
