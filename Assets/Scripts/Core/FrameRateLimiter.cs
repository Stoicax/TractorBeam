using UnityEngine;

public class FrameRateLimiter : MonoBehaviour
{
    [SerializeField, Min(1)] private int targetFPS = 75;

    private void Awake()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFPS;
    }
}