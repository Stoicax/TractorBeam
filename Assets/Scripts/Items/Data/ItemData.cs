using UnityEngine;


public class ItemData : ScriptableObject
{
    [SerializeField] private string itemName;
    [SerializeField] private string itemDescription;
    [SerializeField] private string id;
    [SerializeField] private GameObject prefab;
    [SerializeField] protected int maxStack;
    [SerializeField] private Sprite icon;

    public string ItemName  => itemName;
    public string ItemDescription => itemDescription;
    public string ID => id;
    public GameObject Prefab  => prefab;
    public int MaxStack => maxStack;
    public Sprite Icon => icon;
}
