using UnityEngine;
using static UnityEditor.PlayerSettings;


public class PlayerItemDropper : MonoBehaviour
{
    [SerializeField] private float dropDistance = 1.2f;
    [SerializeField] private float dropHeight = 0.5f;
    [SerializeField] private float dropCheckRadius = 0.3f;
    [SerializeField] private float dropForce = 0.5f;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] Vector3[] positionToCheckArray = new Vector3[5];
    [SerializeField] private Rigidbody playerRigidbody;
    [SerializeField] private Transform playerCamera;
    private bool IsValidDropPosition(Vector3 position)
    {
        return !Physics.CheckSphere(position, dropCheckRadius, obstacleLayer, QueryTriggerInteraction.Ignore);


        
    }

    public bool TryGetDropPosition(out Vector3 position)
    {
        Quaternion horizontalRotation = Quaternion.Euler(0f, playerCamera.eulerAngles.y, 0f);

       
        foreach (var pos in positionToCheckArray)
        {

            Vector3 direction = horizontalRotation * pos;
            Vector3 candidatePosition = playerRigidbody.position
                + direction * dropDistance
                + Vector3.up * dropHeight;

            if (IsValidDropPosition(candidatePosition))
            {

                position = candidatePosition;
                return true;
            }
           


        }

        position = Vector3.zero;
        return false;

    }

    public int DropItem(ItemData item, int amount)
    {
        if (!IsValidDropItem(item,amount))
        {
            return amount;
        }

        if (!TryGetDropPosition(out Vector3 position))
        {

            return amount;

        }

        var spawnedItem = Instantiate(
            item.Prefab,
            position,
            Quaternion.identity);

        bool initialized = false;

        if (item is MaterialsItemData materialData)
        {
            if (spawnedItem.TryGetComponent<MaterialItem>(out var material))
            {
                material.Initialize(materialData, amount);
                initialized = true;
            }
        }
        else if (item is EquipmentData equipmentData)
        {
            if (spawnedItem.TryGetComponent<EquipmentWorldItem>(out var equipment))
            {
                equipment.Initialize(equipmentData);
                initialized = true;
            }
        }

        if (!initialized)
        {
            Destroy(spawnedItem);
            Debug.LogWarning($"Invalid world prefab: {item.name}");
            return amount;
        }



        var rb = spawnedItem.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 direction = Random.insideUnitSphere;
            direction.y = Mathf.Abs(direction.y);

            rb.AddForce(direction * dropForce, ForceMode.Impulse);
        }


        return 0;
    }

    private bool IsValidDropItem(ItemData item , int amount)
    {

        if (item == null || amount <= 0 || item.Prefab == null || (item is not MaterialsItemData && item is not EquipmentData))
        {
            return false;
        }
        if (item is EquipmentData && (amount != 1 || !item.Prefab.TryGetComponent<EquipmentWorldItem>(out _)))
        {
            return false;
        }

        if (item is MaterialsItemData && !item.Prefab.TryGetComponent<MaterialItem>(out _))
        {
            return false;
        }


        return true;

    }
    public bool CanDropItem(ItemData item, int amount)
    {



   
        return IsValidDropItem(item, amount) && TryGetDropPosition(out _);
    



}
}