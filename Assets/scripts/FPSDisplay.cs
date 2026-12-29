using UnityEngine;
using TMPro;

public class FPSDisplay : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI fpsText;

    [SerializeField]
    private float updateInterval = 0.5f;

    private int frameCount;
    private float elapsedTime;

    private void Update()
    {
        frameCount++;
        elapsedTime += Time.unscaledDeltaTime;

        if (elapsedTime >= updateInterval)
        {
            float fps = frameCount / elapsedTime;
            fpsText.text = $"{fps:F1} FPS";
            frameCount = 0;
            elapsedTime = 0f;
        }
    }
}
