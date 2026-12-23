using Sirenix.OdinInspector;
using System.Linq;
using UnityEngine;

public class ScrapItem: MonoBehaviour, IHighlightable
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

    private void Update()
    {
        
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
        if (itemdata == null)
            return false;
       
        return itemdata.ToolsAllowed.Contains(tool);
    }

    private void CompleteDismantle()
    {
        
        isDismantled = true;

        if(platform != null)
        platform.RemoveItem(this);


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

        platform.RemoveItem(this);

        Destroy(this.gameObject);

        return true;

    }

}
