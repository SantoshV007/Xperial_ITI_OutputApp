using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.UI;
using RewardSystem;

namespace DesignPatterns.Quiz
{
    public class QuizManager : MonoBehaviour
    {
        [Header("Quiz Data")]
        [SerializeField]
        private QuizData quizData;

        [SerializeField]
        private Transform layoutsParent;

        [SerializeField]
        private QuizLayoutBase[] availableLayouts;

        [Header("UI References")]
        [SerializeField]
        private QuizFeedbackPage correctFeedbackPage;

        [SerializeField]
        private QuizFeedbackPage incorrectFeedbackPage;

        [SerializeField]
        private ConfettiBurst confettiEffect;

        [SerializeField]
        private SpideySense spideySenseEffect;

        [Tooltip("How long the spider-sense effect stays visible on a wrong answer before fizzling out.")]
        [SerializeField]
        private float spideySenseDuration = 1.2f;

        [SerializeField]
        private CanvasGroup hintCanvasGroup;

        [SerializeField]
        private QuizTextElement hintText;

        [SerializeField]
        private Button submitButton;

        [SerializeField]
        private QuizTextElement submitButtonText;

        [SerializeField]
        private RectTransform submitButtonRect;

        [SerializeField]
        private CanvasGroup submitButtonCanvasGroup;

        [SerializeField]
        private float submitPopScale = 0.2f;

        [SerializeField]
        private float submitPopDuration = 0.35f;

        [SerializeField]
        private Ease submitPopInEase = Ease.OutBack;

        [SerializeField]
        private Ease submitPopOutEase = Ease.InBack;

        [SerializeField]
        private QuizTextElement questionCounterText;

        [SerializeField]
        private QuizTextElement attemptCounterText;

        [SerializeField]
        private GameObject scoreBoardPanel;

        [SerializeField]
        private QuizTextElement scoreTitleText;

        [SerializeField]
        private QuizTextElement scoreDetailText;

        [SerializeField]
        private Button restartButton;

        [SerializeField]
        private QuizTextElement liveScoreScoredText;

        [SerializeField]
        private QuizTextElement liveScoreTotalText;

        [SerializeField]
        private CanvasGroup liveScoreCanvasGroup;

        [Header("Live Score Board Animation")]
        [SerializeField]
        private RectTransform liveScoreRect;

        [SerializeField]
        private Vector2 liveScoreShowOffset = new Vector2(600f, 0f);

        [SerializeField]
        private float liveScoreShowDuration = 0.5f;

        [SerializeField]
        private Ease liveScoreShowEase = Ease.OutCubic;

        [SerializeField]
        private float liveScoreHideDuration = 0.4f;

        [SerializeField]
        private Ease liveScoreHideEase = Ease.InCubic;

        [SerializeField]
        private QuizBeadTracker beadTracker;

        [Header("Feedback FX")]
        [Tooltip("Physical camera shaken as a fallback (only visible for non-overlay canvases).")]
        [SerializeField]
        private Camera shakeCamera;

        [Tooltip("UI root shaken on a wrong answer. Recommended for overlay canvases so the whole quiz visibly shakes.")]
        [SerializeField]
        private RectTransform shakeUiTarget;

        [Tooltip("How long the wrong-answer shake lasts.")]
        [SerializeField]
        private float shakeDuration = 0.4f;

        [Tooltip("Delay before the wrong-answer shake starts.")]
        [SerializeField]
        private float shakeDelay = 0f;

        [Tooltip("How strong the wrong-answer shake is (world units for camera, local pixels for a UI target).")]
        [SerializeField]
        private float shakeStrength = 10f;

        [Tooltip("Shake vibration count (higher = faster/jitterier).")]
        [SerializeField]
        private int shakeVibrato = 18;

        [Header("VoiceOver")]
        [SerializeField]
        private AudioSource voiceOverSource;

        [Tooltip("If true, skips all voice over playback (question, options).")]
        [SerializeField]
        private bool skipVoiceOvers = false;

        [SerializeField]
        private Button skipVoiceOverButton;

        [Tooltip("Image shown on the toggle button when voice overs are skipped (ON).")]
        [SerializeField]
        private Image skipVoiceOverOnImage;

        [Tooltip("Image shown on the toggle button when voice overs play (OFF).")]
        [SerializeField]
        private Image skipVoiceOverOffImage;

