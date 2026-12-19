using TMPro;
using UnityEngine;
using UnityEngine.UI;


public class SellingUI : MonoBehaviour
{
    [SerializeField] private TMP_Text totalValueText;
    [SerializeField] private TMP_Text creditsText;
    [SerializeField] private Button sellButton;
    [SerializeField] private TMP_Text sellButtonText;

    private SellingStation currentStation;
    private PlayerWallet currentWallet;

    private void Awake()
    {
        sellButton.onClick.AddListener(Sell);
    }

    private void OnDestroy()
    {
        sellButton.onClick.RemoveListener(Sell);
        Unbind();
    }

    public void Bind(SellingStation station, PlayerWallet wallet)
    {
        Unbind();

        if(station == null || wallet == null)
        {
            return;
        }

        currentStation = station;
        currentWallet = wallet;

        station.Inventory.OnInventoryChanged += Refresh;
        wallet.OnCreditsChanged += Refresh;
        if (currentStation.Market != null)
            currentStation.Market.OnMarketChanged += Refresh;
        Refresh();
    }

    public void Unbind()
    {
        if(currentStation != null)
        {
            currentStation.Inventory.OnInventoryChanged -= Refresh;
        }

        if (currentWallet != null)
        {
            currentWallet.OnCreditsChanged -= Refresh;
        }

        if (currentStation != null && currentStation.Market != null)
            currentStation.Market.OnMarketChanged -= Refresh;

        currentStation = null;
        currentWallet = null;

        
    }



    private void Refresh()
    {
        if(currentWallet == null || currentStation == null)
        {
            return;
        }

        var total = currentStation.GetTotalValue();

        totalValueText.text = $"{total} CR";
        creditsText.text = $"{currentWallet.Credits} CR";

        sellButton.interactable = total > 0 && currentStation.CanTrade() ;

        if (currentStation.CanTrade())
        {
            sellButtonText.text = "SELL ALL";
        }
        else
        {
            sellButtonText.text = "NO MERCHANT IN RANGE";
        }

    }

    private void Sell()
    {
        if (currentWallet == null || currentStation == null)
        {
            return;
        }

        currentStation.SellAll(currentWallet);

    }
}