using System.Collections.Generic;
using System.Text;
using DesignPatterns.Quiz;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the feedback page (Strength, Improvement and Recommendation sections)
/// from the current score card state and updates the Retry / Next Objective
/// buttons according to the percentage of correct steps.
/// </summary>
public class Obj5A_A_Feedback_Page : MonoBehaviour
{
    private const int StrengthHighPercent = 80;
    private const int StrengthMediumPercent = 50;
    private const int NextObjectiveUnlockPercent = 35;

    [Header("Score Card")]
    [Tooltip("Score card whose entries drive the feedback page. If left empty, the first score card in the scene is used.")]
    [SerializeField]
    private Obj_5A_A_ScoreCard scoreCard;

    [Header("Strength")]
    [Tooltip("Description text for the Strength section.")]
    [SerializeField]
    private DevanagariTextElement strengthDescription;

    [Tooltip("Text listing the correct steps, for example 'Step 1, 3, 5 सही'. Disabled when no step is correct.")]
    [SerializeField]
    private DevanagariTextElement strengthStepsText;

    [Header("Improvement")]
    [Tooltip("Description text for the Improvement section.")]
    [SerializeField]
    private DevanagariTextElement improvementDescription;

    [Tooltip("Text listing the wrong steps, for example 'Step 2, 4 दोबारा देखें'. Disabled when every step is correct.")]
    [SerializeField]
    private DevanagariTextElement improvementStepsText;

    [Header("Recommendation")]
    [Tooltip("Description text for the Recommendation section.")]
    [SerializeField]
    private DevanagariTextElement recommendationDescription;

    [Header("Buttons")]
    [Tooltip("Retry button. It always stays interactable and uses its Highlighted Color when Next Objective is locked.")]
    [SerializeField]
    private Button retryButton;

    [Tooltip("Next Objective button. Interactable only when at least 35% of the steps are correct.")]
    [SerializeField]
    private Button nextObjectiveButton;

    private readonly List<string> correctStepNumbers = new List<string>();
    private readonly List<string> wrongStepNumbers = new List<string>();
    private readonly List<string> criticalWrongStepNumbers = new List<string>();

    private Obj_5A_A_ScoreCard subscribedScoreCard;
    private ColorBlock retryOriginalColors;
    private bool hasRetryOriginalColors;
    private bool retryHighlightApplied;

    private void Awake()
    {
        ResolveScoreCard();
    }

    private void OnEnable()
    {
        ResolveScoreCard();
        SubscribeScoreCard();
        RefreshFeedback();
    }

    private void Start()
    {
        ResolveScoreCard();
        SubscribeScoreCard();
        RefreshFeedback();
    }

    private void OnDisable()
    {
        UnsubscribeScoreCard();
    }

    /// <summary>
    /// Recalculates every feedback text and button state from the score card.
    /// </summary>
    public void RefreshFeedback()
    {
        CollectStepState(out int totalSteps, out int correctSteps, out bool anyCriticalWrong);

        if (strengthDescription != null)
        {
            strengthDescription.SetText(GetStrengthDescription(correctSteps, totalSteps));
        }

        if (strengthStepsText != null)
        {
            bool hasCorrectSteps = correctStepNumbers.Count > 0;
            if (hasCorrectSteps)
            {
                strengthStepsText.SetText("Step " + JoinStepNumbers(correctStepNumbers) + " सही");
            }

            SetGameObjectActive(strengthStepsText, hasCorrectSteps);
        }

        if (improvementDescription != null)
        {
            improvementDescription.SetText(
                GetImprovementDescription(anyCriticalWrong, wrongStepNumbers.Count, totalSteps));
        }

        if (improvementStepsText != null)
        {
            bool hasWrongSteps = wrongStepNumbers.Count > 0;
            if (hasWrongSteps)
            {
                improvementStepsText.SetText(BuildImprovementStepsText());
            }

            SetGameObjectActive(improvementStepsText, hasWrongSteps);
        }

        if (recommendationDescription != null)
        {
            recommendationDescription.SetText(
                GetRecommendationDescription(anyCriticalWrong, correctSteps, totalSteps));
        }

        bool canContinue = AtLeastPercent(correctSteps, totalSteps, NextObjectiveUnlockPercent);

        if (retryButton != null)
        {
            retryButton.interactable = true;
        }

        if (nextObjectiveButton != null)
        {
            nextObjectiveButton.interactable = canContinue;
        }

        ApplyRetryHighlight(!canContinue);
    }

    private void CollectStepState(out int totalSteps, out int correctSteps, out bool anyCriticalWrong)
    {
        totalSteps = 0;
        correctSteps = 0;
        anyCriticalWrong = false;

        correctStepNumbers.Clear();
        wrongStepNumbers.Clear();
        criticalWrongStepNumbers.Clear();

        if (scoreCard == null)
        {
            return;
        }

        IReadOnlyList<Obj_5A_A_ScoreCard.ScoreCardEntry> entries = scoreCard.Entries;
        if (entries == null)
        {
            return;
        }

        for (int i = 0; i < entries.Count; i++)
        {
            Obj_5A_A_ScoreCard.ScoreCardEntry entry = entries[i];
            if (entry == null)
            {
                continue;
            }

            totalSteps++;

            string stepNumber = string.IsNullOrEmpty(entry.stepId)
                ? (i + 1).ToString()
                : entry.stepId;

            if (entry.isCorrect)
            {
                correctSteps++;
                correctStepNumbers.Add(stepNumber);
                continue;
            }

            wrongStepNumbers.Add(stepNumber);

            if (entry.IsStepCrit)
            {
                anyCriticalWrong = true;
                criticalWrongStepNumbers.Add(stepNumber);
            }
        }
    }

