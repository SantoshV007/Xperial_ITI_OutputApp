using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tracks assessment step progress with a slider and a "completed/total" label.
/// The slider always moves smoothly, and the label only updates after the
/// slider animation finishes.
/// </summary>
public class Steps_Progress_Tracker : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Slider that shows how many steps are completed.")]
    [SerializeField]
    private Slider progressSlider;

    [Tooltip("Text that shows the completed steps in the form completed/total, for example 2/9.")]
    [SerializeField]
    private TMP_Text progressText;

    [Header("Steps")]
    [Tooltip("Total number of steps in the assessment.")]
    [Min(1)]
    [SerializeField]
    private int totalSteps = 9;

    [Header("Animation")]
    [Tooltip("Seconds the slider takes to move to its next position.")]
    [Min(0f)]
    [SerializeField]
    private float movementDuration = 0.35f;

    [Tooltip("Easing used while the slider moves.")]
    [SerializeField]
    private Ease movementEase = Ease.OutQuad;

    private int completedSteps;
    private Tween sliderTween;

    /// <summary>Number of steps completed so far.</summary>
    public int CompletedSteps => completedSteps;

    /// <summary>Total number of steps.</summary>
    public int TotalSteps => totalSteps;

    private void Start()
    {
        totalSteps = Mathf.Max(1, totalSteps);
        completedSteps = Mathf.Clamp(completedSteps, 0, totalSteps);

        // Start at the current progress without animating.
        if (progressSlider != null)
        {
            progressSlider.value = GetSliderTarget(completedSteps);
        }

        UpdateText();
    }

    private void OnValidate()
    {
        totalSteps = Mathf.Max(1, totalSteps);
    }

    /// <summary>
    /// Marks one more step as completed and smoothly moves the slider to the
    /// next division. The text is updated once the movement finishes.
    /// </summary>
    public void StepCompleted()
    {
        if (completedSteps >= totalSteps)
        {
            return;
        }

        completedSteps++;
        AnimateSlider();
    }

    /// <summary>
    /// Resets the progress to zero and smoothly returns the slider to the
    /// start. The text is updated once the movement finishes.
    /// </summary>
    public void ResetSteps()
    {
        completedSteps = 0;
        AnimateSlider();
    }

    private void AnimateSlider()
    {
        if (progressSlider == null)
        {
            UpdateText();
            return;
        }

        float target = GetSliderTarget(completedSteps);

        // Retarget from the current value so rapid calls stay smooth.
        sliderTween?.Kill();

        if (movementDuration <= 0f)
        {
            progressSlider.value = target;
            UpdateText();
            return;
        }

        sliderTween = DOTween.To(
                () => progressSlider.value,
                value => progressSlider.value = value,
                target,
                movementDuration)
            .SetEase(movementEase)
            .SetLink(gameObject)
            .OnComplete(UpdateText);
    }

    private float GetSliderTarget(int stepCount)
    {
        if (progressSlider == null)
        {
            return 0f;
        }

        float ratio = totalSteps > 0 ? Mathf.Clamp01((float)stepCount / totalSteps) : 0f;
        return Mathf.Lerp(progressSlider.minValue, progressSlider.maxValue, ratio);
    }

    private void UpdateText()
    {
        if (progressText != null)
        {
            progressText.text = $"{completedSteps}/{totalSteps}";
        }
    }
}
