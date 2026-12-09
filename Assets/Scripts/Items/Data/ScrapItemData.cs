using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "Scriptables",menuName = "Objects/ScrapItemData")]
public class ScrapItemData :SellableItemData
{
   
    [SerializeField] private int dismantleHP;
    public int DismantleHP => dismantleHP;

    [SerializeField] private List<MaterialDrop> materialsAfterDismantle =new();
    public IReadOnlyList<MaterialDrop> MaterialsAfterDismantle => materialsAfterDismantle;

    [SerializeField] private List<ToolType> toolsAllowed = new();
    public IReadOnlyList<ToolType> ToolsAllowed => toolsAllowed;




    private void OnValidate()
    {
        if (dismantleHP <= 0)
        {
            dismantleHP = 1;
        }
        if (materialsAfterDismantle == null)
        {
            Debug.Log("MterialListEmpty");
            return; 
        }


        foreach(var mat in materialsAfterDismantle)
        {if (mat == null)
                continue;

            mat.ValidateAmounts();
        }
    }

}