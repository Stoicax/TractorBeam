using UnityEngine;

public class InteractableSimple : MonoBehaviour,IInteractable
{
    public void Interact()
    {
        Debug.Log("IInteractable Interact");
    }
}
