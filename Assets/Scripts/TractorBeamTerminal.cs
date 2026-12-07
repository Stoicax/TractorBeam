using UnityEngine;

public class TractorBeamTerminal : MonoBehaviour,IHoldInteractable
{

    [SerializeField] TractorBeam tractor;

    [SerializeField] private float manualSpeedMultiplier = 3f;

    private void Awake()
    {
        if (tractor == null)
            Debug.LogError("No tractor");
    }


    public void StartInteract()
    {
        tractor.SetSpeedExtractionMultiplier(manualSpeedMultiplier);
        Debug.Log("AddingSpeed");
    }

    public void EndInteract()
    {
        tractor.SetSpeedExtractionMultiplier(1);
        Debug.Log("Delete Speed");
    }




}
