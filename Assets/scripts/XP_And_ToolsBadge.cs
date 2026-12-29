using System;
using System.Collections.Generic;
using DesignPatterns.Quiz;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Tracks earned tool badges and calculates the XP earned from the score card.
/// Badge quantities are incremented through <see cref="EarnBadge(ToolBadgeType, int)"/>
/// and every Devanagari text assigned to that badge type is updated with the total.
/// XP is recalculated whenever the referenced score card refreshes.
/// </summary>
public class XP_And_ToolsBadge : MonoBehaviour
{
    public enum ToolBadgeType
    {
        Inspection,
        Installation,
        Repair,
        Safety,
        Testing,
        Validation
    }

    [Serializable]
    public class BadgeEntry
    {
        [Tooltip("Type of badge this entry tracks.")]
        public ToolBadgeType badgeType;

        [Tooltip("Total number of this badge earned so far.")]
        [Min(0)]
        public int earnedCount;

        [Tooltip("Every text in this list shows the earned count of this badge type.")]
        public List<DevanagariTextElement> countTexts = new List<DevanagariTextElement>();

        [Tooltip("Optional slider showing earned badges out of the total badge count.")]
        public Slider badgeSlider;

        [Tooltip("Optional text holding the total number of badges available for this type. Its number sets the slider's maximum value.")]
        public DevanagariTextElement totalCountText;

        [Tooltip("Optional button for this badge type. It is interactable only when at least one badge of this type is earned.")]
        public Button badgeButton;

        [Tooltip("Image shown in main_reward_badge_Image when this badge type is earned.")]
        public Sprite badge_image;
    }

    [Header("Score Card")]
    [Tooltip("Score card used to calculate XP from correct steps, critical steps and all-correct bonus.")]
    [SerializeField]
    private Obj_5A_A_ScoreCard scoreCard;

    [Header("XP Settings")]
    [Tooltip("XP added for each correct step.")]
    [SerializeField]
    private int xpPerCorrectStep = 10;

    [Tooltip("Extra XP added when every critical step is correct.")]
    [SerializeField]
    private int allCriticalCorrectBonusXP = 10;

    [Tooltip("Bonus XP added when every step is correct.")]
    [SerializeField]
    private int allStepsCorrectBonusXP = 25;

    [Header("XP Display")]
    [Tooltip("Shows XP earned from correct steps only.")]
    [SerializeField]
    private DevanagariTextElement stepsXPText;

    [Tooltip("Every text in this list shows the total XP score with all elements included (steps XP, critical bonus and all-correct bonus).")]
    [SerializeField]
    private List<DevanagariTextElement> stepsScoreTexts = new List<DevanagariTextElement>();

    [Tooltip("Shows the extra XP for getting all critical steps correct.")]
    [SerializeField]
    private DevanagariTextElement criticalBonusXPText;

    [Tooltip("Shows the bonus XP for getting every step correct.")]
    [SerializeField]
    private DevanagariTextElement allStepsBonusXPText;

    [Tooltip("Every text in this list shows the total XP.")]
    [SerializeField]
    private List<DevanagariTextElement> totalXPTexts = new List<DevanagariTextElement>();

    [Header("Main Reward Badge")]
    [Tooltip("Common image that is replaced with the earned badge type's image.")]
    [SerializeField]
    private Image main_reward_badge_Image;

    [Header("Rewards Page")]
    [Tooltip("Rewards page shown when a badge is earned.")]
    [SerializeField]
    private GameObject rewardsPage;

    [Tooltip("Delay in seconds before the rewards page animation starts.")]
    [SerializeField]
    private float rewardsPageStartDelay = 0f;

    [Tooltip("Seconds for the rewards page to scale from 0 to 1.")]
    [SerializeField]
    private float rewardsPageShowDuration = 0.3f;

    [Tooltip("Seconds the rewards page stays at scale 1 before hiding.")]
    [SerializeField]
    private float rewardsPageHoldDuration = 1.5f;

