using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

namespace DesignPatterns.Quiz
{
    public enum QuizOptionLayoutMode
    {
        List,
        Grid
    }

    [System.Serializable]
    public class QuizOptionsLayout
    {
        [Tooltip("List = options stacked vertically, Grid = options arranged in columns")]
        public QuizOptionLayoutMode mode = QuizOptionLayoutMode.List;

        [Tooltip("Spacing between options (x = horizontal gap, y = vertical gap)")]
        public Vector2 spacing = new Vector2(0f, 10f);

        [Tooltip("Number of columns for Grid mode")]
        public int columns = 2;

        [Tooltip("Cell size used for option positioning. Zero (0,0) falls back to each option's own size")]
        public Vector2 cellSize = new Vector2(300f, 60f);

        [Tooltip("Optional offset applied to all options relative to the container")]
        public Vector2 startOffset;
    }

    public abstract class QuizLayoutBase : MonoBehaviour
    {
        [SerializeField]
        protected RectTransform questionArea;

        [SerializeField]
        protected RectTransform optionsArea;

        [SerializeField]
        protected RectTransform imageArea;

        [SerializeField]
        protected CanvasGroup questionCanvasGroup;

        [SerializeField]
        protected CanvasGroup optionsCanvasGroup;

        [SerializeField]
        protected CanvasGroup imageCanvasGroup;

        [SerializeField]
        protected QuizOptionsLayout optionsLayout = new QuizOptionsLayout();

        [Header("Option Size Feedback")]
        [Tooltip("When enabled, unselected options shrink and the selected option grows. No selection = normal size.")]
        [SerializeField]
        protected bool enableOptionSizeFeedback = false;

        [SerializeField]
        protected float selectedOptionScale = 1.15f;

        [SerializeField]
        protected float unselectedOptionScale = 0.85f;

        [SerializeField]
        protected float optionSizeScaleDuration = 0.3f;

        [SerializeField]
        protected Ease optionSizeScaleEase = Ease.OutBack;

        protected MCQQuestionData currentQuestion;

        public virtual void Initialize()
        {
            if (questionCanvasGroup == null && questionArea != null)
                questionCanvasGroup = questionArea.GetComponent<CanvasGroup>();
            if (optionsCanvasGroup == null && optionsArea != null)
                optionsCanvasGroup = optionsArea.GetComponent<CanvasGroup>();
            if (imageCanvasGroup == null && imageArea != null)
                imageCanvasGroup = imageArea.GetComponent<CanvasGroup>();
        }

        protected void ArrangeOptions(RectTransform container, List<QuizOptionButton> options)
        {
            if (container == null || options == null || options.Count == 0)
                return;

            for (int i = 0; i < options.Count; i++)
            {
                RectTransform optRect = options[i].GetComponent<RectTransform>();
                if (optRect == null)
                    continue;

                float cellW = optionsLayout.cellSize.x > 0f ? optionsLayout.cellSize.x : optRect.rect.width;
                float cellH = optionsLayout.cellSize.y > 0f ? optionsLayout.cellSize.y : optRect.rect.height;

                Vector2 pos = optionsLayout.startOffset;

                if (optionsLayout.mode == QuizOptionLayoutMode.List)
                {
                    pos.y -= i * (cellH + optionsLayout.spacing.y);
                }
                else
                {
                    int cols = Mathf.Max(1, optionsLayout.columns);
                    int row = i / cols;
                    int col = i % cols;

                    float startX = -((cols - 1) * 0.5f) * (cellW + optionsLayout.spacing.x);
                    pos.x = startX + col * (cellW + optionsLayout.spacing.x);
                    pos.y -= row * (cellH + optionsLayout.spacing.y);
                }

                optRect.anchoredPosition = pos;
                optRect.localScale = Vector3.one;
            }
        }

        public abstract void SetupLayout(MCQQuestionData question);

        public virtual void SetOptionsInteractive(bool interactive)
        {
            if (optionsCanvasGroup != null)
            {
                optionsCanvasGroup.interactable = interactive;
                optionsCanvasGroup.blocksRaycasts = interactive;
            }
        }

        public virtual void ClearSpawnedOptions()
        {
        }

        public abstract List<QuizOptionButton> GetSpawnedOptions();

        public void ApplyOptionSizeFeedback(List<int> selectedOptionIndices)
        {
            if (!enableOptionSizeFeedback)
                return;

            List<QuizOptionButton> options = GetSpawnedOptions();

            if (options == null)
                return;

            bool hasSelection = selectedOptionIndices != null && selectedOptionIndices.Count > 0;

            foreach (var opt in options)
            {
                if (opt == null)
                    continue;

                Vector3 target = Vector3.one;

                if (hasSelection)
                    target = selectedOptionIndices.Contains(opt.Index)
                        ? Vector3.one * selectedOptionScale
                        : Vector3.one * unselectedOptionScale;

                opt.SetSizeScale(target, optionSizeScaleDuration, optionSizeScaleEase);
            }
        }

        public abstract void ShowQuestionAnimated(System.Action onComplete);

        public abstract void HideQuestionAnimated(System.Action onComplete);

        public abstract void HideOptionsAnimated(System.Action onComplete);

        public abstract void ShowHintAnimated(int attemptIndex, System.Action onComplete);

        public abstract void ShowImageAnimated(System.Action onComplete);

        public abstract void HideImageAnimated(System.Action onComplete);

        public virtual void ResetLayout()
        {
            if (questionCanvasGroup != null)
            {
                questionCanvasGroup.alpha = 0f;
                questionCanvasGroup.interactable = false;
                questionCanvasGroup.blocksRaycasts = false;
            }
            if (optionsCanvasGroup != null)
            {
                optionsCanvasGroup.alpha = 0f;
                optionsCanvasGroup.interactable = false;
                optionsCanvasGroup.blocksRaycasts = false;
            }
            if (imageCanvasGroup != null)
            {
                imageCanvasGroup.alpha = 0f;
                imageCanvasGroup.interactable = false;
                imageCanvasGroup.blocksRaycasts = false;
            }
        }
    }
}