using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using DG.Tweening;
using System.Collections.Generic;

/// <summary>
/// Paper tag to wire attachment. Mirrors LS_MCQ_CanvasBased flow for 3D tags.
/// - Tag Buttons (UI): click to select (scales to selectedScale, only one at a time)
/// - Cavity Buttons (UI on wires): click to place selected tag -> tag button scales to 0 (hide), tag object moves to target position/rotation
/// - Submit scales in/out when at least one tag placed
/// - N attempts: wrong (not last) -> reset tags+buttons; last -> auto-correct sequence: reset all -> then correct tags move one-at-a-time and hide their buttons
/// - SetInteractable, SFX/VO, Timeline resume (like LS_MCQ_CanvasBased) supported
/// Standalone - does not touch other scripts.
/// </summary>
public class TagAttach : MonoBehaviour
{
    [System.Serializable]
    public class TagEntry
    {
        [Tooltip("UI button representing tag in palette. Scaled to 0 when placed, 1.2 when selected.")]
        public Button tagButton;
        [Tooltip("Glow object on tag button (enabled by default). Will be turned off when not selected.")]
        public GameObject tagGlow;
        [Tooltip("3D paper tag transform that moves to wire.")]
        public Transform tagObject;
        [HideInInspector] public Vector3 originalPosition;
        [HideInInspector] public Quaternion originalRotation;
        [HideInInspector] public Vector3 originalLocalPosition;
        [HideInInspector] public Quaternion originalLocalRotation;
        [HideInInspector] public Vector3 originalButtonScale = Vector3.one;
        [HideInInspector] public Vector3 originalObjectScale = Vector3.one;
    }

    [System.Serializable]
    public class CavityEntry
    {
        [Tooltip("UI button on wire cavity. Click to attach selected tag.")]
        public Button cavityButton;
        [Tooltip("Optional visual placeholder for target (its localPosition/Euler will be used ONLY if you press Copy, otherwise use localPosition/localEuler below).")]
        public Transform target;
        [Tooltip("LOCAL position where tag will move FROM its original (in tag's parent space). Editable - not overwritten.")]
        public Vector3 localPosition;
        [Tooltip("LOCAL euler where tag will rotate (in tag's parent space). Editable - not overwritten.")]
        public Vector3 localEuler;
        [Tooltip("Which tag index (in tags[]) is correct for this cavity.")]
        public int correctTagIndex = -1;
        [Tooltip("Wire outline to blink when a tag is selected and this wire is empty. Auto-found from cavityButton/target if null.")]
        public Outline wireOutline;
        // Helpers - always treat as LOCAL
        public Vector3 GetLocalPosition() => localPosition;
        public Quaternion GetLocalRotation() => Quaternion.Euler(localEuler);
        public void CopyFromTarget()
        {
            if (target != null) { localPosition = target.localPosition; localEuler = target.localEulerAngles; }
        }
        // Legacy world helpers for backwards compat (not used for movement)
        public Vector3 GetPosition() => target != null ? target.position : localPosition;
        public Quaternion GetRotation() => target != null ? target.rotation : Quaternion.Euler(localEuler);
    }

    [Header("Tags & Cavities")]
    public TagEntry[] tags;
    public CavityEntry[] cavities;

    [Header("Selection Visual")]
    public float normalButtonScale = 1f;
    public float selectedButtonScale = 1.2f;
    public float hiddenButtonScale = 0f;
    public float buttonScaleDuration = 0.22f;
    public Ease buttonScaleEase = Ease.OutBack;

    [Header("Tag Move")]
    public float snapDuration = 0.45f;
    public float returnDuration = 0.40f;
    public Ease snapEase = Ease.OutBack;
    public Ease returnEase = Ease.OutCubic;
    public float autoCorrectStepDelay = 0.45f;
    public float autoCorrectGap = 0.20f;

