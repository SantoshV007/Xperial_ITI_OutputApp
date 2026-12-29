using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using RewardSystem;
using DesignPatterns.Quiz;

namespace UserRatingSystem
{
    public class UserRatingPageController : MonoBehaviour
    {
        [Header("Data")]
        [Tooltip("Scriptable config that holds questions and the row prefabs.")]
        public UserRatingConfig config;

        [Header("Identity (used in the submission record)")]
        public string userId;
        public string levelName = "Obj2";

        [Header("Backend (optional)")]
        [Tooltip("When submit enabled, posts the JSON here if provided.")]
        public string submitUrl = "";
        public bool autoSubmitOnBuild = false;

        [Header("Scene UI (assigned by you)")]
        [Tooltip("Scroll view that already exists in your scene.")]
        public ScrollRect scrollRect;

        [Tooltip("Content RectTransform inside the scroll view. Rows are instantiated here.")]
        public RectTransform content;

        [Tooltip("Text that shows the page title.")]
        public TMP_Text titleText;

        [Tooltip("Text that shows the date, e.g. Date : 02 July, 2026.")]
        public TMP_Text dateText;

        [Tooltip("Text used for status / validation messages near the submit button.")]
        public TMP_Text statusText;

        [Tooltip("Submit button (wired automatically).")]
        public Button submitButton;

        [Header("Layout")]
        [Tooltip("Spacing between question rows.")]
        public float rowSpacing = 10f;

        [Header("Appear / Disappear Animations")]
        [Tooltip("CanvasGroup used to fade the whole page. Defaults to the root's first child.")]
        public CanvasGroup pageCanvasGroup;

        [Tooltip("Whole page fade-in duration.")]
        public float pageShowDuration = 0.5f;

        public Ease pageShowEase = Ease.OutCubic;

        [Tooltip("Stagger between the reveal of each fixed element.")]
        public float elementStagger = 0.07f;

        public Ease elementShowEase = Ease.OutBack;

        [Tooltip("Reverse (disappear) animation duration.")]
        public float elementHideDuration = 0.3f;

        public Ease elementHideEase = Ease.InBack;

        [Tooltip("Fixed parts of the page to animate. If empty, the Panel's direct children are used automatically.")]
        public RatingPageElement[] elements = new RatingPageElement[0];

        [Tooltip("Also animate the question rows with a staggered pop-in.")]
        public bool animateRows = true;

        public float rowAnimateInDuration = 0.4f;

        public float rowStagger = 0.04f;

        public Ease rowShowEase = Ease.OutBack;

        public float rowHideDuration = 0.25f;

        public Ease rowHideEase = Ease.InBack;

        [Tooltip("Hide the page (with the disappear animation) after a successful submission.")]
        public bool hideAfterSubmit = true;

        public float autoHideDelay = 1.2f;

        [Header("Rewards")]
        [Tooltip("Reward system reference. If assigned, coins are awarded when the user submits the rating.")]
        public RewardSystemManager rewardSystem;

        [Tooltip("Coins awarded for giving a rating (the whole reward sequence starts on submit click).")]
        public int coinsPerRating = 10;

        public event System.Action<UserRatingSubmission> OnSubmitted;

        private readonly List<RatingRowController> rows = new List<RatingRowController>();
        private readonly List<RectTransform> animatedRowTargets = new List<RectTransform>();
        private readonly Dictionary<RectTransform, ElementOrigin> elementOrigins = new Dictionary<RectTransform, ElementOrigin>();
        private Sequence elementSequence;
        private Coroutine autoHideCoroutine;
        private Coroutine scrollTopCoroutine;

        private void Start()
        {
            if (rows.Count == 0)
            {
                BuildPage();
                if (autoSubmitOnBuild)
                    BuildSubmission();
            }
        }

        public void Show()
        {
            KillAnimations();

            gameObject.SetActive(true);
            transform.localScale = Vector3.one;

            CanvasGroup rootCg = GetComponent<CanvasGroup>();
            if (rootCg != null)
            {
                rootCg.alpha = 1f;
                rootCg.interactable = true;
                rootCg.blocksRaycasts = true;
            }

            ConfigurePageInteractive(false);
            BuildPage();
            SetupPageCanvasGroupForShow();
            PlayShowAnimations();
            ScheduleScrollToTop();
        }

        public void Hide()
        {
            Hide(null);
        }

