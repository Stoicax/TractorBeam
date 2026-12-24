using UnityEngine;

public class PlayerScrapCarrier : MonoBehaviour
{
    [SerializeField] private Transform carryPoint;
    [SerializeField] private PlayerItemDropper playerItemDropper;
    private ScrapItem carriedScrap;

    public bool IsCarrying => carriedScrap != null;
    public ScrapItem CarriedScrap => carriedScrap;

    [SerializeField, Range(0.1f, 1f)]
    private float carrySpeedMultiplier = 0.65f;

    public float MovementMultiplier =>
        IsCarrying ? carrySpeedMultiplier : 1f;

    public bool TryPickUp(ScrapItem scrap)
    {
       if (IsCarrying || scrap == null || carryPoint == null)
         return false;

       if(scrap.TryBeginCarry(carryPoint))
        {
            carriedScrap = scrap;
            return true;
        }

        return false;
    }


    public bool TryDrop()
    {
        if (!IsCarrying || playerItemDropper == null)
            return false;

       if( playerItemDropper.TryGetDropPosition(out Vector3 dropPosition))
        {
            if (carriedScrap.TryEndCarry(dropPosition))
            {
                carriedScrap = null;
                return true;
            }
        }
        

        return false;
    }

    public bool TryStore(ScrapStorage storage)
    {
        if (!IsCarrying || storage == null)
        {
            return false;
        }

        if (storage.TryStoreScrap(carriedScrap))
        {
            carriedScrap = null;
            return true;
        }

        return false;
    }

}