    [Header("Wire Outline Blink")]
    [Tooltip("Outline width when idle (no blink).")]
    public float outlineBaseWidth = 0f;
    [Tooltip("Max outline width during blink.")]
    public float outlineBlinkMaxWidth = 4f;
    public float outlineBlinkDuration = 0.6f;
    public Ease outlineBlinkEase = Ease.InOutSine;
    [Tooltip("Outline color while blinking. Leave alpha 0 to keep original.")]
    public Color outlineBlinkColor = Color.yellow;

    [Header("Canvas & Submit")]
    public Button submitButton;
    public RectTransform submitButtonRect;
    public float submitShowDuration = 0.30f;
    public float submitHideDuration = 0.22f;
    public Ease submitShowEase = Ease.OutBack;
    public Ease submitHideEase = Ease.InBack;
    [Min(1)] public int minTagsForSubmit = 2;

    [Header("Attempts")]
    [Min(1)] public int maxAttempts = 3;
    public float resetDelay = 0.55f;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioSource voiceSource;
    public AudioClip correctSfx;
    public AudioClip wrongSfx;
    [Tooltip("Played when a tag button is clicked/selected.")]
    public AudioClip tagClickSfx;
    [Tooltip("Played when a cavity button is clicked.")]
    public AudioClip cavityClickSfx;
    [Tooltip("Played when tag reaches cavity (snap move completes).")]
    public AudioClip tagSnapSfx;
    public AudioClip correctVoiceOver;
    public AudioClip wrongVoiceOver;

    [Header("Interactability")]
    public bool startInteractable = true;

    [Header("Timeline Integration")]
    [Tooltip("If set, resumed on correct / auto-correct. Falls back to Instance / TimelineController.")]
    public ModularSequenceSystem.TimelineStateController timelineStateController;
    public TimelineController simpleTimelineController;
    public bool resumeTimelineOnCorrect = true;
    public bool resumeTimelineOnAutoCorrect = true;
    public float timelineResumeDelay = 0.6f;
    public bool useOnMinigameSuccess = true;

    [Header("Events")]
    public UnityEvent onCorrect;
    public UnityEvent onWrong;
    public UnityEvent onLastAttemptReveal;
    public UnityEvent onReset;

    // state
    private int selectedTag = -1;
    private int[] tagToCavity;   // tagIdx -> cavityIdx (-1 none)
    private int[] cavityToTag;   // cavityIdx -> tagIdx (-1 empty)
    private int currentAttempt = 0;
    private bool isInteractable = true;
    private bool isLocked = false;
    private bool submitVisible = false;
    private Tween submitTween;
    private readonly Dictionary<Outline, Tween> outlineBlinks = new Dictionary<Outline, Tween>();
    private readonly Dictionary<Outline, Color> outlineOriginalColors = new Dictionary<Outline, Color>();

    #region Unity

    private void Awake()
    {
        CacheOriginals();
        HookButtons();
        InitMappings();
        ResolveSubmit();
        ResolveAudio();
        SetInteractable(startInteractable);
        HideSubmitImmediate();
        RefreshTagGlows();
    }

    private void Start()
    {
        // ensure glows reflect tag selection phase after layout
        RefreshTagGlows();
    }

    private void OnDestroy()
    {
        UnhookButtons();
        submitTween?.Kill();
        StopWireOutlineBlink();
    }

    private void OnValidate()
    {
        maxAttempts = Mathf.Max(1, maxAttempts);
        // Do NOT auto-overwrite localPosition/localEuler - keeps inspector editable
    }

    #endregion

    #region Setup

    private void CacheOriginals()
    {
        if (tags == null) return;
        for (int i = 0; i < tags.Length; i++)
        {
            var t = tags[i];
            if (t == null) continue;
            if (t.tagObject != null)
            {
                t.originalPosition = t.tagObject.position;
                t.originalRotation = t.tagObject.rotation;
                t.originalLocalPosition = t.tagObject.localPosition;
                t.originalLocalRotation = t.tagObject.localRotation;
                t.originalObjectScale = t.tagObject.localScale;
            }
            if (t.tagButton != null)
            {
                var rt = t.tagButton.transform as RectTransform;
                t.originalButtonScale = rt != null ? rt.localScale : Vector3.one;
                if (t.originalButtonScale == Vector3.zero) t.originalButtonScale = Vector3.one * normalButtonScale;
            }
        }
        // cavities localPosition/localEuler are manual - do not overwrite
    }

