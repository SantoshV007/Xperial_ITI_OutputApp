using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using DG.Tweening;
using System.Collections.Generic;

/// <summary>
/// Canvas-based MCQ with draggable Image options and drop cavities (RectTransform positions).
/// - Drag options (Image + RectTransform) onto cavities.
/// - If drop not hovering any cavity on EndDrag -> tween back to original location.
/// - Submit visible only when >=1 option is in a cavity (scale animation).
/// - On Submit: checks answer; plays SFX + VoiceOver for correct/wrong.
/// - Handles N attempts: after each wrong (not last) reset to originals; after last, animate to correct positions.
/// - Interactability can be toggled via SetInteractable().
/// </summary>
public class LS_MCQ_CanvasBased : MonoBehaviour
{
    [System.Serializable]
    public class OptionSlot
    {
        [Tooltip("Draggable option RectTransform (Image).")]
        public RectTransform optionRect;
        [Tooltip("Glow Image for this option (alpha toggled). Auto-found as child 'Glow' if null.")]
        public Image optionGlow;
    }

    [System.Serializable]
    public class CavitySlot
    {
        [Tooltip("RectTransform cavity placeholder. Its position (world/anchored) is the snap target.")]
        public RectTransform cavityRect;
        [Tooltip("Correct draggable option for this cavity (reference to same RectTransform as in options).")]
        public RectTransform correctOption;
        [Tooltip("Glow Image for this cavity (alpha toggled). Auto-found as child 'Glow' if null.")]
        public Image cavityGlow;
        // alternative index-based mapping is resolved at runtime via correctOption
    }

    [Header("Options & Cavities")]
    [Tooltip("Draggable options with glow. Order defines correct mapping.")]
    public OptionSlot[] optionSlots;

    [HideInInspector] public RectTransform[] draggableOptions; // legacy - auto-migrated to optionSlots

    [Tooltip("Cavities + which option is correct for each.")]
    public CavitySlot[] cavitySlots;

    [Header("Canvas & Submit")]
    [Tooltip("Canvas for ScreenPoint conversions. Auto-finds parent canvas if null.")]
    public Canvas targetCanvas;
    [Tooltip("Submit button. Scale 0 = hidden, 1 = visible.")]
    public Button submitButton;
    [Tooltip("If null, taken from submitButton.transform")]
    public RectTransform submitButtonRect;
    public float submitShowDuration = 0.30f;
    public float submitHideDuration = 0.22f;
    public Ease submitShowEase = Ease.OutBack;
    public Ease submitHideEase = Ease.InBack;
    public float snapDuration = 0.30f;
    public float returnDuration = 0.35f;
    public Ease snapEase = Ease.OutBack;
    public Ease returnEase = Ease.OutCubic;

    [Header("Attempts")]
    [Tooltip("Number of allowed attempts before auto-reveal.")]
    [Min(1)] public int maxAttempts = 3;
    [Tooltip("After each wrong attempt (not last) auto-reset after this delay.")]
    public float resetDelay = 0.55f;

    [Header("Audio")]
    public AudioSource sfxSource;
    public AudioSource voiceSource;
    public AudioClip correctSfx;
    public AudioClip wrongSfx;
    [Tooltip("Played when an option snaps into a cavity on drop, or reaches its default position when returned.")]
    public AudioClip dropSfx;
    public AudioClip correctVoiceOver;
    public AudioClip wrongVoiceOver;

    [Header("Interactability")]
    [Tooltip("Initial interactable state.")]
    public bool startInteractable = true;

    [Header("Timeline Integration")]
    [Tooltip("Timeline controller paused during MCQ. If null, will auto-find TimelineStateController.Instance or TimelineController.")]
    public ModularSequenceSystem.TimelineStateController timelineStateController;
    [Tooltip("Also tries simple TimelineController as fallback if modular controller not found.")]
    public TimelineController simpleTimelineController;
    [Tooltip("Resume timeline when answer is correct.")]
    public bool resumeTimelineOnCorrect = true;
    [Tooltip("Resume timeline after auto-correct on last failed attempt.")]
    public bool resumeTimelineOnAutoCorrect = true;
    [Tooltip("Delay after correct/auto-correct animation+VO before resuming. 0 = auto from VO length.")]
    public float timelineResumeDelay = 0.6f;
    [Tooltip("If true calls TimelineStateController.OnMinigameSuccess() (advances to next node). If false calls Resume() (continues paused timeline).")]
    public bool useOnMinigameSuccess = true;

    [Header("Glow (Alpha)")]
    [Range(0f, 1f)] public float glowOnAlpha = 1f;
    [Range(0f, 1f)] public float glowOffAlpha = 0f;
    public float glowFadeDuration = 0.18f;
    [Tooltip("Pulse half-cycle duration. Smaller = faster blink. Used when glow is pulsing.")]
    [Range(0.1f, 3f)] public float glowPulseDuration = 0.6f;