        public void Hide(System.Action onHidden)
        {
            KillAnimations();

            CanvasGroup cg = GetPageCanvasGroup();
            if (cg != null)
            {
                cg.interactable = false;
                cg.blocksRaycasts = false;
            }

            if (!gameObject.activeInHierarchy)
            {
                FinishHide();
                onHidden?.Invoke();
                return;
            }

            PlayElementHideAnimations(() =>
            {
                FinishHide();
                onHidden?.Invoke();
            });
        }

        private void ScheduleScrollToTop()
        {
            if (scrollRect == null)
                return;

            if (scrollTopCoroutine != null)
                StopCoroutine(scrollTopCoroutine);
            scrollTopCoroutine = StartCoroutine(SnapScrollToTopRoutine());
        }

        private IEnumerator SnapScrollToTopRoutine()
        {
            yield return new WaitForEndOfFrame();
            if (scrollRect == null)
                yield break;

            Canvas.ForceUpdateCanvases();
            scrollRect.verticalNormalizedPosition = 1f;

            yield return null;
            if (scrollRect != null)
                scrollRect.verticalNormalizedPosition = 1f;

            scrollTopCoroutine = null;
        }

        private void SnapScrollToTop()
        {
            if (scrollRect == null)
                return;

            Canvas.ForceUpdateCanvases();
            scrollRect.verticalNormalizedPosition = 1f;
        }

        public void Clear()
        {
            for (int i = rows.Count - 1; i >= 0; i--)
            {
                if (rows[i] != null)
                    Destroy(rows[i].gameObject);
            }
            rows.Clear();
            animatedRowTargets.Clear();
        }

        public void BuildPage()
        {
            Clear();

            if (titleText != null)
                titleText.text = config != null && !string.IsNullOrEmpty(config.pageTitle)
                    ? config.pageTitle
                    : "Rate Your Experience";

            if (dateText != null)
                dateText.text = GetTodayDateLabel();

            if (submitButton != null)
            {
                submitButton.onClick.RemoveAllListeners();
                submitButton.onClick.AddListener(OnSubmitClicked);
                submitButton.interactable = false;
            }

            if (scrollRect != null)
            {
                scrollRect.horizontal = false;
                scrollRect.vertical = true;
            }

            SetupContent();
            RenderRows();

            UpdateScrollAvailability();
        }

        private void UpdateScrollAvailability()
        {
            if (scrollRect == null || content == null)
                return;

            Canvas.ForceUpdateCanvases();

            RectTransform viewport = scrollRect.viewport != null ? scrollRect.viewport : scrollRect.transform as RectTransform;
            float viewportHeight = viewport != null ? viewport.rect.height : 0f;
            float contentHeight = content.rect.height;

            bool needsScrolling = contentHeight > viewportHeight + 1f;

            scrollRect.vertical = needsScrolling;

            if (scrollRect.verticalScrollbar != null)
                scrollRect.verticalScrollbar.gameObject.SetActive(needsScrolling);

            if (needsScrolling)
                scrollRect.verticalNormalizedPosition = 1f;
        }

        private void SetupContent()
        {
            if (content == null)
                return;

            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.anchoredPosition = Vector2.zero;
            content.sizeDelta = new Vector2(0f, 0f);

            if (content.GetComponent<VerticalLayoutGroup>() == null)
            {
                VerticalLayoutGroup layout = content.gameObject.AddComponent<VerticalLayoutGroup>();
                layout.spacing = rowSpacing;
                layout.padding = new RectOffset(20, 20, 20, 20);
                layout.childAlignment = TextAnchor.UpperCenter;
                layout.childControlWidth = true;
                layout.childControlHeight = false;
                layout.childForceExpandWidth = true;
                layout.childForceExpandHeight = false;
            }
            else
            {
                content.GetComponent<VerticalLayoutGroup>().spacing = rowSpacing;
            }

            if (content.GetComponent<ContentSizeFitter>() == null)
            {
                ContentSizeFitter fitter = content.gameObject.AddComponent<ContentSizeFitter>();
                fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }
        }

