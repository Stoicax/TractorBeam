using UnityEngine;
using TraversalPro;

[DefaultExecutionOrder(-2100)]
public class PlayerMovementModifier : MonoBehaviour
{
    [SerializeField] private CharacterRun characterRun;
    [SerializeField] private PlayerScrapCarrier scrapCarrier;

    private float baseRunSpeed;
    private float baseSprintSpeed;

    private void Awake()
    {
        if (characterRun == null || scrapCarrier == null)
        {
            Debug.LogError("Missing movement references", this);
            enabled = false;
            return;
        }

        baseRunSpeed = characterRun.runSpeed;
        baseSprintSpeed = characterRun.sprintSpeed;
    }

    private void FixedUpdate()
    {
        float multiplier = scrapCarrier.MovementMultiplier;

        characterRun.runSpeed = baseRunSpeed * multiplier;
        characterRun.sprintSpeed = baseSprintSpeed * multiplier;
    }

    private void OnDisable()
    {
        if (characterRun == null || scrapCarrier == null)
            return;

        characterRun.runSpeed = baseRunSpeed;
        characterRun.sprintSpeed = baseSprintSpeed;
    }
}