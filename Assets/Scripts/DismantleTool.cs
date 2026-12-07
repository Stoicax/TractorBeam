
using UnityEngine;

public class DismantleTool : MonoBehaviour
{
    [SerializeField] private ToolData toolData;
    [SerializeField] private float remainingCooldown;

    public ToolData ToolData => toolData;
    public float RemainingCooldown => remainingCooldown;

    public bool IsOnCooldown => remainingCooldown > 0;


    public void Initialize(ToolData data)
    {
        if(data != null)
        {
            toolData = data;
            remainingCooldown = 0f;

        }
    }

    public bool CanUse( )
    {
        return !IsOnCooldown && toolData !=null;
    }

    public bool TryUse(ScrapItem target)
    {
        Debug.Log("1");
        if (!CanUse())
            return false;
        Debug.Log("2");

        if (target == null)
            return false;

        Debug.Log(target);
        target.TakeDismantelDmg(ToolData.Damage,ToolData.ToolType);

        remainingCooldown = ToolData.UseInterval;

        return true;
    }

    private void Update()
    {
       
        remainingCooldown = Mathf.Max(0, remainingCooldown - Time.deltaTime); 
       
    }
}
