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

    [Header("Refueling")]
    [SerializeField] private TMP_Text currentFuelText;
    [SerializeField] private TMP_Text refuelButtonText;
    [SerializeField] private Button refuelButton;

    private SellingStation currentStation;
    private PlayerWallet wallet;
    private PlayerItemReceiver receiver;
    private Inventory inventory;

    private MerchantOffer selectedOffer;
    private int selectedAmount = 1;

    private readonly List<ShopSlotUI> shopSlots = new();



    public void Bind(
     SellingStation station,
     PlayerWallet wallet,
     PlayerItemReceiver receiver,
     Inventory inventory)
    {
        Unbind();

        if (station == null || wallet == null ||
            receiver == null || inventory == null)
            return;


        currentStation = station;
        this.wallet = wallet;
        this.receiver = receiver;
        this.inventory = inventory;

        wallet.OnCreditsChanged += Refresh;
        inventory.OnInventoryChanged += Refresh;

        if (currentStation.Fuel != null)
            currentStation.Fuel.OnFuelChanged += RefreshFuel;
        GenerateSlots();
        Refresh();
    }
    public void Unbind()
    {
        if (wallet != null)
            wallet.OnCreditsChanged -= Refresh;

        if (inventory != null)
            inventory.OnInventoryChanged -= Refresh;

        if (currentStation != null && currentStation.Fuel != null)
            currentStation.Fuel.OnFuelChanged -= RefreshFuel;

        refuelButton.interactable = false;

        ClearSlots();

        currentStation = null;
        wallet = null;
        receiver = null;
        inventory = null;

        selectedOffer = null;
        selectedAmount = 0;

        increaseButton.interactable = false;
        decreaseButton.interactable = false;
        purchaseButton.interactable = false;
    }
  private void Awake()
    {
        increaseButton.onClick.AddListener(IncreaseAmount);
        decreaseButton.onClick.AddListener(DecreaseAmount);
        purchaseButton.onClick.AddListener(Purchase);
        refuelButton.onClick.AddListener(Refuel);
    }

    private void OnDestroy()
    {
        increaseButton.onClick.RemoveListener(IncreaseAmount);
        decreaseButton.onClick.RemoveListener(DecreaseAmount);
        purchaseButton.onClick.RemoveListener(Purchase);
        refuelButton.onClick.RemoveListener(Refuel);

        Unbind();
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
        RefreshFuel();
        if (selectedOffer == null)
        {
            selectedItemText.text = "Select a product";
            selectedAmount = 0;
            quantityText.text = 0.ToString() ;
            totalPriceText.text = "0 CR";
            decreaseButton.interactable = false;
            increaseButton.interactable = false;
            purchaseButton.interactable = false;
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
        if (currentStation == null || wallet == null ||
            receiver == null || selectedOffer == null ||
            selectedAmount <= 0)
            return;

        currentStation.TryPurchase(
            selectedOffer,
            selectedAmount,
            wallet,
            receiver,
            out _);

        Refresh();
    }


    private void Refuel()
    {
        if(currentStation == null || wallet == null)
        {
            return;
        }

        currentStation.TryBuyFuel(1,wallet);
        RefreshFuel();
       
    }

    private void RefreshFuel()
    {
        if (currentStation == null || wallet == null || currentStation.Fuel == null)
        {
            return;
        }



        currentFuelText.text = $"{currentStation.Fuel.CurrentFuel}/{currentStation.Fuel.Capacity}";

        refuelButtonText.text = $"REFUEL +1 ({currentStation.FuelUnitPrice} CR)";

        refuelButton.interactable = currentStation.CanBuyFuel(1,wallet);

    }

}