
using UnityEngine;
using Sirenix.OdinInspector;
public class DismantleTool : MonoBehaviour
{
    [SerializeField] private ToolData toolData;
    [SerializeField] private float remainingCooldown;
    private ToolStatsManager toolStatsManager;

    public ToolData ToolData => toolData;
    public float RemainingCooldown => remainingCooldown;

    public bool IsOnCooldown => remainingCooldown > 0;
    [ShowInInspector, ReadOnly]
    public int CurrentDamage => toolStatsManager != null? toolStatsManager.GetDamage(toolData): (toolData?.Damage ?? 0);
    [ShowInInspector, ReadOnly]
    public float CurrentUseInterval => toolStatsManager != null ? toolStatsManager.GetUseInterval(toolData) : (toolData?.UseInterval ?? 0);
    [ShowInInspector, ReadOnly]
    public float CurrentRange => toolStatsManager != null ? toolStatsManager.GetRange(ToolData) : (toolData?.Range ?? 0);

    public float CooldownProgress
    {
        get
        {

            if (CurrentUseInterval <= 0f)
                return 1f;

            return Mathf.InverseLerp(
                CurrentUseInterval, 0f, remainingCooldown);
        }
    }

    public void Initialize(ToolData data, ToolStatsManager manager)
    {
        if(data != null && manager !=null)
        {
            toolData = data;
            toolStatsManager = manager;
            remainingCooldown = 0f;

        }
    }

    public bool CanUse( )
    {
        return !IsOnCooldown && toolData !=null;
    }

    public bool TryUse(ScrapItem target)
    {
      
        if (!CanUse())
            return false;
       

        if (target == null)
            return false;

        Debug.Log(target);

        target.TakeDismantelDmg(CurrentDamage,ToolData.ToolType);

        remainingCooldown = CurrentUseInterval;

        return true;
    }

    private void Update()
    {
       
        remainingCooldown = Mathf.Max(0, remainingCooldown - Time.deltaTime); 
       
    }
}
