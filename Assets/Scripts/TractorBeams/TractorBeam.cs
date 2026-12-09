using System;
using System.Collections.Generic;
using UnityEngine;

public class TractorBeam : MonoBehaviour
{

    [SerializeField] float extractionDuration =10f;
    [SerializeField] float remainingExtractionTime;
    [SerializeField] float extractionSpeedMultiplier = 1;

    [SerializeField] private ScrapPlatform platform;
    [SerializeField] private List<ScrapItemData> availableItems = new();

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

        if( maxSpawnItems > 0)
        {

            for (int i = 0; i < maxSpawnItems; i++)
            {
                var r = UnityEngine.Random.Range(0, availableItems.Count);


                platform.SpawnItem(availableItems[r]);
                Debug.Log("Complete");
            }
            
        }


        remainingExtractionTime += extractionDuration;

       
    }

    public bool CanExtract()
    {
        if (platform == null || !platform.HasAvailableSpace() || availableItems.Count == 0 || itemsPerExtraction <=0)
            return false;


        //check del grid

        return true;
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
