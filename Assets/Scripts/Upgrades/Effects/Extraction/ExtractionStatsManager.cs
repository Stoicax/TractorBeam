using UnityEngine;

public class ExtractionStatsManager : MonoBehaviour
{
    private float speedMultiplier = 1f;
    private int bonusItemsPerExtraction;
    private int bonusPlatformCapacity;

    public float SpeedMultiplier => speedMultiplier;
    public int BonusItemsPerExtraction => bonusItemsPerExtraction;
    public int BonusPlatformCapacity => bonusPlatformCapacity;


    public void AddExtractionSpeed(float amount)
    {
        if (amount <= 0)
            return;

        speedMultiplier += amount;
    }

    public void AddItemsPerExtraction(int amount)
    {
        if (amount <= 0)
            return;

        bonusItemsPerExtraction += amount;
    }

    public void AddPlatformCapacity(int amount)
    {
        if (amount <= 0)
            return;

        bonusPlatformCapacity += amount;
    }
}