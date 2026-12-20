using UnityEngine;

public class ScrapPlatformEjectButton : MonoBehaviour,IInteractable
{
    [SerializeField] private ScrapPlatform platform;

    public void Interact(GameObject player)
    {
        if (platform == null)
            return;

        Debug.Log(platform.DiscardAll());


    }
}