    [Tooltip("Seconds for the rewards page to scale from 1 to 0.")]
    [SerializeField]
    private float rewardsPageHideDuration = 0.3f;

    [SerializeField]
    private Ease rewardsPageShowEase = Ease.OutBack;

    [SerializeField]
    private Ease rewardsPageHideEase = Ease.InBack;

    [Header("Rewards Page Audio")]
    [Tooltip("Clip played when the rewards page starts showing.")]
    [SerializeField]
    private AudioClip rewardsPageShowClip;

    [Tooltip("Clip looped during the rewards page hold time.")]
    [SerializeField]
    private AudioClip rewardsPageHoldClip;

    [Tooltip("Clip played when the rewards page starts hiding.")]
    [SerializeField]
    private AudioClip rewardsPageHideClip;

    [Tooltip("Volume used for the rewards page audio clips.")]
    [Range(0f, 1f)]
    [SerializeField]
    private float rewardsPageAudioVolume = 1f;

    [Header("Tools Badges")]
    [Tooltip("Every text in this list shows the total number of tool badges earned across all badge types combined.")]
    [SerializeField]
    private List<DevanagariTextElement> totalEarnedToolsTexts = new List<DevanagariTextElement>();

    [Tooltip("One entry per badge type. Each entry holds its earned count and the texts that display it.")]
    [SerializeField]
    private List<BadgeEntry> badges = new List<BadgeEntry>();

    private Obj_5A_A_ScoreCard subscribedScoreCard;
    private Sequence rewardsPageSequence;
    private AudioSource rewardsPageOneShotSource;
    private AudioSource rewardsPageHoldSource;
    private bool sliderRefreshPending;

    public int StepsXP { get; private set; }
    public int CriticalBonusXP { get; private set; }
    public int AllStepsBonusXP { get; private set; }
    public int TotalXP { get; private set; }
    public int TotalEarnedTools { get; private set; }

    private void Reset()
    {
        EnsureAllBadgeTypes();
    }

    private void Awake()
    {
        EnsureAllBadgeTypes();
        ResolveScoreCard();
        RefreshAll();
    }

    private void OnEnable()
    {
        EnsureAllBadgeTypes();
        ResolveScoreCard();
        SubscribeScoreCard();
        RefreshAll();
    }

    private void Start()
    {
        // All Devanagari texts have run Awake by now, so their total/default
        // values can be read for the badge sliders.
        RefreshAll();
    }

    private void OnDisable()
    {
        UnsubscribeScoreCard();

        if (rewardsPageSequence != null)
        {
            rewardsPageSequence.Kill(false);
            rewardsPageSequence = null;
        }

        StopRewardsPageAudio();

        if (rewardsPage != null)
        {
            rewardsPage.transform.DOKill(false);
            rewardsPage.transform.localScale = Vector3.zero;
            rewardsPage.SetActive(false);
        }
    }

    private void LateUpdate()
    {
        if (!sliderRefreshPending)
        {
            return;
        }

        // DevanagariTextElement initializes its text in Awake. Texts on pages
        // that are still inactive have not run Awake yet, so their slider is
        // updated on the first frame after the page becomes active.
        bool stillWaiting = false;
        EnsureAllBadgeTypes();

        for (int i = 0; i < badges.Count; i++)
        {
            BadgeEntry entry = badges[i];
            if (entry == null || entry.badgeSlider == null)
            {
                continue;
            }

            if (!RefreshBadgeSlider(entry))
            {
                stillWaiting = true;
            }
        }

        sliderRefreshPending = stillWaiting;
    }

    /// <summary>Adds the given quantity to the earned count of a badge type and updates its texts.</summary>
    public void EarnBadge(ToolBadgeType badgeType, int quantity = 1)
    {
        if (quantity <= 0)
        {
            return;
        }

        EnsureAllBadgeTypes();
        BadgeEntry entry = FindBadge(badgeType);
        if (entry == null)
        {
            return;
        }

        entry.earnedCount = Mathf.Max(0, entry.earnedCount + quantity);
        RefreshBadgeTexts(entry);
        RefreshTotalEarnedToolsTexts();
        SetMainRewardBadgeImage(entry);
        PlayRewardsPageAnimation();
    }

