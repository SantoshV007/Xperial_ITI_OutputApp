using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.UI;

namespace DesignPatterns.Quiz
{
    public class QuizLayoutImage : QuizLayoutBase
    {
        [SerializeField]
        private QuizTextElement questionText;

        [SerializeField]
        private RectTransform optionsContainer;

        [SerializeField]
        private QuizOptionButton optionPrefab;

        [SerializeField]
        private Image questionImageDisplay;

        [SerializeField]
        private float animationDuration = 0.5f;

        [SerializeField]
        private Ease animationEase = Ease.OutCubic;

        [SerializeField]
        private Vector2 imageShowStartOffset = new Vector2(-200f, 0f);

        [SerializeField]
        private Vector2 questionShowStartOffset = new Vector2(0f, 100f);

        [SerializeField]
        private Vector2 optionsShowStartOffset = new Vector2(200f, 0f);

        private List<QuizOptionButton> spawnedOptions = new List<QuizOptionButton>();
        private Vector2 imageOriginalPos;
        private Vector2 questionOriginalPos;
        private Vector2 optionsOriginalPos;
        private Vector2 imageAppliedPos;
        private Vector2 optionsAppliedPos;
        private Vector2 optionsOriginalSizeDelta;
        private Vector2 optionsOriginalAnchorMin;
        private Vector2 optionsOriginalAnchorMax;
        private Vector2 optionsOriginalPivot;
        private RectTransform layoutRect;
        private Sequence currentSequence;

        public override void Initialize()
        {
            base.Initialize();

            layoutRect = transform as RectTransform;

            if (imageArea != null)
                imageOriginalPos = imageArea.anchoredPosition;
            if (questionArea != null)
                questionOriginalPos = questionArea.anchoredPosition;
            if (optionsArea != null)
            {
                optionsOriginalPos = optionsArea.anchoredPosition;
                optionsOriginalSizeDelta = optionsArea.sizeDelta;
                optionsOriginalAnchorMin = optionsArea.anchorMin;
                optionsOriginalAnchorMax = optionsArea.anchorMax;
                optionsOriginalPivot = optionsArea.pivot;
            }

            imageAppliedPos = imageOriginalPos;
            optionsAppliedPos = optionsOriginalPos;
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

            bool hasImage = question.ShowImage && question.QuestionImage != null;
            if (imageArea != null)
                imageArea.gameObject.SetActive(hasImage);

            if (questionImageDisplay != null && hasImage)
                questionImageDisplay.sprite = question.QuestionImage;

            ResetLayout();
            ApplyDataLayout(question);
        }

        private void ApplyDataLayout(MCQQuestionData question)
        {
            if (question == null)
                return;

            if (layoutRect == null)
                layoutRect = transform as RectTransform;

            float w = layoutRect.rect.width;
            float h = layoutRect.rect.height;

            if (imageArea != null)
                PositionImage(question.ImagePosition, w, h);

            if (optionsArea != null)
                PositionOptions(question.OptionsPosition, w, h);
        }

        private void PositionImage(ImagePosition pos, float w, float h)
        {
            Vector2 p = imageOriginalPos;

            switch (pos)
            {
                case ImagePosition.Left:
                    p = imageOriginalPos;
                    break;
                case ImagePosition.Right:
                    p = new Vector2(-imageOriginalPos.x, imageOriginalPos.y);
                    break;
                case ImagePosition.Top:
                    p = new Vector2(0f, h * 0.5f - imageArea.rect.height * 0.5f - 250f);
                    break;
                case ImagePosition.Bottom:
                    p = new Vector2(0f, -h * 0.5f + imageArea.rect.height * 0.5f + 80f);
                    break;
            }

            imageArea.anchoredPosition = p;
            imageAppliedPos = p;
        }

        private void PositionOptions(OptionsPosition pos, float w, float h)
        {
            switch (pos)
            {
                case OptionsPosition.RightOfImage:
                    optionsArea.anchorMin = optionsOriginalAnchorMin;
                    optionsArea.anchorMax = optionsOriginalAnchorMax;
                    optionsArea.pivot = optionsOriginalPivot;
                    optionsArea.anchoredPosition = optionsOriginalPos;
                    optionsArea.sizeDelta = optionsOriginalSizeDelta;
                    optionsAppliedPos = optionsOriginalPos;
                    break;
                case OptionsPosition.LeftOfImage:
                    optionsArea.anchorMin = optionsOriginalAnchorMin;
                    optionsArea.anchorMax = optionsOriginalAnchorMax;
                    optionsArea.pivot = optionsOriginalPivot;
                    optionsArea.anchoredPosition = new Vector2(-optionsOriginalPos.x, optionsOriginalPos.y);
                    optionsArea.sizeDelta = optionsOriginalSizeDelta;
                    optionsAppliedPos = new Vector2(-optionsOriginalPos.x, optionsOriginalPos.y);
                    break;
                case OptionsPosition.BelowQuestion:
                case OptionsPosition.BelowImage:
                    optionsArea.anchorMin = new Vector2(0.5f, 0f);
                    optionsArea.anchorMax = new Vector2(0.5f, 0f);
                    optionsArea.pivot = new Vector2(0.5f, 0f);
                    optionsArea.anchoredPosition = new Vector2(0f, 50f);
                    optionsArea.sizeDelta = new Vector2(w - 160f, h * 0.32f);
                    optionsAppliedPos = new Vector2(0f, 50f);
                    break;
            }
        }