        [Header("Settings")]
        [SerializeField]
        private float submitButtonDelay = 1.5f;

        [Header("Rewards")]
        [Tooltip("Reward system reference. If assigned, XP are awarded for correct answers when the next button is clicked.")]
        [SerializeField]
        private RewardSystemManager rewardSystem;

        [Tooltip("XP awarded for a correct quiz answer.")]
        [SerializeField]
        private int xpPerCorrectAnswer = 10;

        [Tooltip("Coins awarded for a correct quiz answer.")]
        [SerializeField]
        private int coinsPerCorrectAnswer = 10;

        private QuizLayoutBase currentLayout;
        private int currentQuestionIndex = -1;
        private int currentAttempt = 0;
        private MCQQuestionData currentQuestion;
        private QuizState state = QuizState.Idle;
        private List<UserAnswerData> userAnswers = new List<UserAnswerData>();
        private List<int> selectedOptionIndices = new List<int>();
        private List<QuizOptionButton> activeOptions = new List<QuizOptionButton>();
        private QuizAudioManager audioManager;
        private Sequence submitSequence;
        private int totalPossibleScore;
        private int currentScore;
        private bool beadAppearanceShown;
        private bool beadDisappearStarted;
        private Vector2 liveScoreOriginalPos;
        private Sequence liveScoreSequence;
        private Tween shakeTween;
        private Coroutine optionVoiceOverCoroutine;

        private void Awake()
        {
            audioManager = FindObjectOfType<QuizAudioManager>();

            for (int i = 0; i < availableLayouts.Length; i++)
                if (availableLayouts[i] != null)
                    availableLayouts[i].Initialize();

            if (liveScoreRect == null && liveScoreCanvasGroup != null)
                liveScoreRect = liveScoreCanvasGroup.GetComponent<RectTransform>();

            if (liveScoreRect != null)
                liveScoreOriginalPos = liveScoreRect.anchoredPosition;

            if (submitButtonRect == null && submitButton != null)
                submitButtonRect = submitButton.GetComponent<RectTransform>();

            if (submitButtonCanvasGroup == null && submitButton != null)
                submitButtonCanvasGroup = submitButton.GetComponent<CanvasGroup>();

            if (submitButtonCanvasGroup == null && submitButtonRect != null)
                submitButtonCanvasGroup = submitButtonRect.gameObject.AddComponent<CanvasGroup>();

            if (submitButton != null)
                submitButton.onClick.AddListener(OnSubmitClicked);

            if (restartButton != null)
                restartButton.onClick.AddListener(RestartQuiz);

            if (skipVoiceOverButton != null)
                skipVoiceOverButton.onClick.AddListener(ToggleSkipVoiceOvers);

            ApplySkipVoiceOverVisuals();

            if (hintCanvasGroup != null)
            {
                hintCanvasGroup.alpha = 0f;
                hintCanvasGroup.interactable = false;
                hintCanvasGroup.blocksRaycasts = false;
            }

            if (scoreBoardPanel != null)
                scoreBoardPanel.SetActive(false);
        }

        private void Start()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 120;

            if (quizData != null && quizData.Questions.Count > 0)
                StartQuiz();
        }

        public void StartQuiz()
        {
            if (quizData == null || quizData.Questions.Count == 0)
            {
                Debug.LogError("QuizData is empty or null!");
                return;
            }

            state = QuizState.Idle;
            currentQuestionIndex = -1;
            userAnswers.Clear();
            currentScore = 0;
            totalPossibleScore = quizData.Questions.Count;
            beadAppearanceShown = false;
            beadDisappearStarted = false;
            UpdateLiveScore();

            if (beadTracker != null)
                beadTracker.Initialize(quizData.Questions.Count);

            NextQuestion();
        }

        public void NextQuestion()
        {
            if (optionVoiceOverCoroutine != null)
            {
                StopCoroutine(optionVoiceOverCoroutine);
                optionVoiceOverCoroutine = null;
            }
            StopOngoingVoiceOvers();

            if (audioManager != null)
                audioManager.PlaySoundEffect("Transition");

            currentQuestionIndex++;

            if (currentQuestionIndex >= quizData.Questions.Count)
            {
                ShowScoreBoard();
                return;
            }

            currentQuestion = quizData.Questions[currentQuestionIndex];
            currentAttempt = 0;
            selectedOptionIndices.Clear();

            if (beadTracker != null)
                beadTracker.SetCurrent(currentQuestionIndex);

            ResetSubmitButton();

            userAnswers.Add(new UserAnswerData(currentQuestion));

            if (questionCounterText != null)
                questionCounterText.SetText($"Question {currentQuestionIndex + 1} / {quizData.Questions.Count}");

            SetupLayoutForQuestion(currentQuestion);
            StartCoroutine(ShowQuestionRoutine());
        }