    /// <summary>Replaces the common reward image with the earned badge type's image.</summary>
    private void SetMainRewardBadgeImage(BadgeEntry entry)
    {
        if (main_reward_badge_Image == null || entry == null || entry.badge_image == null)
        {
            return;
        }

        main_reward_badge_Image.sprite = entry.badge_image;
    }

    /// <summary>
    /// Shows the rewards page at scale 0, scales it to 1, holds it there, then
    /// scales it back to 0 and disables it.
    /// </summary>
    private void PlayRewardsPageAnimation()
    {
        if (rewardsPage == null)
        {
            return;
        }

        if (rewardsPageSequence != null)
        {
            rewardsPageSequence.Kill(false);
            rewardsPageSequence = null;
        }

        StopRewardsPageAudio();

        Transform pageTransform = rewardsPage.transform;
        pageTransform.DOKill(false);

        pageTransform.localScale = Vector3.zero;
        rewardsPage.SetActive(true);

        rewardsPageSequence = DOTween.Sequence();
        rewardsPageSequence.SetUpdate(true);
        rewardsPageSequence.AppendInterval(Mathf.Max(0f, rewardsPageStartDelay));
        rewardsPageSequence.AppendCallback(() => PlayRewardsPageOneShot(rewardsPageShowClip));
        rewardsPageSequence.Append(
            pageTransform.DOScale(Vector3.one, Mathf.Max(0f, rewardsPageShowDuration))
                .SetEase(rewardsPageShowEase));
        rewardsPageSequence.AppendCallback(StartRewardsPageHoldAudio);
        rewardsPageSequence.AppendInterval(Mathf.Max(0f, rewardsPageHoldDuration));
        rewardsPageSequence.AppendCallback(() =>
        {
            StopRewardsPageHoldAudio();
            PlayRewardsPageOneShot(rewardsPageHideClip);
        });
        rewardsPageSequence.Append(
            pageTransform.DOScale(Vector3.zero, Mathf.Max(0f, rewardsPageHideDuration))
                .SetEase(rewardsPageHideEase));
        rewardsPageSequence.OnComplete(() =>
        {
            StopRewardsPageHoldAudio();

            if (rewardsPage != null)
            {
                rewardsPage.SetActive(false);
            }

            rewardsPageSequence = null;
        });
    }

    private void EnsureRewardsPageAudioSources()
    {
        if (rewardsPageOneShotSource == null)
        {
            rewardsPageOneShotSource = gameObject.AddComponent<AudioSource>();
            rewardsPageOneShotSource.playOnAwake = false;
            rewardsPageOneShotSource.loop = false;
            rewardsPageOneShotSource.spatialBlend = 0f;
        }

        if (rewardsPageHoldSource == null)
        {
            rewardsPageHoldSource = gameObject.AddComponent<AudioSource>();
            rewardsPageHoldSource.playOnAwake = false;
            rewardsPageHoldSource.loop = true;
            rewardsPageHoldSource.spatialBlend = 0f;
        }
    }

    private void PlayRewardsPageOneShot(AudioClip clip)
    {
        if (clip == null)
        {
            return;
        }

        EnsureRewardsPageAudioSources();
        rewardsPageOneShotSource.volume = Mathf.Clamp01(rewardsPageAudioVolume);
        rewardsPageOneShotSource.PlayOneShot(clip);
    }

    private void StartRewardsPageHoldAudio()
    {
        if (rewardsPageHoldClip == null)
        {
            return;
        }

        EnsureRewardsPageAudioSources();
        rewardsPageHoldSource.Stop();
        rewardsPageHoldSource.clip = rewardsPageHoldClip;
        rewardsPageHoldSource.loop = true;
        rewardsPageHoldSource.volume = Mathf.Clamp01(rewardsPageAudioVolume);
        rewardsPageHoldSource.Play();
    }