    private void RefreshTagGlows()
    {
        // Spec: when no tag selected (tag selection phase) -> all unplaced tags glow ON
        // when a tag is selected (wire selection phase, wires blinking) -> all tag glows OFF
        if (!isInteractable || isLocked) { SetAllTagGlowsOff(); return; }
        if (selectedTag >= 0)
        {
            // wire selection - tag glows off, wires blink
            SetAllTagGlowsOff();
        }
        else
        {
            // tag selection - all unplaced tags glow on, placed (hidden) stay off
            if (tags == null) return;
            for (int i = 0; i < tags.Length; i++)
            {
                var t = tags[i];
                if (t?.tagGlow == null) continue;
                bool shouldGlow = tagToCavity != null && i < tagToCavity.Length && tagToCavity[i] == -1;
                t.tagGlow.SetActive(shouldGlow);
            }
        }
    }

    public void RefreshOriginals() => CacheOriginals();

    private void HookButtons()
    {
        if (tags != null)
            for (int i = 0; i < tags.Length; i++)
            {
                int idx = i;
                var b = tags[i]?.tagButton;
                if (b != null) { b.onClick.RemoveAllListeners(); b.onClick.AddListener(() => OnTagButtonClicked(idx)); }
            }
        if (cavities != null)
            for (int i = 0; i < cavities.Length; i++)
            {
                int idx = i;
                var b = cavities[i]?.cavityButton;
                if (b != null) { b.onClick.RemoveAllListeners(); b.onClick.AddListener(() => OnCavityButtonClicked(idx)); }
            }
        if (submitButton != null)
        {
            submitButton.onClick.RemoveAllListeners();
            submitButton.onClick.AddListener(OnSubmitClicked);
        }
    }

    private void UnhookButtons()
    {
        if (tags != null) for (int i = 0; i < tags.Length; i++) tags[i]?.tagButton?.onClick.RemoveAllListeners();
        if (cavities != null) for (int i = 0; i < cavities.Length; i++) cavities[i]?.cavityButton?.onClick.RemoveAllListeners();
        submitButton?.onClick.RemoveAllListeners();
    }

    private void InitMappings()
    {
        int nTag = tags != null ? tags.Length : 0;
        int nCav = cavities != null ? cavities.Length : 0;
        tagToCavity = new int[nTag]; for (int i = 0; i < nTag; i++) tagToCavity[i] = -1;
        cavityToTag = new int[nCav]; for (int i = 0; i < nCav; i++) cavityToTag[i] = -1;
    }

    private void ResolveSubmit()
    {
        if (submitButton != null && submitButtonRect == null) submitButtonRect = submitButton.GetComponent<RectTransform>();
    }

    private void ResolveAudio()
    {
        if (sfxSource == null) sfxSource = GetComponent<AudioSource>();
        if (sfxSource == null && voiceSource != null) sfxSource = voiceSource;
    }

    #endregion

    #region Public API

    public void SetInteractable(bool interactable)
    {
        isInteractable = interactable && !isLocked;
        if (tags != null) for (int i = 0; i < tags.Length; i++)
        {
            var b = tags[i]?.tagButton;
            if (b != null) b.interactable = isInteractable && tagToCavity[i] == -1;
        }
        if (cavities != null) for (int i = 0; i < cavities.Length; i++)
        {
            var b = cavities[i]?.cavityButton;
            if (b != null) b.interactable = isInteractable;
        }
        if (submitButton != null) submitButton.interactable = isInteractable && IsAnyTagPlaced();
        if (!isInteractable)
        {
            StopWireOutlineBlink();
            SetAllTagGlowsOff();
        }
        else
        {
            RefreshTagGlows();
            if (selectedTag >= 0) StartWireOutlineBlink();
        }
    }

    public bool IsInteractable() => isInteractable;

