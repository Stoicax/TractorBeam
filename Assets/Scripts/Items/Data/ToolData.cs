using UnityEngine;

[CreateAssetMenu(fileName = "ToolData", menuName = "Scriptable Objects/ToolData")]
public class ToolData : EquipmentData
{
    [SerializeField] private ToolUseMode toolUseMode;

    [SerializeField] private ToolType toolType;

    [SerializeField] private int damage = 5;

    [SerializeField]private float useInterval = 0.5f;

    [SerializeField] private float range = 2;

    [SerializeField] private DismantleTool heldPrefab;

    public DismantleTool HeldPrefab => heldPrefab;
    public ToolUseMode ToolUseMode => toolUseMode; 
    public ToolType ToolType => toolType; 
    public int Damage => damage; 
    public float UseInterval  => useInterval;
    public float Range  => range;


    private void OnValidate()
    {
        maxStack = 1;
        damage = Mathf.Max(1, damage);
        useInterval = Mathf.Max(0.01f, useInterval);
        range = Mathf.Max(0.1f, range);
    }

}