    [Header("Events")]
    public UnityEvent onCorrect;
    public UnityEvent onWrong;
    public UnityEvent onLastAttemptReveal;
    public UnityEvent onResetPositions;

    // internal state
    private Vector3[] originalWorldPositions;
    private Vector2[] originalAnchoredPositions;
    private RectTransform[] originalParents;
    private CanvasGroup[] optionCanvasGroups;
    private LS_MCQ_OptionDragHandler[] dragHandlers;

    // mapping: optionIndex -> cavityIndex (-1 = not placed)
    private int[] optionToCavity;
    // mapping: cavityIndex -> optionIndex (-1 = empty) or RectTransform occupant
    private int[] cavityToOption;
    private bool[] cavityOccupied;

    private int currentAttempt = 0;
    private bool isInteractable = true;
    private bool isAnswerLocked = false;
    private bool submitVisible = false;
    private Tween submitTween;
    private Camera canvasCam;
    private readonly System.Collections.Generic.Dictionary<Image, Tween> glowPulseTweens = new System.Collections.Generic.Dictionary<Image, Tween>();

    #region Unity

    private void Awake()
    {
        MigrateLegacyOptions();
        ResolveCanvas();
        CacheOriginals();
        EnsureOptionComponents();
        InitMappings();
        CacheGlowImages();
        ResolveSubmitButton();
        ResolveAudioSources();
        SetInteractable(startInteractable);
        HideSubmitImmediate();
        UpdateGlowState();
        if (submitButton != null)
            submitButton.onClick.AddListener(OnSubmitClicked);
    }

    private void Start()
    {
        if (targetCanvas != null) Canvas.ForceUpdateCanvases();
        CacheOriginals();
        CacheGlowImages();
        UpdateGlowState();
    }

    private void MigrateLegacyOptions()
    {
        if ((optionSlots == null || optionSlots.Length == 0) && draggableOptions != null && draggableOptions.Length > 0)
        {
            optionSlots = new OptionSlot[draggableOptions.Length];
            for (int i = 0; i < draggableOptions.Length; i++)
                optionSlots[i] = new OptionSlot { optionRect = draggableOptions[i] };
        }
        // keep draggableOptions in sync for any legacy code referencing it
        if (optionSlots != null)
        {
            draggableOptions = new RectTransform[optionSlots.Length];
            for (int i = 0; i < optionSlots.Length; i++) draggableOptions[i] = optionSlots[i]?.optionRect;
        }
    }

    private void OnDestroy()
    {
        if (submitButton != null)
            submitButton.onClick.RemoveListener(OnSubmitClicked);
        submitTween?.Kill();
    }

    private void OnValidate()
    {
        maxAttempts = Mathf.Max(1, maxAttempts);
        if (targetCanvas == null)
            targetCanvas = GetComponentInParent<Canvas>();
    }

    #endregion

    #region Setup

    private void ResolveCanvas()
    {
        if (targetCanvas == null)
            targetCanvas = GetComponentInParent<Canvas>();
        if (targetCanvas == null)
            targetCanvas = FindFirstObjectByType<Canvas>();
        canvasCam = targetCanvas != null ? targetCanvas.worldCamera : null;
        // For Overlay, camera is null which is correct for RectangleContainsScreenPoint
        if (targetCanvas != null && targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            canvasCam = null;
    }

    private void CacheOriginals()
    {
        // Prefer optionSlots as source; fallback to legacy draggableOptions
        int n = optionSlots != null ? optionSlots.Length : (draggableOptions != null ? draggableOptions.Length : 0);
        if (n == 0) return;
        if (targetCanvas != null) Canvas.ForceUpdateCanvases();
        if (originalWorldPositions == null || originalWorldPositions.Length != n)
        {
            originalWorldPositions = new Vector3[n];
            originalAnchoredPositions = new Vector2[n];
            originalParents = new RectTransform[n];
            optionCanvasGroups = new CanvasGroup[n];
        }
        for (int i = 0; i < n; i++)
        {
            var rt = optionSlots != null && i < optionSlots.Length ? optionSlots[i]?.optionRect : null;
            if (rt == null && draggableOptions != null && i < draggableOptions.Length) rt = draggableOptions[i];
            if (rt == null) continue;
            originalWorldPositions[i] = rt.position;
            originalAnchoredPositions[i] = rt.anchoredPosition;
            originalParents[i] = rt.parent as RectTransform;
            var cg = rt.GetComponent<CanvasGroup>();
            if (cg != null) optionCanvasGroups[i] = cg;
        }
        // keep legacy draggableOptions in sync
        if (optionSlots != null)
        {
            draggableOptions = new RectTransform[optionSlots.Length];
            for (int i = 0; i < optionSlots.Length; i++) draggableOptions[i] = optionSlots[i]?.optionRect;
        }
    }

    /// <summary>Call if layout changes at runtime (e.g. after enabling parent).</summary>
    public void RefreshOriginalPositions() => CacheOriginals();

    private Vector2 GetTargetAnchoredPosition(RectTransform optionRect, RectTransform cavityRect)
    {
        if (optionRect == null || cavityRect == null) return Vector2.zero;
        RectTransform parent = optionRect.parent as RectTransform;
        if (parent == null) return cavityRect.anchoredPosition;
        if (parent == cavityRect.parent as RectTransform) return cavityRect.anchoredPosition;

        // Different parents: convert cavity world pos to option parent local point
        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(canvasCam, cavityRect.position);
        // For Overlay, canvasCam is null and WorldToScreenPoint with null returns screen pos incorrectly if canvas is not overlay-scaled.
        // Fallback: use cavity.position directly as it already is world screen point for Overlay.
        if (canvasCam == null && screenPoint == Vector2.zero && cavityRect.position != Vector3.zero)
            screenPoint = (Vector2)cavityRect.position;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parent, screenPoint, canvasCam, out Vector2 localPoint))
            return localPoint;

