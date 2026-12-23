
using UnityEngine;
using UnityEngine.InputSystem;
using Sirenix.Serialization;
using Sirenix.OdinInspector;

public class PlayerInteraction : MonoBehaviour
{
    [OdinSerialize,ShowInInspector] private IInteractable currentIInteractableObject;
    [OdinSerialize,ShowInInspector] private IHoldInteractable currentIHoldInteractable;
    [OdinSerialize,ShowInInspector] private IHoldInteractable activeHoldInteratable;

    [SerializeField] private PlayerScrapCarrier scrapCarrier;
    [SerializeField] float distance = 5f;
    [SerializeField] LayerMask interactLayer;

    [SerializeField] private Camera cam;


    private void Awake()
    {
        if(cam == null)
        {
            Debug.LogError("Cam not assigned");
        }
    }


    private void OnDisable()
    {
        if (activeHoldInteratable != null)
        {
            StopInteraction();
        }
    }
    public void InteractInput(InputAction.CallbackContext context)
    {
        if (!isActiveAndEnabled) return;

        if(context.phase == InputActionPhase.Started)
        {
            StartInteraction();
        }


        if(context.phase == InputActionPhase.Canceled)
        {
            if (activeHoldInteratable !=null)
            {
                StopInteraction();
            }
        }
    }


    private void Update()
    {
        RaycastCheck();
    }

    public void StartInteraction()
    {
        if (ShouldInteract())
        {
            PerformInteraction();
        }
        
    }

    private bool ShouldInteract()
    {
        bool hasTarget = currentIInteractableObject != null ||
                         currentIHoldInteractable != null;

        bool isCarrying = scrapCarrier != null && scrapCarrier.IsCarrying;

        return (hasTarget || isCarrying) && activeHoldInteratable == null;
    }

    private void PerformInteraction()
    {
        if (currentIInteractableObject != null)
        {
            currentIInteractableObject.Interact(gameObject);
            return;
        }

        if (currentIHoldInteractable != null)
        {
            activeHoldInteratable = currentIHoldInteractable;
            activeHoldInteratable.StartInteract();
            return;
        }

        if (scrapCarrier != null && scrapCarrier.IsCarrying)
        {
            scrapCarrier.TryDrop();
        }
    }


    private void StopInteraction()
    {
       

        activeHoldInteratable.EndInteract();
        activeHoldInteratable = null;
    }




    private void RaycastCheck()
    {
        RaycastHit hit;

        currentIInteractableObject = null;
        currentIHoldInteractable = null;

        if(Physics.Raycast(cam.transform.position,cam.transform.forward,out hit,distance,interactLayer)){


           
            currentIInteractableObject = hit.transform.GetComponentInParent<IInteractable>();

            if(currentIInteractableObject == null)
            {
                currentIHoldInteractable = hit.transform.GetComponentInParent<IHoldInteractable>();
               
            }
           
           


        }
       
    }
}