    [ContextMenu("Reset All")]
    public void ResetAll()
    {
        for (int i = 0; i < tags.Length; i++) ResetTagImmediate(i);
        ClearMappings();
        selectedTag = -1;
        StopWireOutlineBlink();
        RefreshTagGlows();
        UpdateSubmitVisibility();
        onReset?.Invoke();
    }

    #endregion

    #region Tag / Cavity clicks

    private void SetTagGlow(int tagIndex, bool on)
    {
        if (tagIndex < 0 || tagIndex >= tags.Length) return;
        var glow = tags[tagIndex]?.tagGlow;
        if (glow != null) glow.SetActive(on);
    }

    private void SetAllTagGlowsOff()
    {
        if (tags == null) return;
        for (int i = 0; i < tags.Length; i++) if (tags[i]?.tagGlow != null) tags[i].tagGlow.SetActive(false);
    }

    private void OnTagButtonClicked(int tagIndex)
    {
        if (!isInteractable || isLocked) return;
        if (tagIndex < 0 || tagIndex >= tags.Length) return;
        if (tagToCavity[tagIndex] != -1) return; // already placed, hidden

        // only one selected at a time
        if (selectedTag == tagIndex)
        {
            // deselect -> back to tag selection phase, all unplaced glows ON
            AnimateTagButtonScale(tagIndex, normalButtonScale);
            selectedTag = -1;
            StopWireOutlineBlink();
            RefreshTagGlows();
            PlaySfx(tagClickSfx, "OptionToggle");
            return;
        }
        // deselect previous visual
        if (selectedTag >= 0 && selectedTag < tags.Length)
            AnimateTagButtonScale(selectedTag, normalButtonScale);

        selectedTag = tagIndex;
        AnimateTagButtonScale(selectedTag, selectedButtonScale);
        PlaySfx(tagClickSfx, "OptionToggle"); // tag click
        // wire selection phase: tag glows OFF, wires blink
        RefreshTagGlows();
        StartWireOutlineBlink();
    }

    private void OnCavityButtonClicked(int cavityIndex)
    {
        if (!isInteractable || isLocked) return;
        if (selectedTag < 0) return; // no tag selected
        if (cavityIndex < 0 || cavityIndex >= cavities.Length) return;

        int tagIdx = selectedTag;
        PlaySfx(cavityClickSfx, "CavityClick");

        // if cavity already occupied, free occupant (return tag + show button)
        int occupant = cavityToTag[cavityIndex];
        if (occupant >= 0 && occupant != tagIdx)
        {
            ReturnTagToOriginal(occupant, true);
            AnimateTagButtonScale(occupant, normalButtonScale);
            tagToCavity[occupant] = -1;
            cavityToTag[cavityIndex] = -1;
        }

        int prevCav = tagToCavity[tagIdx];
        if (prevCav >= 0 && prevCav < cavityToTag.Length && prevCav != cavityIndex)
        {
            cavityToTag[prevCav] = -1;
        }

        PlaceTag(tagIdx, cavityIndex);
        selectedTag = -1;
        StopWireOutlineBlink();
        RefreshTagGlows(); // back to tag selection: remaining unplaced tags glow ON
        UpdateSubmitVisibility();
    }

    private void PlaceTag(int tagIdx, int cavityIdx)
    {
        var tag = tags[tagIdx];
        var cav = cavities[cavityIdx];
        if (tag == null || cav == null) return;

        tagToCavity[tagIdx] = cavityIdx;
        cavityToTag[cavityIdx] = tagIdx;
        SetTagGlow(tagIdx, false);

        AnimateTagButtonScale(tagIdx, hiddenButtonScale);
        if (tag.tagButton != null) tag.tagButton.interactable = false;

        if (tag.tagObject != null)
        {
            tag.tagObject.DOKill();
            Vector3 localPos = cav.GetLocalPosition();
            Quaternion localRot = cav.GetLocalRotation();
            tag.tagObject.DOLocalMove(localPos, snapDuration).SetEase(snapEase).SetUpdate(true)
                .OnComplete(() => PlaySfx(tagSnapSfx, "Snap"));
            tag.tagObject.DOLocalRotateQuaternion(localRot, snapDuration).SetEase(snapEase).SetUpdate(true);
        }
    }

