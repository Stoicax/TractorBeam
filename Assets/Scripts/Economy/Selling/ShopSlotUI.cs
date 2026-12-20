using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopSlotUI : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Image itemIcon;
    [SerializeField] private TMP_Text itemNameText;
    [SerializeField] private TMP_Text stockText;
    [SerializeField] private TMP_Text unitPriceText;
    [SerializeField] private GameObject selectionIndicator;

    private MerchantOffer currentOffer;

    public MerchantOffer Offer => currentOffer;

    public event Action<MerchantOffer> OnOfferSelected;

    private void Awake()
    {
        button.onClick.AddListener(Select);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(Select);
    }



    public void Bind(MerchantOffer offer)
    {
        if (offer == null || offer.Product == null || offer.Product.Item == null)
            return;

        currentOffer = offer;

        itemIcon.sprite = offer.Product.Item.Icon;
        itemNameText.text = offer.Product.Item.ItemName;

        Refresh();
    }

    public void Refresh()
    {
        if (currentOffer == null)
            return;

        unitPriceText.text = $"{currentOffer.Product.BuyPrice} CR";

        if (currentOffer.CurrentStock == 0)
        {
            stockText.text = "SOLD OUT";

        }
        else
        {
            stockText.text = $"Stock: {Offer.CurrentStock}"; 
        }
    }

    private void Select()
    {
        if (currentOffer == null)
            return;

        OnOfferSelected?.Invoke(currentOffer);
    }

    public void SetSelected(bool selected)
    {
        selectionIndicator.SetActive(selected);
    }


}