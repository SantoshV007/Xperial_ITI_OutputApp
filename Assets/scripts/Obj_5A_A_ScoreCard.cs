using System.Collections;
using System.Collections.Generic;
using DesignPatterns.Quiz;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// Per-step score card. Each entry points at one row of the score card UI and
/// has a unique step id string. The common sprites and scores are applied to a
/// row depending on whether that step is marked correct or wrong.
/// </summary>
public class Obj_5A_A_ScoreCard : MonoBehaviour
{
    [System.Serializable]
    public class ScoreCardEntry
    {
        [Tooltip("Unique id of this step.")]
        public string stepId;

        [Tooltip("Whether this step is correct. Toggling it in the Inspector applies the score card automatically.")]
        public bool isCorrect = true;

        [Tooltip("Image that shows the correct / wrong response of this step.")]
        public Image responseImage;

        [Tooltip("Background image of this row. Tinted with correctBGColour when correct and wrongBGColour when wrong.")]
        public Image BGImage;

        [Tooltip("Border background image of this row. Tinted with correctBGBorderColour when correct and wrongBGBorderColour when wrong.")]
        public Image BGBorderImage;

        [Tooltip("Text that shows the score of this step.")]
        public DevanagariTextElement score;

        [Tooltip("Text that shows the reward score of this step.")]
        public DevanagariTextElement rewardScore;

        [Tooltip("Text that shows this step's number. Coloured with the step-number colours.")]
        public DevanagariTextElement stepNumber;

        [Tooltip("Background image behind the step number. Coloured with the step-number background colours.")]
        public Image stepNumberBGImage;

        [Tooltip("GameObject that is enabled when this step is wrong and isStepCrit is true.")]
        public GameObject critStep;

        [Tooltip("Inspector-only. Marks this step as a critical step: when the step is wrong, critStep is enabled. Correct steps always disable critStep.")]
        [SerializeField]
        private bool isStepCrit;

        // Captured once so a wrong row can be restored to its scene colour.
        [HideInInspector]
        public Color originalBGColour = Color.white;

        [HideInInspector]
        public bool hasOriginalBGColour;

        /// <summary>
        /// Inspector-only flag. Read-only in code so it can only be changed
        /// through the Inspector.
        /// </summary>
        public bool IsStepCrit => isStepCrit;
    }

    [System.Serializable]
    public class WrongStepCircle
    {
        [Tooltip("Circle GameObject that is enabled when this step is wrong.")]
        public GameObject circle;

        [Tooltip("TMP text inside the circle that shows the step number. If left empty, the first TMP text under the circle is used.")]
        public TMP_Text stepNumberText;
    }

    [SerializeField]
    private XP_And_ToolsBadge xpAndToolsBadge_Manager;

    [SerializeField]
    private Obj_5A_Assessment_Manager assessmentManager;

    [Header("Common Response Images")]
    [Tooltip("Sprite shown on the response image when a step is marked correct.")]
    [SerializeField]
    private Sprite correctImage;

    [Tooltip("Sprite shown on the response image when a step is marked wrong.")]
    [SerializeField]
    private Sprite wrongImage;

    [Header("Common Scores")]
    [Tooltip("Score shown when a step is marked correct.")]
    [SerializeField]
    private int rightScore;

    [Tooltip("Score shown when a step is marked wrong.")]
    [SerializeField]
    private int wrongScore;

    [Tooltip("Reward score shown when a step is marked correct.")]
    [SerializeField]
    private int rewardScore;

    [Header("Common Colours")]
    [Tooltip("Colour applied to a row's BGImage when its step is marked correct.")]
    [SerializeField]
    private Color correctBGColour = Color.white;

    [Tooltip("Colour applied to a row's BGImage when its step is marked wrong.")]
    [SerializeField]
    private Color wrongBGColour = Color.white;

    [Tooltip("Colour applied to a row's BGBorderImage when its step is marked correct.")]
    [SerializeField]
    private Color correctBGBorderColour = Color.white;

