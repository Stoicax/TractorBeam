using System;
using UnityEngine;

public class GalacticClock : MonoBehaviour
{
    [SerializeField, Min(1)] private int currentDay = 1;

    public int CurrentDay => currentDay;

    public event Action OnDayChanged;

    public void AdvanceDay()
    {
        currentDay++;
        OnDayChanged?.Invoke();
    }



}