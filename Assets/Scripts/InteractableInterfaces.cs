using UnityEngine;


public interface IInteractable
{
    void Interact();
}

public interface IHoldInteractable
{
    void StartInteract();
    void EndInteract();
}