    [Tooltip("Colour applied to a row's BGBorderImage when its step is marked wrong, matching the BGImage colour change.")]
    [SerializeField]
    private Color wrongBGBorderColour = Color.white;

    [Tooltip("Colour applied to a row's stepNumber text when its step is marked correct.")]
    [SerializeField]
    private Color correctStepNumberColour = Color.white;

    [Tooltip("Colour applied to a row's stepNumber text when its step is marked wrong.")]
    [SerializeField]
    private Color wrongStepNumberColour = Color.white;

    [Tooltip("Colour applied to a row's stepNumberBGImage when its step is marked correct.")]
    [SerializeField]
    private Color correctStepNumberBGColour = Color.white;

    [Tooltip("Colour applied to a row's stepNumberBGImage when its step is marked wrong.")]
    [SerializeField]
    private Color wrongStepNumberBGColour = Color.white;

    [Header("Totals")]
    [Tooltip("Text that shows the total score in the form earned/max (for example 30/90).")]
    [SerializeField]
    private DevanagariTextElement totalScore;

    [Tooltip("Text that shows the total score in the form earned / max (for example 80 / 90).")]
    [SerializeField]
    private DevanagariTextElement totalScoreSpaced;

    [Tooltip("Text that shows the total reward in the form +N XP.")]
    [SerializeField]
    private DevanagariTextElement totalReward;

    [Header("Step Counts")]
    [Tooltip("Every text in this list shows the number of correct steps.")]
    [SerializeField]
    private List<DevanagariTextElement> correctStepCountTexts = new List<DevanagariTextElement>();

    [Tooltip("Every text in this list shows the number of wrong steps.")]
    [SerializeField]
    private List<DevanagariTextElement> wrongStepCountTexts = new List<DevanagariTextElement>();

    [Header("Correct Percentage")]
    [Tooltip("Devanagari text that shows the percentage of correct steps, for example 80%.")]
    [SerializeField]
    private DevanagariTextElement correctPercentageText;

    [Tooltip("Every text in this list shows the percentage of correct steps. Use this for additional percentage labels on other score card pages.")]
    [SerializeField]
    private List<DevanagariTextElement> correctPercentageTexts = new List<DevanagariTextElement>();

    [Tooltip("Image whose fillAmount reflects the percentage of correct steps. Set its Image Type to Filled.")]
    [SerializeField]
    private Image percentageFillImage;

    [Tooltip("Every image in this list has its fillAmount set to the percentage of correct steps. Set their Image Type to Filled.")]
    [SerializeField]
    private List<Image> percentageFillImages = new List<Image>();

    [Header("Page Animations")]
    [Tooltip("Page animators that should replay their percentage animation whenever the score card refreshes.")]
    [SerializeField]
    private List<ScoreCardPageAnimator> pageAnimators = new List<ScoreCardPageAnimator>();

    [Header("Wrong Step Circles")]
    [Tooltip("Parent GameObject that contains the wrong-step circles. It is enabled only when at least one step is wrong.")]
    [SerializeField]
    private GameObject wrongStepCirclesRoot;

    [Tooltip("One circle per step, in step order (step 1 first). Wrong steps enable their circle and show the step number; all other circles are disabled.")]
    [SerializeField]
    private List<WrongStepCircle> wrongStepCircles = new List<WrongStepCircle>();

    [Header("Buttons And Banners")]
    [Tooltip("Button shown when there is no critical mistake. Disabled when a critical step is wrong.")]
    [SerializeField]
    private Button nextButton;

    [Tooltip("Button shown only when a critical step is wrong.")]
    [SerializeField]
    private Button critButton;

    [Tooltip("Banner shown when no critical step is wrong.")]
    [SerializeField]
    private GameObject allCorrectBanner;

    [Tooltip("Banner shown only when a critical step is wrong.")]
    [SerializeField]
    private GameObject critBanner;

    /// <summary>Raised after the score card has been applied, so other systems can refresh derived values such as XP.</summary>
    public event System.Action ScoreCardUpdated;

