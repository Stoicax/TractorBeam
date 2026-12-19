using System;
using System.Collections.Generic;
using UnityEngine;


public class NavigationManager : MonoBehaviour
{
    [SerializeField] private int width = 5;
    [SerializeField] private int height = 5;

    [SerializeField] private int initialSalvageCount = 5;
    [SerializeField] private int initialMerchantCount = 2;

    [SerializeField] private Vector2Int currentPosition;
    [SerializeField] private List<LocationData> mapPoint = new();

    [Header("Salvage Generation")]
    [SerializeField] private List<ScrapItemData> salvageCatalog = new();

    [SerializeField, Min(1)] private int minScrapAmount = 10;
    [SerializeField, Min(1)] private int maxScrapAmount = 25;

    [Header("Dynamic Navigation")]
    [SerializeField, Min(1)] private int maxSalvageLocations = 5;
    [SerializeField, Min(1f)] private float salvageSpawnInterval = 30f;

    [Header("Merchant Generation")]
    [SerializeField] private List<ShopProductData> shopCatalog = new();

    [SerializeField, Min(1)] private int maxMerchantOffers = 5;

   

    [Header("Fuel")]
    [SerializeField] private ShipFuel shipFuel;
    public ShipFuel Fuel => shipFuel;


    [Header("Travel")]
    [SerializeField, Min(0.1f)] private float travelDuration = 15f;
    private float remainingTravelTime;
    private Vector2Int travelDestination;
    private bool isTravelling;
    public bool IsTravelling => isTravelling;
    public float RemainingTravelTime => remainingTravelTime;
    public Vector2Int TravelDestination => travelDestination;


    [SerializeField] private GalacticClock galacticClock;
    [SerializeField, Min(1)] private int merchantRefreshInterval = 3;

    private int daysSinceMerchantRefresh;

    [SerializeField, Min(1)] private int salvageLifetimeDays = 5;
    public GalacticClock Clock => galacticClock;

    public Vector2Int CurrentPosition => currentPosition;
    public IReadOnlyList<LocationData> MapPoint => mapPoint;

    public int Capacity => width * height;
    public event Action OnNavigationChange;

    public int DaysUntilMerchantRefresh =>
    Mathf.Max(0, merchantRefreshInterval - daysSinceMerchantRefresh);

    private void Awake()
    {
        Initialize();
        GenerateInitialLocations();

        
    }
    private void OnEnable()
    {
        if (galacticClock != null)
            galacticClock.OnDayChanged += HandleDayChanged;
    }

    private void OnDisable()
    {
        if (galacticClock != null)
            galacticClock.OnDayChanged -= HandleDayChanged;
    }

   private void Update()
{
    UpdateTravel();
}
    public void Initialize()
    {
        if (mapPoint.Count >= Capacity)
            return;

        for (int i = mapPoint.Count; i < Capacity; i++)
        {
            Vector2Int position = new Vector2Int(i % width, i / width);

            mapPoint.Add(new LocationData("Empty Space",position,LocationType.Empty));
        }

        OnNavigationChange?.Invoke();
    }

    public int GetIndex(LocationData data)
    {
        if (data == null)
            return -1;


        return mapPoint.FindIndex(indexSlot => indexSlot == data);

    }
    public bool IsValidPosition(Vector2Int coordinates)
    {
        if (coordinates.x < 0 || coordinates.x >= width || coordinates.y < 0 || coordinates.y >= height)
            return false;


        return true;

    }
    public LocationData GetLocation(Vector2Int coordinates)
    {
        if (!IsValidPosition(coordinates))
            return null;

        int index = coordinates.y * width + coordinates.x;

        if (index < 0 || index >= mapPoint.Count)
            return null;


        return mapPoint[index];
    }

    public bool CanTravel(Vector2Int destination)
    {
        if(GetLocation(destination) == null ||destination == currentPosition 
            || shipFuel == null || isTravelling)
        {
            return false;
        }

        var cost = GetFuelCost(destination);
        return shipFuel.CanConsume(cost);
    }

    public bool TryTravel(Vector2Int destination)
    {
        if (!CanTravel(destination))
            return false;

        var cost = GetFuelCost(destination);

        if (!shipFuel.TryConsume(cost))
        {
            return false;
        }

        travelDestination = destination;
        remainingTravelTime = travelDuration;
        isTravelling = true;


        OnNavigationChange?.Invoke();

        return true;
    }

    private void CompleteTravel()
    {
        if (!isTravelling)
        {
            return;
        }



        var lastPosition = currentPosition;
        currentPosition = travelDestination;

        isTravelling = false;

        remainingTravelTime = 0;


        var lastLocation = GetLocation(lastPosition);

        if (lastLocation != null && lastLocation.LocationType == LocationType.Salvage && lastLocation.Reserve != null && lastLocation.Reserve.IsDepleted)
        {
            if (SetLocation(lastPosition, "Empty Space", LocationType.Empty))
            {
                galacticClock.AdvanceDay();
                return;
            }
               
        }
        galacticClock.AdvanceDay();
        OnNavigationChange?.Invoke();
    }

    private void RefreshMerchantStocks()
    {
        foreach (var location in mapPoint)
        {if (location == null || location.LocationType != LocationType.Merchant || location.Stock ==null)
                continue;

            location.Stock.GenerateOffers(shopCatalog, maxMerchantOffers);
        }
        OnNavigationChange?.Invoke();
    }

