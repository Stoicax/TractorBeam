using UnityEngine;

public class InteractableHolder : MonoBehaviour,IHoldInteractable
{
   

    public void StartInteract()
    {
        Debug.Log("IHoldInteractable Start");
    }

    public void EndInteract()
    {
        Debug.Log("IHoldInteractable End");
    }
}
