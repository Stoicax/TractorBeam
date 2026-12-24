using System.Collections.Generic;
using UnityEngine;

public class ScrapStorage : MonoBehaviour,IInteractable
{
    [SerializeField] private List<Transform> storagePoint = new();
    private readonly Dictionary<Transform, ScrapItem> storedScrap = new();

    Transform GetFreeStoragePoint()
    {
        foreach(var point in storagePoint)
        {
            if (point == null)
                continue;

            if (!storedScrap.ContainsKey(point))
            {
                return point;
            }
        }


        return null;
    }
    public void Interact(GameObject player)
    {
        if (player == null)
            return;

        var playerScCarr = player.GetComponentInParent<PlayerScrapCarrier>();

        if (playerScCarr == null)
            return;

        playerScCarr.TryStore(this);
    }

    public bool CanStoreScrap(ScrapItem scrap)
    {
        if (scrap == null|| !scrap.IsCarried)
            return false;

        return GetFreeStoragePoint() != null;
    }

    public bool TryStoreScrap(ScrapItem scrap)
    {
        if (!CanStoreScrap(scrap))
        {
            return false;
        }

        var free = GetFreeStoragePoint();

        if (scrap.TryEndCarry(free.position))
        {
            storedScrap.Add(free, scrap);
            scrap.SetStorage(this);

            return true;
        }

        return false;
    }

    public bool RemoveScrap(ScrapItem scrap)
    {
        if (scrap == null)
            return false;

        Transform key=null;
        foreach (var trans in storedScrap)
        {
            if(trans.Value == scrap)
            {
                key = trans.Key;
                break;
            }

        }

        if(key != null)
        {
            storedScrap.Remove(key);
            return true;
        }

        return false;
    }
}
