using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    [SerializeField] private Inventory inventory = new();

    public Inventory Inventory => inventory;


    private void Awake()
    {
        inventory.Initialize();
    }
}
