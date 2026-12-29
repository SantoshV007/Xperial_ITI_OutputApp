using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

[Serializable]
public class WireButton
{
    [Tooltip("Text shown on the megger display when the probe is on this wire and Test is pressed.")]
    public string displayValue;

    [Tooltip("Button that moves the red probe to this wire.")]
    public Button button;

    [Tooltip("Local position the red probe moves to.")]
    public Vector3 position;

    [Tooltip("Local rotation (euler angles) the red probe rotates to.")]
    public Vector3 rotation;

    [Tooltip("GameObject inside the notepad that shows this wire's reading. It is enabled when this wire's reading is taken.")]
    [FormerlySerializedAs("readingText")]
    public GameObject notepadReading;

    [Tooltip("Text that shows this wire's display value without leading zeros or extra padding (for example 0010 becomes 10).")]
    public TMP_Text valueText;
}

public class Megger_RedProbeMovement_Obj5A_A : MonoBehaviour
{
    [Header("Red Probe")]
    [Tooltip("Probe object that moves and rotates to the selected wire.")]
    [SerializeField]
    private GameObject redProbe;

    [Tooltip("Selects the red probe. Once pressed the probe stays selected for the rest of the assessment.")]
    [SerializeField]
    private Button redProbeSelectionButton;

    [Header("Wire Buttons")]
    [Tooltip("Each entry holds the button, the probe position/rotation it leads to and the value shown on the megger.")]
    [SerializeField]
    private List<WireButton> wireButtons = new List<WireButton>();

    [Header("Megger")]
    [Tooltip("Dial object whose rotation is checked by the score card.")]
    [SerializeField]
    private GameObject meggerDial;

    [Tooltip("Shows the reading of the wire the probe is currently on.")]
    [SerializeField]
    private Button testButton;

    [Tooltip("Display that shows a wire's value after Test is pressed.")]
    [SerializeField]
    private TMP_Text meggerDisplay;

    [Tooltip("Returns the probe to its reset position and rotation and clears the display.")]
    [SerializeField]
    private Button submitButton;

    [Tooltip("Text shown on the display when no reading is active.")]
    [SerializeField]
    private string defaultDisplayValue = "---";

    [Header("Result Buttons")]
    [Tooltip("Pass button. Pressing it enables Submit and grows the button.")]
    [SerializeField]
    private Button passButton;

    [Tooltip("Fail button. Pressing it enables Submit and grows the button.")]
    [SerializeField]
    private Button failButton;

    [Tooltip("Replace button. Only appears while Fail is selected.")]
    [SerializeField]
    private Button replaceButton;

    [Tooltip("Scale multiplier applied to the last clicked result button.")]
    [Range(1f, 2f)]
    [SerializeField]
    private float selectedResultScale = 1.15f;

    [Tooltip("Seconds the result buttons take to grow/shrink when the selection changes.")]
    [Min(0f)]
    [SerializeField]
    private float resultScaleDuration = 0.1f;

    [Header("Button Visibility Animation")]
    [Tooltip("Seconds a button takes to appear or disappear.")]
    [Min(0f)]
    [SerializeField]
    private float buttonVisibilityDuration = 0.15f;

    [Tooltip("Scale multiplier a button shrinks to while it is hidden.")]
    [Range(0.01f, 1f)]
    [SerializeField]
    private float hiddenButtonScale = 0.8f;

    [Header("Replace Sequence")]
    [Tooltip("Object that moves to Position 1, then back to where it started.")]
    [SerializeField]
    private GameObject object1;

    [Tooltip("Object enabled after Object 1 reaches Position 1. Disabled again after the hold time.")]
    [SerializeField]
    private GameObject object2;

    [Tooltip("Destination for Object 1.")]
    [SerializeField]
    private Vector3 position1;

    [Tooltip("When on, Position 1 is a local position. When off, it is a world position.")]
    [SerializeField]
    private bool position1IsLocal = true;

    [Tooltip("Seconds to wait after Replace is clicked before the replace sequence starts.")]
    [Min(0f)]
    [SerializeField]
    private float replaceSequenceStartDelay = 0.5f;

    [Tooltip("Seconds Object 1 takes for each move.")]
    [Min(0f)]
    [SerializeField]
    private float object1MoveDuration = 0.5f;

    [SerializeField]
    private Ease object1MoveEase = Ease.InOutQuad;

    [Tooltip("Seconds Object 2 stays enabled after Object 1 has returned.")]
    [Min(0f)]
    [SerializeField]
    private float object2EnabledDuration = 5f;

    [Tooltip("GameObject enabled after the replace sequence finishes. It is disabled again after the effect duration.")]
    [SerializeField]
    private GameObject shinyStartEffect;

    [Tooltip("Seconds the shiny start effect stays enabled.")]
    [Min(0f)]
    [SerializeField]
    private float shinyStartEffectDuration = 2f;

    [Header("Replace Voice Over")]
    [Tooltip("AudioSource that plays the replace voice over.")]
    [SerializeField]
    private AudioSource replaceVoiceOverSource;

