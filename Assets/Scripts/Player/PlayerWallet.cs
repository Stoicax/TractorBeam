using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    [SerializeField] private int credits;

    public int Credits => credits;

    public event Action OnCreditsChanged;

    public void AddCredits(int amount)
    {
        if (amount <= 0)
            return;

        credits += amount;
        OnCreditsChanged?.Invoke();
    }

    public bool CanAfford(int amount)
    {
        if (amount < 0)
            return false;


        return  credits >= amount; ;

       
    }

    public bool TrySpendCredits(int amount)
    {
        if (!CanAfford(amount))
            return false;

        if (amount == 0)
            return true;

        credits -= amount;

        OnCreditsChanged?.Invoke();
        return true;
    }

}