        return cavityRect.anchoredPosition;
    }

    private void EnsureOptionComponents()
    {
        int n = optionSlots != null ? optionSlots.Length : (draggableOptions != null ? draggableOptions.Length : 0);
        if (n == 0) return;
        if (optionCanvasGroups == null || optionCanvasGroups.Length != n)
            optionCanvasGroups = new CanvasGroup[n];
        for (int i = 0; i < n; i++)
        {
            var rt = optionSlots != null && i < optionSlots.Length ? optionSlots[i]?.optionRect : null;
            if (rt == null && draggableOptions != null && i < draggableOptions.Length) rt = draggableOptions[i];
            if (rt == null) continue;

            var img = rt.GetComponent<Image>();
            if (img != null) img.raycastTarget = true;

            var cg = rt.GetComponent<CanvasGroup>();
            if (cg == null) cg = rt.gameObject.AddComponent<CanvasGroup>();
            optionCanvasGroups[i] = cg;

            var handler = rt.GetComponent<LS_MCQ_OptionDragHandler>();
            if (handler == null) handler = rt.gameObject.AddComponent<LS_MCQ_OptionDragHandler>();
            dragHandlers = dragHandlers ?? new LS_MCQ_OptionDragHandler[n];
            handler.Init(this, i);
        }
    }

    private void InitMappings()
    {
        int nOpt = optionSlots != null ? optionSlots.Length : (draggableOptions != null ? draggableOptions.Length : 0);
        int nCav = cavitySlots != null ? cavitySlots.Length : 0;
        optionToCavity = new int[nOpt];
        for (int i = 0; i < nOpt; i++) optionToCavity[i] = -1;
        cavityToOption = new int[nCav];
        cavityOccupied = new bool[nCav];
        for (int i = 0; i < nCav; i++) { cavityToOption[i] = -1; cavityOccupied[i] = false; }
    }

    private void ResolveSubmitButton()
    {
        if (submitButton != null && submitButtonRect == null)
            submitButtonRect = submitButton.GetComponent<RectTransform>();
        if (submitButtonRect == null && submitButton != null)
            submitButtonRect = submitButton.transform as RectTransform;
    }

    private void ResolveAudioSources()
    {
        if (sfxSource == null)
            sfxSource = GetComponent<AudioSource>();
        if (sfxSource == null && voiceSource != null)
            sfxSource = voiceSource;
        // try QuizAudioManager fallback
        if (sfxSource == null)
        {
            var qam = FindFirstObjectByType<DesignPatterns.Quiz.QuizAudioManager>();
            // not usable directly, keep null and will log
        }
    }

    #endregion

    #region Public API

    /// <summary>
    /// Turn draggability + submit interactability on/off.
    /// </summary>
    public void SetInteractable(bool interactable)
    {
        isInteractable = interactable && !isAnswerLocked;
        for (int i = 0; i < optionCanvasGroups.Length; i++)
        {
            if (optionCanvasGroups[i] == null) continue;
            optionCanvasGroups[i].blocksRaycasts = isInteractable;
            optionCanvasGroups[i].interactable = isInteractable;
            var handler = draggableOptions[i] != null ? draggableOptions[i].GetComponent<LS_MCQ_OptionDragHandler>() : null;
            if (handler != null) handler.SetInteractableVisual(isInteractable);
        }
        if (submitButton != null)
            submitButton.interactable = isInteractable && IsAnyOptionPlaced();
        UpdateGlowState();
    }

    public bool IsInteractable() => isInteractable;

    [ContextMenu("Reset Positions")]
    public void ResetPositions()
    {
        for (int i = 0; i < draggableOptions.Length; i++)
            ReturnToOriginal(i, true);
        ClearMappings();
        UpdateSubmitVisibility();
        UpdateGlowState();
        onResetPositions?.Invoke();
    }

    #endregion

    #region Drag callbacks from handler

    internal void OnOptionBeginDrag(int optionIndex, PointerEventData eventData)
    {
        if (!isInteractable || isAnswerLocked) return;

        // Vacate previous cavity if any (leave empty until drop decides)
        int prevCav = optionToCavity[optionIndex];
        if (prevCav >= 0 && prevCav < cavityToOption.Length)
        {
            cavityToOption[prevCav] = -1;
            cavityOccupied[prevCav] = false;
            optionToCavity[optionIndex] = -1;
        }

        var rt = draggableOptions[optionIndex];
        if (rt != null) rt.SetAsLastSibling();

        UpdateSubmitVisibility();
        UpdateGlowState();
    }

    internal void OnOptionEndDrag(int optionIndex, Vector2 screenPosition, PointerEventData eventData)
    {
        if (!isInteractable || isAnswerLocked)
        {
            ReturnToOriginal(optionIndex, true);
            UpdateGlowState();
            return;
        }

        var optionRect = draggableOptions[optionIndex];
        if (optionRect == null) return;

        int hoveredCavity = GetHoveredCavity(optionRect, screenPosition);

        if (hoveredCavity < 0)
        {
            ReturnToOriginal(optionIndex, true);
            UpdateSubmitVisibility();
            UpdateGlowState();
            return;
        }

        int occupantOption = cavityToOption[hoveredCavity];
        if (occupantOption >= 0 && occupantOption != optionIndex)
        {
            ReturnToOriginal(occupantOption, true);
            optionToCavity[occupantOption] = -1;
        }

        SnapToCavity(optionIndex, hoveredCavity);
        UpdateSubmitVisibility();
        UpdateGlowState();
    }

    #endregion

    #region Hover / overlap

    private int GetHoveredCavity(RectTransform optionRect, Vector2 screenPoint)
    {
        if (cavitySlots == null) return -1;
        for (int i = 0; i < cavitySlots.Length; i++)
        {
            var cav = cavitySlots[i]?.cavityRect;
            if (cav == null) continue;

            // Primary: pointer inside cavity rect
            bool pointerInside = RectTransformUtility.RectangleContainsScreenPoint(cav, screenPoint, canvasCam);
            if (pointerInside) return i;

            // Secondary: option rect overlapping cavity rect (covers half-dragged but image still over cavity)
            if (IsRectOverlapping(optionRect, cav))
                return i;
        }
        return -1;
    }

    private bool IsRectOverlapping(RectTransform a, RectTransform b)
    {
        if (a == null || b == null) return false;
        Vector3[] aCorners = new Vector3[4];
        Vector3[] bCorners = new Vector3[4];
        a.GetWorldCorners(aCorners);
        b.GetWorldCorners(bCorners);

        float aMinX = Mathf.Min(aCorners[0].x, aCorners[1].x, aCorners[2].x, aCorners[3].x);
        float aMaxX = Mathf.Max(aCorners[0].x, aCorners[1].x, aCorners[2].x, aCorners[3].x);
        float aMinY = Mathf.Min(aCorners[0].y, aCorners[1].y, aCorners[2].y, aCorners[3].y);
        float aMaxY = Mathf.Max(aCorners[0].y, aCorners[1].y, aCorners[2].y, aCorners[3].y);

        float bMinX = Mathf.Min(bCorners[0].x, bCorners[1].x, bCorners[2].x, bCorners[3].x);
        float bMaxX = Mathf.Max(bCorners[0].x, bCorners[1].x, bCorners[2].x, bCorners[3].x);
        float bMinY = Mathf.Min(bCorners[0].y, bCorners[1].y, bCorners[2].y, bCorners[3].y);
        float bMaxY = Mathf.Max(bCorners[0].y, bCorners[1].y, bCorners[2].y, bCorners[3].y);

        bool overlapX = aMaxX > bMinX && aMinX < bMaxX;
        bool overlapY = aMaxY > bMinY && aMinY < bMaxY;
        // require at least 10% of option area overlapping to avoid tiny edge touch counting
        if (overlapX && overlapY)
        {
            float aW = aMaxX - aMinX;
            float aH = aMaxY - aMinY;
            float interW = Mathf.Min(aMaxX, bMaxX) - Mathf.Max(aMinX, bMinX);
            float interH = Mathf.Min(aMaxY, bMaxY) - Mathf.Max(aMinY, bMinY);
            float interArea = Mathf.Max(0, interW) * Mathf.Max(0, interH);
            float aArea = aW * aH;
            if (aArea > 0 && interArea / aArea > 0.10f) return true;
            // fallback to any overlap for small cavities
            return interArea > 0;
        }
        return false;
    }

    #endregion

    #region Snap / Return

    private void SnapToCavity(int optionIndex, int cavityIndex)
    {
        var opt = draggableOptions[optionIndex];
        var cav = cavitySlots[cavityIndex].cavityRect;
        if (opt == null || cav == null) return;

        optionToCavity[optionIndex] = cavityIndex;
        cavityToOption[cavityIndex] = optionIndex;
        cavityOccupied[cavityIndex] = true;

        // Use anchoredPosition conversion so return-to-original stays consistent
        Vector2 targetAnchored = GetTargetAnchoredPosition(opt, cav);
        opt.DOKill();
        opt.DOAnchorPos(targetAnchored, snapDuration).SetEase(snapEase).SetUpdate(true)
            .OnComplete(() => PlaySfx(dropSfx, "Drop"));
    }

    private void ReturnToOriginal(int optionIndex, bool animate)
    {
        if (optionIndex < 0 || optionIndex >= draggableOptions.Length) return;
        var opt = draggableOptions[optionIndex];
        if (opt == null) return;

        int cav = optionToCavity[optionIndex];
        if (cav >= 0 && cav < cavityToOption.Length)
        {
            if (cavityToOption[cav] == optionIndex) cavityToOption[cav] = -1;
            if (cav < cavityOccupied.Length) cavityOccupied[cav] = false;
        }
        optionToCavity[optionIndex] = -1;

        Vector2 targetAnchored = originalAnchoredPositions[optionIndex];
        opt.DOKill();
        if (animate)
            opt.DOAnchorPos(targetAnchored, returnDuration).SetEase(returnEase).SetUpdate(true)
                .OnComplete(() => PlaySfx(dropSfx, "Drop"));
        else
            opt.anchoredPosition = targetAnchored;
    }

    private void ClearMappings()
    {
        for (int i = 0; i < optionToCavity.Length; i++) optionToCavity[i] = -1;
        for (int i = 0; i < cavityToOption.Length; i++) { cavityToOption[i] = -1; if (i < cavityOccupied.Length) cavityOccupied[i] = false; }
    }

    #region Glow (Alpha) - glow Image is now field inside OptionSlot/CavitySlot

    private void CacheGlowImages()
    {
        // Auto-find glow Image as child named "Glow" if not assigned in slot
        if (optionSlots != null)
        {
            for (int i = 0; i < optionSlots.Length; i++)
            {
                var slot = optionSlots[i];
                if (slot == null) continue;
                if (slot.optionGlow != null) continue;
                var rt = slot.optionRect;
                if (rt == null) continue;
                var glowTr = rt.Find("Glow");
                if (glowTr != null) slot.optionGlow = glowTr.GetComponent<Image>();
                if (slot.optionGlow == null)
                {
                    var imgs = rt.GetComponentsInChildren<Image>(true);
                    foreach (var img in imgs)
                        if (img.transform != rt.transform && img.name.ToLower().Contains("glow")) { slot.optionGlow = img; break; }
                }
            }
        }
        else if (draggableOptions != null) // legacy fallback
        {
            for (int i = 0; i < draggableOptions.Length; i++)
            {
                var rt = draggableOptions[i];
                if (rt == null) continue;
                // try find glow for legacy - not stored, just ensure it exists
            }
        }
        if (cavitySlots != null)
        {
            for (int i = 0; i < cavitySlots.Length; i++)
            {
                var slot = cavitySlots[i];
                if (slot == null || slot.cavityGlow != null) continue;
                var cav = slot.cavityRect;
                if (cav == null) continue;
                var glowTr = cav.Find("Glow");
                if (glowTr != null) slot.cavityGlow = glowTr.GetComponent<Image>();
                if (slot.cavityGlow == null)
                {
                    var imgs = cav.GetComponentsInChildren<Image>(true);
                    foreach (var img in imgs)
                        if (img.transform != cav.transform && img.name.ToLower().Contains("glow")) { slot.cavityGlow = img; break; }
                }
            }
        }
    }

    private void UpdateGlowState()
    {
        bool glowEnabled = isInteractable && !isAnswerLocked;
        // Options: pulse when unplaced, off when placed - keep pulse alive without restart
        if (optionSlots != null)
            for (int i = 0; i < optionSlots.Length; i++)
            {
                var img = optionSlots[i]?.optionGlow;
                if (img == null) continue;
                bool isPlaced = i < optionToCavity.Length && optionToCavity[i] >= 0;
                bool shouldPulse = glowEnabled && !isPlaced;
                UpdateSingleGlow(img, shouldPulse);
            }
        // Cavities: pulse when empty, off when occupied
        if (cavitySlots != null)
            for (int i = 0; i < cavitySlots.Length; i++)
            {
                var img = cavitySlots[i]?.cavityGlow;
                if (img == null) continue;
                bool isEmpty = i >= cavityToOption.Length || cavityToOption[i] < 0;
                bool shouldPulse = glowEnabled && isEmpty;
                UpdateSingleGlow(img, shouldPulse);
            }
    }

    private void UpdateSingleGlow(Image img, bool shouldPulse)
    {
        if (img == null) return;
        bool isPulsing = glowPulseTweens.TryGetValue(img, out var tw) && tw != null && tw.IsActive() && tw.IsPlaying();
        if (shouldPulse)
        {
            if (isPulsing) return; // keep pulse going - no restart
            // stop any fade-out and start pulse
            img.DOKill();
            glowPulseTweens.Remove(img);
            var pulse = img.DOFade(glowOnAlpha, glowPulseDuration).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true);
            glowPulseTweens[img] = pulse;
        }
        else
        {
            if (isPulsing)
            {
                tw.Kill();
                glowPulseTweens.Remove(img);
            }
            // only fade off if not already at off alpha to avoid killing pulse that should stay
            if (Mathf.Abs(img.color.a - glowOffAlpha) > 0.01f)
            {
                img.DOKill();
                img.DOFade(glowOffAlpha, glowFadeDuration).SetUpdate(true);
            }
        }
    }

    private void SetGlowAlpha(Image img, float alpha)
    {
        if (img == null) return;
        var c = img.color; c.a = alpha; img.color = c;
    }

    #endregion

    #endregion

    #region Submit visibility (scale animation)

    private bool IsAnyOptionPlaced()
    {
        if (optionToCavity == null) return false;
        for (int i = 0; i < optionToCavity.Length; i++)
            if (optionToCavity[i] >= 0) return true;
        return false;
    }

    private void UpdateSubmitVisibility()
    {
        bool shouldShow = IsAnyOptionPlaced() && !isAnswerLocked;
        if (shouldShow == submitVisible) return;
        if (shouldShow) ShowSubmit();
        else HideSubmit();
    }

    private void ShowSubmit()
    {
        if (submitButton == null || submitButtonRect == null) return;
        submitVisible = true;
        submitButton.gameObject.SetActive(true);
        submitTween?.Kill();
        submitButtonRect.localScale = Vector3.zero;
        submitTween = submitButtonRect.DOScale(Vector3.one, submitShowDuration).SetEase(submitShowEase).SetUpdate(true).OnComplete(() =>
        {
            if (submitButton != null) submitButton.interactable = isInteractable;
        });
        // ensure canvasGroup
        var cg = submitButton.GetComponent<CanvasGroup>();
        if (cg != null) { cg.alpha = 1f; cg.blocksRaycasts = true; }
    }

    private void HideSubmit()
    {
        if (submitButton == null || submitButtonRect == null) return;
        submitVisible = false;
        submitTween?.Kill();
        submitTween = submitButtonRect.DOScale(Vector3.zero, submitHideDuration).SetEase(submitHideEase).SetUpdate(true).OnComplete(() =>
        {
            if (submitButton != null && !submitVisible)
            {
                submitButton.gameObject.SetActive(false);
                submitButton.interactable = false;
            }
        });
    }

    private void HideSubmitImmediate()
    {
        submitVisible = false;
        if (submitButtonRect != null) submitButtonRect.localScale = Vector3.zero;
        if (submitButton != null)
        {
            submitButton.gameObject.SetActive(false);
            submitButton.interactable = false;
        }
    }

    #endregion

    #region Answer checking

    private void OnSubmitClicked()
    {
        if (isAnswerLocked) return;
        // require at least one placed (button shouldn't be visible otherwise)
        if (!IsAnyOptionPlaced()) return;

        bool isCorrect = CheckAnswer();
        if (isCorrect)
            HandleCorrect();
        else
            HandleWrong();
    }

    private bool CheckAnswer()
    {
        if (cavitySlots == null || cavitySlots.Length == 0) return false;
        // All cavities must have correct occupant
        for (int i = 0; i < cavitySlots.Length; i++)
        {
            var slot = cavitySlots[i];
            if (slot == null || slot.cavityRect == null || slot.correctOption == null) continue;
            int placedOptionIndex = cavityToOption[i];
            RectTransform placed = placedOptionIndex >= 0 ? draggableOptions[placedOptionIndex] : null;
            if (placed != slot.correctOption) return false;
        }
        // Also ensure no extra misplaced options? If cavities define full answer, the above covers.
        // If there are more options than cavities, ignore unplaced options.
        return true;
    }

    private void HandleCorrect()
    {
        isAnswerLocked = true;
        SetInteractable(false);
        HideSubmit(); // keep hidden after correct

        PlaySfx(correctSfx, "Correct");
        PlayVoice(correctVoiceOver);

        // optional: pulse correct options or keep them
        onCorrect?.Invoke();
        // could animate success feedback: scale cavities
        for (int i = 0; i < cavitySlots.Length; i++)
        {
            int optIdx = cavityToOption[i];
            if (optIdx >= 0 && draggableOptions[optIdx] != null)
                draggableOptions[optIdx].DOPunchScale(Vector3.one * 0.08f, 0.25f, 8, 0.9f).SetUpdate(true);
        }

        if (resumeTimelineOnCorrect)
            ScheduleTimelineResume(correctVoiceOver);
    }

    private void HandleWrong()
    {
        currentAttempt++;
        PlaySfx(wrongSfx, "Incorrect");
        PlayVoice(wrongVoiceOver);
        onWrong?.Invoke();

        if (currentAttempt >= maxAttempts)
        {
            // last attempt: reveal correct positions via animation
            isAnswerLocked = true;
            SetInteractable(false);
            HideSubmit();
            // small delay then animate
            DOVirtual.DelayedCall(resetDelay, () => AnimateToCorrectPositions()).SetUpdate(true);
        }
        else
        {
            // not last: reset positions after delay
            HideSubmit();
            DOVirtual.DelayedCall(resetDelay, () =>
            {
                ResetPositions();
                // re-enable for next attempt
                if (!isAnswerLocked) SetInteractable(true);
            }).SetUpdate(true);
        }
    }

    [Tooltip("Sequential reveal stagger between each correct move.")]
    public float autoCorrectStepDelay = 0.35f;
    [Tooltip("Pause between reset finish and first correct move.")]
    public float autoCorrectGap = 0.18f;

    private void AnimateToCorrectPositions()
    {
        // 1) Reset all options to original positions first (fixes stale misplaced spots)
        // 2) Then move correct options one-after-other sequentially
        Sequence seq = DOTween.Sequence().SetUpdate(true);

        // Phase 1: reset all to original (parallel with tiny stagger for visual)
        float resetStagger = 0.06f;
        for (int i = 0; i < draggableOptions.Length; i++)
        {
            var opt = draggableOptions[i];
            if (opt == null) continue;
            opt.DOKill();
            seq.Join(opt.DOAnchorPos(originalAnchoredPositions[i], returnDuration).SetEase(returnEase).SetDelay(i * resetStagger));
        }
        float resetPhase = returnDuration + (draggableOptions.Length > 0 ? (draggableOptions.Length - 1) * resetStagger : 0f);
        seq.AppendInterval(autoCorrectGap);

        // Phase 2: sequential correct moves one after other
        float seqStart = resetPhase + autoCorrectGap;
        for (int i = 0; i < cavitySlots.Length; i++)
        {
            var slot = cavitySlots[i];
            if (slot == null || slot.correctOption == null || slot.cavityRect == null) continue;
            var correctOpt = slot.correctOption;
            Vector2 targetAnchored = GetTargetAnchoredPosition(correctOpt, slot.cavityRect);
            float delay = seqStart + i * (snapDuration + autoCorrectStepDelay);
            // Use Insert to place on timeline at absolute time
            seq.Insert(delay, correctOpt.DOAnchorPos(targetAnchored, snapDuration).SetEase(snapEase));
        }

        // Update mappings immediately (visual catches up via seq)
        ClearMappings();
        for (int i = 0; i < cavitySlots.Length; i++)
        {
            var slot = cavitySlots[i];
            if (slot == null || slot.correctOption == null) continue;
            int optIdx = FindOptionIndex(slot.correctOption);
            if (optIdx >= 0)
            {
                optionToCavity[optIdx] = i;
                cavityToOption[i] = optIdx;
                cavityOccupied[i] = true;
            }
        }

        // Callback when full sequence done
        float totalDuration = resetPhase + autoCorrectGap + cavitySlots.Length * (snapDuration + autoCorrectStepDelay);
        seq.OnComplete(() => onLastAttemptReveal?.Invoke());

        if (resumeTimelineOnAutoCorrect)
            ScheduleTimelineResume(correctVoiceOver, totalDuration);
    }

    private int FindOptionIndex(RectTransform rt)
    {
        if (draggableOptions == null) return -1;
        for (int i = 0; i < draggableOptions.Length; i++)
            if (draggableOptions[i] == rt) return i;
        return -1;
    }

    private void ScheduleTimelineResume(AudioClip voiceClip, float extraDelay = 0f)
    {
        float delay = timelineResumeDelay;
        if (delay <= 0.01f && voiceClip != null)
            delay = voiceClip.length + 0.25f;
        delay += extraDelay;
        // ensure at least snap animation finished
        delay = Mathf.Max(delay, snapDuration + 0.1f);
        DOVirtual.DelayedCall(delay, () => TryResumeTimeline()).SetUpdate(true);
    }

    private void TryResumeTimeline()
    {
        // Resolve if not assigned
        var tsc = timelineStateController != null ? timelineStateController : ModularSequenceSystem.TimelineStateController.Instance;
        if (tsc != null)
        {
            if (useOnMinigameSuccess)
            {
                tsc.OnMinigameSuccess();
                // Fallback: if state was not MinigameState, OnMinigameSuccess warns but doesn't resume.
                // Also try Resume as best-effort for paused cutscene.
                // Use reflection-safe check: if current state is not MinigameState, Resume will be needed.
                // We call Resume only if playableDirector is still paused.
                // Avoid double NextNode - so only Resume if not already advanced.
            }
            else
            {
                tsc.Resume();
            }
            return;
        }

        var stc = simpleTimelineController != null ? simpleTimelineController : FindFirstObjectByType<TimelineController>();
        if (stc != null)
        {
            stc.Resume();
            return;
        }

        Debug.LogWarning("[LS_MCQ_CanvasBased] No TimelineStateController/TimelineController found to resume timeline. Assign timelineStateController in inspector.", this);
    }

    #endregion

    #region Audio helpers

    private void PlaySfx(AudioClip clip, string fallbackId)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
            return;
        }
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
        if (voiceSource != null)
        {
            voiceSource.Stop();
            voiceSource.clip = clip;
            voiceSource.Play();
            return;
        }
        var qam = FindFirstObjectByType<DesignPatterns.Quiz.QuizAudioManager>();
        if (qam != null) qam.PlayVoiceOver(clip);
        else if (sfxSource != null) { sfxSource.Stop(); sfxSource.clip = clip; sfxSource.Play(); }
    }

    #endregion

    #region Gizmos / Context

    [ContextMenu("Validate Cavities")]
    private void ValidateCavities()
    {
        if (cavitySlots == null) { Debug.LogWarning("[LS_MCQ_CanvasBased] No cavities assigned.", this); return; }
        for (int i = 0; i < cavitySlots.Length; i++)
        {
            if (cavitySlots[i].cavityRect == null) Debug.LogWarning($"[LS_MCQ_CanvasBased] Cavity {i} rect is null.", this);
            if (cavitySlots[i].correctOption == null) Debug.LogWarning($"[LS_MCQ_CanvasBased] Cavity {i} correctOption is null.", this);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (cavitySlots == null) return;
        Gizmos.color = Color.cyan;
        foreach (var s in cavitySlots)
        {
            if (s?.cavityRect == null) continue;
            var pos = s.cavityRect.position;
            Gizmos.DrawWireCube(pos, new Vector3(s.cavityRect.rect.width * s.cavityRect.lossyScale.x, s.cavityRect.rect.height * s.cavityRect.lossyScale.y, 1f));
        }
    }
#endif

    #endregion
}

