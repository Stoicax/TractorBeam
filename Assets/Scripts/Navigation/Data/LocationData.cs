using System;
using UnityEngine;

[Serializable]
public class LocationData 
{

    [SerializeField] private string locationName;
    [SerializeField] private Vector2Int coordinates;
    [SerializeField] private LocationType locationType;
    [SerializeField] private readonly SalvageReserve salvageReserve;

    private readonly MerchantStock merchantStock;

    public MerchantStock Stock => merchantStock;
    public SalvageReserve Reserve => salvageReserve;

    public string LocationName  => locationName;
    public Vector2Int Coordinates => coordinates; 
    public LocationType LocationType  => locationType; 


    public LocationData(string locationName, Vector2Int coordinates, LocationType locationType)
    {
        this.locationName = locationName;
        this.coordinates = coordinates;
        this.locationType = locationType;

        if(locationType == LocationType.Salvage)
        {
            salvageReserve = new();
        }

        if(locationType == LocationType.Merchant)
        {
            merchantStock = new();
        }
    }

}
