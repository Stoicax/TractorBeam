using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerToolController : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private LayerMask toolLayerMask;
    [SerializeField] private DismantleTool currentTool;

    [SerializeField] private PlayerEquipment playerEquipment;
    [SerializeField] private Transform toolHolder;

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
    

     if(isUsingTool && currentTool != null &&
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

        currentTool.Initialize(toolData);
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


        currentTool.TryUse(GetTarget());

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


   
    private ScrapItem GetTarget()
    {
        RaycastHit hit;


        if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward, out hit, currentTool.ToolData.Range, toolLayerMask))
        {

           
            return hit.transform.gameObject.GetComponentInParent<ScrapItem>();
            
           

        }

        return null;
    }

}