/// <summary>
/// Helper drag handler attached to each draggable option.
/// Keeps LS_MCQ_CanvasBased logic central.
/// </summary>
[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
public class LS_MCQ_OptionDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerDownHandler
{
    private LS_MCQ_CanvasBased controller;
    private int optionIndex = -1;
    private RectTransform rect;
    private RectTransform parentRect;
    private CanvasGroup canvasGroup;
    private Image image;
    private Canvas canvas;
    private RectTransform canvasRect;
    private Vector2 pointerOffset;
    private bool isDragging = false;

    public void Init(LS_MCQ_CanvasBased ctrl, int idx)
    {
        controller = ctrl;
        optionIndex = idx;
        rect = GetComponent<RectTransform>();
        parentRect = rect.parent as RectTransform;
        canvasGroup = GetComponent<CanvasGroup>();
        image = GetComponent<Image>();
        canvas = GetComponentInParent<Canvas>();
        if (canvas != null) canvasRect = canvas.transform as RectTransform;
        if (parentRect == null) parentRect = canvasRect;
    }

    public void SetInteractableVisual(bool interactable)
    {
        if (image != null)
        {
            // subtle dim when disabled, keeps layout intact
            image.raycastTarget = interactable;
            var c = image.color; c.a = interactable ? 1f : 0.6f; image.color = c;
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (controller != null && !controller.IsInteractable()) return;
        RectTransform dragRef = parentRect != null ? parentRect : canvasRect;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(dragRef, eventData.position, GetCam(), out Vector2 localMousePos))
        {
            pointerOffset = rect.anchoredPosition - localMousePos;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (controller != null && !controller.IsInteractable()) { eventData.pointerDrag = null; return; }
        isDragging = true;
        canvasGroup.alpha = 0.92f;
        // allow raycasts to pass through so cavity detection via screen point works, but keep this object as pointerDrag
        canvasGroup.blocksRaycasts = false;
        // bring to front within parent
        rect.SetAsLastSibling();
        controller?.OnOptionBeginDrag(optionIndex, eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        if (controller != null && !controller.IsInteractable()) return;

        RectTransform dragRef = parentRect != null ? parentRect : canvasRect;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(dragRef, eventData.position, GetCam(), out Vector2 localMousePos))
        {
            rect.anchoredPosition = localMousePos + pointerOffset;
        }
        else
        {
            rect.position = eventData.position;
        }
    }



    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging) return;
        isDragging = false;
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = controller != null && controller.IsInteractable();
        controller?.OnOptionEndDrag(optionIndex, eventData.position, eventData);
    }

    private Camera GetCam()
    {
        if (canvas == null) return null;
        if (canvas.renderMode == RenderMode.ScreenSpaceOverlay) return null;
        return canvas.worldCamera;
    }
}
