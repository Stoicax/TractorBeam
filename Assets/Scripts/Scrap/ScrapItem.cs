using Sirenix.OdinInspector;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ScrapItem: MonoBehaviour, IHighlightable,IInteractable
{

   [SerializeField] private ScrapItemData itemdata;


    [SerializeField] private int currentHP;

    [ShowInInspector, ReadOnly] private ScrapPlatform platform;

    [ShowInInspector,ReadOnly] private bool isDismantled;
     public float DismantleProgress => itemdata != null? Mathf.InverseLerp(itemdata.DismantleHP, 0, currentHP): 0f;
    private Outline outline;

    [SerializeField] private float materialSpawnImpulse = 2f;
    [SerializeField] private float materialSpawnRadius = 0.5f;
    public ScrapItemData ItemData => itemdata;

    private bool isCarried;
    public bool IsCarried => isCarried;


    private Rigidbody carriedRigidbody;
    private bool wasKinematic;
    private readonly List<Collider> disabledCarryColliders = new();

    private ScrapStorage storage;

    public void SetStorage(ScrapStorage storage)
    {
        this.storage = storage;
    }

    public void Initialize(ScrapItemData data, ScrapPlatform platform)
    {if(data == null )
        {
            Debug.LogError("Ckeck Data  ");
            return;
        }


        itemdata = data;

        if(platform != null)
        {
            this.platform = platform;
        }
   

        isDismantled = false;
        currentHP = itemdata.DismantleHP;



    }
    private void Awake()
    {
        outline = GetComponentInParent<Outline>();
    }

  
    public void Interact(GameObject player)
    {
        if (player == null)
            return;

        var playerScrap = player.GetComponentInParent<PlayerScrapCarrier>();

        if (playerScrap == null)
            return;

        playerScrap.TryPickUp(this);
    }
    public bool TryBeginCarry(Transform carryPoint)
    {
        if (isDismantled || IsCarried || carryPoint == null)
            return false;

        ReleaseLocation();

        isCarried = true;
        carriedRigidbody = GetComponent<Rigidbody>();

        if (carriedRigidbody != null)
        {
            wasKinematic = carriedRigidbody.isKinematic;

            if (!wasKinematic)
            {
                carriedRigidbody.linearVelocity = Vector3.zero;
                carriedRigidbody.angularVelocity = Vector3.zero;
                carriedRigidbody.isKinematic = true;
            }
        }

        var colliders = GetComponentsInChildren<Collider>();

        disabledCarryColliders.Clear();

        if (colliders != null)
        {
            foreach (var col in colliders)
            {
                if (col == null || !col.enabled)
                    continue;
                disabledCarryColliders.Add(col);
                col.enabled = false;
            }
        }

        this.transform.SetParent(carryPoint);
        this.transform.localPosition = Vector3.zero;
        this.transform.localRotation = Quaternion.identity;

        return true;
    }

    public bool TryEndCarry(Vector3 position)
    {
        if (!isCarried)
        {

            return false;
        }

        transform.SetParent(null);

        transform.position = position;

        if (carriedRigidbody != null)
        {
            carriedRigidbody.isKinematic = wasKinematic;
        }

        foreach (var col in disabledCarryColliders)
        {
            if(col != null)
            {
                col.enabled = true;
            }
        }


        disabledCarryColliders.Clear();
        carriedRigidbody = null;
        isCarried = false;
        return true;
    }

    public void SetHighlighted(bool highlighted)
    {
        if (outline == null)
            return;

        outline.enabled = highlighted;
    }
    public void TakeDismantelDmg(int amount, ToolType tool)
    {
        if (isDismantled)
        {
            return;
        }

        if(amount <= 0)
        {
            return;
        }
       



        if (CanDismantle(tool))
        {
            currentHP = Mathf.Max(0, currentHP - amount);

            if (currentHP == 0)
            {
                CompleteDismantle();
            }
        }



    }

    public bool CanDismantle(ToolType tool)
    {
        if (itemdata == null || isCarried || isDismantled)
            return false;

        return itemdata.ToolsAllowed.Contains(tool);
    }

    private void CompleteDismantle()
    {
        
        isDismantled = true;

        ReleaseLocation();


        SpawnMaterials();

        Destroy(this.gameObject);


    }



    private void SpawnMaterials()
    {
        foreach (var mat in itemdata.MaterialsAfterDismantle)
        {
            if( mat == null)
            {
                continue;
            }
            if (mat.Material == null)
            {
                continue;
            }
            if (mat.Material.Prefab == null)
            {
                continue;
            }
            int amount = mat.GetRandomAmount();

            if(amount <= 0)
            {
                continue;
            }
           
           

            Vector3 impulseDirection = Random.insideUnitSphere;
            impulseDirection = new Vector3(impulseDirection.x, Mathf.Abs(impulseDirection.y), impulseDirection.z);

            Vector2 randomPosition = Random.insideUnitCircle * materialSpawnRadius;

            Vector3 spawnPosition = transform.position +
                new Vector3(randomPosition.x, 0.3f, randomPosition.y);

            var item = Instantiate(mat.Material.Prefab,spawnPosition, Quaternion.identity);

            var rb = item.GetComponentInParent<Rigidbody>();

           

            if(item.TryGetComponent<MaterialItem>(out MaterialItem mate)){
                mate.Initialize(mat.Material, amount);
            }
            else
            {
                var  Colliders = GetComponentsInChildren<Collider>();

                foreach (var coll in Colliders)
                {
                    coll.enabled = false;
                }

                Destroy(item);
                Debug.LogWarning($"No Material item in {mat}");
            }
            if (rb != null)
            {
                rb.AddForce(impulseDirection * materialSpawnImpulse, ForceMode.Impulse);
            }
        }

       
    }

    public bool TryDiscard()
    {
        if (isDismantled || platform == null)
            return false;

        isDismantled = true;

        ReleaseLocation();

        Destroy(this.gameObject);

        return true;

    }

    private void ReleaseLocation()
    {
        if(platform != null)
        {
            platform.RemoveItem(this);
            platform = null;
        }

        if(storage != null)
        {
            storage.RemoveScrap(this);
            storage = null;
        }
    }

}