    [Tooltip("Voice over clip played when Object 2 is enabled.")]
    [SerializeField]
    private AudioClip replaceVoiceOverClip;

    [Header("Probe Movement")]
    [Tooltip("Seconds the probe takes to reach a wire.")]
    [Min(0f)]
    [SerializeField]
    private float moveDuration = 0.5f;

    [SerializeField]
    private Ease moveEase = Ease.InOutQuad;

    [Tooltip("Seconds the probe takes to rotate to a wire.")]
    [Min(0f)]
    [SerializeField]
    private float rotationDuration = 0.5f;

    [SerializeField]
    private Ease rotationEase = Ease.InOutSine;

    [Header("Display Timing")]
    [Tooltip("Seconds a reading stays on the display before returning to the default value.")]
    [Min(0f)]
    [SerializeField]
    private float displayResetDelay = 3f;

    [Header("Right Reading Panel")]
    [Tooltip("Panel that is scaled up while a reading is shown on the display. It is never activated/deactivated.")]
    [SerializeField]
    private GameObject rightReadingPanel;

    [Tooltip("Seconds the panel takes to scale in or out.")]
    [Min(0f)]
    [SerializeField]
    private float rightReadingPanelScaleDuration = 0.2f;

    [SerializeField]
    private Ease rightReadingPanelScaleEase = Ease.OutQuad;

    [Header("Notepad")]
    [Tooltip("Notepad that opens when the first reading is taken. It stays open until Submit is pressed.")]
    [SerializeField]
    private GameObject notepad;

    [Tooltip("Seconds the notepad and its reading entries take to appear or disappear.")]
    [Min(0f)]
    [SerializeField]
    private float notepadAnimationDuration = 0.2f;

    [Tooltip("Scale multiplier the notepad and reading entries shrink to while hidden.")]
    [Range(0.01f, 1f)]
    [SerializeField]
    private float notepadHiddenScale = 0.9f;

    [Tooltip("Ease used while the notepad and reading entries appear.")]
    [SerializeField]
    private Ease notepadShowEase = Ease.OutBack;

    [Tooltip("Ease used while the notepad and reading entries disappear.")]
    [SerializeField]
    private Ease notepadHideEase = Ease.InBack;

    [Header("Probe Reset")]
    [Tooltip("Local position the red probe returns to after a reading has been shown.")]
    [SerializeField]
    private Vector3 resetPosition;

    [Tooltip("Local rotation (euler angles) the red probe returns to after a reading has been shown.")]
    [SerializeField]
    private Vector3 resetRotation;

    // The probe is selected once and stays selected.
    private bool isProbeSelected;

    // Index of the wire the probe is currently on (or heading to). -1 = none yet.
    private int currentWireIndex = -1;

    private Tween probeMoveTween;
    private Tween probeRotateTween;
    private Coroutine displayResetCoroutine;
    private Coroutine shinyStartEffectCoroutine;

    // Original size of each button, so hide/show animations always return to
    // the size it was authored with.
    private Vector3 passButtonNormalScale = Vector3.one;
    private Vector3 failButtonNormalScale = Vector3.one;
    private Vector3 submitButtonNormalScale = Vector3.one;

    // Selection scaling uses these; visibility uses its own tween per button.
    private Tween passButtonScaleTween;
    private Tween failButtonScaleTween;
    private Tween submitVisibilityTween;
    private Tween passVisibilityTween;
    private Tween failVisibilityTween;

    private bool submitVisible;
    private bool resultButtonsVisible = true;

    private Tween replaceSequenceTween;
    private bool isReplaceSequencePlaying;

    // The panel is shown by scaling it, so its authored size is remembered.
    private Vector3 rightReadingPanelNormalScale = Vector3.one;
    private Tween rightReadingPanelTween;

    // The notepad and its reading entries are shown/hidden with a scale + fade
    // animation, so their authored sizes and live tweens are tracked here.
    private Vector3 notepadNormalScale = Vector3.one;
    private Tween notepadTween;
    private bool notepadVisible;

    private readonly Dictionary<GameObject, Vector3> notepadReadingNormalScales =
        new Dictionary<GameObject, Vector3>();

    private readonly Dictionary<GameObject, Tween> notepadReadingTweens =
        new Dictionary<GameObject, Tween>();

    // Cached click handlers so they can be removed again in OnDisable.
    private readonly Dictionary<Button, UnityAction> wireButtonActions = new Dictionary<Button, UnityAction>();

    // Indices of wire buttons that have been tested at least once.
    private readonly HashSet<int> testedWireIndices = new HashSet<int>();

    // Pass/Fail stay hidden until every wire has been tested once.
    private bool resultButtonsUnlocked;

    // Set once Replace is pressed; wire buttons can no longer move the probe.
    private bool probeMovementDisabled;

    /// <summary>True once the red probe selection button has been pressed.</summary>
    public bool IsProbeSelected => isProbeSelected;

    /// <summary>Index of the wire the probe is on, or -1 when it has not moved to a wire yet.</summary>
    public int CurrentWireIndex => currentWireIndex;