    private void ReturnTagToOriginal(int tagIdx, bool animate)
    {
        if (tagIdx < 0 || tagIdx >= tags.Length) return;
        var t = tags[tagIdx];
        if (t == null || t.tagObject == null) return;
        int cav = tagToCavity[tagIdx];
        if (cav >= 0 && cav < cavityToTag.Length && cavityToTag[cav] == tagIdx) cavityToTag[cav] = -1;
        tagToCavity[tagIdx] = -1;
        t.tagObject.DOKill();
        if (animate)
        {
            t.tagObject.DOLocalMove(t.originalLocalPosition, returnDuration).SetEase(returnEase).SetUpdate(true);
            t.tagObject.DOLocalRotateQuaternion(t.originalLocalRotation, returnDuration).SetEase(returnEase).SetUpdate(true);
            t.tagObject.DOScale(t.originalObjectScale, returnDuration).SetEase(returnEase).SetUpdate(true);
        }
        else
        {
            t.tagObject.localPosition = t.originalLocalPosition;
            t.tagObject.localRotation = t.originalLocalRotation;
            t.tagObject.localScale = t.originalObjectScale;
        }
    }

    private void AnimateTagButtonScale(int tagIdx, float targetScale)
    {
        if (tagIdx < 0 || tagIdx >= tags.Length) return;
        var btn = tags[tagIdx]?.tagButton;
        if (btn == null) return;
        var rt = btn.transform as RectTransform;
        if (rt == null) return;
        rt.DOKill();
        rt.DOScale(Vector3.one * targetScale, buttonScaleDuration).SetEase(buttonScaleEase).SetUpdate(true);
        // manage interactable/raycast when hidden
        if (targetScale <= 0.01f)
        {
            // keep interactable false after hide
            DOVirtual.DelayedCall(buttonScaleDuration + 0.02f, () => { if (rt.localScale.x < 0.1f) btn.interactable = false; }).SetUpdate(true);
        }
        else
        {
            btn.interactable = isInteractable;
        }
    }

    private void ResetTagImmediate(int tagIdx)
    {
        if (tagIdx < 0 || tagIdx >= tags.Length) return;
        var t = tags[tagIdx];
        if (t?.tagObject != null) { t.tagObject.DOKill(); t.tagObject.localPosition = t.originalLocalPosition; t.tagObject.localRotation = t.originalLocalRotation; t.tagObject.localScale = t.originalObjectScale; }
        if (t?.tagButton != null)
        {
            var rt = t.tagButton.transform as RectTransform; if (rt != null) { rt.DOKill(); rt.localScale = Vector3.one * normalButtonScale; }
            t.tagButton.interactable = isInteractable;
        }
    }

    private void ClearMappings()
    {
        for (int i = 0; i < tagToCavity.Length; i++) tagToCavity[i] = -1;
        for (int i = 0; i < cavityToTag.Length; i++) cavityToTag[i] = -1;
    }

    #endregion

    #region Submit visibility

    private bool IsAnyTagPlaced()
    {
        if (tagToCavity == null) return false;
        int count = 0;
        for (int i = 0; i < tagToCavity.Length; i++) if (tagToCavity[i] >= 0) count++;
        return count >= Mathf.Max(1, minTagsForSubmit);
    }

    private int GetPlacedTagCount()
    {
        if (tagToCavity == null) return 0;
        int c = 0; for (int i = 0; i < tagToCavity.Length; i++) if (tagToCavity[i] >= 0) c++;
        return c;
    }

    private void UpdateSubmitVisibility()
    {
        bool shouldShow = IsAnyTagPlaced() && !isLocked;
        if (shouldShow == submitVisible) return;
        if (shouldShow) ShowSubmit(); else HideSubmit();
    }

