using UnityEngine;
using UnityEngine.UI;

public class SliderAudioSmoothFade : MonoBehaviour
{
    [Header("References")]
    public Slider slider;
    public AudioSource audioSource;

    [Header("Fade Settings")]
    public float targetVolume = 0.8f;
    public float fadeInDuration = 0.08f;
    public float fadeOutDuration = 0.12f;
    public float stopDelay = 0.05f;

    [Header("Pitch / Speed Settings")]
    [Tooltip("The normal pitch when moving slowly")]
    public float basePitch = 1.0f;

    [Tooltip("The maximum pitch when moving very fast")]
    public float maxPitch = 1.5f;

    [Tooltip("How fast the slider needs to move to reach maxPitch. Tweak this based on your slider's Min/Max values!")]
    public float speedThreshold = 2.0f;

    [Tooltip("How smoothly the pitch transitions (Higher = snappier, Lower = smoother)")]
    public float pitchSmoothing = 10f;

    private float lastChangeTime;
    private bool isMoving = false;
    private float lastValue;

    void Start()
    {
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        audioSource.volume = 0f;
        audioSource.pitch = basePitch; // Start at normal pitch

        lastValue = slider.value;
    }

    void Update()
    {
        float currentValue = slider.value;

        // 1. CHECK FOR MOVEMENT & CALCULATE SPEED
        if (currentValue != lastValue)
        {
            isMoving = true;
            lastChangeTime = Time.time;

            // Calculate how fast the slider is moving (Value change per second)
            float delta = Mathf.Abs(currentValue - lastValue);
            float currentSpeed = 0f;

            // Guard against division by zero on the very first frame
            if (Time.deltaTime > 0.0001f)
            {
                currentSpeed = delta / Time.deltaTime;
            }

            // Map the speed to a 0-1 range based on our threshold
            float normalizedSpeed = Mathf.Clamp01(currentSpeed / speedThreshold);

            // Calculate the target pitch based on that speed
            float targetPitch = Mathf.Lerp(basePitch, maxPitch, normalizedSpeed);

            // Smoothly interpolate the actual pitch to prevent jittering
            audioSource.pitch = Mathf.Lerp(audioSource.pitch, targetPitch, Time.deltaTime * pitchSmoothing);

            lastValue = currentValue; // Update tracker for next frame
        }
        else
        {
            if (Time.time - lastChangeTime > stopDelay)
            {
                isMoving = false;
            }
        }

        // 2. HANDLE THE FADING & PITCH RESET LOGIC
        if (isMoving)
        {
            // --- FADE IN ---
            if (audioSource.volume < targetVolume)
            {
                audioSource.volume += (targetVolume / fadeInDuration) * Time.deltaTime;
                if (audioSource.volume > targetVolume) audioSource.volume = targetVolume;
            }

            if (!audioSource.isPlaying)
            {
                audioSource.volume = 0f;
                audioSource.Play();
            }
        }
        else
        {
            // --- FADE OUT ---
            if (audioSource.isPlaying && audioSource.volume > 0f)
            {
                audioSource.volume -= (targetVolume / fadeOutDuration) * Time.deltaTime;

                if (audioSource.volume <= 0f)
                {
                    audioSource.volume = 0f;
                    audioSource.Stop();
                }
            }

            // --- RESET PITCH ---
            // When not moving, smoothly return the pitch to normal so it's ready for the next drag
            audioSource.pitch = Mathf.Lerp(audioSource.pitch, basePitch, Time.deltaTime * pitchSmoothing);
        }
    }
}