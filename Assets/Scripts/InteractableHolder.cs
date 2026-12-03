using UnityEngine;

public class InteractableHolder : MonoBehaviour,IHoldInteractable
{
    public void EndInteract()
    {
        Debug.Log("IHoldInteractable End");
    }

    public void StartInteract()
    {
        Debug.Log("IHoldInteractable Start");
    }
}
