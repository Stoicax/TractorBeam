using MoreMountains.Tools;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NavigationDisplay : MonoBehaviour
{
    [SerializeField] private NavigationManager navigationManager;

    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text locationText;
    [SerializeField] private TMP_Text fuelText;

    [SerializeField] private MMProgressBar progressBar;
    [SerializeField] private Image progressImage;

    private void Refresh()
    {
        if (navigationManager == null)
            return;
        LocationData locat = null;


        if (navigationManager.IsTravelling)
        {
            statusText.text = "IN TRANSIT";
            locat = navigationManager.GetLocation(navigationManager.TravelDestination);
            Color color = new Color32(105, 169, 232, 255);
            statusText.color = color;
            progressImage.color = color;
        }
        else
        {
            statusText.text = "STATIONARY";
            locat = navigationManager.GetLocation(navigationManager.CurrentPosition);
            Color color = new Color32(85, 200, 130, 255);
            statusText.color = color;
            progressImage.color = color;
            progressBar.SetBar01(1f);

        }

        locationText.text = locat != null? locat.LocationName: "UNKNOWN";
      
        if (navigationManager.Fuel == null)
            return;

        fuelText.text = $"{navigationManager.Fuel.CurrentFuel}/{navigationManager.Fuel.Capacity}";

    }


    private void Update()
    {
    
        if (navigationManager != null && navigationManager.IsTravelling)
        {
            progressBar.SetBar01(navigationManager.TravelProgress);
        }
    
    }

    private void OnEnable()
    {
        if (navigationManager == null)
            return;

        navigationManager.OnNavigationChange += Refresh;
        navigationManager.Fuel.OnFuelChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        navigationManager.OnNavigationChange -= Refresh;
        navigationManager.Fuel.OnFuelChanged -= Refresh;
    }
}
