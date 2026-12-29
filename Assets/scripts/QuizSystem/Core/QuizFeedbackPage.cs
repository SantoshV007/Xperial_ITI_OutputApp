using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

namespace DesignPatterns.Quiz
{
    public class QuizFeedbackPage : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup feedbackCanvasGroup;

        [SerializeField]
        private QuizTextElement titleText;

        [SerializeField]
        private QuizTextElement descriptionText;

        [SerializeField]
        private Image feedbackImage;

        [SerializeField]
        private Button nextButton;

        [SerializeField]
        private QuizTextElement nextButtonText;

        [SerializeField]
        private float showDuration = 0.5f;

        [SerializeField]
        private Ease showEase = Ease.OutCubic;

        [SerializeField]
        private Vector3 showScale = Vector3.one;

        [SerializeField]
        private Vector3 hiddenScale = new Vector3(0.8f, 0.8f, 0.8f);

        [SerializeField]
        private float nextButtonPopInDuration = 0.35f;

        [SerializeField]
        private float nextButtonPopOutDuration = 0.25f;

        [SerializeField]
        private Ease nextButtonPopInEase = Ease.OutBack;

        [SerializeField]
        private Ease nextButtonPopOutEase = Ease.InBack;

        [SerializeField]
        private float nextButtonHiddenScale = 0.5f;

        [SerializeField]
        private float postVoiceOverDelay = 0.3f;

        private System.Action onNextCallback;
        private Sequence currentSequence;
        private Sequence nextButtonSequence;
        private Coroutine nextButtonDelayRoutine;
        private RectTransform nextButtonRect;
        private CanvasGroup nextButtonCanvasGroup;
        private bool nextButtonShown;

        private void Awake()
        {
            if (feedbackCanvasGroup == null)
                feedbackCanvasGroup = GetComponent<CanvasGroup>();

            if (nextButton != null)
            {
                nextButton.onClick.AddListener(OnNextClicked);

                nextButtonRect = nextButton.GetComponent<RectTransform>();
                if (nextButtonRect == null)
                    nextButtonRect = nextButton.transform as RectTransform;

                nextButtonCanvasGroup = nextButton.GetComponent<CanvasGroup>();
                if (nextButtonCanvasGroup == null)
                    nextButtonCanvasGroup = nextButton.gameObject.AddComponent<CanvasGroup>();

                if (nextButtonText != null && nextButtonCanvasGroup != null)
                    nextButtonText.SetFadeSource(nextButtonCanvasGroup);

                SetNextButtonHiddenImmediate();
                nextButton.gameObject.SetActive(false);
            }

            gameObject.SetActive(false);
        }

        public void Show(QuizFeedbackData feedbackData, AnswerResult result, System.Action onNext, System.Action onShown = null, bool skipVoiceOver = false)
        {
            onNextCallback = onNext;

            bool isCorrect = result == AnswerResult.Correct;

            if (titleText != null)
            {
                titleText.SetFadeSource(feedbackCanvasGroup);
                titleText.SetText(isCorrect ? feedbackData.TitleCorrect : feedbackData.TitleIncorrect);
            }

            if (descriptionText != null)
            {
                descriptionText.SetFadeSource(feedbackCanvasGroup);
                descriptionText.SetText(isCorrect ? feedbackData.DescriptionCorrect : feedbackData.DescriptionIncorrect);
            }

            if (feedbackImage != null)
                feedbackImage.sprite = isCorrect ? feedbackData.CorrectImage : feedbackData.IncorrectImage;

            gameObject.SetActive(true);

            if (nextButton != null)
            {
                nextButtonSequence?.Kill();
                StopNextButtonRoutine();
                nextButton.gameObject.SetActive(true);
                SetNextButtonHiddenImmediate();
                nextButtonShown = false;
            }

            if (feedbackCanvasGroup != null)
            {
                feedbackCanvasGroup.alpha = 0f;
                feedbackCanvasGroup.interactable = true;
                feedbackCanvasGroup.blocksRaycasts = true;

                transform.localScale = hiddenScale;

                currentSequence?.Kill();
                currentSequence = DOTween.Sequence();
                currentSequence.Append(transform.DOScale(showScale, showDuration).SetEase(showEase));
                currentSequence.Join(feedbackCanvasGroup.DOFade(1f, showDuration).SetEase(showEase));
                currentSequence.OnComplete(() => onShown?.Invoke());
            }

            QuizAudioManager audioManager = FindObjectOfType<QuizAudioManager>();
            AudioClip clip = null;
            if (!skipVoiceOver && audioManager != null)
            {
                clip = isCorrect ? feedbackData.CorrectVoiceOver : feedbackData.IncorrectVoiceOver;
                if (clip != null)
                    audioManager.PlayVoiceOver(clip);
            }

            nextButtonDelayRoutine = StartCoroutine(DelayNextButtonRoutine(clip, audioManager, skipVoiceOver));
        }