    private void StopRewardsPageHoldAudio()
    {
        if (rewardsPageHoldSource == null)
        {
            return;
        }

        rewardsPageHoldSource.Stop();
        rewardsPageHoldSource.clip = null;
    }

    private void StopRewardsPageAudio()
    {
        if (rewardsPageOneShotSource != null)
        {
            rewardsPageOneShotSource.Stop();
        }

        StopRewardsPageHoldAudio();
    }

    /// <summary>
    /// String version for UnityEvents. Accepts the badge type name, for example
    /// "Inspection" or "Safety".
    /// </summary>
    public void EarnBadgeByName(string badgeType, int quantity = 1)
    {
        if (string.IsNullOrWhiteSpace(badgeType))
        {
            return;
        }

        if (Enum.TryParse(badgeType.Trim(), true, out ToolBadgeType parsed))
        {
            EarnBadge(parsed, quantity);
        }
        else
        {
            Debug.LogWarning($"[XP_And_ToolsBadge] Unknown badge type '{badgeType}'.");
        }
    }

    /// <summary>Returns the total earned count for a badge type.</summary>
    public int GetBadgeCount(ToolBadgeType badgeType)
    {
        BadgeEntry entry = FindBadge(badgeType);
        return entry != null ? entry.earnedCount : 0;
    }

    /// <summary>Recalculates and displays XP from the current score card state.</summary>
    public void RefreshXP()
    {
        int correctSteps = scoreCard != null ? scoreCard.CorrectStepsCount : 0;
        bool allCriticalCorrect = scoreCard != null && scoreCard.AreAllCriticalStepsCorrect;
        bool allStepsCorrect = scoreCard != null && scoreCard.AreAllStepsCorrect;

        StepsXP = correctSteps * xpPerCorrectStep;
        CriticalBonusXP = allCriticalCorrect ? allCriticalCorrectBonusXP : 0;
        AllStepsBonusXP = allStepsCorrect ? allStepsCorrectBonusXP : 0;
        TotalXP = StepsXP + CriticalBonusXP + AllStepsBonusXP;

        SetText(stepsXPText, StepsXP);
        SetTexts(stepsScoreTexts, TotalXP);
        SetText(criticalBonusXPText, CriticalBonusXP);
        SetText(allStepsBonusXPText, AllStepsBonusXP);
        SetTexts(totalXPTexts, TotalXP);
    }

    /// <summary>Refreshes both badge texts and XP texts.</summary>
    public void RefreshAll()
    {
        RefreshBadges();
        RefreshXP();
    }

    private void RefreshBadges()
    {
        EnsureAllBadgeTypes();
        sliderRefreshPending = false;

        for (int i = 0; i < badges.Count; i++)
        {
            if (badges[i] != null)
            {
                RefreshBadgeTexts(badges[i]);
            }
        }

        RefreshTotalEarnedToolsTexts();
    }

    private void RefreshBadgeTexts(BadgeEntry entry)
    {
        if (entry == null)
        {
            return;
        }

        string value = Mathf.Max(0, entry.earnedCount).ToString();

        if (entry.countTexts != null)
        {
            for (int i = 0; i < entry.countTexts.Count; i++)
            {
                if (entry.countTexts[i] != null)
                {
                    entry.countTexts[i].SetText(value);
                }
            }
        }

        if (!RefreshBadgeSlider(entry))
        {
            sliderRefreshPending = true;
        }

        RefreshBadgeButton(entry);
    }

    /// <summary>Enables the badge button only when at least one badge of this type is earned.</summary>
    private static void RefreshBadgeButton(BadgeEntry entry)
    {
        if (entry.badgeButton != null)
        {
            entry.badgeButton.interactable = entry.earnedCount > 0;
        }
    }

