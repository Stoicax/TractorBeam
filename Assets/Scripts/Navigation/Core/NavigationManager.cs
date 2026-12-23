using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;


public class NavigationManager : MonoBehaviour
{
    #region Inspector References & Settings

    [Header("Map")]
    [SerializeField] private int width = 5;
    [SerializeField] private int height = 5;
    [SerializeField] private Vector2Int currentPosition;
    [SerializeField] private List<LocationData> mapPoint = new();

    [Header("Salvage Generation")]
    [SerializeField] private List<SalvageProfile> salvageProfiles = new();
    [SerializeField] private int initialSalvageCount = 5;
    [SerializeField, Min(1)] private int maxSalvageLocations = 5;
    [SerializeField, Min(1f)] private float salvageSpawnInterval = 30f;
    [SerializeField] private SalvageProfile startingSalvageProfile;

    [Header("Salvage Lifetime")]
    [SerializeField, Min(1)] private int minSalvageLifetimeDays = 3;
    [SerializeField, Min(1)] private int maxSalvageLifetimeDays = 7;

    [Header("Starting Progression")]
    [SerializeField, Min(0)] private int startingCompatibleScrapCount = 3;
    [SerializeField] private ToolUnlockManager toolUnlockManager;

    [Header("Merchant Generation")]
    [SerializeField] private List<ShopProductData> shopCatalog = new();
    [SerializeField] private int initialMerchantCount = 2;
    [SerializeField, Min(1)] private int maxMerchantOffers = 5;
    [SerializeField, Min(1)] private int merchantRefreshInterval = 3;

    [Header("Travel")]
    [SerializeField, Min(0.1f)] private float travelDuration = 15f;
    public float TravelProgress => Mathf.Clamp01(1f - remainingTravelTime / travelDuration);
    [Header("Fuel")]
    [SerializeField] private ShipFuel shipFuel;

    [Header("Galactic Clock")]
    [SerializeField] private GalacticClock galacticClock;

    [SerializeField]
    private ToolType startingToolType = ToolType.Wrench;

   


    #endregion


    #region Runtime State

    private float remainingTravelTime;
    private Vector2Int travelDestination;
    private bool isTravelling;

    private int daysSinceMerchantRefresh;
    private int startingCompatibleScrapRemaining;

    #endregion


    #region Public Properties

    // Map
    public Vector2Int CurrentPosition => currentPosition;
    public IReadOnlyList<LocationData> MapPoint => mapPoint;
    public int Capacity => width * height;

    // Travel
    public bool IsTravelling => isTravelling;
    public float RemainingTravelTime => remainingTravelTime;
    public Vector2Int TravelDestination => travelDestination;

    // Fuel
    public ShipFuel Fuel => shipFuel;

    // Galactic Clock
    public GalacticClock Clock => galacticClock;

    // Merchant
    public int DaysUntilMerchantRefresh =>
        Mathf.Max(0, merchantRefreshInterval - daysSinceMerchantRefresh);

    #endregion


    #region Events

    public event Action OnNavigationChange;

    #endregion