    private void ShowSubmit()
    {
        if (submitButton == null || submitButtonRect == null) return;
        submitVisible = true;
        submitButton.gameObject.SetActive(true);
        submitTween?.Kill();
        submitButtonRect.localScale = Vector3.zero;
        submitTween = submitButtonRect.DOScale(Vector3.one, submitShowDuration).SetEase(submitShowEase).SetUpdate(true).OnComplete(() => { if (submitButton != null) submitButton.interactable = isInteractable; });
    }

    private void HideSubmit()
    {
        if (submitButton == null || submitButtonRect == null) return;
        submitVisible = false;
        submitTween?.Kill();
        submitTween = submitButtonRect.DOScale(Vector3.zero, submitHideDuration).SetEase(submitHideEase).SetUpdate(true).OnComplete(() => { if (submitButton != null && !submitVisible) { submitButton.gameObject.SetActive(false); submitButton.interactable = false; } });
    }

    private void HideSubmitImmediate()
    {
        submitVisible = false;
        if (submitButtonRect != null) submitButtonRect.localScale = Vector3.zero;
        if (submitButton != null) { submitButton.gameObject.SetActive(false); submitButton.interactable = false; }
    }

    #endregion

    #region Answer checking

    private void OnSubmitClicked()
    {
        if (isLocked) return;
        if (!IsAnyTagPlaced()) return;
        bool ok = CheckAnswer();
        if (ok) HandleCorrect(); else HandleWrong();
    }

    private bool CheckAnswer()
    {
        if (cavities == null || cavities.Length == 0) return false;
        for (int i = 0; i < cavities.Length; i++)
        {
            var c = cavities[i];
            if (c == null) continue;
            int placed = cavityToTag[i];
            if (placed != c.correctTagIndex) return false;
        }
        return true;
    }

    private void HandleCorrect()
    {
        isLocked = true;
        StopWireOutlineBlink();
        SetAllTagGlowsOff();
        SetInteractable(false);
        HideSubmit();
        PlaySfx(correctSfx, "Correct");
        PlayVoice(correctVoiceOver);
        onCorrect?.Invoke();
        for (int i = 0; i < cavities.Length; i++)
        {
            int t = cavityToTag[i];
            if (t >= 0 && tags[t]?.tagObject != null)
                tags[t].tagObject.DOPunchScale(Vector3.one * 0.08f, 0.25f, 8, 0.9f).SetUpdate(true);
        }
        if (resumeTimelineOnCorrect) ScheduleTimelineResume(correctVoiceOver);
    }

    private void HandleWrong()
    {
        currentAttempt++;
        StopWireOutlineBlink();
        // keep tag glows handling to ResetForRetry/AnimateAutoCorrect
        PlaySfx(wrongSfx, "Incorrect");
        PlayVoice(wrongVoiceOver);
        onWrong?.Invoke();

        if (currentAttempt >= maxAttempts)
        {
            isLocked = true;
            SetInteractable(false);
            HideSubmit();
            DOVirtual.DelayedCall(resetDelay, () => AnimateAutoCorrect()).SetUpdate(true);
        }
        else
        {
            HideSubmit();
            DOVirtual.DelayedCall(resetDelay, () =>
            {
                ResetForRetry();
                if (!isLocked) SetInteractable(true);
            }).SetUpdate(true);
        }
    }

    private void ResetForRetry()
    {
        StopWireOutlineBlink();
        for (int i = 0; i < tags.Length; i++)
        {
            if (tagToCavity[i] >= 0)
            {
                ReturnTagToOriginal(i, true);
                AnimateTagButtonScale(i, normalButtonScale);
            }
        }
        ClearMappings();
        selectedTag = -1;
        UpdateSubmitVisibility();
        RefreshTagGlows();
        onReset?.Invoke();
    }

    private Outline GetOutlineForCavity(CavityEntry c)
    {
        if (c == null) return null;
        if (c.wireOutline != null) return c.wireOutline;
        if (c.cavityButton != null) { var o = c.cavityButton.GetComponentInChildren<Outline>(true); if (o != null) return o; }
        if (c.target != null) { var o = c.target.GetComponentInChildren<Outline>(true); if (o != null) return o; }
        if (c.cavityButton != null) { var o = c.cavityButton.GetComponent<Outline>(); if (o != null) return o; }
        return null;
    }

