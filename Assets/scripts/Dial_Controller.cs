using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public enum RotationAxis
{
    X,
    Y,
    Z
}

[System.Serializable]
public struct DialOption
{
    [Tooltip("Angle (in degrees) the dial goes to.")]
    public float angle;

    [Tooltip("Audio clip played when the dial reaches this angle. Leave empty for no sound.")]
    public AudioClip audioClip;
}

public class Dial_Controller : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Object that will be rotated.")]
    [SerializeField]
    private GameObject dial;

    [Tooltip("Button that moves the dial to the next angle each time it is pressed.")]
    [SerializeField]
    private Button button;

    [Header("Rotation")]
    [Tooltip("Local axis the dial rotates around.")]
    [SerializeField]
    private RotationAxis rotationAxis = RotationAxis.Z;

    [Tooltip("Angles (in degrees) the dial goes through, in order, each with the clip played when it is reached. It moves back down the list after reaching the last angle.")]
    [SerializeField]
    private List<DialOption> optionAngles = new List<DialOption>();

    [Tooltip("Seconds the dial takes to reach the next angle.")]
    [Min(0f)]
    [SerializeField]
    private float rotationDuration = 0.5f;

    [Tooltip("Ease used while the dial rotates.")]
    [SerializeField]
    private Ease rotationEase = Ease.InOutSine;

    [Tooltip("Snap the dial to the first angle when it starts.")]
    [SerializeField]
    private bool startAtFirstAngle = true;

    [Tooltip("Ignore button presses while the dial is already rotating.")]
    [SerializeField]
    private bool ignoreClicksWhileRotating = true;

    [Header("Audio")]
    [Tooltip("AudioSource used for the per-angle clips. If left empty, an AudioSource on this GameObject is used.")]
    [SerializeField]
    private AudioSource audioSource;

    // Index of the angle the dial is currently at (or heading to).
    private int currentIndex;

    // 1 = moving forward through optionAngles, -1 = moving backwards.
    private int direction = 1;

    private Tween rotationTween;

    // Rotation the dial had in the scene, so only the chosen axis is changed.
    private Vector3 initialLocalEulerAngles;

    /// <summary>Index of the angle the dial is currently at.</summary>
    public int CurrentIndex => currentIndex;

    private void Awake()
    {
        if (dial != null)
        {
            initialLocalEulerAngles = dial.transform.localEulerAngles;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void OnEnable()
    {
        if (button != null)
        {
            button.onClick.AddListener(OnButtonClicked);
        }
    }

    private void OnDisable()
    {
        if (button != null)
        {
            button.onClick.RemoveListener(OnButtonClicked);
        }

        rotationTween?.Kill();
        rotationTween = null;

        StopAngleAudio();
    }

    private void Start()
    {
        currentIndex = 0;
        direction = 1;

        if (startAtFirstAngle && optionAngles.Count > 0)
        {
            // The initial snap does not play audio; clips play when the user
            // moves the dial to an angle.
            ApplyAngle(optionAngles[0], false, false);
        }
    }

    private void OnButtonClicked()
    {
        RotateNext();
    }

    /// <summary>
    /// Moves the dial to the next angle in optionAngles. After the last angle
    /// it walks back down the list, then forward again on further presses.
    /// </summary>
    public void RotateNext()
    {
        if (dial == null || optionAngles.Count == 0)
        {
            return;
        }

        if (ignoreClicksWhileRotating && rotationTween != null && rotationTween.IsActive())
        {
            return;
        }

        // The list can be changed in the Inspector while playing.
        currentIndex = Mathf.Clamp(currentIndex, 0, optionAngles.Count - 1);

        currentIndex = GetNextIndex();
        ApplyAngle(optionAngles[currentIndex], true, true);
    }

    private int GetNextIndex()
    {
        if (optionAngles.Count <= 1)
        {
            return 0;
        }

        int nextIndex = currentIndex + direction;

        if (nextIndex >= optionAngles.Count)
        {
            // Last angle reached: reverse and step back one from the end.
            direction = -1;
            nextIndex = optionAngles.Count - 2;
        }
        else if (nextIndex < 0)
        {
            // First angle reached again: go forward from the start.
            direction = 1;
            nextIndex = 1;
        }

        return nextIndex;
    }

    private void ApplyAngle(DialOption option, bool animate, bool playAudio)
    {
        if (dial == null)
        {
            return;
        }

        // The angle is starting to change. If a clip is still playing for the
        // previous angle, stop it and get ready for the next angle's clip.
        if (playAudio)
        {
            StopAngleAudio();
        }

        Vector3 targetEuler = initialLocalEulerAngles;

        switch (rotationAxis)
        {
            case RotationAxis.X:
                targetEuler.x = option.angle;
                break;
            case RotationAxis.Y:
                targetEuler.y = option.angle;
                break;
            default:
                targetEuler.z = option.angle;
                break;
        }

        rotationTween?.Kill();
        rotationTween = null;

        if (!animate || rotationDuration <= 0f)
        {
            dial.transform.localEulerAngles = targetEuler;

            if (playAudio)
            {
                PlayAngleAudio(option.audioClip);
            }

            return;
        }

        AudioClip clip = option.audioClip;
        rotationTween = dial.transform
            .DOLocalRotate(targetEuler, rotationDuration, RotateMode.Fast)
            .SetEase(rotationEase)
            .SetLink(gameObject)
            .OnComplete(() =>
            {
                // The angle has been reached: play its clip.
                if (playAudio)
                {
                    PlayAngleAudio(clip);
                }
            });
    }

    private void PlayAngleAudio(AudioClip clip)
    {
        if (audioSource == null || clip == null)
        {
            return;
        }

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }

    private void StopAngleAudio()
    {
        if (audioSource == null)
        {
            return;
        }

        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        // Clear the clip so the source is ready for the next angle's clip.
        audioSource.clip = null;
    }
}