    private bool motorReplacedFlag = false;

    [Header("Rows")]
    [Tooltip("One entry per score card row. Each stepId must be unique.")]
    [SerializeField]
    private List<ScoreCardEntry> entries = new List<ScoreCardEntry>();

    [Header("Fan Check")]
    [Tooltip("Fan appliance to check. If left empty, the component on the GameObject named 'Fan' is used.")]
    [SerializeField]
    private Fan_Appliance fan;

    [Tooltip("Invoked when the fan has actually rotated at every speed and is still rotating.")]
    [SerializeField]
    private UnityEvent onFanCheckSuccess;

    private Coroutine fanCheckRoutine;

    private void Awake()
    {
        if (assessmentManager == null)
        {
            assessmentManager = GetComponent<Obj_5A_Assessment_Manager>();
        }

        CaptureOriginalBGColours();
        EnsureWrongStepCircles();
    }

    private void Start()
    {
        // Apply after every Awake so the text elements are not overwritten by
        // their own Awake.
        ApplyScoreCard();
    }

    private void OnValidate()
    {
        // Toggling isCorrect (or any other field) in the Inspector re-applies
        // the score card straight away.
        CaptureOriginalBGColours();
        ApplyScoreCard();
    }

    private void OnDisable()
    {
        StopFanCheck();
    }

    /// <summary>
    /// Marks the given step id as correct and awards its tool badge only on the
    /// first transition to correct. If auto-complete was triggered for that step,
    /// the badge is skipped because the step was not completed manually.
    /// </summary>
    public void MarkStepCorrect(string stepId)
    {
        Debug.Log($"MarkStepCorrect: {stepId}");

        bool changedToCorrect = SetStepCorrect(stepId, true);
        if (changedToCorrect && !WasStepAutoCompleted(stepId))
        {
            AddToolBadge(stepId);
        }
    }

    private bool WasStepAutoCompleted(string stepId)
    {
        if (assessmentManager == null)
        {
            assessmentManager = GetComponent<Obj_5A_Assessment_Manager>();
        }

        return assessmentManager != null && assessmentManager.WasStepAutoCompleted(stepId);
    }

    /// <summary>Marks the given step id as wrong.</summary>
    public void MarkStepWrong(string stepId)
    {
        Debug.Log($"MarkStepWrong: {stepId}");
        SetStepCorrect(stepId, false);
    }

    private void AddToolBadge(string stepId)
    {
        if (xpAndToolsBadge_Manager == null)
        {
            Debug.LogWarning("XP_And_ToolsBadge manager is not assigned.");
            return;
        }

        if (stepId == "1")
        {
            xpAndToolsBadge_Manager.EarnBadge(XP_And_ToolsBadge.ToolBadgeType.Safety, 1);
        }
        else if (stepId == "2")
        {
            xpAndToolsBadge_Manager.EarnBadge(XP_And_ToolsBadge.ToolBadgeType.Safety, 1);
        }
        else if (stepId == "3")
        {
            xpAndToolsBadge_Manager.EarnBadge(XP_And_ToolsBadge.ToolBadgeType.Safety, 1);
        }
        else if (stepId == "4")
        {
            xpAndToolsBadge_Manager.EarnBadge(XP_And_ToolsBadge.ToolBadgeType.Inspection, 1);
        }
        else if (stepId == "5")
        {
            xpAndToolsBadge_Manager.EarnBadge(XP_And_ToolsBadge.ToolBadgeType.Testing, 1);
        }
        else if (stepId == "6")
        {
            xpAndToolsBadge_Manager.EarnBadge(XP_And_ToolsBadge.ToolBadgeType.Testing, 1);
        }
        else if (stepId == "7")
        {
            xpAndToolsBadge_Manager.EarnBadge(XP_And_ToolsBadge.ToolBadgeType.Testing, 1);
        }
        else if (stepId == "8")
        {
            xpAndToolsBadge_Manager.EarnBadge(XP_And_ToolsBadge.ToolBadgeType.Testing, 1);
        }
        else if (stepId == "9")
        {
            xpAndToolsBadge_Manager.EarnBadge(XP_And_ToolsBadge.ToolBadgeType.Validation, 1);
        }

    }

