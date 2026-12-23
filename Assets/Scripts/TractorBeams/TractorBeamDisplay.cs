using TMPro;
using UnityEngine;
using MoreMountains.Tools;
using UnityEngine.UI;

public class TractorBeamDisplay : MonoBehaviour
{
    [SerializeField] private TractorBeam tractorBeam;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private MMProgressBar progressBar;
    [SerializeField] private Image progressImage;

    private TractorBeamStatus? previousStatus;

    private void Update()
    {
        if (tractorBeam == null)
            return;

        var currentStatus = tractorBeam.GetStatus();

        if(currentStatus != previousStatus)
        {
            previousStatus = currentStatus;
            Refresh(currentStatus);

            if(currentStatus != TractorBeamStatus.Extracting)
            {
                progressBar.SetBar01(1f);
            }
           
        }
        if (currentStatus == TractorBeamStatus.Extracting)
        {
            progressBar.SetBar01(tractorBeam.ExtractionProgress);
        }
    }



    private void Refresh(TractorBeamStatus status)
    {
        var (message, color) = status switch
        {
            TractorBeamStatus.Extracting =>
                ("EXTRACTING", new Color32(85, 200, 130, 255)),

            TractorBeamStatus.PlatformFull =>
                ("PLATFORM FULL", new Color32(229, 185, 76, 255)),

            TractorBeamStatus.SalvageDepleted =>
                ("SALVAGE DEPLETED", new Color32(229, 104, 104, 255)),

            TractorBeamStatus.NoSalvage =>
                ("NO SALVAGE", new Color32(150, 150, 150, 255)),

            TractorBeamStatus.Travelling =>
                ("IN TRANSIT", new Color32(105, 169, 232, 255)),

            TractorBeamStatus.Paused =>
                ("PAUSED", new Color32(229, 185, 76, 255)),

            _ =>
                ("OFFLINE", new Color32(229, 104, 104, 255))
        };

        statusText.text = message;
        statusText.color = color;
        progressImage.color = color;
    }

}