        private void SetupLayoutForQuestion(MCQQuestionData question)
        {
            foreach (var layout in availableLayouts)
            {
                if (layout != null)
                    layout.ClearSpawnedOptions();
            }

            if (currentLayout != null)
            {
                currentLayout.gameObject.SetActive(false);
                currentLayout.ResetLayout();
            }

            LayoutType layoutType = question.LayoutType;
            QuizLayoutBase matchingLayout = null;

            foreach (var layout in availableLayouts)
            {
                if (layout is QuizLayoutDefault && layoutType == LayoutType.Default)
                    matchingLayout = layout;
                else if (layout is QuizLayoutImage &&
                         (layoutType == LayoutType.ImageLeft ||
                          layoutType == LayoutType.ImageRight ||
                          layoutType == LayoutType.ImageTop ||
                          layoutType == LayoutType.ImageBottom))
                    matchingLayout = layout;
            }

            if (matchingLayout == null && availableLayouts.Length > 0)
                matchingLayout = availableLayouts[0];

            currentLayout = matchingLayout;

            if (currentLayout != null)
            {
                currentLayout.gameObject.SetActive(true);
                currentLayout.SetupLayout(question);
            }

            if (currentLayout is QuizLayoutDefault defaultLayout)
                activeOptions = defaultLayout.GetSpawnedOptions();
            else if (currentLayout is QuizLayoutImage imageLayout)
                activeOptions = imageLayout.GetSpawnedOptions();
        }

        private IEnumerator ShowQuestionRoutine()
        {
            state = QuizState.ShowingQuestion;

            UpdateAttemptCounter();
            ShowLiveScoreAnimated();

            if (!skipVoiceOvers && currentQuestion.QuestionVoiceOver != null && voiceOverSource != null)
            {
                voiceOverSource.clip = currentQuestion.QuestionVoiceOver;
                voiceOverSource.Play();
            }

            if (currentLayout != null)
            {
                bool showImageFirst = currentQuestion.ShowImage;

                if (showImageFirst)
                {
                    currentLayout.ShowImageAnimated(null);
                    yield return new WaitForSeconds(0.3f);
                }

                bool animationComplete = false;
                currentLayout.ShowQuestionAnimated(() =>
                {
                    animationComplete = true;
                    state = QuizState.Answering;
                    optionVoiceOverCoroutine = StartCoroutine(PlayOptionVoiceOversAfterQuestion());
                });

                yield return new WaitUntil(() => animationComplete);
            }
        }

        private void ShowSubmitButtonAfterDelay()
        {
            if (!skipVoiceOvers && voiceOverSource != null && voiceOverSource.isPlaying)
            {
                StartCoroutine(WaitForVoiceOverThenEnableSubmit());
            }
            else
            {
                StartCoroutine(EnableSubmitAfterDelay(submitButtonDelay));
            }
        }

        private IEnumerator PlayOptionVoiceOversAfterQuestion()
        {
            if (skipVoiceOvers || currentQuestion == null)
            {
                ShowSubmitButtonAfterDelay();
                optionVoiceOverCoroutine = null;
                yield break;
            }

            bool hasOptionVO = false;
            if (currentQuestion != null)
            {
                foreach (var option in currentQuestion.Options)
                {
                    if (option.OptionVoiceOver != null)
                    {
                        hasOptionVO = true;
                        break;
                    }
                }
            }

            if (!hasOptionVO)
            {
                ShowSubmitButtonAfterDelay();
                optionVoiceOverCoroutine = null;
                yield break;
            }

            if (voiceOverSource != null)
                yield return new WaitWhile(() => voiceOverSource.isPlaying);
            yield return new WaitForSeconds(0.3f);

            EnableSubmitButton();

            foreach (var option in currentQuestion.Options)
            {
                if (skipVoiceOvers)
                    break;

                if (option.OptionVoiceOver == null || voiceOverSource == null)
                    continue;

                voiceOverSource.clip = option.OptionVoiceOver;
                voiceOverSource.Play();
                yield return new WaitWhile(() => voiceOverSource.isPlaying && !skipVoiceOvers);
                yield return new WaitForSeconds(0.2f);
            }

            optionVoiceOverCoroutine = null;
        }

