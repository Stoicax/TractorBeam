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

    public Vector2Int CurrentPosition => currentPosition;
    public IReadOnlyList<LocationData> MapPoint => mapPoint;

    public int Capacity => width * height;
    public event Action OnNavigationChange;


    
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
        if(GetLocation(destination) == null ||destination == currentPosition)
        {
            return false;
        }

        return true;
    }

    public bool TryTravel(Vector2Int destination)
    {
        if (!CanTravel(destination))
            return false;

        currentPosition = destination;

        OnNavigationChange?.Invoke();

        return true;
    }

    public bool SetLocation(Vector2Int coordinates, string locationName, LocationType locationType)
    {
        

        var loc = GetLocation(coordinates);

        if (loc == null)
            return false;

        int index = coordinates.y * width + coordinates.x;

        mapPoint[index] = new(locationName, coordinates, locationType);

        OnNavigationChange?.Invoke();


        return true;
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
            if (!GenerateLocation("Salvage", LocationType.Salvage))
                return;
        }
      
       
    }
}