    /// <summary>True while the probe is still moving or rotating to a wire.</summary>
    public bool IsProbeMoving =>
        (probeMoveTween != null && probeMoveTween.IsActive()) ||
        (probeRotateTween != null && probeRotateTween.IsActive());

    /// <summary>Submit button, exposed so the assessment flow can listen to it.</summary>
    public Button SubmitButton => submitButton;

    /// <summary>Dial object whose rotation the score card checks.</summary>
    public GameObject MeggerDial => meggerDial;

    // Wire readings are picked from this fixed pool so every wire gets a
    // different value each time the scene starts.
    private static readonly string[] WireDisplayValuePool =
    {
        "0010", "0030", "0050", "000.2", "000.5", "000.7"
    };

    // Readings in this set are healthy enough that the appliance does not
    // need to be replaced.
    private static readonly HashSet<string> NoReplacementReadings =
        new HashSet<string> { "0010", "0030", "0050" };

    // Chance that every assigned reading is healthy, so no replacement is
    // needed. The remaining chance guarantees at least one unhealthy reading.
    private const float NoReplacementChance = 0.5f;

    private bool applianceNeedsReplacement;

    /// <summary>
    /// True when at least one assigned wire reading is outside the healthy
    /// set, meaning the appliance has to be replaced.
    /// </summary>
    public bool ApplianceNeedsReplacement => applianceNeedsReplacement;

    private void Awake()
    {
        AssignWireDisplayValues();

        if (passButton != null)
        {
            passButtonNormalScale = passButton.transform.localScale;
        }

        if (failButton != null)
        {
            failButtonNormalScale = failButton.transform.localScale;
        }

        if (submitButton != null)
        {
            submitButtonNormalScale = submitButton.transform.localScale;
        }

        if (rightReadingPanel != null)
        {
            Vector3 panelScale = rightReadingPanel.transform.localScale;
            // Fall back to unit scale if the panel was authored hidden.
            rightReadingPanelNormalScale = panelScale.sqrMagnitude < 0.0001f ? Vector3.one : panelScale;
        }

        if (notepad != null)
        {
            Vector3 notepadScale = notepad.transform.localScale;
            // Fall back to unit scale if the notepad was authored hidden.
            notepadNormalScale = notepadScale.sqrMagnitude < 0.0001f ? Vector3.one : notepadScale;
        }

        foreach (WireButton wire in wireButtons)
        {
            if (wire == null || wire.notepadReading == null)
            {
                continue;
            }

            Vector3 readingScale = wire.notepadReading.transform.localScale;
            notepadReadingNormalScales[wire.notepadReading] =
                readingScale.sqrMagnitude < 0.0001f ? Vector3.one : readingScale;
        }
    }

    /// <summary>
    /// Gives every wire a different reading from <see cref="WireDisplayValuePool"/>
    /// and works out whether those readings require a replacement.
    /// </summary>
    private void AssignWireDisplayValues()
    {
        int wireCount = wireButtons.Count;
        applianceNeedsReplacement = false;

        if (wireCount == 0)
        {
            return;
        }

        List<string> healthy = new List<string>();
        List<string> unhealthy = new List<string>();
        foreach (string value in WireDisplayValuePool)
        {
            if (NoReplacementReadings.Contains(value))
            {
                healthy.Add(value);
            }
            else
            {
                unhealthy.Add(value);
            }
        }

        // Half of the runs get only healthy readings. The other half always
        // include at least one unhealthy reading, so replacement is needed.
        // If there are more wires than healthy readings, replacement is forced.
        bool needsReplacement =
            UnityEngine.Random.value >= NoReplacementChance || healthy.Count < wireCount;

        List<string> pool;
        if (needsReplacement)
        {
            // Start with one unhealthy reading, then fill the rest from the
            // remaining values so no reading is repeated.
            string firstUnhealthy = unhealthy[UnityEngine.Random.Range(0, unhealthy.Count)];
            pool = new List<string>(WireDisplayValuePool);
            pool.Remove(firstUnhealthy);
            Shuffle(pool);
            pool.Insert(0, firstUnhealthy);
        }
        else
        {
            pool = new List<string>(healthy);
            Shuffle(pool);
        }

        applianceNeedsReplacement = needsReplacement;

        for (int i = 0; i < wireCount && i < pool.Count; i++)
        {
            WireButton wire = wireButtons[i];
            if (wire == null)
            {
                continue;
            }

            wire.displayValue = pool[i];

            if (wire.valueText != null)
            {
                wire.valueText.text = FormatWireValue(pool[i]);
            }
        }
    }

    /// <summary>
    /// Converts a display value such as "0010" or "000.2" into the short form
    /// shown in the notepad ("10" and "0.2").
    /// </summary>
    private static string FormatWireValue(string displayValue)
    {
        if (decimal.TryParse(
                displayValue,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal number))
        {
            return number.ToString("0.###", CultureInfo.InvariantCulture);
        }

        return displayValue;
    }

    private static void Shuffle(List<string> values)
    {
        for (int i = values.Count - 1; i > 0; i--)
        {
            int swapIndex = UnityEngine.Random.Range(0, i + 1);
            string temp = values[i];
            values[i] = values[swapIndex];
            values[swapIndex] = temp;
        }
    }

