
using UnityEngine;

public class MaterialItem : MonoBehaviour
{
    private MaterialsItemData itemData;
    private int amount;

    public void Initialize(MaterialsItemData data, int amount)
    {
        
            if (data == null)
            {
                Debug.LogError("Ckeck Data and Platform ");
                return;
            }


            itemData = data;
        this.amount = amount;
        
    }
}