        public void Hide()
        {
            Hide(true, null);
        }

        public void Hide(System.Action onHidden)
        {
            Hide(true, onHidden);
        }

        public void Hide(bool animateSharedButton, System.Action onHidden)
        {
            currentSequence?.Kill();
            nextButtonSequence?.Kill();
            StopNextButtonRoutine();

            if (feedbackCanvasGroup != null)
            {
                feedbackCanvasGroup.interactable = false;
                feedbackCanvasGroup.blocksRaycasts = false;
            }

            currentSequence = DOTween.Sequence();

            if (animateSharedButton && nextButtonRect != null && nextButtonCanvasGroup != null && nextButtonShown)
            {
                currentSequence.Append(nextButtonRect.DOScale(Vector3.one * nextButtonHiddenScale, nextButtonPopOutDuration).SetEase(nextButtonPopOutEase));
                currentSequence.Join(nextButtonCanvasGroup.DOFade(0f, nextButtonPopOutDuration).SetEase(nextButtonPopOutEase));
                nextButtonShown = false;
            }

            if (feedbackCanvasGroup != null)
            {
                currentSequence.Append(transform.DOScale(hiddenScale, showDuration).SetEase(showEase));
                currentSequence.Join(feedbackCanvasGroup.DOFade(0f, showDuration).SetEase(showEase));
            }

            currentSequence.OnComplete(() =>
            {
                if (animateSharedButton && nextButton != null)
                    nextButton.gameObject.SetActive(false);
                gameObject.SetActive(false);
                onHidden?.Invoke();
            });
        }

        private IEnumerator DelayNextButtonRoutine(AudioClip clip, QuizAudioManager audioManager, bool skipVoiceOver)
        {
            if (!skipVoiceOver && clip != null && audioManager != null)
            {
                yield return new WaitWhile(() => audioManager != null && audioManager.IsVoiceOverPlaying());
                yield return new WaitForSeconds(postVoiceOverDelay);
            }
            else
            {
                yield return new WaitForSeconds(showDuration);
            }

            if (nextButton != null && gameObject.activeInHierarchy)
                ShowNextButton();
        }

        private void ShowNextButton()
        {
            if (nextButton == null || nextButtonRect == null)
                return;

            nextButtonShown = true;
            nextButton.gameObject.SetActive(true);

            nextButtonSequence?.Kill();
            nextButtonSequence = DOTween.Sequence();
            nextButtonSequence.Join(nextButtonRect.DOScale(Vector3.one, nextButtonPopInDuration).SetEase(nextButtonPopInEase));
            if (nextButtonCanvasGroup != null)
                nextButtonSequence.Join(nextButtonCanvasGroup.DOFade(1f, nextButtonPopInDuration).SetEase(nextButtonPopInEase));
        }

        private void SetNextButtonHiddenImmediate()
        {
            if (nextButtonRect != null)
                nextButtonRect.localScale = Vector3.one * nextButtonHiddenScale;
            if (nextButtonCanvasGroup != null)
                nextButtonCanvasGroup.alpha = 0f;
        }

        private void StopNextButtonRoutine()
        {
            if (nextButtonDelayRoutine != null)
            {
                StopCoroutine(nextButtonDelayRoutine);
                nextButtonDelayRoutine = null;
            }
        }

        private void OnNextClicked()
        {
            if (!gameObject.activeInHierarchy)
                return;

            QuizAudioManager audioManager = FindObjectOfType<QuizAudioManager>();
            if (audioManager != null)
                audioManager.PlaySoundEffect("Click");

            var cb = onNextCallback;
            Hide(() => cb?.Invoke());
        }

        private void OnDestroy()
        {
            currentSequence?.Kill();
            nextButtonSequence?.Kill();
            StopNextButtonRoutine();
        }
    }
}
