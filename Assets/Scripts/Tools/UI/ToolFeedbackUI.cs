using UnityEngine;
using TMPro;

public class ToolFeedbackUI : MonoBehaviour
{
    [SerializeField] private TMP_Text feedbackText;
    [SerializeField] private float displayDuration = 1.5f;

    private float remainingTime;

    public void ShowMessage(string message)
    {
        feedbackText.text = message;

        feedbackText.gameObject.SetActive(true);

        remainingTime = displayDuration;

    }

    private void Update()
    {
        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0)
        {
            feedbackText.gameObject.SetActive(false);
            return;
        }
          


    }
}