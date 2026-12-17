using System;
using System.Collections.Generic;
using UnityEngine;

public class TractorBeam : MonoBehaviour
{

    [SerializeField] float extractionDuration =10f;
    [SerializeField] float remainingExtractionTime;
    [SerializeField] float extractionSpeedMultiplier = 1;

    [SerializeField] private ScrapPlatform platform;
   

    [SerializeField] private NavigationManager navigationManager;

    [SerializeField] private int itemsPerExtraction =3;

  
    private bool isPaused;
    public bool IsExtracting => !isPaused && CanExtract();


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
        var maxSpawnItems = Mathf.Min(itemsPerExtraction, platform.AvailableSpace);


     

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

            }



        remainingExtractionTime += extractionDuration;

       
    }

    public bool CanExtract()
    {
        if (platform == null ||navigationManager == null|| !platform.HasAvailableSpace() ||  itemsPerExtraction <=0)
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