    private static string GetStrengthDescription(int correctSteps, int totalSteps)
    {
        if (correctSteps <= 0)
        {
            return "आपने टेस्ट पूरा किया – यह पहला कदम है।";
        }

        if (AtLeastPercent(correctSteps, totalSteps, StrengthHighPercent))
        {
            return "आपने ज़्यादातर स्टेप्स सही तरीके से पूरे किए।";
        }

        if (AtLeastPercent(correctSteps, totalSteps, StrengthMediumPercent))
        {
            return "आपने कई ज़रूरी स्टेप्स सही तरीके से पूरे किए।";
        }

        return "आपने टेस्ट पूरा किया और कुछ स्टेप्स सही किए।";
    }

    private static string GetImprovementDescription(bool anyCriticalWrong, int wrongSteps, int totalSteps)
    {
        if (anyCriticalWrong)
        {
            return "कुछ महत्वपूर्ण स्टेप्स में गलती हुई – इन पर खास ध्यान दें।";
        }

        if (wrongSteps <= 0)
        {
            return "कोई सुधार ज़रूरी नहीं – बहुत बढ़िया!";
        }

        if (wrongSteps * 2 > totalSteps)
        {
            return "ज़्यादातर स्टेप्स में सुधार की ज़रूरत है – पूरी प्रक्रिया दोबारा सीखें।";
        }

        return "कुछ स्टेप्स में सुधार की ज़रूरत है।";
    }

    private string BuildImprovementStepsText()
    {
        StringBuilder builder = new StringBuilder();

        builder.Append("Step ");
        builder.Append(JoinStepNumbers(wrongStepNumbers));
        builder.Append(" दोबारा देखें");

        if (criticalWrongStepNumbers.Count > 0)
        {
            builder.Append(" · महत्वपूर्ण: Step ");
            builder.Append(JoinStepNumbers(criticalWrongStepNumbers));
            builder.Append(".");
        }

        return builder.ToString();
    }

    private static string GetRecommendationDescription(bool anyCriticalWrong, int correctSteps, int totalSteps)
    {
        if (anyCriticalWrong)
        {
            return "सीनारियो-आधारित प्रश्न पूरे करें, फिर टेस्ट दोबारा दें।";
        }

        if (AtLeastPercent(correctSteps, totalSteps, StrengthHighPercent))
        {
            return "आप तैयार हैं! अगले उद्देश्य (Next Objective) पर बढ़ें।";
        }

        if (AtLeastPercent(correctSteps, totalSteps, StrengthMediumPercent))
        {
            return "थोड़ी और मेहनत करें और टेस्ट दोबारा दें।";
        }

        return "लर्निंग सेशन (Learning Session) दोबारा ध्यान से देखें और टेस्ट फिर से दें";
    }

    private static bool AtLeastPercent(int correctSteps, int totalSteps, int percent)
    {
        return totalSteps > 0 && correctSteps * 100 >= percent * totalSteps;
    }

    private static string JoinStepNumbers(List<string> stepNumbers)
    {
        return string.Join(", ", stepNumbers);
    }

    private static void SetGameObjectActive(Component component, bool isActive)
    {
        if (component != null && component.gameObject.activeSelf != isActive)
        {
            component.gameObject.SetActive(isActive);
        }
    }

    /// <summary>
    /// Keeps the Retry button's Highlighted Color applied while the Next
    /// Objective button is locked, and restores its original colors otherwise.
    /// </summary>
    private void ApplyRetryHighlight(bool highlight)
    {
        if (retryButton == null)
        {
            return;
        }

        if (!hasRetryOriginalColors)
        {
            retryOriginalColors = retryButton.colors;
            hasRetryOriginalColors = true;
        }

        if (retryHighlightApplied == highlight)
        {
            return;
        }

        retryHighlightApplied = highlight;

        ColorBlock colors = retryOriginalColors;
        if (highlight)
        {
            // Using the highlighted color as the normal color keeps the button
            // highlighted even after the pointer leaves it.
            colors.normalColor = retryOriginalColors.highlightedColor;
            colors.selectedColor = retryOriginalColors.highlightedColor;
        }

        retryButton.colors = colors;

        Graphic targetGraphic = retryButton.targetGraphic;
        if (targetGraphic != null)
        {
            Color tint = highlight ? colors.highlightedColor : colors.normalColor;
            targetGraphic.CrossFadeColor(
                tint * colors.colorMultiplier,
                colors.fadeDuration,
                true,
                true);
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
        RefreshFeedback();
    }
}