        private void RenderRows()
        {
            List<RatingQuestion> questions = GetQuestions();
            if (content == null)
            {
                SetStatus("Content is not assigned on UserRatingPageController.", Color.red);
                return;
            }

            foreach (RatingQuestion q in questions)
            {
                GameObject prefab = q.answerType == RatingAnswerType.Stars
                    ? (config != null ? config.starRowPrefab : null)
                    : (config != null ? config.yesNoRowPrefab : null);

                if (prefab == null)
                {
                    SetStatus($"Missing row prefab for question '{q.questionId}' ({q.answerType}).", Color.red);
                    continue;
                }

                GameObject rowGo = Instantiate(prefab, content);
                rowGo.name = "Row_" + q.questionId;

                RatingRowController row = rowGo.GetComponent<RatingRowController>();
                if (row == null)
                {
                    SetStatus($"Prefab for '{q.questionId}' is missing a RatingRowController.", Color.red);
                    continue;
                }

                row.Initialize(q, UpdateSubmitState);
                rows.Add(row);

                RectTransform rowRect = rowGo.GetComponent<RectTransform>();
                if (rowRect != null)
                    animatedRowTargets.Add(rowRect);
            }
        }

        private List<RatingQuestion> GetQuestions()
        {
            if (config != null && config.questions != null && config.questions.Count > 0)
                return config.questions;
            return null;
        }

        private void OnSubmitClicked()
        {
            PlaySubmitClickSound();

            UserRatingSubmission submission = BuildSubmission();
            if (submission == null)
                return;

            if (!string.IsNullOrEmpty(submitUrl))
            {
                StartCoroutine(PostSubmissionAsync(submission));
            }
            else
            {
                SetStatus("Submission JSON: " + JsonUtility.ToJson(submission), Color.green);
            }

            OnSubmitted?.Invoke(submission);

            // Disappear the page right away, then run the coin reward animation.
            // The coroutine must run on the reward manager (a persistent object):
            // deactivating this page (FinishHide -> SetActive(false)) stops any
            // coroutine that runs on this component before the reward can start.
            RewardSystemManager system = rewardSystem != null ? rewardSystem : RewardSystemManager.Instance;
            if (system != null)
                system.StartCoroutine(HidePageAndPlayCoinReward());
            else
                StartCoroutine(HidePageAndPlayCoinReward());
        }

        private IEnumerator HidePageAndPlayCoinReward()
        {
            RewardSystemManager system = rewardSystem != null ? rewardSystem : RewardSystemManager.Instance;

            bool hidden = false;
            Hide(() => hidden = true);

            float hideTimeout = Time.unscaledTime + 3f;
            while (!hidden && Time.unscaledTime < hideTimeout)
                yield return null;

            if (system == null)
            {
                Debug.LogWarning("[UserRatingPageController] Coin reward skipped: no RewardSystemManager found. Assign the 'rewardSystem' field in the Inspector or ensure a RewardSystemManager exists in the scene.", this);
                yield break;
            }

            if (coinsPerRating <= 0)
            {
                Debug.LogWarning("[UserRatingPageController] Coin reward skipped: 'coinsPerRating' is 0.", this);
                yield break;
            }

            bool rewardDone = false;
            system.AwardReward(RewardType.Coins, coinsPerRating, () => rewardDone = true);

            float rewardTimeout = Time.unscaledTime + 10f;
            while (!rewardDone && Time.unscaledTime < rewardTimeout)
                yield return null;
        }

        private void PlaySubmitClickSound()
        {
            QuizAudioManager audioManager = FindObjectOfType<QuizAudioManager>();
            if (audioManager != null)
                audioManager.PlaySoundEffect("Submit");
        }

        public void UpdateSubmitState()
        {
            if (submitButton == null)
                return;

            bool allAnswered = true;
            List<RatingQuestion> questions = GetQuestions();
            for (int i = 0; i < questions.Count; i++)
            {
                RatingRowController row = i < rows.Count ? rows[i] : null;
                if (questions[i].isRequired && (row == null || !row.IsAnswered))
                {
                    allAnswered = false;
                    break;
                }
            }

            submitButton.interactable = allAnswered;
        }

        public UserRatingSubmission BuildSubmission()
        {
            List<RatingQuestion> questions = GetQuestions();
            for (int i = 0; i < questions.Count; i++)
            {
                RatingRowController row = i < rows.Count ? rows[i] : null;
                if (questions[i].isRequired && (row == null || !row.IsAnswered))
                {
                    SetStatus("Please answer all required questions.", Color.red);
                    return null;
                }
            }

            UserRatingSubmission submission = new UserRatingSubmission
            {
                user_id = userId,
                level = levelName,
                submitted_at = System.DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")
            };

            foreach (RatingRowController row in rows)
            {
                if (row.Record != null)
                    submission.answers.Add(row.Record);
            }

            return submission;
        }

