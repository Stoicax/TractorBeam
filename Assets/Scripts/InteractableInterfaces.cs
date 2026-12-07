using UnityEngine;


public interface IInteractable 
{
    void Interact(GameObject player);
}

public interface IHoldInteractable
{
    void StartInteract();
    void EndInteract();
}
