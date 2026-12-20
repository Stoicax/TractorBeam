using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class NavigationUI : MonoBehaviour
{
    [Header("Map")]
    [SerializeField] private LocationSlotUI locationSlotPrefab;
    [SerializeField] private Transform mapContainer;

    [Header("Destination Information")]
    [SerializeField] private TMP_Text locationNameText;
    [SerializeField] private TMP_Text locationTypeText;
    [SerializeField] private Button travelButton;

    [SerializeField] private TMP_Text remainingScrapLabel;
    [SerializeField] private TMP_Text remainingScrapText;

    [SerializeField] private TMP_Text fuelText;
    [SerializeField] private TMP_Text fuelCostText;

    [SerializeField] private TMP_Text travelButtonText;

    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text lifetimeText;

    private NavigationManager navigationManager;

    private Vector2Int? selectedPosition;

    private readonly List<LocationSlotUI> locationSlots = new();
    private void Awake()
    {
        travelButton.onClick.AddListener(Travel);
    }

    private void OnDestroy()
    {
        travelButton.onClick.RemoveListener(Travel);
        Unbind();
    }
    public void Bind(NavigationManager manager) {

        if (manager == null)
            return;
        Unbind();

        navigationManager = manager;

        manager.OnNavigationChange += Refresh;

        selectedPosition = navigationManager.CurrentPosition;

        if (navigationManager.Fuel != null)
            navigationManager.Fuel.OnFuelChanged += Refresh;
        GenerateSlots();
        Refresh();
    }

    public void Unbind() {

        if (navigationManager != null)
            navigationManager.OnNavigationChange -= Refresh;

        if (navigationManager != null && navigationManager.Fuel != null)
            navigationManager.Fuel.OnFuelChanged -= Refresh;

        ClearSlots();
        navigationManager = null;
        selectedPosition = null;
    }

    private void GenerateSlots() {

        ClearSlots();

        if (navigationManager == null)
            return;

        foreach (var point in navigationManager.MapPoint)
        {
            if (point == null)
                continue;

            var insPre = Instantiate(locationSlotPrefab, mapContainer);

            insPre.Bind(point);

            insPre.OnLocationSelected += SelectLocation;

            locationSlots.Add(insPre);
        }

    }

    private void ClearSlots() {

        foreach (var point in locationSlots)
        {
            if (point == null)
                continue;

            point.OnLocationSelected -= SelectLocation;

            point.gameObject.SetActive(false);
            Destroy(point.gameObject);
        }


        locationSlots.Clear();
    }

    private void SelectLocation(Vector2Int coordinates) {

        if (navigationManager == null)
            return;


        var pos = navigationManager.GetLocation(coordinates);

        if (pos == null)
            return;

        selectedPosition = coordinates;

        Refresh();

    }

    private void Refresh() {

        if (navigationManager == null)
            return;

        RefreshSlots();
        RefreshDestination();
        RefreshFuel();
        RefreshTravelStatus();
        RefreshDay();

    }

    private void RefreshSlots() {

      
        foreach (var location in locationSlots)
        {
            if (location == null || location.Location == null)
                continue;

            var data = location.Location;
            var getData = navigationManager.GetLocation(data.Coordinates);

            if (getData == null)
                continue;

            location.Bind(getData);

            location.SetSelected(getData.Coordinates == selectedPosition);

            location.SetCurrent(getData.Coordinates == navigationManager.CurrentPosition);


        }

    }

    private void RefreshDestination() {
        lifetimeText.text = "";
        fuelCostText.text = "";
        if (navigationManager == null || selectedPosition == null)
        {
            locationNameText.text = "";
            locationTypeText.text = "";

       
          

            travelButton.interactable = false;
            remainingScrapLabel.gameObject.SetActive(false);
            remainingScrapText.text = "";
            return;

        }

       
       

        var data = navigationManager.GetLocation((Vector2Int)selectedPosition);

        if(data == null  )
        {
            locationNameText.text = "";
            locationTypeText.text = "";

            travelButton.interactable = false;
            remainingScrapLabel.gameObject.SetActive(false);
            remainingScrapText.text = "";
            return;
        }

       

        if (data.Reserve == null)
        {
            remainingScrapLabel.gameObject.SetActive(false);
            remainingScrapText.text = "";
        }
        else
        {
            remainingScrapLabel.gameObject.SetActive(true);
            remainingScrapText.text = data.Reserve.GetTotalAmount().ToString() ;
        }

        locationNameText.text = data.LocationName;
        locationTypeText.text = data.LocationType.ToString();
        travelButton.interactable = navigationManager.CanTravel(selectedPosition.Value);

        if (selectedPosition.Value == navigationManager.CurrentPosition)
        {
            fuelCostText.text = "";
        }
        else
        {
            int cost = navigationManager.GetFuelCost(selectedPosition.Value);

            fuelCostText.text = cost == 0 ? "FREE" : $"{cost} FUEL";
        }

        switch (data.LocationType)
        {
            case LocationType.Salvage:
                lifetimeText.text = $"DAYS LEFT: {data.DaysRemaining}";
                break;

            case LocationType.Merchant:
                lifetimeText.text =
                    $"RESTOCK IN: {navigationManager.DaysUntilMerchantRefresh} DAYS";
                break;

            default:
                lifetimeText.text = "";
                break;
        }
    }

    private void RefreshDay()
    {
        if (navigationManager == null || navigationManager.Clock == null)
            return;

        dayText.text = $"DAY {navigationManager.Clock.CurrentDay}";
    }
    private void Travel()
    {

        if (navigationManager == null || selectedPosition == null)
        {
            return;
        }

        navigationManager.TryTravel((Vector2Int)selectedPosition);
    }

    private void RefreshFuel()
    {
        if (navigationManager == null || navigationManager.Fuel == null)
            return;

        var fuel = navigationManager.Fuel;

        fuelText.text = $"{fuel.CurrentFuel} / {fuel.Capacity}";
    }


    private void RefreshTravelStatus()
    {
        if (navigationManager == null)
            return;

        if (navigationManager.IsTravelling)
        {
            int seconds = Mathf.CeilToInt(
                navigationManager.RemainingTravelTime);

            travelButtonText.text = $"TRAVELLING: {seconds}s";
        }
        else
        {
            travelButtonText.text = "TRAVEL";
        }
    }
    private void Update()
    {
        if (navigationManager != null && navigationManager.IsTravelling)
            RefreshTravelStatus();
    }
}