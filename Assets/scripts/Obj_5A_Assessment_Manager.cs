using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class Obj_5A_Assessment_Manager : MonoBehaviour
{
    public enum Obj_5A_AssessmentSteps
    {
        Step1,
        Step2,
        Step3,
        Step4,
        Step5,
        Step6,
        Step7,
        Step8,
        Step9,
    }

    /// <summary>
    /// Selects what starts the automatic completion of a step's remaining buttons.
    /// Each step sequence picks one of these options.
    /// </summary>
    public enum AutoCompleteTriggerMode
    {
        [InspectorName("1 - Click Anywhere Else (Default)")]
        ClickAnywhereElse = 0,

        [InspectorName("2 - Click Specific Button")]
        ClickSpecificButton = 1,

        [InspectorName("3 - Click Specific GameObject")]
        ClickSpecificGameObject = 2
    }

    /// <summary>
    /// One button in a step's ordered sequence. The interval is the delay that is
    /// used before this button is pressed when the sequence plays itself.
    /// </summary>
    [Serializable]
    public class StepButtonEntry
    {
        [Tooltip("Button that must be pressed.")]
        public Button button;

        [Tooltip("Seconds to wait before this button is pressed automatically.")]
        [Min(0f)]
        public float autoCompleteInterval = 0.75f;
    }

    /// <summary>
    /// Ordered list of buttons that belongs to one assessment step, together with
    /// the wrong order dialogue that is unique to that step.
    /// </summary>
    [Serializable]
    public class StepButtonSequence
    {
        [Tooltip("The assessment step this ordered button list belongs to.")]
        public Obj_5A_AssessmentSteps step = Obj_5A_AssessmentSteps.Step1;

        [Tooltip("Buttons that must be pressed in exactly this order. Each entry has its own auto-complete delay.")]
        public List<StepButtonEntry> orderedButtons = new List<StepButtonEntry>();

        [Header("Wrong Order Dialogue (unique to this step)")]
        [Tooltip("GameObject that is enabled when a button of this step is clicked out of order.")]
        public GameObject dialogueBox;

        [Tooltip("First dialogue button. It only closes this step's dialogue.")]
        public Button dialogueButtonA;

        [Tooltip("Second dialogue button. It only closes this step's dialogue.")]
        public Button dialogueButtonB;

        [Header("Auto Complete Trigger (unique to this step)")]
        [Tooltip("Selects how auto-complete is triggered for this step.")]
        public AutoCompleteTriggerMode autoCompleteTrigger = AutoCompleteTriggerMode.ClickAnywhereElse;

        [Tooltip("Button whose click starts auto-complete. Used by option 2. Only the click is detected: the button's own onClick is disabled and never runs.")]
        public Button autoCompleteTriggerButton;

        [Tooltip("GameObject whose click counts as an auto-complete attempt. Used by option 3: the allowed attempts show the dialogue and the next click auto-completes without it.")]
        public GameObject autoCompleteTriggerObject;

        [Header("Auto Complete (unique to this step)")]
        [Tooltip("Number of allowed attempts before the remaining sequence plays automatically. Mode 1 counts unexpected clicks, mode 2 counts trigger-button clicks, mode 3 counts trigger-object clicks. Dialogue-box button clicks never count.")]
        [Min(1)]
        public int autoCompletePressThreshold = 3;

        [Header("Auto Complete Events (unique to this step)")]
        [Tooltip("Invoked when auto-complete is triggered for this step. Set the listeners in the Inspector.")]
        public UnityEvent onAutoCompleteStarted;

        [Tooltip("Invoked when this step is left (the step changes) without auto-complete having been triggered for it.")]
        public UnityEvent onStepChangedWithoutAutoComplete;
    }

    private class ButtonSubscription
    {
        public Button button;
        public UnityAction action;
    }

    [Header("Current State")]
    [Tooltip("Step that is currently being assessed.")]
    public Obj_5A_AssessmentSteps currentStep = Obj_5A_AssessmentSteps.Step1;

    [Tooltip("Clicks on these buttons are always ignored by the assessment flow (navigation, hints, etc.).")]
    public List<Button> controlButtons = new List<Button>();

    [Header("Per Step Button Order And Dialogue")]
    [Tooltip("One entry per assessment step. Each entry holds that step's ordered buttons, its own dialogue box and its own auto-complete settings.")]
    public List<StepButtonSequence> stepSequences = new List<StepButtonSequence>();

    [Header("Behaviour")]
    [Tooltip("Jump to the next configured step automatically once a step's sequence is complete.")]
    public bool autoAdvanceStep = true;

    [Header("Button Use Animation")]
    [Tooltip("Seconds for the button to travel to the centre of the screen.")]
    [Min(0f)]
    public float buttonUseMoveDuration = 0.25f;

    [Tooltip("Seconds for the button to shrink.")]
    [Min(0f)]
    public float buttonUseShrinkDuration = 0.12f;

    [Tooltip("Seconds to wait after the button reaches the centre of the screen before shrinking.")]
    [Min(0f)]
    public float buttonUseCentreHoldDuration = 0.3f;

    [Tooltip("Seconds for the button to grow while it fades out.")]
    [Min(0f)]
    public float buttonUseGrowDuration = 0.2f;

    [Tooltip("Scale multiplier for the smaller pose.")]
    [Range(0.1f, 1f)]
    public float buttonUseShrinkScale = 0.8f;

    [Tooltip("Scale multiplier for the larger pose.")]
    [Range(1f, 3f)]
    public float buttonUseGrowScale = 1.2f;

    [Tooltip("Ease used while the button travels to the centre.")]
    public Ease buttonUseMoveEase = Ease.OutQuad;

    [Tooltip("Ease used while the button shrinks and grows.")]
    public Ease buttonUseScaleEase = Ease.InOutQuad;

    [Tooltip("Optional AudioSource used for the button use sound.")]
    public AudioSource buttonUseAudioSource;

    [Tooltip("Optional clip played when a button is used.")]
    public AudioClip buttonUseAudioClip;

    public GameObject workCompletedButton;

    [Header("Events")]
    public UnityEvent onWrongOrder;
    public UnityEvent onStepCompleted;
    public UnityEvent onSequenceCompleted;
    public UnityEvent onAutoCompleteStarted;
    public UnityEvent onStepChangedWithoutAutoComplete;

    private readonly Dictionary<Obj_5A_AssessmentSteps, StepButtonSequence> sequenceLookup =
        new Dictionary<Obj_5A_AssessmentSteps, StepButtonSequence>();

    // Steps whose auto-complete was triggered. A step in this set must not
    // raise the "changed without auto-complete" event when it is left.
    private readonly HashSet<Obj_5A_AssessmentSteps> autoCompleteTriggeredSteps =
        new HashSet<Obj_5A_AssessmentSteps>();

    private readonly Dictionary<Obj_5A_AssessmentSteps, int> stepProgress =
        new Dictionary<Obj_5A_AssessmentSteps, int>();

    private readonly Dictionary<Obj_5A_AssessmentSteps, int> dialoguePressCounts =
        new Dictionary<Obj_5A_AssessmentSteps, int>();

    private readonly HashSet<Button> controlButtonSet = new HashSet<Button>();
    private readonly List<ButtonSubscription> sequenceButtonSubscriptions = new List<ButtonSubscription>();
    private readonly List<ButtonSubscription> dialogueButtonSubscriptions = new List<ButtonSubscription>();

    // Mode 2 trigger buttons are detected by raycast only. Their Button component
    // is disabled so clicking them never invokes onClick or any of its listeners.
    private readonly Dictionary<Button, bool> autoCompleteTriggerButtonOriginalEnabled =
        new Dictionary<Button, bool>();

    // Reused while resolving what the last pointer/touch pressed.
    private readonly List<RaycastResult> pointerRaycastResults = new List<RaycastResult>();

    // Buttons that are currently playing their "used" animation.
    private readonly HashSet<Button> animatingButtons = new HashSet<Button>();

    // Full-screen, transparent overlay that swallows every UI touch while the
    // auto-complete coroutine is pressing the buttons on its own.
    private GameObject inputBlocker;

    private Obj_5A_AssessmentSteps observedStep;
    private bool isAutoCompleting;
    private bool autoClickInProgress;
    private Coroutine autoCompleteRoutine;

    /// <summary>True while the remaining buttons are being pressed automatically.</summary>
    public bool IsAutoCompleting => isAutoCompleting;

    /// <summary>How many auto-complete attempts the current step has counted since that step started.</summary>
    public int DialogueRepeatPresses => GetDialoguePresses(currentStep);

    private void Awake()
    {
        BuildSequenceLookup();
        EnsureProgressForAllSteps();

        observedStep = currentStep;
    }

    private void OnEnable()
    {
        BuildSequenceLookup();
        EnsureProgressForAllSteps();

        RegisterSequenceButtonListeners();
        RegisterDialogueButtonListeners();
        RegisterAutoCompleteTriggerListeners();
    }

    private void Start()
    {
        // Dialogues must only appear after a wrong click.
        HideAllDialogues();
    }

    private void OnDisable()
    {
        UnregisterSequenceButtonListeners();
        UnregisterDialogueButtonListeners();
        UnregisterAutoCompleteTriggerListeners();
        AbortAutoComplete();
    }

    private void OnDestroy()
    {
        if (inputBlocker != null)
        {
            Destroy(inputBlocker);
        }
    }

    private void Update()
    {
        // currentStep is public, so another script can change it at any time.
        if (observedStep != currentStep)
        {
            Obj_5A_AssessmentSteps previousStep = observedStep;
            observedStep = currentStep;

            // A running auto-complete is not cancelled by a step change; it has
            // to finish the step that started it.
            if (!isAutoCompleting)
            {
                AbortAutoComplete();
            }

            HideAllDialogues();

            // The press counter only resets when a step starts.
            dialoguePressCounts[currentStep] = 0;

            // The previous step's option 2 trigger button is restored and the
            // new step's trigger button (if any) is disabled.
            RefreshAutoCompleteTriggerButtons();

            NotifyStepChangedWithoutAutoComplete(previousStep, currentStep);
        }

        DetectUnexpectedPointerDown();
    }

    // ------------------------------------------------------------------
    // Public API
    // ------------------------------------------------------------------

    /// <summary>Moves to another step and optionally restarts that step's progress and press counter.</summary>
    public void SetCurrentStep(Obj_5A_AssessmentSteps step, bool restartStep = true)
    {
        Obj_5A_AssessmentSteps previousStep = currentStep;

        HideAllDialogues();

        currentStep = step;
        observedStep = step;

        // The press counter belongs to the step and always restarts with it.
        dialoguePressCounts[step] = 0;

        if (restartStep)
        {
            stepProgress[step] = 0;
            autoCompleteTriggeredSteps.Remove(step);
        }

        RefreshAutoCompleteTriggerButtons();

        NotifyStepChangedWithoutAutoComplete(previousStep, step);
    }


    public void SetCurrentStep2()
    {
        SetCurrentStep(Obj_5A_AssessmentSteps.Step2, false);
    }

    public void SetCurrentStep5()
    {
        SetCurrentStep(Obj_5A_AssessmentSteps.Step5, false);
    }

    public void SetCurrentStep6()
    {
        SetCurrentStep(Obj_5A_AssessmentSteps.Step6, false);
    }

    /// <summary>Restarts the current step without changing currentStep.</summary>
    public void RestartCurrentStep()
    {
        AbortAutoComplete();
        HideAllDialogues();

        stepProgress[currentStep] = 0;
        dialoguePressCounts[currentStep] = 0;
        autoCompleteTriggeredSteps.Remove(currentStep);

        RefreshAutoCompleteTriggerButtons();
    }

    /// <summary>Presses all remaining buttons of the current step automatically.</summary>
    public void AutoCompleteCurrentStep()
    {
        StartAutoCompleteForCurrentStep();
    }

    /// <summary>Shows the dialogue box that belongs to the current step.</summary>
    public void ShowDialogue()
    {
        ShowDialogue(currentStep);
    }

    public void enableWorkCompletedButton()
    {
        if (workCompletedButton != null)
        {
            workCompletedButton.transform.DOScale(Vector3.zero, 0f);
            workCompletedButton.SetActive(true);
            workCompletedButton.transform.DOScale(Vector3.one, 0.5f);
        }
    }

    /// <summary>Shows the dialogue box that belongs to the given step.</summary>
    public void ShowDialogue(Obj_5A_AssessmentSteps step)
    {
        StepButtonSequence sequence = GetSequence(step);
        if (sequence != null && sequence.dialogueBox != null)
        {
            sequence.dialogueBox.SetActive(true);
        }
    }

    /// <summary>Hides the dialogue box that belongs to the current step.</summary>
    public void HideDialogue()
    {
        HideDialogue(currentStep);
    }

    /// <summary>Hides the dialogue box that belongs to the given step.</summary>
    public void HideDialogue(Obj_5A_AssessmentSteps step)
    {
        StepButtonSequence sequence = GetSequence(step);
        if (sequence != null && sequence.dialogueBox != null)
        {
            sequence.dialogueBox.SetActive(false);
        }
    }

    /// <summary>Hides every step's dialogue box.</summary>
    public void HideAllDialogues()
    {
        foreach (StepButtonSequence sequence in sequenceLookup.Values)
        {
            if (sequence != null && sequence.dialogueBox != null)
            {
                sequence.dialogueBox.SetActive(false);
            }
        }
    }

    /// <summary>Returns the button that has to be pressed next for the given step.</summary>
    public Button GetCurrentButton(Obj_5A_AssessmentSteps step)
    {
        StepButtonEntry entry = GetCurrentEntry(step);
        return entry != null ? entry.button : null;
    }

    /// <summary>
    /// True when auto-complete has been triggered for the given step since it
    /// was last started, so rewards that are only for manual completion can be
    /// skipped. Accepts the score card step id strings, for example "1".."9".
    /// </summary>
    public bool WasStepAutoCompleted(string stepId)
    {
        if (string.IsNullOrWhiteSpace(stepId))
        {
            return false;
        }

        string trimmed = stepId.Trim();

        // Step ids are 1-based strings ("1" is Step1), while the enum starts at 0.
        if (int.TryParse(trimmed, out int number))
        {
            int enumIndex = number - 1;
            if (Enum.IsDefined(typeof(Obj_5A_AssessmentSteps), enumIndex))
            {
                return autoCompleteTriggeredSteps.Contains((Obj_5A_AssessmentSteps)enumIndex);
            }

            return false;
        }

        return Enum.TryParse(trimmed, true, out Obj_5A_AssessmentSteps step) &&
            autoCompleteTriggeredSteps.Contains(step);
    }

    /// <summary>True when every button of the given step has been pressed in order.</summary>
    public bool IsStepComplete(Obj_5A_AssessmentSteps step)
    {
        if (!sequenceLookup.TryGetValue(step, out StepButtonSequence sequence) ||
            sequence == null ||
            sequence.orderedButtons == null ||
            sequence.orderedButtons.Count == 0)
        {
            return false;
        }

        return GetProgress(step) >= sequence.orderedButtons.Count;
    }

    /// <summary>How many auto-complete attempts the given step has counted.</summary>
    public int GetDialoguePresses(Obj_5A_AssessmentSteps step)
    {
        return dialoguePressCounts.TryGetValue(step, out int count) ? count : 0;
    }

    // ------------------------------------------------------------------
    // Button use animation
    // ------------------------------------------------------------------

    /// <summary>
    /// Plays the "used" animation on a button: it moves to the centre of the
    /// screen, shrinks, then grows and fades out before being disabled.
    /// </summary>
    public void AnimateButtonUse(Button button)
    {
        if (button == null || animatingButtons.Contains(button))
        {
            return;
        }

        if (!(button.transform is RectTransform buttonRect))
        {
            return;
        }

        animatingButtons.Add(button);

        Canvas canvas = button.GetComponentInParent<Canvas>();
        RectTransform originalParent = buttonRect.parent as RectTransform;
        int originalSiblingIndex = buttonRect.GetSiblingIndex();

        Vector2 originalAnchorMin = buttonRect.anchorMin;
        Vector2 originalAnchorMax = buttonRect.anchorMax;
        Vector2 originalPivot = buttonRect.pivot;
        Vector2 originalAnchoredPosition = buttonRect.anchoredPosition;
        Vector3 originalLocalScale = buttonRect.localScale;
        Quaternion originalLocalRotation = buttonRect.localRotation;

        CanvasGroup canvasGroup = button.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = button.gameObject.AddComponent<CanvasGroup>();
        }

        // Block clicks without disabling the button, because setting interactable
        // to false would trigger the Button's disabled tint and fade it early.
        bool originalBlocksRaycasts = canvasGroup.blocksRaycasts;
        canvasGroup.blocksRaycasts = false;

        // The pressed/selected tint of the Button changes the graphic's alpha
        // too, so freeze it on the normal tint. This way the CanvasGroup fade is
        // the only thing that changes alpha, and only in the second half of grow.
        Selectable.Transition originalTransition = button.transition;
        button.transition = Selectable.Transition.None;

        Graphic targetGraphic = button.targetGraphic;
        if (targetGraphic != null)
        {
            targetGraphic.CrossFadeColor(
                button.colors.normalColor * button.colors.colorMultiplier,
                0f,
                true,
                true);
        }

        float originalAlpha = canvasGroup.alpha;
        canvasGroup.alpha = 1f;

        RectTransform animationRoot = canvas != null
            ? canvas.rootCanvas.transform as RectTransform
            : originalParent;

        if (animationRoot != null && buttonRect.parent != animationRoot)
        {
            // Keep the button visible even if its original parent clips it.
            buttonRect.SetParent(animationRoot, true);
        }

        buttonRect.SetAsLastSibling();

        Vector2 screenCentre = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        Vector3 targetWorldPosition = buttonRect.position;

        if (animationRoot != null)
        {
            Camera canvasCamera = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? canvas.worldCamera
                : null;

            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    animationRoot,
                    screenCentre,
                    canvasCamera,
                    out Vector3 worldCentre))
            {
                targetWorldPosition = worldCentre;
            }
        }

        Vector3 baseScale = buttonRect.localScale;
        Vector3 shrinkScale = baseScale * Mathf.Max(0.01f, buttonUseShrinkScale);
        Vector3 growScale = baseScale * Mathf.Max(0.01f, buttonUseGrowScale);

        buttonRect.DOKill();
        canvasGroup.DOKill();

        Sequence sequence = DOTween.Sequence();
        sequence.SetUpdate(true);
        sequence.Append(buttonRect.DOMove(targetWorldPosition, buttonUseMoveDuration).SetEase(buttonUseMoveEase));
        sequence.AppendInterval(buttonUseCentreHoldDuration);
        sequence.Append(buttonRect.DOScale(shrinkScale, buttonUseShrinkDuration).SetEase(buttonUseScaleEase));
        sequence.AppendCallback(PlayButtonUseAudio);
        sequence.Append(buttonRect.DOScale(growScale, buttonUseGrowDuration).SetEase(buttonUseScaleEase));

        // Keep alpha at 1 during the first half of the grow, then fade it to 0
        // during the second half.
        float growStartTime = buttonUseMoveDuration + buttonUseCentreHoldDuration + buttonUseShrinkDuration;
        float fadeDuration = Mathf.Max(0f, buttonUseGrowDuration * 0.5f);
        float fadeStartTime = growStartTime + fadeDuration;

        sequence.Insert(fadeStartTime, canvasGroup.DOFade(0f, fadeDuration).SetEase(buttonUseScaleEase));

        bool animationCompleted = false;

        sequence.OnComplete(() =>
        {
            animationCompleted = true;
            animatingButtons.Remove(button);

            if (button == null)
            {
                return;
            }

            // Restore the button to its original place before disabling it so
            // a later re-enable of the same step looks normal again.
            if (originalParent != null)
            {
                buttonRect.SetParent(originalParent, true);
                buttonRect.SetSiblingIndex(originalSiblingIndex);
            }

            buttonRect.anchorMin = originalAnchorMin;
            buttonRect.anchorMax = originalAnchorMax;
            buttonRect.pivot = originalPivot;
            buttonRect.anchoredPosition = originalAnchoredPosition;
            buttonRect.localScale = originalLocalScale;
            buttonRect.localRotation = originalLocalRotation;

            canvasGroup.alpha = originalAlpha;
            canvasGroup.blocksRaycasts = originalBlocksRaycasts;

            button.transition = originalTransition;

            button.gameObject.SetActive(false);
        });

        // If something kills the sequence early, undo the temporary visual state
        // and allow the button to animate again later.
        sequence.OnKill(() =>
        {
            animatingButtons.Remove(button);

            if (animationCompleted || button == null)
            {
                return;
            }

            if (originalParent != null)
            {
                buttonRect.SetParent(originalParent, true);
                buttonRect.SetSiblingIndex(originalSiblingIndex);
                buttonRect.anchoredPosition = originalAnchoredPosition;
                buttonRect.localScale = originalLocalScale;
                buttonRect.localRotation = originalLocalRotation;
            }

            canvasGroup.alpha = originalAlpha;
            canvasGroup.blocksRaycasts = originalBlocksRaycasts;
            button.transition = originalTransition;
        });
    }

    public void triggerButtonOnClick(Button currentButton)
    {
        StartCoroutine(WaitForButtonClickTrigger(currentButton));
    }

    IEnumerator WaitForButtonClickTrigger(Button currentButton)
    {
        yield return new WaitForSeconds(0.25f); // Wait for 0.5 seconds before triggering the button click

        if (currentButton != null)
        {
            currentButton.onClick.Invoke();
        }
    }

    private void PlayButtonUseAudio()
    {
        if (buttonUseAudioSource == null)
        {
            buttonUseAudioSource = GetComponent<AudioSource>();
        }

        if (buttonUseAudioSource == null)
        {
            return;
        }

        if (buttonUseAudioClip != null)
        {
            buttonUseAudioSource.PlayOneShot(buttonUseAudioClip);
        }
        else if (buttonUseAudioSource.clip != null)
        {
            buttonUseAudioSource.Play();
        }
    }

    // ------------------------------------------------------------------
    // Ordered button handling
    // ------------------------------------------------------------------

    private void OnStepButtonClicked(Obj_5A_AssessmentSteps step, Button button)
    {
        // The coroutine's own clicks must still advance the step that started
        // auto-complete, even if currentStep changed midway.
        bool isAutoClick = isAutoCompleting && autoClickInProgress;

        if (button == null || (!isAutoClick && step != currentStep))
        {
            return;
        }

        // Control buttons never take part in the ordering and never raise the dialogue.
        if (controlButtonSet.Contains(button))
        {
            return;
        }

        StepButtonSequence sequence = GetSequence(step);
        if (sequence == null || sequence.orderedButtons == null || sequence.orderedButtons.Count == 0)
        {
            return;
        }

        if (isAutoCompleting)
        {
            // Ignore real user clicks while the remaining sequence is playing itself.
            // Only the clicks generated by the coroutine are accepted.
            if (!autoClickInProgress)
            {
                return;
            }

            if (button == GetCurrentButton(step))
            {
                AdvanceStep(step, sequence);
            }

            return;
        }

        // Clicks behind this step's dialogue are ignored until it is closed.
        if (sequence.dialogueBox != null && sequence.dialogueBox.activeSelf)
        {
            return;
        }

        Button expectedButton = GetCurrentButton(step);
        if (expectedButton == null)
        {
            return;
        }

        if (button == expectedButton)
        {
            AdvanceStep(step, sequence);
        }
        else
        {
            ShowDialogue(step);
            onWrongOrder?.Invoke();
        }
    }

    private void AdvanceStep(Obj_5A_AssessmentSteps step, StepButtonSequence sequence)
    {
        int nextIndex = GetProgress(step) + 1;
        stepProgress[step] = nextIndex;

        if (nextIndex >= sequence.orderedButtons.Count)
        {
            CompleteStep(step);
        }
    }

    private void CompleteStep(Obj_5A_AssessmentSteps completedStep)
    {
        HideAllDialogues();

        onStepCompleted?.Invoke();

        if (!autoAdvanceStep)
        {
            // The completed step stays current, so its trigger button must be
            // restored now that there is nothing left to auto-complete.
            RefreshAutoCompleteTriggerButtons();
            return;
        }

        // If the step was changed while this step was auto-completing, keep the
        // step that is current now instead of jumping ahead from the old one.
        if (completedStep != currentStep)
        {
            RefreshAutoCompleteTriggerButtons();
            return;
        }

        if (TryGetNextConfiguredStep(completedStep, out Obj_5A_AssessmentSteps nextStep))
        {
            // Internal step change: keep the observed step in sync so Update does not reset progress.
            currentStep = nextStep;
            observedStep = nextStep;

            // The next step starts with a fresh press counter.
            dialoguePressCounts[nextStep] = 0;

            RefreshAutoCompleteTriggerButtons();

            // The step was left normally or through auto-complete; the event
            // itself decides whether auto-complete had been triggered.
            NotifyStepChangedWithoutAutoComplete(completedStep, nextStep);
            return;
        }

        onSequenceCompleted?.Invoke();
        RefreshAutoCompleteTriggerButtons();
    }

    /// <summary>
    /// Fires the previous step's "changed without auto-complete" event when the
    /// step is left without auto-complete having been triggered for it.
    /// </summary>
    private void NotifyStepChangedWithoutAutoComplete(
        Obj_5A_AssessmentSteps previousStep,
        Obj_5A_AssessmentSteps newStep)
    {
        if (previousStep == newStep)
        {
            return;
        }

        if (!autoCompleteTriggeredSteps.Contains(previousStep))
        {
            StepButtonSequence previousSequence = GetSequence(previousStep);
            if (previousSequence != null)
            {
                previousSequence.onStepChangedWithoutAutoComplete?.Invoke();
            }

            onStepChangedWithoutAutoComplete?.Invoke();
        }

        // Each visit to a step starts with no auto-complete recorded.
        autoCompleteTriggeredSteps.Remove(newStep);
    }

    private bool TryGetNextConfiguredStep(Obj_5A_AssessmentSteps fromStep, out Obj_5A_AssessmentSteps nextStep)
    {
        nextStep = fromStep;

        foreach (Obj_5A_AssessmentSteps candidate in Enum.GetValues(typeof(Obj_5A_AssessmentSteps)))
        {
            if ((int)candidate <= (int)fromStep)
            {
                continue;
            }

            if (sequenceLookup.TryGetValue(candidate, out StepButtonSequence sequence) &&
                sequence != null &&
                sequence.orderedButtons != null &&
                sequence.orderedButtons.Count > 0)
            {
                nextStep = candidate;
                return true;
            }
        }

        return false;
    }

    // ------------------------------------------------------------------
    // Unexpected touch handling
    // ------------------------------------------------------------------

    private void DetectUnexpectedPointerDown()
    {
        if (Input.touchCount > 0)
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                if (touch.phase != TouchPhase.Began)
                {
                    continue;
                }

                if (HandlePointerDown(touch.position))
                {
                    return;
                }
            }

            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            HandlePointerDown(Input.mousePosition);
        }
    }

    /// <summary>
    /// Applies the current step's auto-complete trigger mode to a pointer press.
    /// Returns true when the press was consumed.
    /// </summary>
    private bool HandlePointerDown(Vector2 screenPosition)
    {
        if (isAutoCompleting)
        {
            return false;
        }

        StepButtonSequence sequence = GetSequence(currentStep);
        if (sequence == null ||
            sequence.orderedButtons == null ||
            sequence.orderedButtons.Count == 0 ||
            GetProgress(currentStep) >= sequence.orderedButtons.Count)
        {
            return false;
        }

        // While the dialogue is open its own buttons handle the input.
        if (sequence.dialogueBox != null && sequence.dialogueBox.activeSelf)
        {
            return false;
        }

        switch (sequence.autoCompleteTrigger)
        {
            case AutoCompleteTriggerMode.ClickSpecificButton:
                if (sequence.autoCompleteTriggerButton != null &&
                    IsPointerOnGameObject(screenPosition, sequence.autoCompleteTriggerButton.gameObject))
                {
                    // Option 2 counts each trigger-button click as one attempt:
                    // the allowed attempts show the dialogue, and the next one
                    // auto-completes without showing it.
                    HandleAutoCompleteTriggerAttempt(sequence);
                    return true;
                }

                return false;

            case AutoCompleteTriggerMode.ClickSpecificGameObject:
                if (IsPointerOnGameObject(screenPosition, sequence.autoCompleteTriggerObject, true))
                {
                    // Option 3 counts each trigger-object click as one attempt,
                    // exactly like option 2: the allowed attempts show the
                    // dialogue and the next one auto-completes without it.
                    HandleAutoCompleteTriggerAttempt(sequence);
                    return true;
                }

                return false;

            default:
                if (IsUnexpectedPointer(screenPosition))
                {
                    // Mode 1 counts each unexpected click as one attempt: the
                    // allowed attempts show the dialogue, and the next one
                    // auto-completes without showing it.
                    HandleAutoCompleteTriggerAttempt(sequence);
                    return true;
                }

                return false;
        }
    }

    /// <summary>
    /// True when the screen position is not the intended next button and not a
    /// control button, so it must be treated as a wrong interaction.
    /// </summary>
    private bool IsUnexpectedPointer(Vector2 screenPosition)
    {
        if (isAutoCompleting)
        {
            return false;
        }

        StepButtonSequence sequence = GetSequence(currentStep);
        if (sequence == null ||
            sequence.orderedButtons == null ||
            sequence.orderedButtons.Count == 0 ||
            GetProgress(currentStep) >= sequence.orderedButtons.Count)
        {
            return false;
        }

        // While the dialogue is open its own buttons handle the input.
        if (sequence.dialogueBox != null && sequence.dialogueBox.activeSelf)
        {
            return false;
        }

        return !IsPointerOnAllowedButton(screenPosition, sequence);
    }

    /// <summary>
    /// True when the screen position hits the given GameObject or any of its
    /// children, either as UI or as a physics collider in the world.
    /// When <paramref name="requireTopmost"/> is true, another UI element in
    /// front of the target blocks the hit.
    /// </summary>
    private bool IsPointerOnGameObject(Vector2 screenPosition, GameObject target, bool requireTopmost = false)
    {
        if (target == null)
        {
            return false;
        }

        Camera worldCamera = Camera.main;

        EventSystem eventSystem = EventSystem.current;
        if (eventSystem != null)
        {
            PointerEventData eventData = new PointerEventData(eventSystem)
            {
                position = screenPosition
            };

            pointerRaycastResults.Clear();
            eventSystem.RaycastAll(eventData, pointerRaycastResults);

            if (!requireTopmost)
            {
                foreach (RaycastResult result in pointerRaycastResults)
                {
                    if (result.gameObject != null &&
                        IsSameOrChildOf(result.gameObject.transform, target.transform))
                    {
                        return true;
                    }
                }
            }
            else
            {
                // If the topmost UI hit is an interactable control that is not
                // the target, the click belongs to that control. This also
                // covers a button that is parented under the target.
                if (pointerRaycastResults.Count > 0)
                {
                    RaycastResult top = pointerRaycastResults[0];
                    if (top.gameObject != null && !IsHitOnTarget(top.gameObject, target))
                    {
                        Selectable topSelectable = top.gameObject.GetComponentInParent<Selectable>();
                        if (topSelectable != null && topSelectable.IsInteractable())
                        {
                            return false;
                        }
                    }
                }

                // Find the target's own hit and distance, either as UI or as a
                // physics collider.
                int targetIndex = -1;
                float targetDistance = float.PositiveInfinity;

                for (int i = 0; i < pointerRaycastResults.Count; i++)
                {
                    RaycastResult result = pointerRaycastResults[i];
                    if (result.gameObject == null)
                    {
                        continue;
                    }

                    if (IsHitOnTarget(result.gameObject, target) && result.distance < targetDistance)
                    {
                        targetIndex = i;
                        targetDistance = result.distance;
                    }
                }

                // The target may be a world object that is not part of the UI
                // raycast, so also check the physics hit.
                if (worldCamera != null)
                {
                    Ray ray = worldCamera.ScreenPointToRay(screenPosition);
                    if (Physics.Raycast(ray, out RaycastHit hit))
                    {
                        if (IsHitOnTarget(hit.transform.gameObject, target))
                        {
                            if (hit.distance < targetDistance)
                            {
                                targetDistance = hit.distance;
                                targetIndex = -1;
                            }
                        }
                        else if (hit.distance < targetDistance)
                        {
                            // A solid collider is in front of the target.
                            return false;
                        }
                    }
                }

                if (float.IsPositiveInfinity(targetDistance))
                {
                    return false;
                }

                // Any UI hit closer than the target blocks the tap, even when
                // the canvas sorting order puts the target earlier in the list.
                for (int i = 0; i < pointerRaycastResults.Count; i++)
                {
                    RaycastResult result = pointerRaycastResults[i];
                    if (result.gameObject == null ||
                        IsHitOnTarget(result.gameObject, target))
                    {
                        continue;
                    }

                    bool isInFront = result.distance < targetDistance ||
                        (Mathf.Approximately(result.distance, targetDistance) && i < targetIndex);

                    if (isInFront)
                    {
                        // Being in the raycast results means it is interactable
                        // or blocks raycasts, so the tap belongs to it.
                        return false;
                    }
                }

                return true;
            }
        }

        if (worldCamera != null)
        {
            Ray ray = worldCamera.ScreenPointToRay(screenPosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                if (requireTopmost)
                {
                    return IsHitOnTarget(hit.transform.gameObject, target);
                }

                return IsSameOrChildOf(hit.transform, target.transform);
            }
        }

        return false;
    }

    private static bool IsSameOrChildOf(Transform candidate, Transform target)
    {
        if (candidate == null || target == null)
        {
            return false;
        }

        return candidate == target || candidate.IsChildOf(target);
    }

    /// <summary>
    /// True when the hit belongs to the target itself and not to an
    /// interactable control that happens to sit inside or in front of it.
    /// A Button parented under the target is still its own control, so a click
    /// on it must not be treated as a click on the target.
    /// </summary>
    private static bool IsHitOnTarget(GameObject hit, GameObject target)
    {
        if (hit == null || target == null)
        {
            return false;
        }

        if (hit == target)
        {
            return true;
        }

        if (!hit.transform.IsChildOf(target.transform))
        {
            return false;
        }

        // Walk from the hit up to (but not including) the target. Crossing an
        // interactable control means the click belongs to that control.
        Transform current = hit.transform;
        while (current != null && current != target.transform)
        {
            Selectable selectable = current.GetComponent<Selectable>();
            if (selectable != null && selectable.IsInteractable())
            {
                return false;
            }

            current = current.parent;
        }

        return true;
    }

    private bool IsPointerOnAllowedButton(Vector2 screenPosition, StepButtonSequence sequence)
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            return false;
        }

        PointerEventData eventData = new PointerEventData(eventSystem)
        {
            position = screenPosition
        };

        pointerRaycastResults.Clear();
        eventSystem.RaycastAll(eventData, pointerRaycastResults);

        if (pointerRaycastResults.Count == 0)
        {
            // Nothing UI was hit (empty space or the 3D world).
            return false;
        }

        GameObject topHit = pointerRaycastResults[0].gameObject;
        if (topHit == null)
        {
            return false;
        }

        Button expectedButton = GetCurrentButton(currentStep);

        // Walk up from the object that was actually hit so text/icon children
        // of a button are recognised as that button.
        Transform current = topHit.transform;
        while (current != null)
        {
            Button button = current.GetComponent<Button>();

            if (button != null &&
                (button == expectedButton ||
                 button == sequence.dialogueButtonA ||
                 button == sequence.dialogueButtonB ||
                 controlButtonSet.Contains(button)))
            {
                return true;
            }

            current = current.parent;
        }

        return false;
    }

    private void TriggerUnexpectedTouchDialogue()
    {
        ShowDialogue(currentStep);
        onWrongOrder?.Invoke();
    }

    /// <summary>
    /// Counts one auto-complete attempt for a step. The first
    /// <c>autoCompletePressThreshold</c> attempts show the dialogue; the next
    /// attempt auto-completes without showing it. Dialogue-box button clicks
    /// never reach this method, so they are not attempts.
    /// </summary>
    private void HandleAutoCompleteTriggerAttempt(StepButtonSequence sequence)
    {
        if (sequence == null)
        {
            return;
        }

        int attempts = GetDialoguePresses(currentStep) + 1;
        dialoguePressCounts[currentStep] = attempts;

        int threshold = Mathf.Max(1, sequence.autoCompletePressThreshold);

        if (attempts > threshold)
        {
            // The allowed attempts are used up, so this attempt completes the
            // step without showing the dialogue again.
            StartAutoCompleteForCurrentStep();
            return;
        }

        TriggerUnexpectedTouchDialogue();
    }

    // ------------------------------------------------------------------
    // Per step dialogue handling
    // ------------------------------------------------------------------

    private void OnDialogueButtonClicked(Obj_5A_AssessmentSteps step, Button pressedButton)
    {
        StepButtonSequence sequence = GetSequence(step);
        if (sequence == null)
        {
            return;
        }

        // Dialogue buttons only close their own step's dialogue. They never
        // count as auto-complete attempts.
        if (sequence.dialogueBox != null)
        {
            sequence.dialogueBox.SetActive(false);
        }
    }

    private void StartAutoCompleteForCurrentStep()
    {
        StepButtonSequence sequence = GetSequence(currentStep);
        if (sequence == null ||
            sequence.orderedButtons == null ||
            sequence.orderedButtons.Count == 0 ||
            IsStepComplete(currentStep))
        {
            return;
        }

        AbortAutoComplete();

        // Remember that this step's auto-complete ran. If the step is left
        // later, the "changed without auto-complete" event must not fire.
        autoCompleteTriggeredSteps.Add(currentStep);

        autoCompleteRoutine = StartCoroutine(AutoCompleteRemainingButtons(currentStep));

        // Fire this step's own event first so it can be wired in the Inspector.
        sequence.onAutoCompleteStarted?.Invoke();
        onAutoCompleteStarted?.Invoke();
    }

    // ------------------------------------------------------------------
    // Auto complete input blocker
    // ------------------------------------------------------------------

    /// <summary>
    /// Covers the whole screen with a transparent, raycastable graphic so no
    /// user touch can reach any button while the sequence plays itself.
    /// </summary>
    private void ShowInputBlocker()
    {
        if (inputBlocker == null)
        {
            inputBlocker = CreateInputBlocker();
        }

        inputBlocker.SetActive(true);
    }

    private void HideInputBlocker()
    {
        if (inputBlocker != null)
        {
            inputBlocker.SetActive(false);
        }
    }

    private static GameObject CreateInputBlocker()
    {
        GameObject blocker = new GameObject(
            "AutoCompleteInputBlocker",
            typeof(Canvas),
            typeof(CanvasRenderer),
            typeof(GraphicRaycaster),
            typeof(Image));

        // Highest sorting order so it is hit before every other canvas.
        Canvas blockerCanvas = blocker.GetComponent<Canvas>();
        blockerCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
        blockerCanvas.sortingOrder = short.MaxValue;

        RectTransform blockerRect = blocker.GetComponent<RectTransform>();
        blockerRect.anchorMin = Vector2.zero;
        blockerRect.anchorMax = Vector2.one;
        blockerRect.offsetMin = Vector2.zero;
        blockerRect.offsetMax = Vector2.zero;

        // Invisible, but still blocks raycasts.
        Image blockerImage = blocker.GetComponent<Image>();
        blockerImage.color = new Color(0f, 0f, 0f, 0f);
        blockerImage.raycastTarget = true;

        return blocker;
    }

    private IEnumerator AutoCompleteRemainingButtons(Obj_5A_AssessmentSteps step)
    {
        isAutoCompleting = true;

        // Swallow every user touch until the sequence has finished on its own.
        ShowInputBlocker();

        // Defer to the next frame so the click that triggered this coroutine can finish.
        yield return null;

        // The sequence keeps going even if currentStep changes midway: the step
        // that started auto-complete is always finished in order.
        while (true)
        {
            StepButtonSequence sequence = GetSequence(step);
            if (sequence == null || sequence.orderedButtons == null)
            {
                break;
            }

            int index = GetProgress(step);
            if (index < 0 || index >= sequence.orderedButtons.Count)
            {
                break;
            }

            StepButtonEntry entry = sequence.orderedButtons[index];
            if (entry == null)
            {
                AdvanceStep(step, sequence);
                continue;
            }

            // Each button has its own delay that is applied before it is pressed.
            float interval = Mathf.Max(0f, entry.autoCompleteInterval);
            if (interval > 0f)
            {
                yield return new WaitForSecondsRealtime(interval);
            }

            Button nextButton = entry.button;

            if (nextButton != null)
            {
                autoClickInProgress = true;
                try
                {
                    // Invoke the button exactly like a real click so all of its listeners run.
                    nextButton.onClick.Invoke();
                }
                finally
                {
                    autoClickInProgress = false;
                }

                // If the button had no reaction (for example it is a control button that
                // this manager ignores), advance manually so the sequence still completes.
                if (GetProgress(step) == index)
                {
                    AdvanceStep(step, sequence);
                }
            }
            else
            {
                AdvanceStep(step, sequence);
            }

            if (IsStepComplete(step))
            {
                break;
            }
        }

        isAutoCompleting = false;
        autoCompleteRoutine = null;
        HideInputBlocker();
    }

    private void AbortAutoComplete()
    {
        if (autoCompleteRoutine != null)
        {
            StopCoroutine(autoCompleteRoutine);
            autoCompleteRoutine = null;
        }

        isAutoCompleting = false;
        autoClickInProgress = false;
        HideInputBlocker();
    }

    // ------------------------------------------------------------------
    // Listener registration
    // ------------------------------------------------------------------

    private void RegisterSequenceButtonListeners()
    {
        UnregisterSequenceButtonListeners();

        foreach (KeyValuePair<Obj_5A_AssessmentSteps, StepButtonSequence> pair in sequenceLookup)
        {
            Obj_5A_AssessmentSteps step = pair.Key;
            StepButtonSequence sequence = pair.Value;

            if (sequence == null || sequence.orderedButtons == null)
            {
                continue;
            }

            // A button can be listed more than once in a sequence; subscribe only once.
            HashSet<Button> registeredForStep = new HashSet<Button>();

            foreach (StepButtonEntry entry in sequence.orderedButtons)
            {
                if (entry == null || entry.button == null || !registeredForStep.Add(entry.button))
                {
                    continue;
                }

                Button capturedButton = entry.button;
                UnityAction action = () => OnStepButtonClicked(step, capturedButton);

                capturedButton.onClick.AddListener(action);
                sequenceButtonSubscriptions.Add(new ButtonSubscription
                {
                    button = capturedButton,
                    action = action
                });
            }
        }
    }

    private void UnregisterSequenceButtonListeners()
    {
        foreach (ButtonSubscription subscription in sequenceButtonSubscriptions)
        {
            if (subscription.button != null)
            {
                subscription.button.onClick.RemoveListener(subscription.action);
            }
        }

        sequenceButtonSubscriptions.Clear();
    }

    private void RegisterDialogueButtonListeners()
    {
        UnregisterDialogueButtonListeners();

        foreach (KeyValuePair<Obj_5A_AssessmentSteps, StepButtonSequence> pair in sequenceLookup)
        {
            Obj_5A_AssessmentSteps step = pair.Key;
            StepButtonSequence sequence = pair.Value;

            if (sequence == null)
            {
                continue;
            }

            HashSet<Button> registeredForStep = new HashSet<Button>();
            RegisterDialogueButtonListener(step, sequence.dialogueButtonA, registeredForStep);
            RegisterDialogueButtonListener(step, sequence.dialogueButtonB, registeredForStep);
        }
    }

    private void RegisterDialogueButtonListener(
        Obj_5A_AssessmentSteps step,
        Button button,
        HashSet<Button> registeredForStep)
    {
        if (button == null || !registeredForStep.Add(button))
        {
            return;
        }

        Button capturedButton = button;
        UnityAction action = () => OnDialogueButtonClicked(step, capturedButton);

        capturedButton.onClick.AddListener(action);
        dialogueButtonSubscriptions.Add(new ButtonSubscription
        {
            button = capturedButton,
            action = action
        });
    }

    private void UnregisterDialogueButtonListeners()
    {
        foreach (ButtonSubscription subscription in dialogueButtonSubscriptions)
        {
            if (subscription.button != null)
            {
                subscription.button.onClick.RemoveListener(subscription.action);
            }
        }

        dialogueButtonSubscriptions.Clear();
    }

    // ------------------------------------------------------------------
    // Auto complete trigger button handling
    // ------------------------------------------------------------------

    private void RegisterAutoCompleteTriggerListeners()
    {
        RefreshAutoCompleteTriggerButtons();
    }

    private void UnregisterAutoCompleteTriggerListeners()
    {
        foreach (KeyValuePair<Button, bool> pair in autoCompleteTriggerButtonOriginalEnabled)
        {
            if (pair.Key != null)
            {
                pair.Key.enabled = pair.Value;
            }
        }

        autoCompleteTriggerButtonOriginalEnabled.Clear();
    }

    /// <summary>
    /// Keeps the option 2 trigger button disabled only while its step is the
    /// current one. When the step changes, the previous trigger button is
    /// restored and the new step's trigger button is disabled.
    /// </summary>
    private void RefreshAutoCompleteTriggerButtons()
    {
        HashSet<Button> shouldBeDisabled = new HashSet<Button>();

        if (sequenceLookup.TryGetValue(currentStep, out StepButtonSequence sequence) &&
            sequence != null &&
            sequence.autoCompleteTrigger == AutoCompleteTriggerMode.ClickSpecificButton &&
            sequence.autoCompleteTriggerButton != null &&
            !IsStepComplete(currentStep))
        {
            shouldBeDisabled.Add(sequence.autoCompleteTriggerButton);
        }

        // Restore every trigger button that is no longer needed.
        List<Button> buttonsToRestore = new List<Button>();
        foreach (KeyValuePair<Button, bool> pair in autoCompleteTriggerButtonOriginalEnabled)
        {
            if (!shouldBeDisabled.Contains(pair.Key))
            {
                buttonsToRestore.Add(pair.Key);
            }
        }

        foreach (Button button in buttonsToRestore)
        {
            if (button != null)
            {
                button.enabled = autoCompleteTriggerButtonOriginalEnabled[button];
            }

            autoCompleteTriggerButtonOriginalEnabled.Remove(button);
        }

        // The button is only used as a click target. Disabling the Button
        // component stops its onClick and every listener attached to it,
        // while its Graphic still shows and can be raycast for detection.
        foreach (Button button in shouldBeDisabled)
        {
            if (button == null)
            {
                continue;
            }

            if (!autoCompleteTriggerButtonOriginalEnabled.ContainsKey(button))
            {
                autoCompleteTriggerButtonOriginalEnabled[button] = button.enabled;
            }

            button.enabled = false;
        }
    }

    // ------------------------------------------------------------------
    // Helpers
    // ------------------------------------------------------------------

    private void BuildSequenceLookup()
    {
        sequenceLookup.Clear();
        controlButtonSet.Clear();

        foreach (Button controlButton in controlButtons)
        {
            if (controlButton != null)
            {
                controlButtonSet.Add(controlButton);
            }
        }

        foreach (StepButtonSequence sequence in stepSequences)
        {
            if (sequence == null)
            {
                continue;
            }

            if (sequenceLookup.ContainsKey(sequence.step))
            {
                Debug.LogWarning(
                    $"[{nameof(Obj_5A_Assessment_Manager)}] Duplicate sequence for {sequence.step} on '{name}'. Only the first entry is used.",
                    this);
                continue;
            }

            sequenceLookup.Add(sequence.step, sequence);
        }
    }

    private void EnsureProgressForAllSteps()
    {
        foreach (Obj_5A_AssessmentSteps step in sequenceLookup.Keys)
        {
            if (!stepProgress.ContainsKey(step))
            {
                stepProgress[step] = 0;
            }

            if (!dialoguePressCounts.ContainsKey(step))
            {
                dialoguePressCounts[step] = 0;
            }
        }
    }

    private StepButtonSequence GetSequence(Obj_5A_AssessmentSteps step)
    {
        return sequenceLookup.TryGetValue(step, out StepButtonSequence sequence) ? sequence : null;
    }

    private StepButtonEntry GetCurrentEntry(Obj_5A_AssessmentSteps step)
    {
        if (!sequenceLookup.TryGetValue(step, out StepButtonSequence sequence) ||
            sequence == null ||
            sequence.orderedButtons == null)
        {
            return null;
        }

        int index = GetProgress(step);
        return index >= 0 && index < sequence.orderedButtons.Count ? sequence.orderedButtons[index] : null;
    }

    private int GetProgress(Obj_5A_AssessmentSteps step)
    {
        return stepProgress.TryGetValue(step, out int index) ? index : 0;
    }
}