    private void Start()
    {
        if (meggerDisplay != null)
        {
            meggerDisplay.text = defaultDisplayValue;
        }

        // Submit starts hidden until Pass or Fail is chosen. Pass and Fail stay
        // hidden until every wire has been tested.
        submitVisible = false;
        resultButtonsVisible = false;

        SetButtonVisible(submitButton, false, submitButtonNormalScale, ref submitVisibilityTween, true);
        SetButtonVisible(passButton, false, passButtonNormalScale, ref passVisibilityTween, true);
        SetButtonVisible(failButton, false, failButtonNormalScale, ref failVisibilityTween, true);

        // Replace only works with a Fail selection, so it starts hidden.
        SetReplaceButtonActive(false);

        // The reading panel is hidden purely through its scale.
        SetRightReadingPanelVisible(false, true);

        // The notepad and every wire's reading text start hidden. The notepad
        // opens on the first reading and stays open until Submit.
        CloseNotepad(true);
    }

    private void OnEnable()
    {
        SubscribeButtons();
    }

    private void OnDisable()
    {
        UnsubscribeButtons();

        probeMoveTween?.Kill();
        probeMoveTween = null;
        probeRotateTween?.Kill();
        probeRotateTween = null;

        replaceSequenceTween?.Kill();
        replaceSequenceTween = null;

        rightReadingPanelTween?.Kill();
        rightReadingPanelTween = null;

        notepadTween?.Kill();
        notepadTween = null;

        foreach (Tween readingTween in notepadReadingTweens.Values)
        {
            readingTween?.Kill();
        }

        notepadReadingTweens.Clear();

        if (displayResetCoroutine != null)
        {
            StopCoroutine(displayResetCoroutine);
            displayResetCoroutine = null;
            SetRightReadingPanelVisible(false, true);
        }

        if (shinyStartEffectCoroutine != null)
        {
            StopCoroutine(shinyStartEffectCoroutine);
            shinyStartEffectCoroutine = null;

            if (shinyStartEffect != null)
            {
                shinyStartEffect.SetActive(false);
            }
        }
    }

    private void SubscribeButtons()
    {
        if (redProbeSelectionButton != null)
        {
            redProbeSelectionButton.onClick.AddListener(OnRedProbeSelectionClicked);
        }

        if (testButton != null)
        {
            testButton.onClick.AddListener(OnTestClicked);
        }

        if (submitButton != null)
        {
            submitButton.onClick.AddListener(OnSubmitClicked);
        }

        if (passButton != null)
        {
            passButton.onClick.AddListener(OnPassClicked);
        }

        if (failButton != null)
        {
            failButton.onClick.AddListener(OnFailClicked);
        }

        if (replaceButton != null)
        {
            replaceButton.onClick.AddListener(OnReplaceClicked);
        }

        wireButtonActions.Clear();

        foreach (WireButton wire in wireButtons)
        {
            if (wire == null || wire.button == null || wireButtonActions.ContainsKey(wire.button))
            {
                continue;
            }

            WireButton capturedWire = wire;
            UnityAction action = () => OnWireButtonClicked(capturedWire);

            wireButtonActions[wire.button] = action;
            wire.button.onClick.AddListener(action);
        }
    }

    private void UnsubscribeButtons()
    {
        if (redProbeSelectionButton != null)
        {
            redProbeSelectionButton.onClick.RemoveListener(OnRedProbeSelectionClicked);
        }

        if (testButton != null)
        {
            testButton.onClick.RemoveListener(OnTestClicked);
        }

        if (submitButton != null)
        {
            submitButton.onClick.RemoveListener(OnSubmitClicked);
        }

        if (passButton != null)
        {
            passButton.onClick.RemoveListener(OnPassClicked);
        }

        if (failButton != null)
        {
            failButton.onClick.RemoveListener(OnFailClicked);
        }

        if (replaceButton != null)
        {
            replaceButton.onClick.RemoveListener(OnReplaceClicked);
        }

        foreach (KeyValuePair<Button, UnityAction> entry in wireButtonActions)
        {
            if (entry.Key != null)
            {
                entry.Key.onClick.RemoveListener(entry.Value);
            }
        }

        wireButtonActions.Clear();
    }

    private void OnRedProbeSelectionClicked()
    {
        // The probe stays selected once chosen, so further clicks are ignored.
        isProbeSelected = true;
    }

    private void OnWireButtonClicked(WireButton wire)
    {
        // A wire can only be used after the red probe has been selected.
        if (!isProbeSelected || wire == null || redProbe == null)
        {
            return;
        }

        // Once Replace has been pressed the probe can no longer be moved
        // between wires.
        if (probeMovementDisabled)
        {
            return;
        }

        int index = wireButtons.IndexOf(wire);
        if (index < 0)
        {
            return;
        }

        // A pending reading reset must not pull the probe back home while it
        // is heading to the newly chosen wire.
        if (displayResetCoroutine != null)
        {
            StopCoroutine(displayResetCoroutine);
            displayResetCoroutine = null;
            HideRightReadingPanel();

            if (meggerDisplay != null)
            {
                meggerDisplay.text = defaultDisplayValue;
            }
        }

        currentWireIndex = index;
        MoveProbeTo(wire);
    }

