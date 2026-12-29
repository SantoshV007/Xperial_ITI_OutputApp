using System.Collections.Generic;
using DesignPatterns.Quiz;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Animates one score card page. Attach it to the page root.
/// When the page is enabled its mini cards fade from alpha 0 to 1 (staggered)
/// and the optional percentage label / fill image count up from 0 to their
/// actual values. When the page is disabled everything is reset to 0 so the
/// next enable plays the animation again.
/// </summary>
public class ScoreCardPageAnimator : MonoBehaviour
{
    [Header("Mini Cards")]
    [Tooltip("CanvasGroups of the mini cards on this page, in reveal order. Leave empty to use the direct children of Cards Root.")]
    [SerializeField]
    private List<CanvasGroup> miniCards = new List<CanvasGroup>();

    [Tooltip("Container whose direct children are the mini cards. Used only when Mini Cards is empty. Defaults to this page.")]
    [SerializeField]
    private Transform cardsRoot;

    [Tooltip("If a mini card has no CanvasGroup yet, add one automatically.")]
    [SerializeField]
    private bool addMissingCanvasGroups = true;

    [Tooltip("Seconds for one mini card to fade in.")]
    [SerializeField]
    private float cardFadeDuration = 0.25f;

    [Tooltip("Delay added between each mini card.")]
    [SerializeField]
    private float cardStaggerDelay = 0.05f;

    [SerializeField]
    private Ease cardEase = Ease.OutCubic;

    [Header("Percentage Progress")]
    [Tooltip("Optional percentage label on this page. Rises from 0% to the actual value when the page is enabled.")]
    [SerializeField]
    private DevanagariTextElement percentageText;

    [Tooltip("Additional percentage labels on this page. Every text rises from 0% to the actual value when the page is enabled.")]
    [SerializeField]
    private List<DevanagariTextElement> percentageTexts = new List<DevanagariTextElement>();

    [Tooltip("Optional filled image on this page. fillAmount rises from 0 to the actual ratio when the page is enabled.")]
    [SerializeField]
    private Image percentageFillImage;

    [Tooltip("Additional filled images on this page. Every fillAmount rises from 0 to the actual ratio when the page is enabled.")]
    [SerializeField]
    private List<Image> percentageFillImages = new List<Image>();

    [SerializeField]
    private float percentageDuration = 0.8f;

    [Tooltip("Extra delay added after the percentage card's reveal fade finishes before the count-up starts.")]
    [SerializeField]
    private float percentageStartDelay = 0f;

    [SerializeField]
    private Ease percentageEase = Ease.OutCubic;

    private Sequence cardSequence;
    private Tween percentageTween;
    private float targetRatio;
    private bool miniCardsReady;
    private Obj_5A_A_ScoreCard scoreCard;
    private bool registeredWithScoreCard;

    public float TargetRatio => targetRatio;

    private void Awake()
    {
        EnsureMiniCards();
        ResolveScoreCard();
    }

    private void OnEnable()
    {
        EnsureMiniCards();
        ResolveScoreCard();

        // Pages that are opened later are enabled after the score card has
        // already calculated its percentage. Pull the current ratio directly
        // instead of waiting for the next score card refresh.
        if (scoreCard != null)
        {
            targetRatio = Mathf.Clamp01(scoreCard.CorrectPercentageRatio);
        }

        PlayCardReveal();
        PlayPercentage();
    }

    private void OnDisable()
    {
        ResetVisuals();
    }

    /// <summary>
    /// Sets the actual percentage (0..1) shown by this page. If the page is
    /// active the count-up restarts immediately; otherwise the value is stored
    /// and played the next time the page is enabled.
    /// </summary>
    public void SetPercentage(float ratio)
    {
        targetRatio = Mathf.Clamp01(ratio);

        if (Application.isPlaying && isActiveAndEnabled)
        {
            PlayPercentage();
        }
    }

    /// <summary>
    /// Finds the score card driving this page and registers this animator so
    /// it receives percentage updates.
    /// </summary>
    private void ResolveScoreCard()
    {
        if (scoreCard == null)
        {
            scoreCard = FindFirstObjectByType<Obj_5A_A_ScoreCard>();
        }

        if (scoreCard != null && !registeredWithScoreCard)
        {
            scoreCard.RegisterPageAnimator(this);
            registeredWithScoreCard = true;
        }
    }

    /// <summary>
    /// Builds the mini card list from the direct children of cardsRoot when no
    /// cards were assigned explicitly. Missing CanvasGroups are added so each
    /// mini card can be faded individually.
    /// </summary>
    private void EnsureMiniCards()
    {
        if (miniCards == null)
        {
            miniCards = new List<CanvasGroup>();
        }

        if (miniCardsReady)
        {
            return;
        }

        miniCardsReady = true;

        if (miniCards.Count > 0)
        {
            return;
        }

        Transform root = cardsRoot != null ? cardsRoot : transform;

        for (int i = 0; i < root.childCount; i++)
        {
            Transform child = root.GetChild(i);
            CanvasGroup group = child.GetComponent<CanvasGroup>();

            if (group == null)
            {
                if (!addMissingCanvasGroups)
                {
                    continue;
                }

                group = child.gameObject.AddComponent<CanvasGroup>();
            }

            miniCards.Add(group);
        }
    }