        private IEnumerator WaitForVoiceOverThenEnableSubmit()
        {
            yield return new WaitWhile(() => voiceOverSource != null && voiceOverSource.isPlaying);
            yield return new WaitForSeconds(0.5f);
            EnableSubmitButton();
        }

        private IEnumerator EnableSubmitAfterDelay(float delay)
        {
            yield return new WaitForSeconds(delay);
            EnableSubmitButton();
        }

        private void EnableSubmitButton()
        {
            if (submitButton != null && state == QuizState.Answering)
            {
                submitButton.interactable = false;
                ShowSubmitButtonAnimated();
                EnableOptions(true);

                if (!beadAppearanceShown && beadTracker != null)
                {
                    beadAppearanceShown = true;
                    beadTracker.AnimateAppearance();
                }
            }
        }

        private void ShowSubmitButtonAnimated()
        {
            if (submitButtonRect == null)
            {
                if (submitButton != null)
                    submitButton.gameObject.SetActive(true);
                return;
            }

            submitSequence?.Kill();
            submitButton.gameObject.SetActive(true);

            if (submitButtonCanvasGroup != null)
                submitButtonCanvasGroup.alpha = 1f;

            submitButtonRect.localScale = Vector3.one * submitPopScale;

            submitSequence = DOTween.Sequence();
            submitSequence.Join(submitButtonRect.DOScale(Vector3.one, submitPopDuration).SetEase(submitPopInEase));
        }

        private void HideSubmitButton()
        {
            if (submitButtonRect == null)
            {
                if (submitButton != null)
                    submitButton.gameObject.SetActive(false);
                return;
            }

            submitSequence?.Kill();
            submitSequence = DOTween.Sequence();
            submitSequence.Join(submitButtonRect.DOScale(Vector3.one * submitPopScale, submitPopDuration * 0.6f).SetEase(submitPopOutEase));
            submitSequence.OnComplete(() =>
            {
                if (submitButton != null)
                    submitButton.gameObject.SetActive(false);
            });
        }

        private void ResetSubmitButton()
        {
            submitSequence?.Kill();

            if (submitButtonRect != null)
                submitButtonRect.localScale = Vector3.one;

            if (submitButtonCanvasGroup != null)
                submitButtonCanvasGroup.alpha = 1f;
        }

        public void OnOptionToggled(int optionIndex, bool isSelected)
        {
            if (state != QuizState.Answering)
                return;

            if (audioManager != null)
                audioManager.PlaySoundEffect("OptionToggle");

            if (currentQuestion.SelectionType == SelectionType.Single)
            {
                if (isSelected)
                {
                    selectedOptionIndices.Clear();
                    selectedOptionIndices.Add(optionIndex);

                    foreach (var opt in activeOptions)
                        opt.SetSelected(opt.Index == optionIndex);
                }
                else
                {
                    selectedOptionIndices.Clear();

                    foreach (var opt in activeOptions)
                        opt.SetSelected(false);
                }
            }
            else
            {
                if (isSelected && !selectedOptionIndices.Contains(optionIndex))
                    selectedOptionIndices.Add(optionIndex);
                else if (!isSelected)
                    selectedOptionIndices.Remove(optionIndex);
            }

            if (submitButton != null)
                submitButton.interactable = selectedOptionIndices.Count > 0;

            if (currentLayout != null)
                currentLayout.ApplyOptionSizeFeedback(selectedOptionIndices);
        }

        private void OnSubmitClicked()
        {
            if (state != QuizState.Answering || selectedOptionIndices.Count == 0)
                return;

            if (optionVoiceOverCoroutine != null)
            {
                StopCoroutine(optionVoiceOverCoroutine);
                optionVoiceOverCoroutine = null;
            }
            StopOngoingVoiceOvers();

            if (audioManager != null)
                audioManager.PlaySoundEffect("Submit");

            state = QuizState.ShowingHint;
            EnableOptions(false);

            HideSubmitButton();

            CheckAnswer();
        }

