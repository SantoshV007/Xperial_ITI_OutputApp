using DesignPatterns.Quiz;
using UnityEngine;
using UnityEngine.UI;

namespace UserRatingSystem
{
    [RequireComponent(typeof(RectTransform))]
    public class RatingRowController : MonoBehaviour
    {
        [Header("Assigned in the prefab")]
        [SerializeField]
        private QuizTextElement questionText;

        [SerializeField]
        private RatingStarSelector starSelector;

        [SerializeField]
        private RatingYesNoSelector yesNoSelector;

        [Header("Symbol Image (optional - falls back to child named 'SymbolImage')")]
        [SerializeField]
        private Image symbolImage;

        private RatingQuestion question;
        private RatingAnswerRecord record;
        private bool initialized;

        public string QuestionId => question != null ? question.questionId : null;
        public RatingAnswerRecord Record => record;

        public void Initialize(RatingQuestion q, ValueChanged onChanged = null)
        {
            if (initialized)
                return;
            initialized = true;

            question = q;
            record = new RatingAnswerRecord
            {
                question_id = q.questionId,
                question_text = q.questionText,
                answer_type = q.answerType
            };

            if (questionText != null)
                questionText.SetText(q.questionText);

            ApplySymbolImage(q.symbolImage);

            if (q.answerType == RatingAnswerType.Stars)
            {
                if (starSelector != null)
                {
                    starSelector.Reset();
                    starSelector.OnValueChanged += value =>
                    {
                        record.star_value = value;
                        record.answered = value > 0;
                        onChanged?.Invoke();
                    };
                }
            }
            else
            {
                if (yesNoSelector != null)
                {
                    yesNoSelector.Reset();
                    yesNoSelector.OnValueChanged += value =>
                    {
                        record.yes_no_value = value ?? false;
                        record.answered = value.HasValue;
                        onChanged?.Invoke();
                    };
                }
            }
        }

        public bool IsAnswered => record != null && record.answered;

        private void ApplySymbolImage(Sprite sprite)
        {
            Image symbol = symbolImage;
            if (symbol == null)
            {
                Transform symbolTransform = FindChild(transform, "SymbolImage");
                symbol = symbolTransform != null ? symbolTransform.GetComponent<Image>() : null;
            }
            if (symbol == null)
                return;

            if (sprite != null)
            {
                symbol.sprite = sprite;
                symbol.enabled = true;
                symbol.color = Color.white;
            }
            else
            {
                symbol.sprite = null;
                symbol.enabled = false;
            }
        }

        private static Transform FindChild(Transform parent, string name)
        {
            for (int i = 0; i < parent.childCount; i++)
            {
                Transform child = parent.GetChild(i);
                if (child.name == name)
                    return child;
                Transform nested = FindChild(child, name);
                if (nested != null)
                    return nested;
            }
            return null;
        }
    }

    public delegate void ValueChanged();
}