    private void PlayCardReveal()
    {
        if (cardSequence != null)
        {
            cardSequence.Kill(false);
            cardSequence = null;
        }

        if (miniCards == null || miniCards.Count == 0)
        {
            return;
        }

        float duration = Mathf.Max(0f, cardFadeDuration);
        float stagger = Mathf.Max(0f, cardStaggerDelay);

        if (duration <= 0f && stagger <= 0f)
        {
            SetAllCardsAlpha(1f);
            return;
        }

        SetAllCardsAlpha(0f);

        cardSequence = DOTween.Sequence();
        cardSequence.SetUpdate(true);

        for (int i = 0; i < miniCards.Count; i++)
        {
            CanvasGroup group = miniCards[i];
            if (group == null)
            {
                continue;
            }

            Tween fade = group.DOFade(1f, duration).SetEase(cardEase);
            cardSequence.Insert(i * stagger, fade);
        }
    }

    private void PlayPercentage()
    {
        if (!HasPercentageTargets())
        {
            return;
        }

        if (percentageTween != null)
        {
            percentageTween.Kill(false);
            percentageTween = null;
        }

        ApplyPercentage(0f);

        if (targetRatio <= 0f)
        {
            return;
        }

        float duration = Mathf.Max(0f, percentageDuration);
        float startDelay = GetPercentageStartDelay();

        if (duration <= 0f && startDelay <= 0f)
        {
            ApplyPercentage(targetRatio);
            return;
        }

        if (duration <= 0f)
        {
            percentageTween = DOVirtual.DelayedCall(startDelay, () => ApplyPercentage(targetRatio))
                .SetUpdate(true);
            return;
        }

        percentageTween = DOVirtual.Float(0f, targetRatio, duration, ApplyPercentage)
            .SetEase(percentageEase)
            .SetDelay(startDelay)
            .SetUpdate(true)
            .OnComplete(() => ApplyPercentage(targetRatio));
    }

    /// <summary>
    /// Waits until the mini cards containing the percentage label / fill have
    /// finished fading in, plus the optional extra start delay. Without this
    /// the count-up can finish while the percentage card is still transparent.
    /// </summary>
    private float GetPercentageStartDelay()
    {
        float delay = Mathf.Max(0f, percentageStartDelay);

        if (miniCards == null || miniCards.Count == 0)
        {
            return delay;
        }

        float fadeDuration = Mathf.Max(0f, cardFadeDuration);
        float stagger = Mathf.Max(0f, cardStaggerDelay);
        float revealEnd = 0f;

        CollectRevealEndTime(percentageText != null ? percentageText.transform : null, fadeDuration, stagger, ref revealEnd);
        CollectRevealEndTime(percentageFillImage != null ? percentageFillImage.transform : null, fadeDuration, stagger, ref revealEnd);

        if (percentageTexts != null)
        {
            for (int i = 0; i < percentageTexts.Count; i++)
            {
                if (percentageTexts[i] != null)
                {
                    CollectRevealEndTime(percentageTexts[i].transform, fadeDuration, stagger, ref revealEnd);
                }
            }
        }

        if (percentageFillImages != null)
        {
            for (int i = 0; i < percentageFillImages.Count; i++)
            {
                if (percentageFillImages[i] != null)
                {
                    CollectRevealEndTime(percentageFillImages[i].transform, fadeDuration, stagger, ref revealEnd);
                }
            }
        }

        return delay + revealEnd;
    }

    private void CollectRevealEndTime(
        Transform target,
        float fadeDuration,
        float stagger,
        ref float revealEnd)
    {
        Transform current = target;

        while (current != null)
        {
            for (int i = 0; i < miniCards.Count; i++)
            {
                CanvasGroup group = miniCards[i];
                if (group != null && group.transform == current)
                {
                    float cardEnd = i * stagger + fadeDuration;
                    if (cardEnd > revealEnd)
                    {
                        revealEnd = cardEnd;
                    }

                    return;
                }
            }

            current = current.parent;
        }
    }

    private bool HasPercentageTargets()
    {
        if (percentageText != null || percentageFillImage != null)
        {
            return true;
        }

        if (percentageTexts != null)
        {
            for (int i = 0; i < percentageTexts.Count; i++)
            {
                if (percentageTexts[i] != null)
                {
                    return true;
                }
            }
        }

        if (percentageFillImages != null)
        {
            for (int i = 0; i < percentageFillImages.Count; i++)
            {
                if (percentageFillImages[i] != null)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private void ApplyPercentage(float ratio)
    {
        ratio = Mathf.Clamp01(ratio);
        string label = Mathf.RoundToInt(ratio * 100f) + "%";

        SetPercentageFill(percentageFillImage, ratio);
        SetPercentageText(percentageText, label);

        if (percentageFillImages != null)
        {
            for (int i = 0; i < percentageFillImages.Count; i++)
            {
                SetPercentageFill(percentageFillImages[i], ratio);
            }
        }

        if (percentageTexts != null)
        {
            for (int i = 0; i < percentageTexts.Count; i++)
            {
                SetPercentageText(percentageTexts[i], label);
            }
        }
    }

    private static void SetPercentageFill(Image image, float ratio)
    {
        if (image != null)
        {
            image.fillAmount = ratio;
        }
    }

    private static void SetPercentageText(DevanagariTextElement text, string label)
    {
        if (text != null)
        {
            text.SetText(label);
        }
    }

    private void ResetVisuals()
    {
        if (cardSequence != null)
        {
            cardSequence.Kill(false);
            cardSequence = null;
        }

        if (percentageTween != null)
        {
            percentageTween.Kill(false);
            percentageTween = null;
        }

        SetAllCardsAlpha(0f);
        ApplyPercentage(0f);
    }

    private void SetAllCardsAlpha(float alpha)
    {
        if (miniCards == null)
        {
            return;
        }

        for (int i = 0; i < miniCards.Count; i++)
        {
            if (miniCards[i] != null)
            {
                miniCards[i].alpha = alpha;
            }
        }
    }
}