        private void CheckAnswer()
        {
            var answer = userAnswers[currentQuestionIndex];
            answer.selectedOptionIndices = new List<int>(selectedOptionIndices);
            answer.attemptsUsed = currentAttempt + 1;

            bool allCorrect = true;
            bool anyCorrect = false;

            foreach (int idx in selectedOptionIndices)
            {
                if (idx < currentQuestion.Options.Count && currentQuestion.Options[idx].IsCorrect)
                    anyCorrect = true;
                else
                    allCorrect = false;
            }

            foreach (int idx in answer.correctOptionIndices)
            {
                if (!selectedOptionIndices.Contains(idx))
                {
                    allCorrect = false;
                    break;
                }
            }

            if (allCorrect && selectedOptionIndices.Count == answer.correctOptionIndices.Count)
            {
                answer.result = AnswerResult.Correct;
                answer.isCorrect = true;
                OnAnswerCorrect();
            }
            else if (anyCorrect && currentQuestion.SelectionType == SelectionType.Multiple)
            {
                answer.result = AnswerResult.PartialCorrect;
                answer.isCorrect = false;
                OnAnswerIncorrect();
            }
            else
            {
                answer.result = AnswerResult.Incorrect;
                answer.isCorrect = false;
                OnAnswerIncorrect();
            }
        }

        private void OnAnswerCorrect()
        {
            if (currentQuestion.ShowFeedbackPage && correctFeedbackPage != null)
            {
                HideQuestionAndShowFeedback(true);
            }
            else
            {
                StartCoroutine(AutoAdvanceAfterDelay());
            }
        }

        private void OnAnswerIncorrect()
        {
            ShakeCamera();
            PlaySpideySense();

            currentAttempt++;

            if (currentAttempt < currentQuestion.MaxAttempts)
            {
                ShowHintForAttempt(currentAttempt - 1);
            }
            else
            {
                if (currentQuestion.ShowFeedbackPage && incorrectFeedbackPage != null)
                {
                    HideQuestionAndShowFeedback(false);
                }
                else
                {
                    StartCoroutine(AutoAdvanceAfterDelay());
                }
            }
        }

        private void ShowHintForAttempt(int attemptIndex)
        {
            UpdateAttemptCounter();

            if (currentLayout != null)
            {
                currentLayout.ShowHintAnimated(attemptIndex, () =>
                {
                    state = QuizState.Answering;
                    ShowSubmitButtonAfterDelay();
                });
            }
            else
            {
                state = QuizState.Answering;
                ShowSubmitButtonAfterDelay();
            }
        }

        private void HideQuestionAndShowFeedback(bool isCorrect)
        {
            HideLiveScoreAnimated();

            if (hintCanvasGroup != null)
            {
                hintCanvasGroup.alpha = 0f;
                hintCanvasGroup.interactable = false;
                hintCanvasGroup.blocksRaycasts = false;
            }

            if (currentLayout != null)
            {
                currentLayout.HideOptionsAnimated(() => ShowFeedbackPage(isCorrect));
            }
            else
            {
                ShowFeedbackPage(isCorrect);
            }
        }

        private void ShowFeedbackPage(bool isCorrect)
        {
            QuizFeedbackPage page = isCorrect ? correctFeedbackPage : incorrectFeedbackPage;
            QuizFeedbackPage other = isCorrect ? incorrectFeedbackPage : correctFeedbackPage;

            if (page != null && currentQuestion.Feedback != null)
            {
                if (other != null)
                    other.Hide(false, null);

                if (isCorrect)
                    PlayCorrectConfetti();

                if (audioManager != null)
                    audioManager.PlaySoundEffect(isCorrect ? "Correct" : "Incorrect");

                AnswerResult result = isCorrect ? AnswerResult.Correct : AnswerResult.Incorrect;
                page.Show(currentQuestion.Feedback, result, OnFeedbackNext, OnFeedbackPageShown, skipVoiceOvers);

                if (isCorrect)
                    PlayRewardAlongsideFeedback();
            }
            else
            {
                StartCoroutine(AutoAdvanceAfterDelay());
            }
        }

        private void PlayCorrectConfetti()
        {
            if (confettiEffect == null)
                return;

            confettiEffect.gameObject.SetActive(true);
            confettiEffect.Play();
        }

