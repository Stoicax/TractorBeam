using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{


    public void InteractInput(InputAction.CallbackContext context)
    {
        if (!isActiveAndEnabled) return;

        if(context.phase == InputActionPhase.Started)
        {
            StartInteraction();
        }
    }




    public void StartInteraction()
    {
        if (ShouldInteract())
        {
            PerformInteraction();
        }
        
    }

    bool ShouldInteract()
    {





        return false;
    }


    private void PerformInteraction()
    {

    }


    private void StopInteraction()
    {

    }



}
