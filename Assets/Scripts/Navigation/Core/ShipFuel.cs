using System;
using UnityEngine;

public class ShipFuel : MonoBehaviour
{
    [SerializeField, Min(1)] private int capacity = 10;
    [SerializeField, Min(0)] private int currentFuel = 5;

    public int Capacity => capacity;
    public int CurrentFuel => currentFuel;

    public event Action OnFuelChanged;

    private void Awake()
    {
        currentFuel = Mathf.Clamp(currentFuel, 0, capacity);
    }

    public bool CanConsume(int amount)
    {
        if (amount < 0)
            return false;

        return currentFuel >= amount;
    }

    public bool TryConsume(int amount)
    {
        if (!CanConsume(amount))
            return false;

        if (amount == 0)
            return true;

        currentFuel -= amount;

        OnFuelChanged?.Invoke();
        return true;

    }
    public int AddFuel(int amount)
    {
        if (amount <= 0)
            return 0;

        var remaining = capacity - currentFuel;

        amount = Mathf.Clamp(amount,0, remaining);

        if(amount == 0)
        {
            return 0;
        }

        currentFuel += amount;

        OnFuelChanged?.Invoke();

        return amount;

    }


}