        private void PlaySpideySense()
        {
            if (spideySenseEffect == null)
                return;

            spideySenseEffect.gameObject.SetActive(true);
            spideySenseEffect.PlayForDuration(spideySenseDuration);
        }

        private void ShakeCamera()
        {
            shakeTween?.Kill();

            if (shakeUiTarget != null)
            {
                shakeTween = shakeUiTarget
                    .DOShakeAnchorPos(shakeDuration, shakeStrength, shakeVibrato, 90f, false, true)
                    .SetDelay(shakeDelay)
                    .OnComplete(() => shakeTween = null);
                return;
            }

            if (shakeCamera == null)
                shakeCamera = Camera.main;
            if (shakeCamera == null)
                return;

            shakeTween = shakeCamera.transform
                .DOShakePosition(shakeDuration, shakeStrength, shakeVibrato, 90f, false, true)
                .SetDelay(shakeDelay)
                .OnComplete(() => shakeTween = null);
        }

        private void OnFeedbackPageShown()
        {
            if (currentQuestionIndex < 0 || currentQuestionIndex >= userAnswers.Count)
                return;

            UserAnswerData answer = userAnswers[currentQuestionIndex];

            if (beadTracker != null)
                beadTracker.MarkResult(currentQuestionIndex, answer.isCorrect);
        }

        private void OnFeedbackNext()
        {
            UpdateLiveScore();

            if (currentQuestionIndex == quizData.Questions.Count - 1 && beadTracker != null && !beadDisappearStarted)
            {
                beadDisappearStarted = true;
                beadTracker.AnimateDisappear();
            }

            if (rewardSystem != null)
                rewardSystem.SetPopSoundEnabled(true);

            AdvanceToNextQuestionAnimated();
        }

        private bool ShouldPlayReward()
        {
            if (rewardSystem == null || xpPerCorrectAnswer <= 0)
                return false;

            if (currentQuestionIndex < 0 || currentQuestionIndex >= userAnswers.Count)
                return false;

            return userAnswers[currentQuestionIndex].isCorrect;
        }

        private void PlayRewardAlongsideFeedback()
        {
            if (!ShouldPlayReward())
                return;

            rewardSystem.SetPopSoundEnabled(false);
            rewardSystem.AwardReward(RewardType.XP, xpPerCorrectAnswer, null);
            rewardSystem.AwardReward(RewardType.Coins, coinsPerCorrectAnswer, null);
        }

        private void AdvanceToNextQuestionAnimated()
        {
            if (currentLayout != null)
            {
                currentLayout.HideQuestionAnimated(NextQuestion);
            }
            else
            {
                NextQuestion();
            }
        }

        private IEnumerator HideQuizAreasAndPlayReward(System.Action afterReward)
        {
            bool layoutHidden = true;
            if (currentLayout != null)
            {
                layoutHidden = false;
                currentLayout.HideQuestionAnimated(() => layoutHidden = true);
            }

            bool liveScoreHidden = true;
            if (liveScoreRect != null)
            {
                liveScoreHidden = false;
                HideLiveScoreAnimated(() => liveScoreHidden = true);
            }

            if (scoreBoardPanel != null)
                scoreBoardPanel.SetActive(false);

            while (!layoutHidden || !liveScoreHidden)
                yield return null;

            if (liveScoreRect != null)
                liveScoreRect.gameObject.SetActive(false);

            rewardSystem.AwardReward(RewardType.XP, xpPerCorrectAnswer, afterReward);
        }

        private void ContinueAfterQuizReward()
        {
            if (liveScoreRect != null)
                liveScoreRect.gameObject.SetActive(true);

            NextQuestion();
        }

        private void FinalizeCurrentQuestionResult()
        {
            if (currentQuestionIndex < 0 || currentQuestionIndex >= userAnswers.Count)
                return;

            UserAnswerData answer = userAnswers[currentQuestionIndex];

            if (beadTracker != null)
                beadTracker.MarkResult(currentQuestionIndex, answer.isCorrect);

            UpdateLiveScore();
        }

