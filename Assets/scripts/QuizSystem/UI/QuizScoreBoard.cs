using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DesignPatterns.Quiz
{
    public class QuizScoreBoard : MonoBehaviour
    {
        [SerializeField]
        private CanvasGroup scoreBoardCanvasGroup;

        [Header("Text Components")]
        [SerializeField]
        private TextMeshProUGUI titleText;

        [SerializeField]
        private TextMeshProUGUI scoreText;

        [SerializeField]
        private TextMeshProUGUI detailsText;

        [SerializeField]
        private TextMeshProUGUI totalScoreText;

        [SerializeField]
        private TextMeshProUGUI maxPossibleScoreText;

        [SerializeField]
        private TextMeshProUGUI dateText;

        [Header("Scroll View & Rows")]
        [SerializeField]
        private ScrollRect scoreScrollRect;

        [SerializeField]
        private RectTransform scoreContent;

        [SerializeField]
        private GameObject questionAnswerDisplayRowPrefab;

        [SerializeField]
        private Scrollbar verticalScrollbar;

        [SerializeField]
        private CanvasGroup scrollbarCanvasGroup;

        [Header("Spacing Options")]
        [SerializeField]
        private float rowSpacing = 10f;

        [SerializeField]
        private float topPadding = 10f;

        [SerializeField]
        private float bottomPadding = 10f;

        [SerializeField]
        private float leftPadding = 0f;

        [SerializeField]
        private float rightPadding = 0f;

        [Header("Scrollbar Auto-Hide Settings")]
        [SerializeField]
        private float scrollbarFadeDelay = 2f;

        [SerializeField]
        private float scrollbarFadeDuration = 0.5f;

        [Header("Buttons")]
        [SerializeField]
        private Button restartButton;

        [SerializeField]
        private Button quitButton;

        [Tooltip("Lets the user skip/leave the score board and load the MaybeLater scene.")]
        [SerializeField]
        private Button maybeLaterButton;

        [Tooltip("Name of the scene to load when MaybeLater is clicked. Leave empty to ignore the click.")]
        [SerializeField]
        private string maybeLaterSceneName = "";

        [SerializeField]
        private RectTransform restartButtonRect;

        [SerializeField]
        private CanvasGroup restartButtonCanvasGroup;

        [SerializeField]
        private RectTransform quitButtonRect;

        [SerializeField]
        private CanvasGroup quitButtonCanvasGroup;

        [SerializeField]
        private RectTransform maybeLaterButtonRect;

        [SerializeField]
        private CanvasGroup maybeLaterButtonCanvasGroup;

        [Header("Rating")]
        [SerializeField]
        private Button rateButton;

        [SerializeField]
        private UserRatingSystem.UserRatingPageController ratingPageController;

        [Header("Animations")]
        [SerializeField]
        private float buttonPopScale = 0.2f;

        [SerializeField]
        private float buttonPopDuration = 0.35f;

        [SerializeField]
        private Ease buttonPopInEase = Ease.OutBack;

        [SerializeField]
        private float showDuration = 0.5f;

        [SerializeField]
        private Ease showEase = Ease.OutCubic;

        [Header("Score Ring Animation")]
        [SerializeField]
        private Image scoreRingImage;

        [SerializeField]
        private float ringFillDuration = 1.2f;

        [SerializeField]
        private Ease ringFillEase = Ease.OutCubic;

        [Header("Element Reveal Animation")]
        [SerializeField]
        private ScoreBoardElement[] scoreElements = new ScoreBoardElement[0];

        [SerializeField]
        private float elementStagger = 0.08f;

        [SerializeField]
        private Ease elementEase = Ease.OutBack;

        [SerializeField]
        private float elementHideDuration = 0.3f;

        [SerializeField]
        private Ease elementHideEase = Ease.InBack;

        [Header("Score Row Reveal Animation")]
        [SerializeField]
        private bool animateRows = true;

        [SerializeField]
        private float rowShowDuration = 0.4f;

        [SerializeField]
        private float rowStagger = 0.04f;

        [SerializeField]
        private Ease rowShowEase = Ease.OutBack;

        [SerializeField]
        private float rowHideDuration = 0.25f;

        [SerializeField]
        private Ease rowHideEase = Ease.InBack;

        [Header("Score Count Up")]
        [SerializeField]
        private float scoreCountDuration = 1.2f;

        [SerializeField]
        private Ease scoreCountEase = Ease.OutQuad;

        private Coroutine scrollbarFadeCoroutine;
        private Coroutine scrollTopCoroutine;
        private Tweener scrollbarFadeTweener;
        private bool intentionallyHidden = true;
        private Sequence elementSequence;
        private Tweener scoreCountTweener;
        private int lastTotalQuestions;
        private readonly List<RectTransform> scoreRowTargets = new List<RectTransform>();
        private Dictionary<RectTransform, ElementOrigin> elementOrigins = new Dictionary<RectTransform, ElementOrigin>();

        private void Awake()
        {
            CaptureElementOrigins();

            if (scoreBoardCanvasGroup == null)
                scoreBoardCanvasGroup = GetComponent<CanvasGroup>();

            if (restartButtonRect == null && restartButton != null)
                restartButtonRect = restartButton.GetComponent<RectTransform>();

            if (restartButtonCanvasGroup == null && restartButton != null)
                restartButtonCanvasGroup = restartButton.GetComponent<CanvasGroup>();

            if (restartButtonCanvasGroup == null && restartButtonRect != null)
                restartButtonCanvasGroup = restartButtonRect.gameObject.AddComponent<CanvasGroup>();

            if (quitButtonRect == null && quitButton != null)
                quitButtonRect = quitButton.GetComponent<RectTransform>();

            if (quitButtonCanvasGroup == null && quitButton != null)
                quitButtonCanvasGroup = quitButton.GetComponent<CanvasGroup>();

            if (quitButtonCanvasGroup == null && quitButtonRect != null)
                quitButtonCanvasGroup = quitButtonRect.gameObject.AddComponent<CanvasGroup>();

            if (restartButton != null)
                restartButton.onClick.AddListener(OnRestartClicked);

            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitClicked);

            if (maybeLaterButtonRect == null && maybeLaterButton != null)
                maybeLaterButtonRect = maybeLaterButton.GetComponent<RectTransform>();

            if (maybeLaterButtonCanvasGroup == null && maybeLaterButton != null)
                maybeLaterButtonCanvasGroup = maybeLaterButton.GetComponent<CanvasGroup>();

            if (maybeLaterButtonCanvasGroup == null && maybeLaterButtonRect != null)
                maybeLaterButtonCanvasGroup = maybeLaterButtonRect.gameObject.AddComponent<CanvasGroup>();

            if (maybeLaterButton != null)
                maybeLaterButton.onClick.AddListener(OnMaybeLaterClicked);

            if (rateButton != null)
                rateButton.onClick.AddListener(OnRateClicked);

            SetupScrollRect();

            if (scoreContent == null && scoreScrollRect != null)
                scoreContent = scoreScrollRect.content;

            if (intentionallyHidden)
                gameObject.SetActive(false);
        }

        private void SetupScrollRect()
        {
            if (scoreScrollRect != null)
            {
                scoreScrollRect.horizontal = false;
                scoreScrollRect.vertical = true;
                scoreScrollRect.onValueChanged.AddListener(OnScrollValueChanged);
            }

            if (verticalScrollbar != null && scrollbarCanvasGroup == null)
            {
                scrollbarCanvasGroup = verticalScrollbar.GetComponent<CanvasGroup>();
                if (scrollbarCanvasGroup == null)
                    scrollbarCanvasGroup = verticalScrollbar.gameObject.AddComponent<CanvasGroup>();
            }
        }

        public void Show(string quizTitle, int correctCount, int totalQuestions, string[] questionResults, int[] attemptsUsed)
        {
            intentionallyHidden = false;
            transform.localScale = Vector3.one;
            gameObject.SetActive(true);

            if (titleText != null)
            {
                titleText.text = $"{quizTitle} - Complete!";
            }

            if (dateText != null)
            {
                dateText.text = GetTodayDateLabel();
            }

            if (scoreText != null)
            {
                scoreText.text = "0";
            }

            if (detailsText != null)
            {
                string details = "";
                for (int i = 0; i < totalQuestions; i++)
                {
                    string status = questionResults != null && i < questionResults.Length ? questionResults[i] : "";
                    int attempts = attemptsUsed != null && i < attemptsUsed.Length ? attemptsUsed[i] : 0;
                    details += $"Q{i + 1}: {status} ({attempts} attempt(s))\n";
                }
                detailsText.text = details;
            }

            if (totalScoreText != null)
            {
                totalScoreText.text = $"{correctCount}/{totalQuestions}";
            }

            if (maxPossibleScoreText != null)
            {
                maxPossibleScoreText.text = $"{totalQuestions}";
            }

            PopulateScoreRows(totalQuestions, questionResults, attemptsUsed);

            if (scoreRingImage != null)
                scoreRingImage.fillAmount = 0f;

            if (scoreBoardCanvasGroup != null)
            {
                scoreBoardCanvasGroup.alpha = 0f;
                scoreBoardCanvasGroup.interactable = true;
                scoreBoardCanvasGroup.blocksRaycasts = true;
            }

            PlayElementShowAnimations(correctCount, totalQuestions);

            if (scoreBoardCanvasGroup != null)
                scoreBoardCanvasGroup.DOFade(1f, showDuration).SetEase(showEase);

            PopInButton(restartButtonRect, restartButtonCanvasGroup, 0.2f);
            PopInButton(quitButtonRect, quitButtonCanvasGroup, 0.35f);
            PopInButton(maybeLaterButtonRect, maybeLaterButtonCanvasGroup, 0.4f);

            ShowScrollbarAndResetFadeTimer();
            SnapScrollToTopAfterShow();
        }

        private void CaptureElementOrigins()
        {
            for (int i = 0; i < scoreElements.Length; i++)
            {
                ScoreBoardElement el = scoreElements[i];
                if (el == null || el.target == null)
                    continue;

                if (elementOrigins.ContainsKey(el.target))
                    continue;

                elementOrigins[el.target] = new ElementOrigin
                {
                    anchoredPosition = el.target.anchoredPosition,
                    localScale = el.target.localScale
                };
            }
        }

        private void PopulateScoreRows(int totalQuestions, string[] questionResults, int[] attemptsUsed)
        {
            if (scoreContent == null)
                return;

            scoreRowTargets.Clear();

            scoreContent.anchorMin = new Vector2(0.5f, 1f);
            scoreContent.anchorMax = new Vector2(0.5f, 1f);
            scoreContent.pivot = new Vector2(0.5f, 1f);
            scoreContent.anchoredPosition = Vector2.zero;

            for (int i = scoreContent.childCount - 1; i >= 0; i--)
            {
                Destroy(scoreContent.GetChild(i).gameObject);
            }

            VerticalLayoutGroup layoutGroup = scoreContent.GetComponent<VerticalLayoutGroup>();
            if (layoutGroup == null)
            {
                layoutGroup = scoreContent.gameObject.AddComponent<VerticalLayoutGroup>();
            }

            layoutGroup.spacing = rowSpacing;
            layoutGroup.padding = new RectOffset((int)leftPadding, (int)rightPadding, (int)topPadding, (int)bottomPadding);
            layoutGroup.childAlignment = TextAnchor.UpperCenter;
            layoutGroup.childControlWidth = true;
            layoutGroup.childControlHeight = false;
            layoutGroup.childForceExpandWidth = true;
            layoutGroup.childForceExpandHeight = false;

            ContentSizeFitter sizeFitter = scoreContent.GetComponent<ContentSizeFitter>();
            if (sizeFitter == null)
            {
                sizeFitter = scoreContent.gameObject.AddComponent<ContentSizeFitter>();
            }
            sizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            if (questionAnswerDisplayRowPrefab == null)
                return;

            for (int i = 0; i < totalQuestions; i++)
            {
                GameObject rowObj = Instantiate(questionAnswerDisplayRowPrefab, scoreContent);
                rowObj.SetActive(true);

                TextMeshProUGUI[] tmpTexts = rowObj.GetComponentsInChildren<TextMeshProUGUI>(true);
                TextMeshProUGUI qNumText = null;
                TextMeshProUGUI aScoreText = null;

                foreach (var txt in tmpTexts)
                {
                    if (txt.gameObject.name.Contains("QuestionNumber"))
                        qNumText = txt;
                    else if (txt.gameObject.name.Contains("AnswerScore"))
                        aScoreText = txt;
                }

                if (qNumText == null && tmpTexts.Length > 0) qNumText = tmpTexts[0];
                if (aScoreText == null && tmpTexts.Length > 1) aScoreText = tmpTexts[1];

                if (qNumText != null)
                {
                    qNumText.text = $"Q{i + 1}";
                }

                if (aScoreText != null)
                {
                    string status = questionResults != null && i < questionResults.Length ? questionResults[i] : "";
                    aScoreText.text = status;
                }

                RectTransform rowRect = rowObj.GetComponent<RectTransform>();
                if (rowRect != null)
                    scoreRowTargets.Add(rowRect);
            }

            Canvas.ForceUpdateCanvases();
            if (scoreScrollRect != null)
            {
                scoreScrollRect.verticalNormalizedPosition = 1f;
            }
        }

        private void OnScrollValueChanged(Vector2 pos)
        {
            ShowScrollbarAndResetFadeTimer();
        }

        private void ShowScrollbarAndResetFadeTimer()
        {
            if (scrollbarCanvasGroup == null)
                return;

            scrollbarFadeTweener?.Kill();
            if (scrollbarFadeCoroutine != null)
            {
                StopCoroutine(scrollbarFadeCoroutine);
                scrollbarFadeCoroutine = null;
            }

            scrollbarCanvasGroup.alpha = 1f;
            scrollbarFadeCoroutine = StartCoroutine(FadeScrollbarAfterDelay());
        }

        private IEnumerator FadeScrollbarAfterDelay()
        {
            yield return new WaitForSeconds(scrollbarFadeDelay);
            if (scrollbarCanvasGroup != null)
            {
                scrollbarFadeTweener = scrollbarCanvasGroup.DOFade(0f, scrollbarFadeDuration);
            }
        }

        private void PopInButton(RectTransform rect, CanvasGroup cg, float delay)
        {
            if (rect == null)
                return;

            rect.localScale = Vector3.one * buttonPopScale;

            if (cg != null)
            {
                cg.alpha = 1f;
                cg.interactable = true;
                cg.blocksRaycasts = true;
            }

            rect.DOScale(Vector3.one, buttonPopDuration).SetDelay(delay).SetEase(buttonPopInEase);
        }

        private void SnapScrollToTopAfterShow()
        {
            if (scrollTopCoroutine != null)
                StopCoroutine(scrollTopCoroutine);
            scrollTopCoroutine = StartCoroutine(SnapScrollToTopRoutine());
        }

        private IEnumerator SnapScrollToTopRoutine()
        {
            yield return new WaitForEndOfFrame();
            if (scoreScrollRect == null)
                yield break;

            Canvas.ForceUpdateCanvases();
            scoreScrollRect.verticalNormalizedPosition = 1f;

            yield return null;
            if (scoreScrollRect != null)
                scoreScrollRect.verticalNormalizedPosition = 1f;

            scrollTopCoroutine = null;
        }

        private void SnapScrollToTop()
        {
            if (scoreScrollRect == null)
                return;

            Canvas.ForceUpdateCanvases();
            scoreScrollRect.verticalNormalizedPosition = 1f;
        }

        public void Hide()
        {
            Hide(null);
        }

        public void Hide(System.Action onHidden)
        {
            intentionallyHidden = true;

            if (scoreRingImage != null)
                scoreRingImage.DOKill();

            if (scoreCountTweener != null)
                scoreCountTweener.Kill();

            if (scoreBoardCanvasGroup != null)
            {
                scoreBoardCanvasGroup.DOKill();
                scoreBoardCanvasGroup.interactable = false;
                scoreBoardCanvasGroup.blocksRaycasts = false;
            }

            if (HasRevealElements() && !gameObject.activeInHierarchy)
            {
                FinishHide();
                onHidden?.Invoke();
                return;
            }

            if (HasRevealElements())
            {
                PlayElementHideAnimations(() =>
                {
                    FinishHide();
                    onHidden?.Invoke();
                });
            }
            else
            {
                FinishHide();
                onHidden?.Invoke();
            }
        }

        private bool HasRevealElements()
        {
            for (int i = 0; i < scoreElements.Length; i++)
            {
                if (scoreElements[i] != null && scoreElements[i].target != null)
                    return true;
            }
            return false;
        }

        private void FinishHide()
        {
            if (scoreBoardCanvasGroup != null)
            {
                scoreBoardCanvasGroup.alpha = 0f;
                scoreBoardCanvasGroup.interactable = false;
                scoreBoardCanvasGroup.blocksRaycasts = false;
            }

            gameObject.SetActive(false);
        }

        private void PlayElementShowAnimations(int scoreValue, int totalQuestions)
        {
            elementSequence?.Kill();
            elementSequence = DOTween.Sequence();

            lastTotalQuestions = totalQuestions;

            float t = 0f;
            for (int i = 0; i < scoreElements.Length; i++)
            {
                ScoreBoardElement el = scoreElements[i];
                if (el == null || el.target == null)
                {
                    t += elementStagger;
                    continue;
                }

                ElementOrigin origin = GetElementOrigin(el);
                bool isSlide = el.animationType == ScoreBoardElement.ElementAnimationType.Slide;

                if (isSlide)
                {
                    el.target.anchoredPosition = origin.anchoredPosition + el.hiddenOffset;
                    el.target.localScale = origin.localScale;
                }
                else
                {
                    el.target.anchoredPosition = origin.anchoredPosition;
                    el.target.localScale = el.hiddenScale;
                }

                if (el.canvasGroup != null)
                    el.canvasGroup.alpha = 0f;

                float d = Mathf.Max(0.05f, el.duration);
                float at = t + el.delay;

                if (el.canvasGroup != null)
                    elementSequence.Insert(at, el.canvasGroup.DOFade(1f, d).SetEase(elementEase));
                elementSequence.Insert(at, el.target.DOAnchorPos(origin.anchoredPosition, d).SetEase(elementEase));
                elementSequence.Insert(at, el.target.DOScale(origin.localScale, d).SetEase(elementEase));

                t += d + elementStagger;
            }

            if (animateRows)
            {
                float rt = t;
                for (int i = 0; i < scoreRowTargets.Count; i++)
                {
                    RectTransform row = scoreRowTargets[i];
                    if (row == null)
                        continue;

                    row.localScale = Vector3.zero;
                    elementSequence.Insert(rt, row.DOScale(Vector3.one, rowShowDuration).SetEase(rowShowEase));
                    rt += rowStagger;
                }
            }

            elementSequence.OnComplete(() =>
            {
                AnimateScoreReveal(scoreValue);
                SnapScrollToTop();
            });
        }

        private void AnimateScoreReveal(int scoreValue)
        {
            if (scoreRingImage != null)
            {
                scoreRingImage.DOKill();
                scoreRingImage.fillAmount = 0f;

                float target = lastTotalQuestions > 0 ? (float)scoreValue / lastTotalQuestions : 0f;
                scoreRingImage.DOFillAmount(target, ringFillDuration).SetEase(ringFillEase);
            }

            if (scoreText != null)
            {
                scoreText.DOKill();
                scoreCountTweener?.Kill();
                scoreCountTweener = DOVirtual.Int(0, Mathf.Max(0, scoreValue), scoreCountDuration,
                    value => scoreText.text = value.ToString()).SetEase(scoreCountEase);
            }
        }

        private void PlayElementHideAnimations(System.Action onComplete)
        {
            elementSequence?.Kill();
            elementSequence = DOTween.Sequence();

            float start = 0f;
            for (int i = 0; i < scoreElements.Length; i++)
            {
                ScoreBoardElement el = scoreElements[i];
                if (el == null || el.target == null)
                    continue;

                ElementOrigin origin = GetElementOrigin(el);
                bool isSlide = el.animationType == ScoreBoardElement.ElementAnimationType.Slide;

                if (el.canvasGroup != null)
                    elementSequence.Insert(start, el.canvasGroup.DOFade(0f, elementHideDuration).SetEase(elementHideEase));
                if (isSlide)
                    elementSequence.Insert(start, el.target.DOAnchorPos(origin.anchoredPosition + el.hiddenOffset, elementHideDuration).SetEase(elementHideEase));
                else
                    elementSequence.Insert(start, el.target.DOScale(el.hiddenScale, elementHideDuration).SetEase(elementHideEase));
            }

            if (animateRows)
            {
                float rt = 0f;
                for (int i = 0; i < scoreRowTargets.Count; i++)
                {
                    RectTransform row = scoreRowTargets[i];
                    if (row == null)
                        continue;

                    elementSequence.Insert(rt, row.DOScale(Vector3.zero, rowHideDuration).SetEase(rowHideEase));
                    rt += 0.02f;
                }
            }

            if (onComplete != null)
                elementSequence.OnComplete(() => onComplete());
        }

        private ElementOrigin GetElementOrigin(ScoreBoardElement el)
        {
            if (!elementOrigins.TryGetValue(el.target, out ElementOrigin origin))
            {
                origin = new ElementOrigin
                {
                    anchoredPosition = el.target.anchoredPosition,
                    localScale = el.target.localScale
                };
                elementOrigins[el.target] = origin;
            }
            return origin;
        }

        private void OnDisable()
        {
            elementSequence?.Kill();
            scrollbarFadeTweener?.Kill();
            if (scrollTopCoroutine != null)
            {
                StopCoroutine(scrollTopCoroutine);
                scrollTopCoroutine = null;
            }
            if (scrollbarFadeCoroutine != null)
            {
                StopCoroutine(scrollbarFadeCoroutine);
                scrollbarFadeCoroutine = null;
            }
        }

        private void OnRestartClicked()
        {
            QuizAudioManager audioManager = FindObjectOfType<QuizAudioManager>();
            if (audioManager != null)
                audioManager.PlaySoundEffect("Click");

            QuizManager quizManager = FindObjectOfType<QuizManager>();
            if (quizManager != null)
                quizManager.RestartQuiz();

            Hide();
        }

        private void OnQuitClicked()
        {
            QuizAudioManager audioManager = FindObjectOfType<QuizAudioManager>();
            if (audioManager != null)
                audioManager.PlaySoundEffect("Click");

            SceneManager.LoadScene(0);
        }

        private void OnMaybeLaterClicked()
        {
            QuizAudioManager audioManager = FindObjectOfType<QuizAudioManager>();
            if (audioManager != null)
                audioManager.PlaySoundEffect("Click");

            if (string.IsNullOrEmpty(maybeLaterSceneName))
                return;

            SceneManager.LoadScene(maybeLaterSceneName);
        }

        private void OnRateClicked()
        {
            QuizAudioManager audioManager = FindObjectOfType<QuizAudioManager>();
            if (audioManager != null)
                audioManager.PlaySoundEffect("Click");

            if (ratingPageController != null)
            {
                Transform ratingTransform = ratingPageController.transform;
                if (ratingTransform.IsChildOf(transform) && transform.parent != null)
                    ratingTransform.SetParent(transform.parent, false);

                Hide(() => ratingPageController.Show());
            }
            else
            {
                Hide();
            }
        }

        private static string GetTodayDateLabel()
        {
            return $"Date : {DateTime.Now:dd MMMM, yyyy}";
        }

        [System.Serializable]
        public class ScoreBoardElement
        {
            public enum ElementAnimationType
            {
                Pop,
                Slide
            }

            public RectTransform target;
            public CanvasGroup canvasGroup;
            public ElementAnimationType animationType = ElementAnimationType.Pop;
            public Vector2 hiddenOffset = new Vector2(0f, 80f);
            public Vector3 hiddenScale = new Vector3(0.8f, 0.8f, 1f);
            public float duration = 0.45f;
            public float delay;
            public bool playScoreCountUp;
        }

        private struct ElementOrigin
        {
            public Vector2 anchoredPosition;
            public Vector3 localScale;
        }
    }
}