    private void HandleDayChanged()
    {
        daysSinceMerchantRefresh++;
        if(daysSinceMerchantRefresh >= merchantRefreshInterval)
        {
            daysSinceMerchantRefresh = 0;
            RefreshMerchantStocks();
        }
        UpdateSalvageLocations();
    }
   private void UpdateTravel()
    {
        if (!isTravelling)
            return;

        remainingTravelTime -= Time.deltaTime;

        if (remainingTravelTime <= 0)
        {
            CompleteTravel();
        }
    }
    public bool SetLocation(Vector2Int coordinates, string locationName, LocationType locationType)
    {
        

        var loc = GetLocation(coordinates);

        if (loc == null)
            return false;

        int index = coordinates.y * width + coordinates.x;

        mapPoint[index] = new(locationName, coordinates, locationType);

        if (mapPoint[index].LocationType== LocationType.Salvage)
        {
            PopulateSalvageReserve(mapPoint[index].Reserve);
            mapPoint[index].SetLifetime(salvageLifetimeDays);
        }

        if (mapPoint[index].LocationType == LocationType.Merchant)
        {
            mapPoint[index].Stock.GenerateOffers(shopCatalog,maxMerchantOffers);
        }


        OnNavigationChange?.Invoke();


        return true;
    }

    private void UpdateSalvageLocations()
    {
        for (int i = 0; i < mapPoint.Count; i++)
        {
            var point = mapPoint[i];

            if (point == null || point.LocationType != LocationType.Salvage || point.Coordinates == currentPosition)
                continue;
            if(point.AdvanceDay())
            {
                SetLocation(point.Coordinates, "Empty Space",  LocationType.Empty);
            }
        }

        TryGenerateSalvageLocation();
        OnNavigationChange?.Invoke();
    }
    public LocationData GetRandomEmptyLocation()
    {
        List<LocationData> emptyLocations = new();

        foreach (var location in mapPoint)
        {
            if(location.LocationType == LocationType.Empty)
            {
                if(location.Coordinates != currentPosition)
                {
                    emptyLocations.Add(location);
                }
            }

        }

        if (emptyLocations.Count == 0)
            return null;

       
            int random = UnityEngine.Random.Range(0,emptyLocations.Count);

                return emptyLocations[random];
            
    }

    public bool GenerateLocation(string locationName, LocationType locationType)
    {
        var empty = GetRandomEmptyLocation();

        if (empty == null)
            return false;

       return SetLocation(empty.Coordinates,locationName,locationType);
    }

    public void GenerateInitialLocations()
    {

        for (int i = 0; i < initialMerchantCount; i++)
        {
            if (!GenerateLocation("Merchant", LocationType.Merchant))
                return;
        }

        for (int i = 0; i < initialSalvageCount; i++)
        {
            if (!TryGenerateSalvageLocation())
                return;
        }
      
       
    }


    private void PopulateSalvageReserve(SalvageReserve reserve)
    {
        if (reserve == null || salvageCatalog.Count <=0|| maxScrapAmount <minScrapAmount)
            return;

        var randomNumber = UnityEngine.Random.Range(minScrapAmount, maxScrapAmount+1);
      

        for (int i = 0; i < randomNumber; i++)
        {
            var randomIndex = UnityEngine.Random.Range(0, salvageCatalog.Count);

            reserve.AddScrap(salvageCatalog[randomIndex],1);
            
        }



    }


    public bool TryExtractScrap( out ScrapItemData scrap, out SalvageReserve sourceReserve)
    { 
        scrap = null;
        sourceReserve = null;

        var location = GetLocation(currentPosition);

        if (location == null || IsTravelling||  location.LocationType != LocationType.Salvage || location.Reserve == null)
            return false;


        if(location.Reserve.TryExtractScrap(out scrap))
        {
            sourceReserve = location.Reserve;
            OnNavigationChange?.Invoke();
            return true;

        }



        return false;


    }

    public bool CanExtractScrap()
    {
        var location = GetLocation(currentPosition);
        if (location == null || location.LocationType != LocationType.Salvage || IsTravelling|| location.Reserve == null)
            return false;

        return !location.Reserve.IsDepleted;
    }

    public void ReturnScrap(SalvageReserve sourceReserve, ScrapItemData scrap)
    {
        if (sourceReserve == null || scrap == null)
            return;
        sourceReserve.AddScrap(scrap, 1);

        OnNavigationChange?.Invoke();

    }


    public int GetLocationCount(LocationType type)
    {

        var total = 0;

        foreach (var point in mapPoint)
        {
            if (point.LocationType == type)
                total++;

        }
        return total;
    }

    public bool TryGenerateSalvageLocation()
    {
        var total = GetLocationCount(LocationType.Salvage);

        if(total >= maxSalvageLocations)
        {
            return false;
        }

        return GenerateLocation("Salvage", LocationType.Salvage);

    }

    public int GetTravelDistance(Vector2Int destination)
    {
        int distanceX = Mathf.Abs(destination.x - currentPosition.x);
        int distanceY = Mathf.Abs(destination.y - currentPosition.y);

        return distanceX + distanceY;
    }

    public int GetFuelCost(Vector2Int destination)
    {
        var distance = GetTravelDistance(destination);

        distance--;

        distance = Mathf.Max(0, distance);

        return distance;
    }
}
