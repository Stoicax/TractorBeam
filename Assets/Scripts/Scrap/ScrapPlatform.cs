using System.Collections.Generic;
using UnityEngine;

public class ScrapPlatform : MonoBehaviour
{
    [SerializeField] private int maxItemsAllowed = 5;
    
    [SerializeField] private List<ScrapItem> currentItems = new();
    [SerializeField] private ExtractionStatsManager extractionStatsManager;
    public IReadOnlyList<ScrapItem> CurrentItems => currentItems;

    public int CurrentCountItem => currentItems.Count;

    public int AvailableSpace => Mathf.Max(0, MaxItemsAllowed - CurrentCountItem);
    public int MaxItemsAllowed =>
    maxItemsAllowed +
    (extractionStatsManager != null ? extractionStatsManager.BonusPlatformCapacity : 0);

    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnRadius = 1.5f;


    public bool HasAvailableSpace()
    {
       
        return AvailableSpace > 0;
    }


    public bool SpawnItem(ScrapItemData data)
    {
        if (HasAvailableSpace())
        {
            //el onvalidate deberia validar esto ssi no me equivoco ,
            if (data == null || data.Prefab == null || spawnPoint == null)
            {
                return false;
            }

            Vector2 offset = Random.insideUnitCircle * spawnRadius;

            Vector3 displacement = new Vector3(offset.x, 0, offset.y);

            Vector3 spawnPosition = spawnPoint.TransformPoint(displacement);

            var item = Instantiate(data.Prefab, spawnPosition,Quaternion.identity);

            if(item.TryGetComponent<ScrapItem>(out ScrapItem scItem))
            {
                scItem.Initialize(data,this);
                currentItems.Add(scItem);
                return true;
            }
            else
            {
                Debug.Log("WithOutComponent");
                Destroy(item);
                return false;
            }
              

        }
        return false;
    }


    public void RemoveItem(ScrapItem item)
    {
        if (currentItems.Remove(item))
        {
            Debug.Log("Item removed");
        }
        else
        {
            Debug.Log("Can´t remove");
        }

            
    }


    public void IncreaseCapacity(int amount)
    {
        if (amount > 0)
        {
            maxItemsAllowed += amount;
        }
    }

    public int DiscardAll()
    {
        List<ScrapItem> copy = new(currentItems);

        int count = 0;

        foreach (var item in copy)
        {
            if (item == null)
                continue;

            if (item.TryDiscard())
            {
                count++;
            }
        }

        return count;
    }

}
