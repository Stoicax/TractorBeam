using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;


public class PlayerToolController : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LayerMask toolLayerMask;
    [SerializeField] private DismantleTool currentTool;
    private IHighlightable highlightedTarget;
   

    [SerializeField] private PlayerEquipment playerEquipment;
    [SerializeField] private Transform toolHolder;
    [SerializeField] private ToolStatsManager toolStatsManager;
    [SerializeField] private ToolFeedbackUI toolFeedbackUI;

    private bool isUsingTool;

    public DismantleTool CurrentTool => currentTool;
    public bool IsUsingTool => isUsingTool;


    private void Awake()
    {
        if (playerCamera == null)
        {
            Debug.LogError("Cam not assigned");
        }
    }

   
    private void RefreshHighlight()
    {
        var target = GetTarget<IHighlightable>();

        if (target == highlightedTarget)
            return;

        if (highlightedTarget is MonoBehaviour previous && previous != null)
        {
            highlightedTarget.SetHighlighted(false);
        }


        highlightedTarget = target;
        if (highlightedTarget != null)
        {
            highlightedTarget.SetHighlighted(true);
        }
    }

    private void OnEnable()
    {
        playerEquipment.OnActiveEquipmentChanged += RefreshCurrentTool;
        RefreshCurrentTool();
    }

    private void OnDisable()
    {
        playerEquipment.OnActiveEquipmentChanged -= RefreshCurrentTool;
        ClearCurrentTool();
    }

    private void Update() {

        RefreshHighlight();

        if (isUsingTool && currentTool != null &&
    currentTool.ToolData != null && currentTool.ToolData.ToolUseMode == ToolUseMode.Continuous){

        TryUseCurrentTool();
     }

      

       
    }


    private void RefreshCurrentTool()
    {
        ClearCurrentTool();

        if (playerEquipment.ActiveEquipment is not ToolData toolData)
            return;

        if (toolData.HeldPrefab == null || toolHolder == null)
            return;

        currentTool = Instantiate(toolData.HeldPrefab, toolHolder);

        currentTool.transform.localPosition = Vector3.zero;
        currentTool.transform.localRotation = Quaternion.identity;

        currentTool.Initialize(toolData, toolStatsManager);
    }

    private void ClearCurrentTool()
    {
        isUsingTool = false;

        if (currentTool != null)
        {
            currentTool.gameObject.SetActive(false);
            Destroy(currentTool.gameObject);
        }

        currentTool = null;
    }

    private void TryUseCurrentTool()
    {
        if (!ShouldInteract())
            return;
        var target = GetTarget<ScrapItem>();

        if (target == null)
            return;

        if (!target.CanDismantle(currentTool.ToolData.ToolType))
        {
            toolFeedbackUI.ShowMessage("Incorrect tool");
            return;
        }

        currentTool.TryUse(target);

    }

  

    public void InteractInput(InputAction.CallbackContext context)
    {
        if (!isActiveAndEnabled) return;

      
        if (context.phase == InputActionPhase.Started)
        {
            
                Interact();
            
        }


        if (context.phase == InputActionPhase.Canceled)
        {
           
                isUsingTool = false;
            
        }
    }
  
    bool ShouldInteract()
    {

        return currentTool != null  && currentTool.CanUse() && playerCamera != null ;
    }



    private void Interact()
    {
        if (currentTool == null || currentTool.ToolData == null)
            return;

        
            isUsingTool = true;
        
        TryUseCurrentTool();
       

       
    }

  

    private T GetTarget<T>() where T : class
    {
        RaycastHit hit;


        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, currentTool.CurrentRange, toolLayerMask))
        {


            return hit.collider.GetComponentInParent<T>();



        }

        return null;
    }

}

public interface IHighlightable
{
    void SetHighlighted(bool highlighted);
}