        public override void ShowQuestionAnimated(System.Action onComplete)
        {
            currentSequence?.Kill();
            currentSequence = DOTween.Sequence();

            bool hasImage = currentQuestion.ShowImage && currentQuestion.QuestionImage != null;

            if (hasImage && imageArea != null)
            {
                imageArea.anchoredPosition = imageAppliedPos + imageShowStartOffset;
                imageCanvasGroup.alpha = 1f;
                currentSequence.Append(imageArea.DOAnchorPos(imageAppliedPos, animationDuration).SetEase(animationEase));
            }

            if (questionArea != null)
            {
                questionArea.anchoredPosition = questionOriginalPos + questionShowStartOffset;
                questionCanvasGroup.alpha = 0f;
                currentSequence.Join(questionCanvasGroup.DOFade(1f, animationDuration * 0.7f).SetEase(animationEase));
                currentSequence.Join(questionArea.DOAnchorPos(questionOriginalPos, animationDuration * 0.7f).SetEase(animationEase));
            }

            if (optionsArea != null)
            {
                optionsArea.anchoredPosition = optionsAppliedPos + optionsShowStartOffset;
                optionsCanvasGroup.alpha = 0f;
                currentSequence.Append(optionsCanvasGroup.DOFade(1f, animationDuration).SetEase(animationEase));
                currentSequence.Join(optionsArea.DOAnchorPos(optionsAppliedPos, animationDuration).SetEase(animationEase));
            }

            currentSequence.OnComplete(() => onComplete?.Invoke());
        }

        public override void HideQuestionAnimated(System.Action onComplete)
        {
            currentSequence?.Kill();
            currentSequence = DOTween.Sequence();

            if (optionsCanvasGroup != null)
            {
                optionsCanvasGroup.interactable = false;
                optionsCanvasGroup.blocksRaycasts = false;
                currentSequence.Append(optionsCanvasGroup.DOFade(0f, animationDuration * 0.4f).SetEase(animationEase));
                currentSequence.Join(optionsArea.DOAnchorPos(optionsAppliedPos + optionsShowStartOffset, animationDuration * 0.4f).SetEase(animationEase));
            }

            if (questionCanvasGroup != null)
            {
                currentSequence.Append(questionCanvasGroup.DOFade(0f, animationDuration * 0.4f).SetEase(animationEase));
                currentSequence.Join(questionArea.DOAnchorPos(questionOriginalPos + questionShowStartOffset, animationDuration * 0.4f).SetEase(animationEase));
            }

            if (imageCanvasGroup != null && currentQuestion != null && currentQuestion.ShowImage)
            {
                currentSequence.Append(imageCanvasGroup.DOFade(0f, animationDuration * 0.4f).SetEase(animationEase));
                currentSequence.Join(imageArea.DOAnchorPos(imageAppliedPos + imageShowStartOffset, animationDuration * 0.4f).SetEase(animationEase));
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
                currentSequence.Join(optionsArea.DOAnchorPos(optionsAppliedPos + optionsShowStartOffset, animationDuration * 0.4f).SetEase(animationEase));
            }

            if (imageCanvasGroup != null && currentQuestion != null && currentQuestion.ShowImage)
            {
                currentSequence.Append(imageCanvasGroup.DOFade(0f, animationDuration * 0.4f).SetEase(animationEase));
                currentSequence.Join(imageArea.DOAnchorPos(imageAppliedPos + imageShowStartOffset, animationDuration * 0.4f).SetEase(animationEase));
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

            if (attempt.AdjustImagePosition && imageArea != null)
            {
                imageArea.DOAnchorPos(attempt.AdjustedImagePosition, animationDuration).SetEase(animationEase);
                imageArea.DOScale(attempt.AdjustedImageSize, animationDuration).SetEase(animationEase);
            }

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
            if (imageArea == null || !imageArea.gameObject.activeSelf)
            {
                onComplete?.Invoke();
                return;
            }

            imageArea.anchoredPosition = imageAppliedPos + imageShowStartOffset;
            if (imageCanvasGroup != null)
                imageCanvasGroup.alpha = 1f;

            imageArea.DOAnchorPos(imageAppliedPos, animationDuration).SetEase(animationEase)
                .OnComplete(() => onComplete?.Invoke());
        }

        public override void HideImageAnimated(System.Action onComplete)
        {
            if (imageArea == null || !imageArea.gameObject.activeSelf)
            {
                onComplete?.Invoke();
                return;
            }

            imageArea.DOAnchorPos(imageAppliedPos + imageShowStartOffset, animationDuration * 0.5f).SetEase(animationEase)
                .OnComplete(() => onComplete?.Invoke());
        }

        public override void ResetLayout()
        {
            base.ResetLayout();

            if (imageArea != null)
                imageArea.anchoredPosition = imageOriginalPos;
            if (questionArea != null)
                questionArea.anchoredPosition = questionOriginalPos;
            if (optionsArea != null)
            {
                optionsArea.anchorMin = optionsOriginalAnchorMin;
                optionsArea.anchorMax = optionsOriginalAnchorMax;
                optionsArea.pivot = optionsOriginalPivot;
                optionsArea.anchoredPosition = optionsOriginalPos;
                optionsArea.sizeDelta = optionsOriginalSizeDelta;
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