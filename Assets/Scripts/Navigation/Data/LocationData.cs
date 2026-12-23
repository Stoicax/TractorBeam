using System;
using UnityEngine;

[Serializable]
public class LocationData 
{

    [SerializeField] private string locationName;
    [SerializeField] private Vector2Int coordinates;
    [SerializeField] private LocationType locationType;
    [SerializeField] private readonly SalvageReserve salvageReserve;

    private SalvageProfile salvageProfile;

    public SalvageProfile Profile => salvageProfile;

    private int daysRemaining;

    public int DaysRemaining => daysRemaining;

    private readonly MerchantStock merchantStock;

    public MerchantStock Stock => merchantStock;
    public SalvageReserve Reserve => salvageReserve;

    public string LocationName  => locationName;
    public Vector2Int Coordinates => coordinates; 
    public LocationType LocationType  => locationType; 


    public LocationData(string locationName, Vector2Int coordinates, LocationType locationType,SalvageProfile profile = null)
    {
        this.locationName = locationName;
        this.coordinates = coordinates;
        this.locationType = locationType;

        if(locationType == LocationType.Salvage)
        {
            salvageReserve = new();
            salvageProfile = profile;
        }

        if(locationType == LocationType.Merchant)
        {
            merchantStock = new();
        }
    }
    public void SetLifetime(int days)
    {
        daysRemaining = Mathf.Max(0, days); 

    }

    public bool AdvanceDay()
    {
        if (locationType != LocationType.Salvage)
            return false;
        
        daysRemaining = Mathf.Max(0, daysRemaining-1);

        return daysRemaining == 0;
    }
}