    private void StartWireOutlineBlink()
    {
        StopWireOutlineBlink();
        if (!isInteractable || isLocked) return;
        if (selectedTag < 0) return;
        if (cavities == null) return;
        for (int i = 0; i < cavities.Length; i++)
        {
            if (cavityToTag[i] != -1) continue; // already has tag -> no blink per spec
            var c = cavities[i];
            var outline = GetOutlineForCavity(c);
            if (outline == null) continue;
            if (!outlineOriginalColors.ContainsKey(outline))
                outlineOriginalColors[outline] = outline.OutlineColor;
            if (outlineBlinkColor.a > 0.01f) outline.OutlineColor = outlineBlinkColor;
            outline.enabled = true;
            outline.OutlineWidth = outlineBaseWidth;
            var tw = DOTween.To(() => outline.OutlineWidth, x => outline.OutlineWidth = x, outlineBlinkMaxWidth, outlineBlinkDuration)
                .SetEase(outlineBlinkEase).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
            outlineBlinks[outline] = tw;
        }
    }

    private void StopWireOutlineBlink()
    {
        foreach (var kv in outlineBlinks)
        {
            kv.Value?.Kill();
            if (kv.Key != null)
            {
                kv.Key.OutlineWidth = outlineBaseWidth;
                // restore original color if we changed it
                if (outlineOriginalColors.TryGetValue(kv.Key, out var col))
                    kv.Key.OutlineColor = col;
                // keep enabled but at base width 0 -> invisible; optionally disable
                if (outlineBaseWidth <= 0.01f) kv.Key.enabled = false; else kv.Key.enabled = true;
            }
        }
        outlineBlinks.Clear();
        // also ensure any outline that was not in dictionary but might have been left at max is reset
        if (cavities != null)
            for (int i = 0; i < cavities.Length; i++)
            {
                var o = GetOutlineForCavity(cavities[i]);
                if (o != null && !outlineBlinks.ContainsKey(o) && !outlineOriginalColors.ContainsKey(o))
                {
                    // not blinking, ensure base
                    o.OutlineWidth = outlineBaseWidth;
                }
            }
    }