        private void UpdateLiveScore()
        {
            int scored = 0;
            for (int i = 0; i < userAnswers.Count; i++)
            {
                if (userAnswers[i].isCorrect)
                    scored++;
            }

            currentScore = scored;

            if (liveScoreScoredText == null || liveScoreTotalText == null)
                return;

            if (liveScoreCanvasGroup != null)
                liveScoreScoredText.SetFadeSource(liveScoreCanvasGroup);
            liveScoreScoredText.SetText($"{currentScore}");

            if (liveScoreCanvasGroup != null)
                liveScoreTotalText.SetFadeSource(liveScoreCanvasGroup);
            liveScoreTotalText.SetText($"{totalPossibleScore}");
        }

        private void ShowLiveScoreAnimated()
        {
            if (liveScoreRect == null)
                return;

            liveScoreSequence?.Kill();
            liveScoreRect.anchoredPosition = liveScoreOriginalPos + liveScoreShowOffset;

            if (liveScoreCanvasGroup != null)
                liveScoreCanvasGroup.alpha = 0f;

            liveScoreSequence = DOTween.Sequence();

            if (liveScoreCanvasGroup != null)
                liveScoreSequence.Join(liveScoreCanvasGroup.DOFade(1f, liveScoreShowDuration).SetEase(liveScoreShowEase));
            liveScoreSequence.Join(liveScoreRect.DOAnchorPos(liveScoreOriginalPos, liveScoreShowDuration).SetEase(liveScoreShowEase));
        }

        private void HideLiveScoreAnimated(System.Action onComplete = null)
        {
            if (liveScoreRect == null)
            {
                onComplete?.Invoke();
                return;
            }

            liveScoreSequence?.Kill();
            liveScoreSequence = DOTween.Sequence();

            if (liveScoreCanvasGroup != null)
            {
                liveScoreCanvasGroup.interactable = false;
                liveScoreCanvasGroup.blocksRaycasts = false;
                liveScoreSequence.Join(liveScoreCanvasGroup.DOFade(0f, liveScoreHideDuration).SetEase(liveScoreHideEase));
            }

            liveScoreSequence.Join(liveScoreRect.DOAnchorPos(liveScoreOriginalPos + liveScoreShowOffset, liveScoreHideDuration).SetEase(liveScoreHideEase));
            liveScoreSequence.OnComplete(() => onComplete?.Invoke());
        }

        private IEnumerator AutoAdvanceAfterDelay()
        {
            yield return new WaitForSeconds(2f);
            FinalizeCurrentQuestionResult();
            NextQuestion();
        }

        public void ShowHintText(string text)
        {
            if (hintText != null)
            {
                hintText.SetFadeSource(hintCanvasGroup);
                hintText.SetText(text);
            }

            if (hintCanvasGroup != null)
            {
                hintCanvasGroup.alpha = 0f;
                hintCanvasGroup.DOFade(1f, 0.4f).SetEase(Ease.OutCubic);
            }
        }

        private void EnableOptions(bool enabled)
        {
            foreach (var opt in activeOptions)
                opt.SetInteractable(enabled);

            if (currentLayout != null)
                currentLayout.SetOptionsInteractive(enabled);
        }

        private void UpdateAttemptCounter()
        {
            if (attemptCounterText != null)
            {
                attemptCounterText.SetText($"Attempts: {currentAttempt + 1} / {currentQuestion?.MaxAttempts ?? 1}");
            }
        }