    /// <summary>
    /// Applies the common response image, score, reward score, background
    /// colour and critStep to every row according to its isCorrect flag.
    /// </summary>
    public void ApplyScoreCard()
    {
        int earnedScore = 0;
        int maxScore = 0;
        int totalRewardValue = 0;
        int correctSteps = 0;
        int totalSteps = 0;

        if (entries != null)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                ScoreCardEntry entry = entries[i];
                if (entry == null)
                {
                    continue;
                }

                totalSteps++;
                ApplyEntry(entry, entry.isCorrect);

                maxScore += rightScore;
                earnedScore += entry.isCorrect ? rightScore : wrongScore;

                if (entry.isCorrect)
                {
                    correctSteps++;
                    totalRewardValue += rewardScore;
                }
            }
        }

        if (totalScore != null)
        {
            totalScore.SetText($"{earnedScore}/{maxScore}");
        }

        if (totalScoreSpaced != null)
        {
            totalScoreSpaced.SetText($"{earnedScore} / {maxScore}");
        }

        if (totalReward != null)
        {
            totalReward.SetText(FormatReward(totalRewardValue));
        }

        int wrongSteps = totalSteps - correctSteps;
        SetStepCountTexts(correctStepCountTexts, correctSteps);
        SetStepCountTexts(wrongStepCountTexts, wrongSteps);

        float correctRatio = totalSteps > 0 ? (float)correctSteps / totalSteps : 0f;
        string percentageLabel = Mathf.RoundToInt(correctRatio * 100f) + "%";

        SetPercentageText(correctPercentageText, percentageLabel);
        SetPercentageTexts(correctPercentageTexts, percentageLabel);
        SetPercentageFill(percentageFillImage, correctRatio);
        SetPercentageFills(percentageFillImages, correctRatio);

        NotifyPageAnimators(correctRatio);

        RefreshWrongStepCircles();
        RefreshBannersAndButtons();
        ScoreCardUpdated?.Invoke();
    }

    private static readonly ScoreCardEntry[] EmptyEntries = new ScoreCardEntry[0];

    /// <summary>Read-only view of the score card entries for feedback and rewards systems.</summary>
    public IReadOnlyList<ScoreCardEntry> Entries => entries != null ? entries : EmptyEntries;

    /// <summary>Number of non-null score card entries.</summary>
    public int TotalStepsCount
    {
        get
        {
            int count = 0;
            if (entries == null)
            {
                return 0;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                if (entries[i] != null)
                {
                    count++;
                }
            }

            return count;
        }
    }

    /// <summary>Number of entries currently marked correct.</summary>
    public int CorrectStepsCount
    {
        get
        {
            int count = 0;
            if (entries == null)
            {
                return 0;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                ScoreCardEntry entry = entries[i];
                if (entry != null && entry.isCorrect)
                {
                    count++;
                }
            }

            return count;
        }
    }

    /// <summary>True when at least one critical step exists and every critical step is correct.</summary>
    public bool AreAllCriticalStepsCorrect
    {
        get
        {
            bool anyCritical = false;
            if (entries == null)
            {
                return false;
            }

            for (int i = 0; i < entries.Count; i++)
            {
                ScoreCardEntry entry = entries[i];
                if (entry == null || !entry.IsStepCrit)
                {
                    continue;
                }

                anyCritical = true;
                if (!entry.isCorrect)
                {
                    return false;
                }
            }

            return anyCritical;
        }
    }

    /// <summary>True when there is at least one step and every step is correct.</summary>
    public bool AreAllStepsCorrect
    {
        get
        {
            int total = TotalStepsCount;
            return total > 0 && CorrectStepsCount == total;
        }
    }

    /// <summary>Current ratio (0..1) of correct steps.</summary>
    public float CorrectPercentageRatio
    {
        get
        {
            int total = TotalStepsCount;
            return total > 0 ? (float)CorrectStepsCount / total : 0f;
        }
    }

    /// <summary>
    /// Registers a page animator so it receives percentage updates even when it
    /// was not added to the Page Animators list in the Inspector.
    /// </summary>
    public void RegisterPageAnimator(ScoreCardPageAnimator animator)
    {
        if (animator == null)
        {
            return;
        }

        if (pageAnimators == null)
        {
            pageAnimators = new List<ScoreCardPageAnimator>();
        }

        if (!pageAnimators.Contains(animator))
        {
            pageAnimators.Add(animator);
        }
    }

    /// <summary>
    /// Passes the correct-step ratio to every page animator so a visible page
    /// replays its percentage count-up, and a hidden page plays it on next enable.
    /// </summary>
    private void NotifyPageAnimators(float correctRatio)
    {
        if (pageAnimators == null)
        {
            return;
        }

        for (int i = 0; i < pageAnimators.Count; i++)
        {
            if (pageAnimators[i] != null)
            {
                pageAnimators[i].SetPercentage(correctRatio);
            }
        }
    }

    /// <summary>Sets every text in the list to the given step count.</summary>
    private static void SetStepCountTexts(List<DevanagariTextElement> texts, int count)
    {
        if (texts == null)
        {
            return;
        }

        for (int i = 0; i < texts.Count; i++)
        {
            if (texts[i] != null)
            {
                texts[i].SetText(count.ToString());
            }
        }
    }

    private static void SetPercentageText(DevanagariTextElement text, string label)
    {
        if (text != null)
        {
            text.SetText(label);
        }
    }

    private static void SetPercentageTexts(List<DevanagariTextElement> texts, string label)
    {
        if (texts == null)
        {
            return;
        }

        for (int i = 0; i < texts.Count; i++)
        {
            SetPercentageText(texts[i], label);
        }
    }

    private static void SetPercentageFill(Image image, float ratio)
    {
        if (image != null)
        {
            image.fillAmount = ratio;
        }
    }

    private static void SetPercentageFills(List<Image> images, float ratio)
    {
        if (images == null)
        {
            return;
        }

        for (int i = 0; i < images.Count; i++)
        {
            SetPercentageFill(images[i], ratio);
        }
    }

    /// <summary>
    /// If no circles were assigned manually, builds the list from the direct
    /// children of <see cref="wrongStepCirclesRoot"/> in hierarchy order.
    /// </summary>
    private void EnsureWrongStepCircles()
    {
        if (wrongStepCircles == null)
        {
            wrongStepCircles = new List<WrongStepCircle>();
        }

        if (wrongStepCircles.Count > 0 || wrongStepCirclesRoot == null)
        {
            return;
        }

        Transform root = wrongStepCirclesRoot.transform;
        for (int i = 0; i < root.childCount; i++)
        {
            Transform child = root.GetChild(i);
            wrongStepCircles.Add(new WrongStepCircle
            {
                circle = child.gameObject,
                stepNumberText = child.GetComponentInChildren<TMP_Text>(true)
            });
        }
    }

    /// <summary>
    /// Shows the wrong-step circle container when at least one step is wrong.
    /// Wrong steps fill the circles from the first element onwards, in order,
    /// and each circle shows the step number; the remaining circles are hidden.
    /// </summary>
    private void RefreshWrongStepCircles()
    {
        bool anyWrong = false;
        int circleIndex = 0;

        // Hide every circle first; wrong steps enable theirs again below.
        if (wrongStepCircles != null)
        {
            for (int i = 0; i < wrongStepCircles.Count; i++)
            {
                WrongStepCircle circle = wrongStepCircles[i];
                if (circle != null && circle.circle != null)
                {
                    circle.circle.SetActive(false);
                }
            }
        }

        if (entries != null)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                ScoreCardEntry entry = entries[i];
                if (entry == null || entry.isCorrect)
                {
                    continue;
                }

                anyWrong = true;

                // Fill the circles from the first element onwards so they
                // always appear in serial order, regardless of the step id.
                if (wrongStepCircles == null || circleIndex >= wrongStepCircles.Count)
                {
                    continue;
                }

                WrongStepCircle circle = wrongStepCircles[circleIndex];
                circleIndex++;

                if (circle == null || circle.circle == null)
                {
                    continue;
                }

                circle.circle.SetActive(true);

                TMP_Text numberText = circle.stepNumberText;
                if (numberText == null)
                {
                    numberText = circle.circle.GetComponentInChildren<TMP_Text>(true);
                }

                if (numberText != null)
                {
                    numberText.text = entry.stepId;
                }
            }
        }

        if (wrongStepCirclesRoot != null)
        {
            wrongStepCirclesRoot.SetActive(anyWrong);
        }
    }

    /// <summary>
    /// Shows exactly one banner state and exactly one enabled button:
    /// any wrong critical step shows the crit banner and crit button,
    /// otherwise the all-correct banner and next button are shown.
    /// </summary>
    private void RefreshBannersAndButtons()
    {
        bool hasEntries = false;
        bool anyCriticalWrong = false;

        if (entries != null)
        {
            for (int i = 0; i < entries.Count; i++)
            {
                ScoreCardEntry entry = entries[i];
                if (entry == null)
                {
                    continue;
                }

                hasEntries = true;

                if (!entry.isCorrect && entry.IsStepCrit)
                {
                    anyCriticalWrong = true;
                }
            }
        }

        if (anyCriticalWrong)
        {
            SetButtonActive(nextButton, false);
            SetButtonActive(critButton, true);

            SetBannerActive(allCorrectBanner, false);
            SetBannerActive(critBanner, true);
            return;
        }

        SetButtonActive(nextButton, true);
        SetButtonActive(critButton, false);

        SetBannerActive(critBanner, false);
        SetBannerActive(allCorrectBanner, hasEntries);
    }

    private static void SetButtonActive(Button button, bool isActive)
    {
        if (button != null && button.gameObject.activeSelf != isActive)
        {
            button.gameObject.SetActive(isActive);
        }
    }

    private static void SetBannerActive(GameObject banner, bool isActive)
    {
        if (banner != null && banner.activeSelf != isActive)
        {
            banner.SetActive(isActive);
        }
    }

    /// <summary>Rewards are shown with a leading + and a trailing XP, e.g. +10 XP.</summary>
    private static string FormatReward(int value)
    {
        return "+" + value + " XP";
    }

    private bool SetStepCorrect(string stepId, bool isCorrect)
    {
        if (string.IsNullOrEmpty(stepId) || entries == null)
        {
            return false;
        }

        bool changed = false;

        for (int i = 0; i < entries.Count; i++)
        {
            ScoreCardEntry entry = entries[i];
            if (entry != null && entry.stepId == stepId)
            {
                if (entry.isCorrect != isCorrect)
                {
                    changed = true;
                }

                entry.isCorrect = isCorrect;
            }
        }

        // Runtime marks must also refresh the rows, totals, banners and buttons.
        ApplyScoreCard();
        return changed;
    }

    private void CaptureOriginalBGColours()
    {
        if (entries == null)
        {
            return;
        }

        for (int i = 0; i < entries.Count; i++)
        {
            ScoreCardEntry entry = entries[i];
            if (entry == null || entry.BGImage == null || entry.hasOriginalBGColour)
            {
                continue;
            }

            entry.originalBGColour = entry.BGImage.color;
            entry.hasOriginalBGColour = true;
        }
    }

    private void ApplyEntry(ScoreCardEntry entry, bool isCorrect)
    {
        if (entry.responseImage != null)
        {
            Sprite sprite = isCorrect ? correctImage : wrongImage;
            if (sprite != null)
            {
                entry.responseImage.sprite = sprite;
            }
        }

        if (entry.score != null)
        {
            entry.score.SetText((isCorrect ? rightScore : wrongScore).ToString());
        }

        if (entry.rewardScore != null)
        {
            entry.rewardScore.SetText(FormatReward(isCorrect ? rewardScore : 0));
        }

        // Correct and wrong colours are applied to the row background, its
        // border, the step number text and the step number background.
        if (entry.BGImage != null)
        {
            entry.BGImage.color = isCorrect ? correctBGColour : wrongBGColour;
        }

        if (entry.BGBorderImage != null)
        {
            entry.BGBorderImage.color = isCorrect ? correctBGBorderColour : wrongBGBorderColour;
        }

        if (entry.stepNumber != null)
        {
            entry.stepNumber.SetColor(isCorrect ? correctStepNumberColour : wrongStepNumberColour);
        }

        if (entry.stepNumberBGImage != null)
        {
            entry.stepNumberBGImage.color = isCorrect ? correctStepNumberBGColour : wrongStepNumberBGColour;
        }

        // critStep is only shown for a wrong step that is marked as critical.
        // It is hidden when the step is correct or when isStepCrit is false.
        if (entry.critStep != null)
        {
            bool showCritStep = !isCorrect && entry.IsStepCrit;
            entry.critStep.SetActive(showCritStep);
        }
    }

    public void checkStep6(GameObject meggerDial)
    {
        if (meggerDial.transform.localEulerAngles.z == 334.0f || meggerDial.transform.localEulerAngles.z == -26.0f)
        {
            MarkStepCorrect("6");
        }
        else
        {
            MarkStepWrong("6");
        }

    }

    public void checkStep7(Megger_RedProbeMovement_Obj5A_A megger)
    {
        bool dialCorrect = false;
        if (megger != null && megger.MeggerDial != null)
        {
            float dialAngle = megger.MeggerDial.transform.localEulerAngles.z;
            dialCorrect = dialAngle == 334.0f || dialAngle == -26.0f;
        }

        // The replacement was handled correctly when the motor was replaced
        // exactly in the cases where the wire readings say it is needed.
        bool replacementCorrect =
            megger != null && motorReplacedFlag == megger.ApplianceNeedsReplacement;

        if (replacementCorrect)
        {
            MarkStepCorrect("7");
        }
        else
        {
            MarkStepWrong("7");
        }

    }

    public void motorReplaced()
    {
        motorReplacedFlag = true;
    }

    /// <summary>
    /// Starts monitoring the fan. From this point on it keeps checking until
    /// the fan has actually rotated at every speed and is still rotating, then
    /// invokes <see cref="onFanCheckSuccess"/>.
    /// </summary>
    public void CheckFanSpeeds()
    {
        if (fanCheckRoutine != null)
        {
            return;
        }

        fanCheckRoutine = StartCoroutine(MonitorFanSpeeds());
    }

    /// <summary>Stops the fan speed monitor started by <see cref="CheckFanSpeeds"/>.</summary>
    public void StopFanCheck()
    {
        if (fanCheckRoutine != null)
        {
            StopCoroutine(fanCheckRoutine);
            fanCheckRoutine = null;
        }
    }

    private IEnumerator MonitorFanSpeeds()
    {
        // Always wait one frame before the first check. This also makes sure
        // the coroutine handle has been stored before it can finish.
        yield return null;

        Fan_Appliance fanAppliance = ResolveFan();

        while (fanAppliance == null ||
               !fanAppliance.HasRotatedAtAllSpeeds ||
               !fanAppliance.IsRotating)
        {
            if (fanAppliance == null)
            {
                fanAppliance = ResolveFan();

                if (fanAppliance == null)
                {
                    // The fan may not be available yet; retry twice per second.
                    yield return new WaitForSecondsRealtime(0.5f);
                    continue;
                }
            }

            yield return null;
        }

        fanCheckRoutine = null;
        onFanCheckSuccess?.Invoke();
    }

    private Fan_Appliance ResolveFan()
    {
        if (fan == null)
        {
            GameObject fanObject = GameObject.Find("Fan");
            if (fanObject != null)
            {
                fan = fanObject.GetComponent<Fan_Appliance>();
            }
        }

        return fan;
    }
}