        public string BuildSubmissionJson()
        {
            UserRatingSubmission submission = BuildSubmission();
            return submission != null ? JsonUtility.ToJson(submission) : null;
        }

        public List<RatingAnswerRecord> GetAnswerRecords()
        {
            List<RatingAnswerRecord> records = new List<RatingAnswerRecord>();
            foreach (RatingRowController row in rows)
            {
                if (row.Record != null)
                    records.Add(row.Record);
            }
            return records;
        }

        private static string GetTodayDateLabel()
        {
            return $"Date : {System.DateTime.Now:dd MMMM, yyyy}";
        }

        private void SetStatus(string message, Color color)
        {
            if (statusText != null)
            {
                statusText.text = message;
                statusText.color = color;
            }
        }

        private System.Collections.IEnumerator PostSubmissionAsync(UserRatingSubmission submission)
        {
            string json = JsonUtility.ToJson(submission);
            SetStatus("Submitting...", Color.yellow);

            using (UnityEngine.Networking.UnityWebRequest request = new UnityEngine.Networking.UnityWebRequest(submitUrl, "POST"))
            {
                request.uploadHandler = new UnityEngine.Networking.UploadHandlerRaw(new System.Text.UTF8Encoding().GetBytes(json));
                request.downloadHandler = new UnityEngine.Networking.DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");

                string token = PlayerPrefs.GetString("Token");
                if (!string.IsNullOrEmpty(token))
                    request.SetRequestHeader("Authorization", "Bearer " + token);

                var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
                request.certificateHandler = cert;

                yield return request.SendWebRequest();

                if (request.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
                {
                    SetStatus("Submitted successfully!", Color.green);
                }
                else
                {
                    SetStatus("Submission failed: " + request.error, Color.red);
                }
            }
        }

        public void Rebuild()
        {
            BuildPage();
        }

        private void OnDisable()
        {
            elementSequence?.Kill();
            if (scrollTopCoroutine != null)
            {
                StopCoroutine(scrollTopCoroutine);
                scrollTopCoroutine = null;
            }
        }

        private CanvasGroup GetPageCanvasGroup()
        {
            if (pageCanvasGroup != null)
                return pageCanvasGroup;

            if (transform.childCount > 0)
            {
                CanvasGroup cg = transform.GetChild(0).GetComponent<CanvasGroup>();
                if (cg != null)
                    pageCanvasGroup = cg;
            }
            return pageCanvasGroup;
        }

        private void ConfigurePageInteractive(bool interactive)
        {
            CanvasGroup cg = GetPageCanvasGroup();
            if (cg != null)
            {
                cg.interactable = interactive;
                cg.blocksRaycasts = interactive;
            }
        }

        private void SetupPageCanvasGroupForShow()
        {
            CanvasGroup cg = GetPageCanvasGroup();
            if (cg != null)
            {
                cg.alpha = 0f;
                cg.interactable = true;
                cg.blocksRaycasts = true;
                cg.DOFade(1f, pageShowDuration).SetEase(pageShowEase);
            }
        }

        private List<RatingPageElement> ResolveElements()
        {
            List<RatingPageElement> result = new List<RatingPageElement>();

            if (elements != null && elements.Length > 0)
            {
                for (int i = 0; i < elements.Length; i++)
                {
                    if (elements[i] != null && elements[i].target != null)
                        result.Add(elements[i]);
                }
                return result;
            }

            if (transform.childCount == 0)
                return result;

            RectTransform panel = transform.GetChild(0) as RectTransform;
            if (panel != null)
            {
                for (int i = 0; i < panel.childCount; i++)
                {
                    RectTransform child = panel.GetChild(i) as RectTransform;
                    if (child != null)
                        result.Add(new RatingPageElement { target = child });
                }
            }
            else
            {
                for (int i = 0; i < transform.childCount; i++)
                {
                    RectTransform child = transform.GetChild(i) as RectTransform;
                    if (child != null)
                        result.Add(new RatingPageElement { target = child });
                }
            }

            return result;
        }

        private ElementOrigin GetElementOrigin(RectTransform target)
        {
            if (!elementOrigins.TryGetValue(target, out ElementOrigin origin))
            {
                origin = new ElementOrigin
                {
                    anchoredPosition = target.anchoredPosition,
                    localScale = target.localScale
                };
                elementOrigins[target] = origin;
            }
            return origin;
        }

        private void PlayShowAnimations()
        {
            elementSequence?.Kill();
            elementSequence = DOTween.Sequence();

            List<RatingPageElement> resolved = ResolveElements();
            float t = 0f;

            for (int i = 0; i < resolved.Count; i++)
            {
                RatingPageElement el = resolved[i];
                if (el == null || el.target == null)
                {
                    t += elementStagger;
                    continue;
                }

                ElementOrigin origin = GetElementOrigin(el.target);
                bool isSlide = el.animationType == RatingPageElement.ElementAnimationType.Slide;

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
                    elementSequence.Insert(at, el.canvasGroup.DOFade(1f, d).SetEase(elementShowEase));
                elementSequence.Insert(at, el.target.DOAnchorPos(origin.anchoredPosition, d).SetEase(elementShowEase));
                elementSequence.Insert(at, el.target.DOScale(origin.localScale, d).SetEase(elementShowEase));

                t += d + elementStagger;
            }

            elementSequence.InsertCallback(t, SnapScrollToTop);

            if (animateRows)
            {
                float rt = t;
                for (int i = 0; i < animatedRowTargets.Count; i++)
                {
                    RectTransform row = animatedRowTargets[i];
                    if (row == null)
                        continue;

                    row.localScale = Vector3.zero;
                    elementSequence.Insert(rt, row.DOScale(Vector3.one, rowAnimateInDuration).SetEase(rowShowEase));
                    rt += rowStagger;
                }
            }

            elementSequence.OnComplete(() =>
            {
                ConfigurePageInteractive(true);
                SnapScrollToTop();
            });
        }

        private void PlayElementHideAnimations(System.Action onComplete)
        {
            elementSequence?.Kill();
            elementSequence = DOTween.Sequence();

            float start = 0f;
            List<RatingPageElement> resolved = ResolveElements();

            for (int i = 0; i < resolved.Count; i++)
            {
                RatingPageElement el = resolved[i];
                if (el == null || el.target == null)
                    continue;

                ElementOrigin origin = GetElementOrigin(el.target);
                bool isSlide = el.animationType == RatingPageElement.ElementAnimationType.Slide;

                if (el.canvasGroup != null)
                    elementSequence.Insert(start, el.canvasGroup.DOFade(0f, elementHideDuration).SetEase(elementHideEase));
                if (isSlide)
                    elementSequence.Insert(start, el.target.DOAnchorPos(origin.anchoredPosition + el.hiddenOffset, elementHideDuration).SetEase(elementHideEase));
                else
                    elementSequence.Insert(start, el.target.DOScale(el.hiddenScale, elementHideDuration).SetEase(elementHideEase));

                start += 0.02f;
            }

            if (animateRows)
            {
                float rt = 0f;
                for (int i = 0; i < animatedRowTargets.Count; i++)
                {
                    RectTransform row = animatedRowTargets[i];
                    if (row == null)
                        continue;

                    elementSequence.Insert(rt, row.DOScale(Vector3.zero, rowHideDuration).SetEase(rowHideEase));
                    rt += 0.02f;
                }
            }

            CanvasGroup cg = GetPageCanvasGroup();
            if (cg != null)
                elementSequence.Insert(0f, cg.DOFade(0f, elementHideDuration + 0.15f).SetEase(elementHideEase));

            if (onComplete != null)
                elementSequence.OnComplete(() => onComplete());
        }

        private void FinishHide()
        {
            CanvasGroup cg = GetPageCanvasGroup();
            if (cg != null)
            {
                cg.alpha = 0f;
                cg.interactable = false;
                cg.blocksRaycasts = false;
            }

            gameObject.SetActive(false);
        }

        private void KillAnimations()
        {
            elementSequence?.Kill();
            elementSequence = null;

            CanvasGroup cg = GetPageCanvasGroup();
            if (cg != null)
                cg.DOKill();
        }

        private void ScheduleAutoHide()
        {
            if (!hideAfterSubmit)
                return;

            if (autoHideCoroutine != null)
                StopCoroutine(autoHideCoroutine);

            autoHideCoroutine = StartCoroutine(AutoHideRoutine());
        }

        private IEnumerator AutoHideRoutine()
        {
            yield return new WaitForSeconds(autoHideDelay);

            if (gameObject.activeSelf)
                Hide();
        }

        private struct ElementOrigin
        {
            public Vector2 anchoredPosition;
            public Vector3 localScale;
        }
    }

    [System.Serializable]
    public class RatingPageElement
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
        public Vector3 hiddenScale = new Vector3(0f, 0f, 1f);
        public float duration = 0.45f;
        public float delay;
    }
}