    private void AnimateAutoCorrect()
    {
        StopWireOutlineBlink();
        SetAllTagGlowsOff();
        // glows stay off during auto-correct sequence (locked)
        // Sequence: 1) reset tag objects (LOCAL) to original + buttons to normal 2) one-by-one move correct tags (LOCAL) to cavities and hide buttons
        Sequence seq = DOTween.Sequence().SetUpdate(true);

        // Phase 1: reset all to original LOCAL
        float stagger = 0.06f;
        for (int i = 0; i < tags.Length; i++)
        {
            var t = tags[i];
            if (t == null) continue;
            if (t.tagObject != null)
            {
                t.tagObject.DOKill();
                seq.Join(t.tagObject.DOLocalMove(t.originalLocalPosition, returnDuration).SetEase(returnEase).SetDelay(i * stagger));
                seq.Join(t.tagObject.DOLocalRotateQuaternion(t.originalLocalRotation, returnDuration).SetEase(returnEase).SetDelay(i * stagger));
                seq.Join(t.tagObject.DOScale(t.originalObjectScale, returnDuration).SetEase(returnEase).SetDelay(i * stagger));
            }
            if (t.tagButton != null)
            {
                var rt = t.tagButton.transform as RectTransform;
                if (rt != null)
                {
                    rt.DOKill();
                    seq.Join(rt.DOScale(Vector3.one * normalButtonScale, buttonScaleDuration).SetEase(buttonScaleEase).SetDelay(i * stagger));
                    t.tagButton.interactable = true;
                }
            }
        }
        float resetPhase = returnDuration + (tags.Length > 0 ? (tags.Length - 1) * stagger : 0f);
        seq.AppendInterval(autoCorrectGap);

        // Phase 2: one-at-a-time correct moves (LOCAL)
        float seqStart = resetPhase + autoCorrectGap;
        for (int i = 0; i < cavities.Length; i++)
        {
            var c = cavities[i];
            if (c == null || c.correctTagIndex < 0 || c.correctTagIndex >= tags.Length) continue;
            var tag = tags[c.correctTagIndex];
            if (tag == null || tag.tagObject == null) continue;
            Vector3 localPos = c.GetLocalPosition();
            Quaternion localRot = c.GetLocalRotation();
            float at = seqStart + i * (snapDuration + autoCorrectStepDelay);
            var t = tag.tagObject;
            t.DOKill();
            seq.Insert(at, t.DOLocalMove(localPos, snapDuration).SetEase(snapEase));
            seq.Insert(at, t.DOLocalRotateQuaternion(localRot, snapDuration).SetEase(snapEase));
            if (tag.tagButton != null)
            {
                var rt = tag.tagButton.transform as RectTransform;
                if (rt != null)
                {
                    rt.DOKill();
                    seq.Insert(at, rt.DOScale(Vector3.one * hiddenButtonScale, buttonScaleDuration).SetEase(buttonScaleEase));
                }
            }
        }

        // update logical mappings after sequence start (visual catches up)
        ClearMappings();
        for (int i = 0; i < cavities.Length; i++)
        {
            var c = cavities[i];
            if (c == null || c.correctTagIndex < 0) continue;
            tagToCavity[c.correctTagIndex] = i;
            cavityToTag[i] = c.correctTagIndex;
        }
        selectedTag = -1;

        float totalDuration = resetPhase + autoCorrectGap + cavities.Length * (snapDuration + autoCorrectStepDelay);
        seq.OnComplete(() => onLastAttemptReveal?.Invoke());

        if (resumeTimelineOnAutoCorrect)
            ScheduleTimelineResume(correctVoiceOver, totalDuration);
    }

    #endregion

    #region Timeline / Audio

    private void ScheduleTimelineResume(AudioClip voiceClip, float extraDelay = 0f)
    {
        float delay = timelineResumeDelay;
        if (delay <= 0.01f && voiceClip != null) delay = voiceClip.length + 0.25f;
        delay += extraDelay;
        delay = Mathf.Max(delay, snapDuration + 0.1f);
        DOVirtual.DelayedCall(delay, () => TryResumeTimeline()).SetUpdate(true);
    }

    private void TryResumeTimeline()
    {
        var tsc = timelineStateController != null ? timelineStateController : ModularSequenceSystem.TimelineStateController.Instance;
        if (tsc != null)
        {
            if (useOnMinigameSuccess) tsc.OnMinigameSuccess(); else tsc.Resume();
            return;
        }
        var stc = simpleTimelineController != null ? simpleTimelineController : FindFirstObjectByType<TimelineController>();
        if (stc != null) { stc.Resume(); return; }
        Debug.LogWarning("[TagAttach] No TimelineStateController/TimelineController found to resume.", this);
    }

    private void PlaySfx(AudioClip clip, string fallbackId)
    {
        if (clip != null && sfxSource != null) { sfxSource.PlayOneShot(clip); return; }
        if (clip == null)
        {
            var qam = FindFirstObjectByType<DesignPatterns.Quiz.QuizAudioManager>();
            if (qam != null) { qam.PlaySoundEffect(fallbackId); return; }
        }
        if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
    }

    private void PlayVoice(AudioClip clip)
    {
        if (clip == null) return;
        if (voiceSource != null) { voiceSource.Stop(); voiceSource.clip = clip; voiceSource.Play(); return; }
        var qam = FindFirstObjectByType<DesignPatterns.Quiz.QuizAudioManager>();
        if (qam != null) qam.PlayVoiceOver(clip);
        else if (sfxSource != null) { sfxSource.Stop(); sfxSource.clip = clip; sfxSource.Play(); }
    }

    #endregion
}