    private void MoveProbeTo(WireButton wire)
    {
        probeMoveTween?.Kill();
        probeRotateTween?.Kill();

        Transform probeTransform = redProbe.transform;

        probeMoveTween = probeTransform
            .DOLocalMove(wire.position, moveDuration)
            .SetEase(moveEase)
            .SetLink(redProbe);

        probeRotateTween = probeTransform
            .DOLocalRotate(wire.rotation, rotationDuration, RotateMode.Fast)
            .SetEase(rotationEase)
            .SetLink(redProbe);
    }

    /// <summary>Returns the probe to its local reset position and rotation.</summary>
    public void ResetProbe()
    {
        // The probe is no longer on a wire once it goes back to its rest pose.
        currentWireIndex = -1;

        if (redProbe == null)
        {
            return;
        }

        probeMoveTween?.Kill();
        probeRotateTween?.Kill();

        Transform probeTransform = redProbe.transform;

        probeMoveTween = probeTransform
            .DOLocalMove(resetPosition, moveDuration)
            .SetEase(moveEase)
            .SetLink(redProbe);

        probeRotateTween = probeTransform
            .DOLocalRotate(resetRotation, rotationDuration, RotateMode.Fast)
            .SetEase(rotationEase)
            .SetLink(redProbe);
    }

    private void OnTestClicked()
    {
        if (meggerDisplay == null || IsProbeMoving)
        {
            return;
        }

        if (currentWireIndex < 0 || currentWireIndex >= wireButtons.Count)
        {
            return;
        }

        WireButton wire = wireButtons[currentWireIndex];
        if (wire == null)
        {
            return;
        }

        if (displayResetCoroutine != null)
        {
            StopCoroutine(displayResetCoroutine);
            displayResetCoroutine = null;
        }

        meggerDisplay.text = wire.displayValue;
        ShowRightReadingPanel();

        // Keep the short value text in sync even if it lives on a notepad
        // entry that was inactive when the readings were assigned.
        if (wire.valueText != null)
        {
            wire.valueText.text = FormatWireValue(wire.displayValue);
        }

        // A reading was completed: open the notepad on the first reading and
        // reveal the text entry that belongs to this wire's button.
        OpenNotepadForReading(wire);

        displayResetCoroutine = StartCoroutine(ResetDisplayAfterDelay());

        // This wire has now been tested. Pass/Fail appear once all wires are done.
        testedWireIndices.Add(currentWireIndex);
        TryUnlockResultButtons();
    }

    private void OnPassClicked()
    {
        SelectResultButton(passButton);
    }

    private void OnFailClicked()
    {
        SelectResultButton(failButton);
    }

    private void SelectResultButton(Button selected)
    {
        if (selected == null)
        {
            return;
        }

        AnimateResultScale(
            passButton,
            selected == passButton ? passButtonNormalScale * selectedResultScale : passButtonNormalScale,
            ref passButtonScaleTween);

        AnimateResultScale(
            failButton,
            selected == failButton ? failButtonNormalScale * selectedResultScale : failButtonNormalScale,
            ref failButtonScaleTween);

        // A result is chosen, so Submit appears. Replace only appears while
        // Fail is the selected result.
        SetSubmitVisible(true);
        SetReplaceButtonActive(selected == failButton);
    }

    private void AnimateResultScale(Button button, Vector3 targetScale, ref Tween tween, bool instant = false)
    {
        if (button == null)
        {
            return;
        }

        tween?.Kill();
        tween = null;

        if (instant || resultScaleDuration <= 0f)
        {
            button.transform.localScale = targetScale;
            return;
        }

        tween = button.transform
            .DOScale(targetScale, resultScaleDuration)
            .SetEase(Ease.OutQuad)
            .SetLink(button.gameObject);
    }

    private void SetSubmitVisible(bool visible)
    {
        if (submitVisible == visible)
        {
            return;
        }

        submitVisible = visible;
        SetButtonVisible(submitButton, visible, submitButtonNormalScale, ref submitVisibilityTween);
    }

    private void SetResultVisible(bool visible)
    {
        if (resultButtonsVisible == visible)
        {
            return;
        }

        resultButtonsVisible = visible;
        SetButtonVisible(passButton, visible, passButtonNormalScale, ref passVisibilityTween);
        SetButtonVisible(failButton, visible, failButtonNormalScale, ref failVisibilityTween);
    }

    /// <summary>
    /// Shows Pass/Fail the first time every wire button has been tested.
    /// </summary>
    private void TryUnlockResultButtons()
    {
        if (resultButtonsUnlocked || !AreAllWiresTested())
        {
            return;
        }

        resultButtonsUnlocked = true;
        SetResultVisible(true);
    }

    private bool AreAllWiresTested()
    {
        int testableWires = 0;

        for (int i = 0; i < wireButtons.Count; i++)
        {
            WireButton wire = wireButtons[i];
            if (wire == null || wire.button == null)
            {
                continue;
            }

            testableWires++;

            if (!testedWireIndices.Contains(i))
            {
                return false;
            }
        }

        // With no configured wires there is nothing to unlock against.
        return testableWires > 0;
    }