    private void Awake()
    {
        Initialize();
        GenerateInitialLocations();
        startingCompatibleScrapRemaining = startingCompatibleScrapCount;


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

    private void OnValidate()
    {
        if (maxSalvageLifetimeDays < minSalvageLifetimeDays)
            maxSalvageLifetimeDays = minSalvageLifetimeDays;
    }
    private bool IsProfileUnlocked(SalvageProfile profile)
    {
        if (toolUnlockManager != null &&
     toolUnlockManager.IsUnlocked(ToolType.Wrench))
        {
            return true;
        }

        if (toolUnlockManager.IsUnlocked(ToolType.Wrench))
        {
            return true;
        }

        return profile == startingSalvageProfile;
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
    public bool SetLocation(Vector2Int coordinates, string locationName, LocationType locationType,SalvageProfile profile = null)
    {
        

        var loc = GetLocation(coordinates);

        if (loc == null)
            return false;

        int index = coordinates.y * width + coordinates.x;

        if (locationType == LocationType.Salvage)
        {
            if (profile == null)
                profile = GetRandomSalvageProfile();

            if (!IsValidSalvageProfile(profile))
                return false;

            locationName = profile.ProfileName;
        }

        mapPoint[index] = new(locationName, coordinates, locationType,profile);

        if (mapPoint[index].LocationType== LocationType.Salvage)
        {
           

            PopulateSalvageReserve(mapPoint[index].Reserve,profile);
            int random = UnityEngine.Random.Range(minSalvageLifetimeDays, maxSalvageLifetimeDays + 1);
            mapPoint[index].SetLifetime(random);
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

    public bool GenerateLocation(string locationName, LocationType locationType,SalvageProfile profile = null)
    {
        var empty = GetRandomEmptyLocation();

        if (empty == null)
            return false;

       return SetLocation(empty.Coordinates,locationName,locationType,profile);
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
            var profile = i == 0 ? startingSalvageProfile : null;

            if (!TryGenerateSalvageLocation(profile))
                return;
        }
      
       
    }


    private void PopulateSalvageReserve( SalvageReserve reserve, SalvageProfile profile)
    {
        if (reserve == null ||!IsValidSalvageProfile(profile))
            return;


        List<ScrapItemData> profileScrap = new();
        List<ScrapItemData> compatibleScrapWithInitialTool = new();



        foreach (var scrap in profile.ScrapCatalog)
        {
            if (scrap == null)
                continue;

            profileScrap.Add(scrap);

            if (scrap.ToolsAllowed.Contains(startingToolType))
            {
                compatibleScrapWithInitialTool.Add(scrap);
            }

        }


        int totalScrap = UnityEngine.Random.Range(profile.MinScrapAmount,profile.MaxScrapAmount + 1);
        int guaranteed = Mathf.Min(totalScrap,startingCompatibleScrapRemaining);
        

        for (int i = 0; i < totalScrap; i++)
        {
            var catalog = i < guaranteed && compatibleScrapWithInitialTool.Count > 0 ? compatibleScrapWithInitialTool : profileScrap;

            int randomIndex = UnityEngine.Random.Range(0, catalog.Count);



            reserve.AddScrap(catalog[randomIndex], 1);
            
        }



    }

    private SalvageProfile GetRandomSalvageProfile()
    {
        List<SalvageProfile> tempProfiles = new();

        foreach (var profile in salvageProfiles)
        {
            if (!IsValidSalvageProfile(profile) || !IsProfileUnlocked(profile))
                continue;
           

            tempProfiles.Add(profile);
        }

        if(tempProfiles.Count == 0)
        {
            return null;

        }
        
            int random = UnityEngine.Random.Range(0, tempProfiles.Count);

           return tempProfiles[random];
        

    }
    private bool IsValidSalvageProfile(SalvageProfile profile)
    {
        if (profile == null || profile.ScrapCatalog.Count == 0 || profile.MinScrapAmount < 1 || profile.MaxScrapAmount < profile.MinScrapAmount)
            return false;


        foreach (var scrapItem in profile.ScrapCatalog)
        {
            if (scrapItem != null)
                return true;
        }

        return false;
    }

    public bool TryExtractScrap( out ScrapItemData scrap,out SalvageReserve sourceReserve)
    {
        scrap = null;
        sourceReserve = null;

        if (!CanExtractScrap())
            return false;

        var location = GetLocation(currentPosition);
        var reserve = location.Reserve;

        bool extracted = false;

        if (startingCompatibleScrapRemaining > 0)
        {
            extracted = reserve.TryExtractScrap(out scrap, startingToolType);
        }

        if (!extracted)
        {
            extracted = reserve.TryExtractScrap(out scrap);
        }

        if (!extracted)
            return false;

        sourceReserve = reserve;

        OnNavigationChange?.Invoke();

        return true;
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

    public bool TryGenerateSalvageLocation(SalvageProfile profile = null)
    {
        var total = GetLocationCount(LocationType.Salvage);

        if(total >= maxSalvageLocations)
        {
            return false;
        }

        return GenerateLocation("Salvage", LocationType.Salvage,profile);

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

    public void ConfirmScrapExtraction(ScrapItemData scrap)
    {
        if (startingCompatibleScrapRemaining <= 0 || scrap == null)
            return;

        if (scrap.ToolsAllowed.Contains(startingToolType))
        {
            startingCompatibleScrapRemaining--;
        }
    }
}