    /// <summary>
    /// Updates the badge slider: its maximum comes from the total-number text
    /// and its current value is the earned count of this badge type. Returns
    /// false while the total-number text has not been initialized yet.
    /// </summary>
    private static bool RefreshBadgeSlider(BadgeEntry entry)
    {
        if (entry == null || entry.badgeSlider == null)
        {
            return true;
        }

        int total = -1;

        if (entry.totalCountText != null)
        {
            // Text is null until DevanagariTextElement.Awake has run.
            if (entry.totalCountText.Text == null)
            {
                return false;
            }

            total = ParseFirstInteger(entry.totalCountText.Text);
        }

        if (total >= 0)
        {
            entry.badgeSlider.maxValue = Mathf.Max(total, 1);
        }
        else
        {
            entry.badgeSlider.maxValue = Mathf.Max(
                entry.badgeSlider.maxValue,
                entry.earnedCount,
                1f);
        }

        entry.badgeSlider.value = Mathf.Clamp(
            entry.earnedCount,
            entry.badgeSlider.minValue,
            entry.badgeSlider.maxValue);

        return true;
    }

    private void RefreshTotalEarnedToolsTexts()
    {
        int total = 0;

        if (badges != null)
        {
            for (int i = 0; i < badges.Count; i++)
            {
                BadgeEntry entry = badges[i];
                if (entry != null)
                {
                    total += Mathf.Max(0, entry.earnedCount);
                }
            }
        }

        TotalEarnedTools = total;
        SetTexts(totalEarnedToolsTexts, TotalEarnedTools);
    }

    private static int ParseFirstInteger(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return -1;
        }

        int value = 0;
        bool foundDigit = false;

        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c >= '0' && c <= '9')
            {
                foundDigit = true;
                value = value * 10 + (c - '0');
            }
            else if (foundDigit)
            {
                break;
            }
        }

        return foundDigit ? value : -1;
    }

    private BadgeEntry FindBadge(ToolBadgeType badgeType)
    {
        if (badges == null)
        {
            return null;
        }

        for (int i = 0; i < badges.Count; i++)
        {
            BadgeEntry entry = badges[i];
            if (entry != null && entry.badgeType == badgeType)
            {
                return entry;
            }
        }

        return null;
    }

    /// <summary>
    /// Adds missing entries for any badge types added to the enum later, so
    /// extending <see cref="ToolBadgeType"/> automatically makes them available.
    /// </summary>
    private void EnsureAllBadgeTypes()
    {
        if (badges == null)
        {
            badges = new List<BadgeEntry>();
        }

        Array types = Enum.GetValues(typeof(ToolBadgeType));
        for (int i = 0; i < types.Length; i++)
        {
            ToolBadgeType type = (ToolBadgeType)types.GetValue(i);
            if (FindBadge(type) == null)
            {
                badges.Add(new BadgeEntry { badgeType = type });
            }
        }
    }

    private void ResolveScoreCard()
    {
        if (scoreCard == null)
        {
            scoreCard = FindFirstObjectByType<Obj_5A_A_ScoreCard>();
        }
    }

    private void SubscribeScoreCard()
    {
        if (subscribedScoreCard == scoreCard)
        {
            return;
        }

        UnsubscribeScoreCard();

        if (scoreCard != null)
        {
            scoreCard.ScoreCardUpdated += HandleScoreCardUpdated;
            subscribedScoreCard = scoreCard;
        }
    }

    private void UnsubscribeScoreCard()
    {
        if (subscribedScoreCard != null)
        {
            subscribedScoreCard.ScoreCardUpdated -= HandleScoreCardUpdated;
            subscribedScoreCard = null;
        }
    }

    private void HandleScoreCardUpdated()
    {
        RefreshXP();
    }

    private static void SetText(DevanagariTextElement text, int value)
    {
        if (text != null)
        {
            text.SetText(value.ToString());
        }
    }

    private static void SetTexts(List<DevanagariTextElement> texts, int value)
    {
        if (texts == null)
        {
            return;
        }

        string textValue = value.ToString();
        for (int i = 0; i < texts.Count; i++)
        {
            if (texts[i] != null)
            {
                texts[i].SetText(textValue);
            }
        }
    }
}