    private void SetReplaceButtonActive(bool value)
    {
        if (replaceButton != null && replaceButton.gameObject.activeSelf != value)
        {
            replaceButton.gameObject.SetActive(value);
        }
    }

    private void OnReplaceClicked()
    {
        // Replace disappears immediately.
        SetReplaceButtonActive(false);

        // Kill selection scaling so it cannot fight the hide animation.
        passButtonScaleTween?.Kill();
        passButtonScaleTween = null;
        failButtonScaleTween?.Kill();
        failButtonScaleTween = null;

        // Replacing a wire also submits the current reading. Invoke the button
        // so every listener on Submit runs exactly like a real click.
        if (submitButton != null)
        {
            submitButton.onClick.Invoke();
        }

        // Submit clears this flag when it returns the probe to rest. Replace
        // must keep the probe locked so it cannot move to another wire.
        probeMovementDisabled = true;

        // Keep the replace path self-contained in case Submit is not wired.
        SetResultVisible(false);
        CloseNotepad();

        // The replace sequence now starts after its configured delay.
        PlayReplaceSequence();
    }

    private void PlayReplaceSequence()
    {
        if (object1 == null)
        {
            // Nothing to animate, so Submit must stay usable.
            return;
        }

        replaceSequenceTween?.Kill();

        isReplaceSequencePlaying = true;
        SetSubmitVisible(false);

        Transform target = object1.transform;
        Vector3 originalPosition = position1IsLocal ? target.localPosition : target.position;

        Sequence sequence = DOTween.Sequence();
        sequence.SetLink(gameObject);

        // Wait before the visible replacement animation begins.
        if (replaceSequenceStartDelay > 0f)
        {
            sequence.AppendInterval(replaceSequenceStartDelay);
        }

        sequence.Append(MoveObject1(target, position1));
        sequence.AppendCallback(() =>
        {
            // The shiny effect and voice over appear together with Object 2.
            EnableObject2();
            EnableShinyStartEffect();
            PlayReplaceVoiceOver();
        });
        sequence.Append(MoveObject1(target, originalPosition));
        sequence.AppendCallback(() =>
        {
            // Object 1 is back where it started, so Submit can be used again.
            SetSubmitVisible(true);
        });
        sequence.AppendInterval(object2EnabledDuration);
        sequence.AppendCallback(DisableObject2);
        sequence.AppendCallback(() => isReplaceSequencePlaying = false);

        sequence.OnKill(() =>
        {
            if (!isReplaceSequencePlaying)
            {
                return;
            }

            // Interrupted: restore the state the sequence would have ended in.
            isReplaceSequencePlaying = false;
            SetSubmitVisible(true);
            DisableObject2();
        });

        replaceSequenceTween = sequence;
    }

    private Tween MoveObject1(Transform target, Vector3 destination)
    {
        Tween move = position1IsLocal
            ? target.DOLocalMove(destination, object1MoveDuration)
            : target.DOMove(destination, object1MoveDuration);

        return move.SetEase(object1MoveEase);
    }

    private void EnableObject2()
    {
        if (object2 != null)
        {
            object2.SetActive(true);
        }
    }

    private void DisableObject2()
    {
        if (object2 != null)
        {
            object2.SetActive(false);
        }
    }

    /// <summary>Plays the replace voice over through its AudioSource.</summary>
    private void PlayReplaceVoiceOver()
    {
        if (replaceVoiceOverSource == null || replaceVoiceOverClip == null)
        {
            return;
        }

        replaceVoiceOverSource.Stop();
        replaceVoiceOverSource.clip = replaceVoiceOverClip;
        replaceVoiceOverSource.Play();
    }

    /// <summary>
    /// Enables the shiny start effect after the replace sequence completes and
    /// disables it again after <see cref="shinyStartEffectDuration"/> seconds.
    /// </summary>
    private void EnableShinyStartEffect()
    {
        if (shinyStartEffect == null)
        {
            return;
        }

        if (shinyStartEffectCoroutine != null)
        {
            StopCoroutine(shinyStartEffectCoroutine);
            shinyStartEffectCoroutine = null;
        }

        shinyStartEffect.SetActive(true);
        shinyStartEffectCoroutine = StartCoroutine(DisableShinyStartEffectAfterDelay());
    }

    private IEnumerator DisableShinyStartEffectAfterDelay()
    {
        yield return new WaitForSeconds(shinyStartEffectDuration);

        shinyStartEffectCoroutine = null;

        if (shinyStartEffect != null)
        {
            shinyStartEffect.SetActive(false);
        }
    }

    private void ShowRightReadingPanel()
    {
        SetRightReadingPanelVisible(true);
    }

    /// <summary>
    /// Opens the notepad on the first completed reading and reveals the
    /// notepad entry that belongs to the wire whose reading was just taken.
    /// The notepad then stays open until Submit is pressed.
    /// </summary>
    private void OpenNotepadForReading(WireButton wire)
    {
        SetNotepadVisible(true);

        if (wire != null)
        {
            SetNotepadReadingVisible(wire.notepadReading, true);
        }
    }

