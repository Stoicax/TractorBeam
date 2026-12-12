using UnityEngine;
using MoreMountains.Tools;
using MoreMountains.Feedbacks;

public class ToolCooldownUI : MonoBehaviour
{
    [SerializeField] private PlayerToolController toolController;
    [SerializeField] private MMProgressBar cooldownBar;
    [SerializeField] private GameObject cooldownVisual;

    [SerializeField] private MMF_Player cooldownCompleteFeedback;

    private bool wasOnCooldown;
    private DismantleTool previousTool;

    private void Update()
    {
       
        var currrentTool = toolController.CurrentTool;

        bool isOnCooldown = currrentTool != null
                    && currrentTool.IsOnCooldown;

        if (currrentTool != null &&
     currrentTool == previousTool &&
     wasOnCooldown &&
     !isOnCooldown)
        {
            cooldownCompleteFeedback.PlayFeedbacks();
        }




        previousTool = currrentTool;
        wasOnCooldown = isOnCooldown;

        if (!isOnCooldown)
        {
            cooldownVisual.SetActive(false);
            return;
        }

        cooldownVisual.SetActive(true);
        cooldownBar.SetBar01(currrentTool.CooldownProgress);
       

    }
}