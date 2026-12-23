using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(
    fileName = "SalvageProfile",
    menuName = "Navigation/Salvage Profile")]
public class SalvageProfile : ScriptableObject
{

    [SerializeField] private string profileName;
    [TextArea][SerializeField] private string description;
    [SerializeField] private Sprite icon;
    [SerializeField] private List<ScrapItemData> scrapCatalog = new();
    [SerializeField, Min(1)] private int minScrapAmount = 8;
    [SerializeField, Min(1)] private int maxScrapAmount = 12;
    public string ProfileName  => profileName;
    public string Description  => description;
    public Sprite Icon=> icon;
    public IReadOnlyList<ScrapItemData> ScrapCatalog => scrapCatalog;
    public int MinScrapAmount => minScrapAmount;        
    public int MaxScrapAmount => maxScrapAmount;
}