    /// <summary>Closes the notepad and hides every wire's reading entry.</summary>
    private void CloseNotepad(bool instant = false)
    {
        SetNotepadVisible(false, instant);

        foreach (WireButton wire in wireButtons)
        {
            if (wire != null)
            {
                SetNotepadReadingVisible(wire.notepadReading, false, instant);
            }
        }
    }

    /// <summary>
    /// Shows or hides the notepad with a scale + fade animation. The notepad
    /// GameObject is only deactivated once a hide animation has finished.
    /// </summary>
    private void SetNotepadVisible(bool visible, bool instant = false)
    {
        if (notepad == null)
        {
            return;
        }

        if (notepadVisible == visible && !instant)
        {
            return;
        }

        notepadVisible = visible;

        notepadTween?.Kill();
        notepadTween = null;

        CanvasGroup canvasGroup = GetOrAddCanvasGroup(notepad);
        Vector3 hiddenScale = notepadNormalScale * Mathf.Clamp(notepadHiddenScale, 0.01f, 1f);

        if (instant || notepadAnimationDuration <= 0f)
        {
            canvasGroup.alpha = visible ? 1f : 0f;
            notepad.transform.localScale = visible ? notepadNormalScale : hiddenScale;
            notepad.SetActive(visible);
            return;
        }

        if (visible)
        {
            notepad.SetActive(true);
            canvasGroup.alpha = 0f;
            notepad.transform.localScale = hiddenScale;

            Sequence sequence = DOTween.Sequence();
            sequence.SetLink(gameObject);
            sequence.Append(notepad.transform
                .DOScale(notepadNormalScale, notepadAnimationDuration)
                .SetEase(notepadShowEase));
            sequence.Join(canvasGroup.DOFade(1f, notepadAnimationDuration).SetEase(Ease.OutQuad));
            notepadTween = sequence;
        }
        else
        {
            Sequence sequence = DOTween.Sequence();
            sequence.SetLink(gameObject);
            sequence.Append(notepad.transform
                .DOScale(hiddenScale, notepadAnimationDuration)
                .SetEase(notepadHideEase));
            sequence.Join(canvasGroup.DOFade(0f, notepadAnimationDuration).SetEase(Ease.InQuad));
            sequence.OnComplete(() =>
            {
                if (notepad == null)
                {
                    return;
                }

                // Keep the hidden pose so the next show animation starts from it.
                canvasGroup.alpha = 0f;
                notepad.transform.localScale = hiddenScale;
                notepad.SetActive(false);
            });
            notepadTween = sequence;
        }
    }

    /// <summary>
    /// Shows or hides a single notepad reading entry with a scale + fade
    /// animation. The entry is only deactivated after a hide animation.
    /// </summary>
    private void SetNotepadReadingVisible(GameObject reading, bool visible, bool instant = false)
    {
        if (reading == null)
        {
            return;
        }

        notepadReadingTweens.TryGetValue(reading, out Tween runningTween);
        bool tweenActive = runningTween != null && runningTween.IsActive();

        // Already in the requested state and not mid-animation: nothing to do.
        if (!instant && !tweenActive && reading.activeSelf == visible)
        {
            return;
        }

        if (tweenActive)
        {
            runningTween.Kill();
        }

        notepadReadingTweens.Remove(reading);

        if (!notepadReadingNormalScales.TryGetValue(reading, out Vector3 normalScale))
        {
            Vector3 authoredScale = reading.transform.localScale;
            normalScale = authoredScale.sqrMagnitude < 0.0001f ? Vector3.one : authoredScale;
            notepadReadingNormalScales[reading] = normalScale;
        }

        CanvasGroup canvasGroup = GetOrAddCanvasGroup(reading);
        Vector3 hiddenScale = normalScale * Mathf.Clamp(notepadHiddenScale, 0.01f, 1f);

        if (instant || notepadAnimationDuration <= 0f)
        {
            canvasGroup.alpha = visible ? 1f : 0f;
            reading.transform.localScale = visible ? normalScale : hiddenScale;
            reading.SetActive(visible);
            return;
        }

        if (visible)
        {
            reading.SetActive(true);
            canvasGroup.alpha = 0f;
            reading.transform.localScale = hiddenScale;

            Sequence sequence = DOTween.Sequence();
            sequence.SetLink(gameObject);
            sequence.Append(reading.transform
                .DOScale(normalScale, notepadAnimationDuration)
                .SetEase(notepadShowEase));
            sequence.Join(canvasGroup.DOFade(1f, notepadAnimationDuration).SetEase(Ease.OutQuad));
            notepadReadingTweens[reading] = sequence;
        }
        else
        {
            Sequence sequence = DOTween.Sequence();
            sequence.SetLink(gameObject);
            sequence.Append(reading.transform
                .DOScale(hiddenScale, notepadAnimationDuration)
                .SetEase(notepadHideEase));
            sequence.Join(canvasGroup.DOFade(0f, notepadAnimationDuration).SetEase(Ease.InQuad));
            sequence.OnComplete(() =>
            {
                if (reading == null)
                {
                    return;
                }

                // Keep the hidden pose so the next show animation starts from it.
                canvasGroup.alpha = 0f;
                reading.transform.localScale = hiddenScale;
                reading.SetActive(false);
            });
            notepadReadingTweens[reading] = sequence;
        }
    }