        private void ShowScoreBoard()
        {
            state = QuizState.ScoreBoard;
            HideLiveScoreAnimated();

            if (beadTracker != null && !beadDisappearStarted)
                beadTracker.AnimateDisappear();

            if (!quizData.ShowScoreBoard)
            {
                if (audioManager != null)
                    audioManager.PlaySoundEffect("QuizComplete");
                return;
            }

            QuizScoreBoard quizScoreBoard = null;
            if (scoreBoardPanel != null)
            {
                quizScoreBoard = scoreBoardPanel.GetComponent<QuizScoreBoard>();
            }
            if (quizScoreBoard == null)
            {
                quizScoreBoard = FindObjectOfType<QuizScoreBoard>();
            }

            if (quizScoreBoard != null)
            {
                int correctCount = 0;
                int totalQuestions = userAnswers.Count;
                foreach (var answer in userAnswers)
                {
                    if (answer.isCorrect)
                        correctCount++;
                }

                string[] questionResults = new string[totalQuestions];
                int[] attemptsUsed = new int[totalQuestions];

                for (int i = 0; i < totalQuestions; i++)
                {
                    questionResults[i] = userAnswers[i].isCorrect ? "1" : "0";
                    attemptsUsed[i] = userAnswers[i].attemptsUsed;
                }

                quizScoreBoard.Show(quizData.QuizTitle, correctCount, totalQuestions, questionResults, attemptsUsed);

                if (rewardSystem != null)
                {
                    UserRatingSystem.UserRatingPageController ratingPage = null;
                    if (scoreBoardPanel != null)
                        ratingPage = scoreBoardPanel.GetComponentInChildren<UserRatingSystem.UserRatingPageController>(true);
                    if (ratingPage == null)
                        ratingPage = FindObjectOfType<UserRatingSystem.UserRatingPageController>();

                    if (ratingPage != null)
                        rewardSystem.HideAllTotalAreas();
                }

                if (audioManager != null)
                    audioManager.PlaySoundEffect("QuizComplete");

                return;
            }

            if (scoreBoardPanel != null)
            {
                scoreBoardPanel.SetActive(true);

                CanvasGroup scoreCG = scoreBoardPanel.GetComponent<CanvasGroup>();
                if (scoreCG == null)
                    scoreCG = scoreBoardPanel.AddComponent<CanvasGroup>();

                int correctCount = 0;
                int totalQuestions = userAnswers.Count;
                foreach (var answer in userAnswers)
                {
                    if (answer.isCorrect)
                        correctCount++;
                }

                if (scoreTitleText != null)
                {
                    scoreTitleText.SetFadeSource(scoreCG);
                    scoreTitleText.SetText($"{quizData.QuizTitle} - Complete!");
                }

                if (scoreDetailText != null)
                {
                    string details = $"Score: {correctCount} / {totalQuestions}\n\n";
                    for (int i = 0; i < userAnswers.Count; i++)
                    {
                        string status = userAnswers[i].isCorrect ? "1" : "0";
                        details += $"Q{i + 1}: {status} ({userAnswers[i].attemptsUsed} attempt(s))\n";
                    }
                    scoreDetailText.SetFadeSource(scoreCG);
                    scoreDetailText.SetText(details);
                }

                if (audioManager != null)
                    audioManager.PlaySoundEffect("QuizComplete");

                scoreCG.alpha = 0f;
                scoreCG.DOFade(1f, 0.5f).SetEase(Ease.OutCubic);
            }
        }

        public void ToggleSkipVoiceOvers()
        {
            skipVoiceOvers = !skipVoiceOvers;
            ApplySkipVoiceOverVisuals();

            if (skipVoiceOvers)
                StopOngoingVoiceOvers();
        }

        private void StopOngoingVoiceOvers()
        {
            if (voiceOverSource != null)
                voiceOverSource.Stop();

            if (audioManager != null)
                audioManager.StopVoiceOver();
        }

        private void ApplySkipVoiceOverVisuals()
        {
            if (skipVoiceOverOnImage != null)
                skipVoiceOverOnImage.enabled = skipVoiceOvers;

            if (skipVoiceOverOffImage != null)
                skipVoiceOverOffImage.enabled = !skipVoiceOvers;
        }

        public void RestartQuiz()
        {
            if (optionVoiceOverCoroutine != null)
            {
                StopCoroutine(optionVoiceOverCoroutine);
                optionVoiceOverCoroutine = null;
            }
            StopOngoingVoiceOvers();

            if (audioManager != null)
                audioManager.PlaySoundEffect("Click");

            ResetSubmitButton();

            QuizScoreBoard quizScoreBoard = null;
            if (scoreBoardPanel != null)
                quizScoreBoard = scoreBoardPanel.GetComponent<QuizScoreBoard>();
            if (quizScoreBoard == null)
                quizScoreBoard = FindObjectOfType<QuizScoreBoard>();

            if (quizScoreBoard != null)
                quizScoreBoard.Hide();

            if (scoreBoardPanel != null)
                scoreBoardPanel.SetActive(false);

            if (correctFeedbackPage != null)
                correctFeedbackPage.Hide();

            if (incorrectFeedbackPage != null)
                incorrectFeedbackPage.Hide();

            if (hintCanvasGroup != null)
            {
                hintCanvasGroup.alpha = 0f;
                if (hintText != null)
                    hintText.SetText("");
            }

            StartQuiz();
        }
    }
}