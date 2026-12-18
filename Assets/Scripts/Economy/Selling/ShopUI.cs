using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    [Header("Offers")]
    [SerializeField] private ShopSlotUI shopSlotPrefab;
    [SerializeField] private Transform offersContainer;

    [Header("Purchase Panel")]
    [SerializeField] private TMP_Text selectedItemText;
    [SerializeField] private TMP_Text quantityText;
    [SerializeField] private TMP_Text totalPriceText;
    [SerializeField] private TMP_Text creditsText;

    [SerializeField] private Button decreaseButton;
    [SerializeField] private Button increaseButton;
    [SerializeField] private Button purchaseButton;

    private SellingStation currentStation;
    private PlayerWallet wallet;
    private PlayerItemReceiver receiver;
    private Inventory inventory;

    private MerchantOffer selectedOffer;
    private int selectedAmount = 1;

    private readonly List<ShopSlotUI> shopSlots = new();



    public void Bind(SellingStation station, PlayerWallet wallet,
    PlayerItemReceiver receiver, Inventory inventory)
    {

    }

    public void Unbind()
    {
       
    }

    private void GenerateSlots()
    {
        ClearSlots();
        if (currentStation == null)
            return;

        var currentStock = currentStation.GetCurrentMerchantStock();

        if (currentStock == null)
        {
            return;
        }

        foreach (var offer in currentStock.Offers)
        {
            if (offer == null || offer.Product == null || offer.Product.Item == null || offer.Product.BuyPrice <= 0)
                continue;

            var inst = Instantiate(shopSlotPrefab, offersContainer);

            inst.Bind(offer);

            inst.OnOfferSelected += SelectOffer;
            shopSlots.Add(inst);

        }

    }

    private void ClearSlots()
    {
        foreach (var slot in shopSlots)
        {
            if (slot == null)
                continue;

            slot.OnOfferSelected -= SelectOffer;
            slot.gameObject.SetActive(false);
            Destroy(slot.gameObject);
        }

        shopSlots.Clear();
    }

    private void SelectOffer(MerchantOffer offer)
    {
        if (offer == null || currentStation == null)
            return;

        var currentStock = currentStation.GetCurrentMerchantStock();

        if (currentStock == null || !currentStock.ContainsOffer(offer))
            return;

        selectedOffer = offer;

        if (offer.HasStock(1))
        {
            selectedAmount = 1;
        }
        else
        {
            selectedAmount = 0;
        }

        Refresh();
    }

    private void IncreaseAmount()
    {
        if (selectedOffer == null)
            return;

        if (selectedAmount >= selectedOffer.CurrentStock)
            return;

        selectedAmount++;
        Refresh();
    }

    private void DecreaseAmount()
    {
        if(selectedOffer == null || selectedAmount <= 1)
        {
            return;
        }

        selectedAmount--;

        Refresh();
    }

    private void Refresh()
    {
        if (currentStation == null || wallet == null || receiver == null)
            return;


        creditsText.text = $"{wallet.Credits} CR";

        var currentStock = currentStation.GetCurrentMerchantStock();

        if (currentStock == null || !currentStock.ContainsOffer(selectedOffer))
        {
            selectedOffer = null;
        }

        foreach (var slot in shopSlots)
        {
            if (slot == null)
                continue;

            slot.Refresh();

            slot.SetSelected(slot.Offer == selectedOffer);


        }
        if (selectedOffer == null)
        {
            selectedItemText.text = "Select a product";
            selectedAmount = 0;
            quantityText.text = 0.ToString() ;
            totalPriceText.text = "0 CR";
            decreaseButton.enabled = false;
            increaseButton.enabled = false;
            purchaseButton.enabled = false;
            return;

        }

        if(selectedOffer.CurrentStock ==0)
        {
            selectedAmount = 0;
        }
        else
        {
            selectedAmount = Mathf.Clamp( selectedAmount, 1, selectedOffer.CurrentStock); 
        }

        selectedItemText.text = selectedOffer.Product.Item.ItemName;

        quantityText.text = selectedAmount.ToString();

        totalPriceText.text =
            $"{selectedOffer.Product.BuyPrice * selectedAmount} CR";

        decreaseButton.interactable = selectedAmount > 1;

        increaseButton.interactable =
            selectedAmount < selectedOffer.CurrentStock;

        purchaseButton.interactable = currentStation.CanPurchase(selectedOffer, selectedAmount, wallet,receiver);
    }

    private void Purchase()
    {

    }

}