    private void HideRightReadingPanel()
    {
        SetRightReadingPanelVisible(false);
    }

    /// <summary>
    /// Shows or hides the reading panel by scaling it. The panel's GameObject
    /// is never activated or deactivated.
    /// </summary>
    private void SetRightReadingPanelVisible(bool visible, bool instant = false)
    {
        if (rightReadingPanel == null)
        {
            return;
        }

        rightReadingPanelTween?.Kill();
        rightReadingPanelTween = null;

        Vector3 targetScale = visible ? rightReadingPanelNormalScale : Vector3.zero;

        if (instant || rightReadingPanelScaleDuration <= 0f)
        {
            rightReadingPanel.transform.localScale = targetScale;
            return;
        }

        rightReadingPanelTween = rightReadingPanel.transform
            .DOScale(targetScale, rightReadingPanelScaleDuration)
            .SetEase(rightReadingPanelScaleEase)
            .SetLink(gameObject);
    }

    /// <summary>
    /// Activates or deactivates a whole button GameObject with a small
    /// scale/fade animation instead of toggling Button.interactable.
    /// </summary>
    private void SetButtonVisible(Button button, bool visible, Vector3 normalScale, ref Tween tween, bool instant = false)
    {
        if (button == null)
        {
            return;
        }

        tween?.Kill();
        tween = null;

        GameObject target = button.gameObject;
        CanvasGroup canvasGroup = GetOrAddCanvasGroup(target);
        Vector3 hiddenScale = normalScale * Mathf.Clamp(hiddenButtonScale, 0.01f, 1f);

        if (instant || buttonVisibilityDuration <= 0f)
        {
            canvasGroup.alpha = visible ? 1f : 0f;
            button.transform.localScale = visible ? normalScale : hiddenScale;
            target.SetActive(visible);
            return;
        }

        if (visible)
        {
            target.SetActive(true);
            canvasGroup.alpha = 0f;
            button.transform.localScale = hiddenScale;

            Sequence sequence = DOTween.Sequence();
            sequence.SetLink(gameObject);
            sequence.Append(button.transform.DOScale(normalScale, buttonVisibilityDuration).SetEase(Ease.OutBack));
            sequence.Join(canvasGroup.DOFade(1f, buttonVisibilityDuration).SetEase(Ease.OutQuad));
            tween = sequence;
        }
        else
        {
            Sequence sequence = DOTween.Sequence();
            sequence.SetLink(gameObject);
            sequence.Append(button.transform.DOScale(hiddenScale, buttonVisibilityDuration).SetEase(Ease.InBack));
            sequence.Join(canvasGroup.DOFade(0f, buttonVisibilityDuration).SetEase(Ease.InQuad));
            sequence.OnComplete(() =>
            {
                if (button == null)
                {
                    return;
                }

                // Keep the hidden pose so the next show animation starts from it.
                canvasGroup.alpha = 0f;
                button.transform.localScale = hiddenScale;
                target.SetActive(false);
            });
            tween = sequence;
        }
    }

    private static CanvasGroup GetOrAddCanvasGroup(GameObject target)
    {
        CanvasGroup canvasGroup = target.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = target.AddComponent<CanvasGroup>();
        }

        return canvasGroup;
    }

    private void OnSubmitClicked()
    {
        // Kill any selection scaling so it cannot fight the hide animation.
        passButtonScaleTween?.Kill();
        passButtonScaleTween = null;
        failButtonScaleTween?.Kill();
        failButtonScaleTween = null;

        // After submitting, the result buttons and Submit hide themselves with
        // an animation; a result must be chosen again before the next Submit.
        SetResultVisible(false);
        SetSubmitVisible(false);
        SetReplaceButtonActive(false);

        // Submitting ends the current reading, so cancel the pending reset
        // and clear the display before returning the probe to its rest pose.
        if (displayResetCoroutine != null)
        {
            StopCoroutine(displayResetCoroutine);
            displayResetCoroutine = null;
        }

        if (meggerDisplay != null)
        {
            meggerDisplay.text = defaultDisplayValue;
        }

        HideRightReadingPanel();

        // Submit ends the reading session, so the notepad closes and its
        // per-wire reading texts are cleared for the next pass.
        CloseNotepad();

        // Submit starts a fresh session, so wire buttons may move the probe again.
        probeMovementDisabled = false;

        ResetProbe();
    }

    private IEnumerator ResetDisplayAfterDelay()
    {
        yield return new WaitForSeconds(displayResetDelay);

        if (meggerDisplay != null)
        {
            meggerDisplay.text = defaultDisplayValue;
        }

        HideRightReadingPanel();

        ResetProbe();

        displayResetCoroutine = null;
    }
}
