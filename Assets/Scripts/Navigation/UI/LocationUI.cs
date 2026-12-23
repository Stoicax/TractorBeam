using System;
using UnityEngine;
using UnityEngine.UI;

public class LocationSlotUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private Image locationIcon;
    [SerializeField] private GameObject selectionIndicator;
    [SerializeField] private GameObject playerIndicator;

    [Header("Icons")]
    [SerializeField] private Sprite salvageIcon;
    [SerializeField] private Sprite merchantIcon;

    private LocationData location;

    public LocationData Location => location;

    public event Action<Vector2Int> OnLocationSelected;


    private void Awake()
    {
        button.onClick.AddListener(Select);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(Select);
    }

    public void Bind(LocationData data)
    {
        if (data == null)
            return;

        location = data;

        RefreshIcon();
    }
    private void RefreshIcon()
    {
        if (location == null)
            return;

        switch (location.LocationType)
        {
            case LocationType.Empty:
                locationIcon.enabled = false;
                break;
            case LocationType.Merchant:
                locationIcon.sprite = merchantIcon;
                locationIcon.enabled = true;
                break;
            case LocationType.Salvage:

                locationIcon.sprite = location.Profile != null &&
                                      location.Profile.Icon != null
                    ? location.Profile.Icon
                    : salvageIcon;

                locationIcon.enabled = true;
                break;
            default:
                locationIcon.enabled = false;
                break;
        }
    }
    private void Select()
    {

        if (location == null)
            return;

        OnLocationSelected?.Invoke(location.Coordinates);
    }
    public void SetSelected(bool selected)
    {
        selectionIndicator.SetActive(selected);

    }
    public void SetCurrent(bool isCurrent)
    {
        playerIndicator.SetActive(isCurrent);
    }
}