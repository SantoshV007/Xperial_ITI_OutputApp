using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

namespace DesignPatterns.Quiz
{
    public class QuizLayoutDefault : QuizLayoutBase
    {
        [SerializeField]
        private QuizTextElement questionText;

        [SerializeField]
        private RectTransform optionsContainer;

        [SerializeField]
        private QuizOptionButton optionPrefab;

        [SerializeField]
        private float animationDuration = 0.5f;

        [SerializeField]
        private Ease animationEase = Ease.OutCubic;

        [SerializeField]
        private Vector2 questionShowStartOffset = new Vector2(0f, 100f);

        [SerializeField]
        private Vector2 optionsShowStartOffset = new Vector2(200f, 0f);

        [SerializeField]
        private float optionsPopInScale = 0.2f;

        [SerializeField]
        private Ease optionsPopInEase = Ease.OutBack;

        [SerializeField]
        private float optionsPopOutScale = 0.2f;

        [SerializeField]
        private Ease optionsPopOutEase = Ease.InBack;

        private List<QuizOptionButton> spawnedOptions = new List<QuizOptionButton>();
        private Vector2 questionOriginalPos;
        private Vector2 optionsOriginalPos;
        private Sequence currentSequence;

        public override void Initialize()
        {
            base.Initialize();

            if (questionArea != null)
                questionOriginalPos = questionArea.anchoredPosition;
            if (optionsArea != null)
                optionsOriginalPos = optionsArea.anchoredPosition;
        }

        public override void SetupLayout(MCQQuestionData question)
        {
            currentQuestion = question;

            if (questionText != null)
            {
                questionText.SetText(question.QuestionText);
                questionText.SetFadeSource(questionCanvasGroup);
            }

            ClearSpawnedOptions();

            if (optionsContainer != null && optionPrefab != null)
            {
                for (int i = 0; i < question.Options.Count; i++)
                {
                    var option = Instantiate(optionPrefab, optionsContainer);
                    option.Setup(i, question.Options[i]);
                    spawnedOptions.Add(option);

                    var optionTextEls = option.GetComponentsInChildren<QuizTextElement>();
                    for (int t = 0; t < optionTextEls.Length; t++)
                        optionTextEls[t].SetFadeSource(optionsCanvasGroup);
                }

                ArrangeOptions(optionsContainer, spawnedOptions);
            }

            ResetLayout();
        }

        public override void ShowQuestionAnimated(System.Action onComplete)
        {
            currentSequence?.Kill();
            currentSequence = DOTween.Sequence();

            if (questionArea != null)
            {
                questionArea.anchoredPosition = questionOriginalPos + questionShowStartOffset;
                questionCanvasGroup.alpha = 0f;
                currentSequence.Append(questionCanvasGroup.DOFade(1f, animationDuration * 0.7f).SetEase(animationEase));
                currentSequence.Join(questionArea.DOAnchorPos(questionOriginalPos, animationDuration * 0.7f).SetEase(animationEase));
            }

            if (optionsArea != null)
            {
                optionsCanvasGroup.alpha = 0f;
                optionsArea.localScale = Vector3.one * optionsPopInScale;
                currentSequence.Append(optionsCanvasGroup.DOFade(1f, animationDuration).SetEase(animationEase));
                currentSequence.Join(optionsArea.DOScale(Vector3.one, animationDuration).SetEase(optionsPopInEase));
            }

            currentSequence.OnComplete(() => onComplete?.Invoke());
        }

        public override void HideQuestionAnimated(System.Action onComplete)
        {
            currentSequence?.Kill();
            currentSequence = DOTween.Sequence();

            if (optionsArea != null)
            {
                optionsCanvasGroup.interactable = false;
                optionsCanvasGroup.blocksRaycasts = false;
                currentSequence.Append(optionsCanvasGroup.DOFade(0f, animationDuration * 0.4f).SetEase(animationEase));
                currentSequence.Join(optionsArea.DOScale(Vector3.one * optionsPopOutScale, animationDuration * 0.4f).SetEase(optionsPopOutEase));
            }

            if (questionArea != null)
            {
                currentSequence.Append(questionCanvasGroup.DOFade(0f, animationDuration * 0.4f).SetEase(animationEase));
                currentSequence.Join(questionArea.DOAnchorPos(questionOriginalPos + questionShowStartOffset, animationDuration * 0.4f).SetEase(animationEase));
            }

            currentSequence.OnComplete(() => onComplete?.Invoke());
        }

        public override void HideOptionsAnimated(System.Action onComplete)
        {
            currentSequence?.Kill();
            currentSequence = DOTween.Sequence();

            if (optionsArea != null)
            {
                optionsCanvasGroup.interactable = false;
                optionsCanvasGroup.blocksRaycasts = false;
                currentSequence.Append(optionsCanvasGroup.DOFade(0f, animationDuration * 0.4f).SetEase(animationEase));
                currentSequence.Join(optionsArea.DOScale(Vector3.one * optionsPopOutScale, animationDuration * 0.4f).SetEase(optionsPopOutEase));
            }

            currentSequence.OnComplete(() => onComplete?.Invoke());
        }

        public override void ShowHintAnimated(int attemptIndex, System.Action onComplete)
        {
            if (currentQuestion == null || attemptIndex >= currentQuestion.Attempts.Count)
            {
                onComplete?.Invoke();
                return;
            }

            var attempt = currentQuestion.Attempts[attemptIndex];

            if (attempt.AdjustOptionsPosition && optionsArea != null)
            {
                optionsArea.DOAnchorPos(attempt.AdjustedOptionsPosition, animationDuration).SetEase(animationEase);
            }

            QuizManager quizManager = FindObjectOfType<QuizManager>();
            if (quizManager != null)
                quizManager.ShowHintText(attempt.HintText);

            onComplete?.Invoke();
        }

        public override void ShowImageAnimated(System.Action onComplete)
        {
            onComplete?.Invoke();
        }

        public override void HideImageAnimated(System.Action onComplete)
        {
            onComplete?.Invoke();
        }

        public override void ResetLayout()
        {
            base.ResetLayout();

            if (questionArea != null)
                questionArea.anchoredPosition = questionOriginalPos;
            if (optionsArea != null)
            {
                optionsArea.anchoredPosition = optionsOriginalPos;
                optionsArea.localScale = Vector3.one;
            }
        }

        public override List<QuizOptionButton> GetSpawnedOptions()
        {
            return spawnedOptions;
        }

        public override void ClearSpawnedOptions()
        {
            foreach (var opt in spawnedOptions)
            {
                if (opt != null)
                    Destroy(opt.gameObject);
            }
            spawnedOptions.Clear();

            if (optionsContainer != null)
            {
                for (int i = optionsContainer.childCount - 1; i >= 0; i--)
                {
                    Transform child = optionsContainer.GetChild(i);
                    if (child != null && child.GetComponent<QuizOptionButton>() != null)
                        Destroy(child.gameObject);
                }
            }
        }

        private void OnDestroy()
        {
            currentSequence?.Kill();
        }
    }
}