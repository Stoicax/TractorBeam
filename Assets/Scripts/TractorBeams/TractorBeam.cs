using System;
using System.Collections.Generic;
using UnityEngine;

public class TractorBeam : MonoBehaviour
{

    [SerializeField] float extractionDuration =10f;
    [SerializeField] float remainingExtractionTime;
    [SerializeField] float extractionSpeedMultiplier = 1;

    [SerializeField] private ScrapPlatform platform;
    [SerializeField] private ExtractionStatsManager extractionStatsManager;

    [SerializeField] private NavigationManager navigationManager;

    [SerializeField] private int itemsPerExtraction =3;

  
    private bool isPaused;
    public bool IsExtracting => !isPaused && CanExtract();
    public float CurrentSpeedMultiplier =>extractionSpeedMultiplier *
        (extractionStatsManager != null ? extractionStatsManager.SpeedMultiplier : 1f);

    public int CurrentItemsPerExtraction =>itemsPerExtraction +
        (extractionStatsManager != null ? extractionStatsManager.BonusItemsPerExtraction : 0);

    private void Awake()
    {
        
        remainingExtractionTime = extractionDuration;
    }

    public void StartBeam()
    {
       
          
            remainingExtractionTime = extractionDuration;
        
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;
    }

    private void Extract()
    {

        //logica de extraccion 

        remainingExtractionTime -= Time.deltaTime * extractionSpeedMultiplier;

        if (remainingExtractionTime <= 0)
        {
            CompleteExtraction();

        }
       
    }

    public void StopBeam()
    {

       
        remainingExtractionTime = extractionDuration;

    }


    private void CompleteExtraction()
    {
        var maxSpawnItems = Mathf.Min(CurrentItemsPerExtraction, platform.AvailableSpace);


     

            for (int i = 0; i < maxSpawnItems; i++)
            {
               if(!navigationManager.TryExtractScrap(out var scrap, out var  sourceReserve))
                {
                    break;
                }



               if(!platform.SpawnItem(scrap))
                {
                    navigationManager.ReturnScrap( sourceReserve, scrap);
                    break;
                }
             navigationManager.ConfirmScrapExtraction(scrap);
        }



        remainingExtractionTime += extractionDuration;

       
    }

    public bool CanExtract()
    {
        if (platform == null ||navigationManager == null|| !platform.HasAvailableSpace() ||  CurrentItemsPerExtraction <=0)
            return false;


        //check del grid

        return navigationManager.CanExtractScrap();
    }

    public void SetSpeedExtractionMultiplier(float multiplier)
    {
        if (multiplier <= 0)
            return;

        extractionSpeedMultiplier = multiplier;

    }


    private void Update()
    {
        if(IsExtracting)
        {
            Extract();
        }


    }
}
