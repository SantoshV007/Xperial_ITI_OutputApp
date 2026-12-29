using System.Collections;
using System.Collections.Generic;
using DesignPatterns.Quiz;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace RewardSystem
{
    /// <summary>
    /// Plays the reward celebration:
    /// 1. A center popup shows "+{quantity}" together with the reward symbol image.
    /// 2. A small explosion scatters individual icons of that reward type inside the burst area.
    /// 3. All those icons fly to the reward's specific total area while the total counter counts up.
    /// </summary>
    public class RewardBurstEffect : MonoBehaviour
    {
        [Header("Center Popup")]
        [Tooltip("Root RectTransform of the popup placed in the middle of the screen.")]
        [SerializeField] private RectTransform popupRoot;

        [Tooltip("Fades the whole popup in/out.")]
        [SerializeField] private CanvasGroup popupCanvasGroup;

        [Tooltip("Shows the awarded quantity, e.g. '+10'.")]
        [SerializeField] private QuizTextElement amountText;

        [Tooltip("Shows the reward type symbol image.")]
        [SerializeField] private Image symbolImage;

        [Header("Visibility")]
        [Tooltip("CanvasGroup wrapping the reward symbol + amount text. Its alpha is 0 whenever this effect is not playing and 1 while it plays, so the popup is never visible on its own.")]
        [SerializeField] private CanvasGroup fxCanvasGroup;

        [Header("Explosion")]
        [Tooltip("Area where the singularity icons scatter. Usually the full-screen RectTransform.")]
        [SerializeField] private RectTransform burstArea;

        [Tooltip("Prefab for a single singularity icon. Must have an Image.")]
        [SerializeField] private Image singularityPrefab;

        [Tooltip("Maximum number of singularity icons spawned for one reward.")]
        [SerializeField] private int maxSingularities = 15;

        [Tooltip("Width of a single singularity icon (set to the prefab's world/screen size).")]
        [SerializeField] private float singularityWidth = 28f;

        [Tooltip("Height of a single singularity icon (set to the prefab's world/screen size).")]
        [SerializeField] private float singularityHeight = 28f;

        [Tooltip("Max random offset (pixels) from the popup centre where singularities pop out.")]
        [SerializeField] private float spawnJitter = 24f;

        [Tooltip("Max distance (pixels) singularities scatter out to from the popup centre when they explode, so they do not all bunch together.")]
        [SerializeField] private float singularityScatter = 140f;

        [Header("Timings")]
        [SerializeField] private float popupInDuration = 0.45f;
        [Tooltip("How long the reward popup stays on screen before it explodes into singularities.")]
        [SerializeField] private float popupHoldDuration = 0.6f;
        [SerializeField] private float explodeDuration = 0.35f;
        [SerializeField] private float flyDuration = 0.85f;
        [Tooltip("Time gap (seconds) between consecutive singularities starting/ending their flight to the total symbol.")]
        [SerializeField] private float flyGap = 0.1f;
        [SerializeField] private float countDuration = 0.7f;

        [Header("Absorb Animation")]
        [Tooltip("How much the total symbol scales out when a single singularity arrives at it.")]
        [SerializeField] private float arrivalPunch = 0.12f;

        [Tooltip("Duration of the per-singularity total symbol punch as each singularity arrives.")]
        [SerializeField] private float arrivalPunchDuration = 0.22f;

        [Tooltip("How much the total symbol scales out when all singularities have been absorbed into it.")]
        [SerializeField] private float absorbPunch = 0.25f;

        [Tooltip("Duration of the total symbol absorb punch.")]
        [SerializeField] private float absorbPunchDuration = 0.35f;

        [Header("Total Reward Panel")]
        [Tooltip("GameObject that holds the total amount and its symbol. It is slid into view when the reward starts and slid back out of view when it finishes.")]
        [SerializeField] private RectTransform totalRewardPanel;

        [Tooltip("How far (offset) the total panel is pushed out of view when hidden. Slides back to its authored position during the reward.")]
        [SerializeField] private Vector2 panelSlideOffset = new Vector2(0f, 320f);

        [Tooltip("Duration of the total panel slide in/out animation.")]
        [SerializeField] private float panelSlideDuration = 0.5f;

        [Tooltip("Wait time before the total panel slides back out of view after the reward animation finishes.")]
        [SerializeField] private float panelHideDelay = 0.5f;

        [Header("Sound Effects")]
        [Tooltip("Played every time the +amount popup symbol pops (breathing pulse while it is held on screen).")]
        [SerializeField] private AudioClip popSound;

        [Tooltip("Played when the popup scales down and the singularities burst out of it.")]
        [SerializeField] private AudioClip explosionSound;

        [Tooltip("Played every time a singularity reaches the main total symbol and it pops.")]
        [SerializeField] private AudioClip singularityArriveSound;

        [Header("Sound Toggles")]
        [Tooltip("When enabled, the pop sound plays during the breathing pulse animation.")]
        [SerializeField] private bool playPopSound = true;

        [Tooltip("When enabled, the explosion sound plays when singularities burst out.")]
        [SerializeField] private bool playExplosionSound = true;

        [Tooltip("When enabled, the singularity arrive sound plays as each icon reaches the total.")]
        [SerializeField] private bool playSingularityArriveSound = true;

        [Tooltip("AudioSource used to play the reward sounds. If empty, one is added automatically.")]
        [SerializeField] private AudioSource audioSource;

        private readonly Queue<RewardRequest> pending = new Queue<RewardRequest>();
        private bool playing;
        private readonly List<Image> spawnedIcons = new List<Image>();
        private Tween totalPunch;
        private Vector2 panelVisiblePosition;

        private struct RewardRequest
        {
            public RewardTypeData Data;
            public int Amount;
            public int OldTotal;
            public int NewTotal;
            public System.Action OnComplete;
        }

        private void Awake()
        {
            if (fxCanvasGroup == null && popupCanvasGroup == null && popupRoot != null)
                popupCanvasGroup = popupRoot.gameObject.AddComponent<CanvasGroup>();

            CanvasGroup fadeSource = fxCanvasGroup != null ? fxCanvasGroup : popupCanvasGroup;
            if (fadeSource != null)
                fadeSource.alpha = 0f;
            if (amountText != null)
                amountText.SetFadeSource(fadeSource);

            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                if (audioSource == null)
                    audioSource = gameObject.AddComponent<AudioSource>();
            }

            if (totalRewardPanel != null)
            {
                panelVisiblePosition = totalRewardPanel.anchoredPosition;
                totalRewardPanel.anchoredPosition = panelVisiblePosition + panelSlideOffset;
            }
        }

        public void PlayReward(RewardTypeData data, int amount, int oldTotal, int newTotal, System.Action onComplete)
        {
            pending.Enqueue(new RewardRequest
            {
                Data = data,
                Amount = amount,
                OldTotal = oldTotal,
                NewTotal = newTotal,
                OnComplete = onComplete
            });

            if (!playing)
                StartCoroutine(PlayQueue());
        }

        private IEnumerator PlayQueue()
        {
            playing = true;

            try
            {
                while (pending.Count > 0)
                {
                    RewardRequest request = pending.Dequeue();
                    yield return PlayOne(request);
                }
            }
            finally
            {
                playing = false;
            }
        }

        private IEnumerator PlayOne(RewardRequest request)
        {
            RewardTypeData data = request.Data;
            int amount = Mathf.Max(1, request.Amount);

            // Slide the total reward panel into view while the popup is playing.
            Tween panelSlideIn = SlideTotalPanelIn();

            // ---------------------------------------------------------------
            // 1) Eye-catching center popup: +quantity with the reward symbol
            // ---------------------------------------------------------------
            bool phaseOk = true;
            try
            {
                if (amountText != null)
                    amountText.SetText("+" + amount);
                if (symbolImage != null && data != null && data.symbolImage != null)
                    symbolImage.sprite = data.symbolImage;

                CleanupIcons();

                CanvasGroup contentGroup = fxCanvasGroup != null ? fxCanvasGroup : popupCanvasGroup;
                if (contentGroup != null)
                    contentGroup.alpha = 0f;

                if (popupRoot != null)
                {
                    popupRoot.gameObject.SetActive(true);
                    popupRoot.localScale = Vector3.one * 0.25f;
                    popupRoot.localRotation = Quaternion.Euler(0f, 0f, -10f);
                }

                if (symbolImage != null)
                {
                    symbolImage.gameObject.SetActive(true);
                    symbolImage.rectTransform.localScale = Vector3.one * 0.3f;
                    symbolImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 12f);
                }
                if (amountText != null)
                    amountText.gameObject.SetActive(true);

                if (popupCanvasGroup != null)
                    popupCanvasGroup.alpha = 0f;
            }
            catch (System.Exception ex)
            {
                Fail(request, ex);
                phaseOk = false;
            }
            if (!phaseOk)
                yield break;

            // Pop in: punchy overshoot scale then settle, rotation wiggle, strong fade.
            Sequence popupSeq = null;
            try
            {
                popupSeq = DOTween.Sequence().SetUpdate(true);
                if (popupRoot != null)
                {
                    popupSeq.Join(popupRoot.DOScale(Vector3.one * 1.15f, popupInDuration).SetEase(Ease.OutBack));
                    popupSeq.Join(popupRoot.DORotate(Vector3.zero, popupInDuration * 0.8f).SetEase(Ease.OutCubic));
                }
                if (popupCanvasGroup != null)
                    popupSeq.Join(popupCanvasGroup.DOFade(1f, popupInDuration).SetEase(Ease.OutCubic));
                if (fxCanvasGroup != null && fxCanvasGroup != popupCanvasGroup)
                    popupSeq.Join(fxCanvasGroup.DOFade(1f, popupInDuration).SetEase(Ease.OutCubic));
                if (symbolImage != null)
                {
                    popupSeq.Join(symbolImage.rectTransform.DOScale(Vector3.one, popupInDuration).SetEase(Ease.OutBack));
                    popupSeq.Join(symbolImage.rectTransform.DORotate(Vector3.zero, popupInDuration * 0.8f).SetEase(Ease.OutCubic));
                }
                if (popupRoot != null)
                    popupSeq.Append(popupRoot.DOScale(Vector3.one, popupInDuration * 0.35f).SetEase(Ease.OutQuad));
            }
            catch (System.Exception ex)
            {
                Fail(request, ex);
                popupSeq = null;
            }
            if (popupSeq == null)
                yield break;

            yield return WaitForTweenDone(popupSeq);

            // Gentle "breathe" pulse while the popup is held on screen.
            Sequence holdPulse = null;
            try
            {
                holdPulse = DOTween.Sequence().SetUpdate(true);
                if (popupRoot != null)
                {
                    holdPulse.AppendCallback(() => { if (playPopSound) PlayRewardSound(popSound); });
                    holdPulse.Join(popupRoot.DOScale(Vector3.one * 1.05f, 0.18f).SetEase(Ease.OutQuad));
                    holdPulse.Append(popupRoot.DOScale(Vector3.one, 0.18f).SetEase(Ease.InQuad));
                    holdPulse.SetLoops(-1);
                }
            }
            catch (System.Exception ex)
            {
                if (holdPulse != null && holdPulse.IsActive())
                    holdPulse.Kill();
                holdPulse = null;
                Fail(request, ex);
            }
            if (holdPulse == null)
                yield break;

            float holdElapsed = 0f;
            while (holdElapsed < popupHoldDuration)
            {
                yield return null;
                holdElapsed += Time.unscaledDeltaTime;
            }
            if (holdPulse != null && holdPulse.IsActive())
                holdPulse.Kill();

            // ---------------------------------------------------------------
            // 2) Explosion: popup bursts away, singularities spawn from it
            // ---------------------------------------------------------------
            Sequence explodeSeq = null;
            try
            {
                int count = Mathf.Clamp(amount, 1, maxSingularities);
                spawnedIcons.Clear();

                Vector3 popupCenterLocal = Vector3.zero;
                if (burstArea != null && popupRoot != null)
                    popupCenterLocal = burstArea.InverseTransformPoint(popupRoot.position);

                // The popup shrinks away (scale down) while the singularities burst out of it.
                explodeSeq = DOTween.Sequence().SetUpdate(true);
                if (playExplosionSound) PlayRewardSound(explosionSound);
                if (popupRoot != null)
                    explodeSeq.Join(popupRoot.DOScale(Vector3.zero, explodeDuration).SetEase(Ease.InQuad));
                if (popupCanvasGroup != null)
                    explodeSeq.Join(popupCanvasGroup.DOFade(0f, explodeDuration).SetEase(Ease.InQuad));
                if (fxCanvasGroup != null && fxCanvasGroup != popupCanvasGroup)
                    explodeSeq.Join(fxCanvasGroup.DOFade(0f, explodeDuration).SetEase(Ease.InQuad));

                // All singularities are born exactly where the amount + symbol popup just
                // was, then burst outward to their scattered positions: fast at first,
                // easing down as they reach their landing spot.
                // The singularity prefab already carries its own sprite, so it is left
                // unchanged here.
                for (int i = 0; i < count; i++)
                {
                    Image icon = CreateSingularity();
                    if (icon == null)
                        continue;

                    RectTransform iconRect = icon.rectTransform;
                    Vector2 jitter = Random.insideUnitCircle * spawnJitter;
                    float scatterAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
                    float scatterDist = Random.Range(0.35f, 1f) * singularityScatter;
                    Vector2 scatterOffset = new Vector2(Mathf.Cos(scatterAngle), Mathf.Sin(scatterAngle)) * scatterDist;
                    Vector3 scatterLocal = popupCenterLocal + (Vector3)(scatterOffset + jitter);

                    // Born at the popup centre, released with a tiny random nudge.
                    iconRect.localPosition = popupCenterLocal + (Vector3)Random.insideUnitCircle * 2f;
                    iconRect.localScale = Vector3.one * 0.3f;

                    float stagger = Random.Range(0f, 0.06f);

                    // Fast start then decelerate into the scattered landing spot.
                    explodeSeq.Insert(stagger, iconRect.DOLocalMove(scatterLocal, explodeDuration).SetEase(Ease.OutQuad));
                    explodeSeq.Insert(stagger, iconRect.DOScale(Vector3.one, explodeDuration).SetEase(Ease.OutBack));
                    explodeSeq.Insert(stagger, icon.DOFade(1f, explodeDuration * 0.6f).SetEase(Ease.OutCubic));

                    spawnedIcons.Add(icon);
                }
            }
            catch (System.Exception ex)
            {
                Fail(request, ex);
                explodeSeq = null;
            }
            if (explodeSeq == null)
                yield break;

            if (spawnedIcons.Count > 0)
                yield return WaitForTweenDone(explodeSeq);

            // Popup content is fully gone now; only the singularity icons remain.
            phaseOk = true;
            try
            {
                if (popupRoot != null)
                    popupRoot.gameObject.SetActive(false);
                if (symbolImage != null)
                    symbolImage.gameObject.SetActive(false);
                if (amountText != null)
                    amountText.gameObject.SetActive(false);
                if (popupCanvasGroup != null)
                    popupCanvasGroup.alpha = 0f;

                CanvasGroup contentGroup = fxCanvasGroup != null ? fxCanvasGroup : popupCanvasGroup;
                if (contentGroup != null)
                    contentGroup.alpha = 0f;
            }
            catch (System.Exception ex)
            {
                Fail(request, ex);
                phaseOk = false;
            }
            if (!phaseOk)
                yield break;

            // ---------------------------------------------------------------
            // 3) Fly to the reward's total symbol while its number counts up
            // ---------------------------------------------------------------
            // Make sure the total panel is fully in view before computing the fly target.
            if (panelSlideIn != null)
                yield return WaitForTweenDone(panelSlideIn);

            Sequence flySeq = null;
            try
            {
                RectTransform target = ResolveTotalTarget(data);
                Vector3 targetLocal = Vector3.zero;
                if (burstArea != null && target != null)
                    targetLocal = burstArea.InverseTransformPoint(target.position);

                flySeq = DOTween.Sequence().SetUpdate(true);

                int iconCount = Mathf.Max(1, spawnedIcons.Count);
                float totalFlightSpan = (iconCount - 1) * flyGap + flyDuration;
                float countSpan = Mathf.Max(countDuration, totalFlightSpan);

                // All singularities travel in parallel: each one begins its flight
                // flyGap seconds after the previous one, without waiting for it.
                // Sequence.Insert places every tween at an absolute timeline position,
                // so later icons overlap in flight instead of running one after another.
                for (int i = 0; i < spawnedIcons.Count; i++)
                {
                    Image icon = spawnedIcons[i];
                    if (icon == null)
                        continue;

                    RectTransform iconRect = icon.rectTransform;
                    float startTime = i * flyGap;

                    flySeq.Insert(startTime, iconRect.DOLocalMove(targetLocal, flyDuration).SetEase(Ease.InQuad).OnComplete(() => PunchTotalSymbol(data)));
                    flySeq.Insert(startTime, iconRect.DOScale(Vector3.one * 0.15f, flyDuration).SetEase(Ease.InQuad));
                    flySeq.Insert(startTime, iconRect.DORotate(new Vector3(0f, 0f, Random.Range(-140f, 140f)), flyDuration));
                    flySeq.Insert(startTime + flyDuration * 0.7f, icon.DOFade(0f, flyDuration * 0.3f));
                }

                // Count up strictly in parallel with the travel: a standalone tween that
                // runs for the entire flight window, independent of the fly sequence.
                if (data != null && data.totalText != null && request.NewTotal != request.OldTotal)
                {
                    QuizTextElement totalText = data.totalText;
                    DOVirtual.Int(request.OldTotal, request.NewTotal, countSpan, value =>
                    {
                        if (totalText != null)
                        {
                            try
                            {
                                totalText.SetText(value.ToString());
                            }
                            catch (System.Exception inner)
                            {
                                Debug.LogException(inner, this);
                            }
                        }
                    }).SetEase(Ease.OutCubic).SetUpdate(true);
                }
            }
            catch (System.Exception ex)
            {
                Fail(request, ex);
                flySeq = null;
            }
            if (flySeq == null)
                yield break;

            if (spawnedIcons.Count > 0)
                yield return WaitForTweenDone(flySeq);

            // ---------------------------------------------------------------
            // 4) Absorb punch: total symbol reacts as all singularities sink in
            // ---------------------------------------------------------------
            if (data != null && data.totalArea != null)
            {
                if (totalPunch != null && totalPunch.IsActive())
                    totalPunch.Kill();

                Sequence absorbSeq = null;
                try
                {
                    absorbSeq = DOTween.Sequence().SetUpdate(true);
                    absorbSeq.Join(data.totalArea.DOPunchScale(Vector3.one * absorbPunch, absorbPunchDuration).SetEase(Ease.OutQuad));
                    if (data.totalText != null && data.totalText.RectTransform != null)
                        absorbSeq.Join(data.totalText.RectTransform.DOPunchScale(Vector3.one * absorbPunch * 0.8f, absorbPunchDuration));
                }
                catch (System.Exception ex)
                {
                    Fail(request, ex);
                    absorbSeq = null;
                }
                if (absorbSeq == null)
                    yield break;

                yield return WaitForTweenDone(absorbSeq);
            }

            // ---------------------------------------------------------------
            // Cleanup: hide the popup, remove icons, slide the total panel back out
            // ---------------------------------------------------------------
            HidePopup();
            CleanupIcons();

            if (totalRewardPanel != null)
            {
                float hideDelayElapsed = 0f;
                while (hideDelayElapsed < panelHideDelay)
                {
                    yield return null;
                    hideDelayElapsed += Time.unscaledDeltaTime;
                }
                yield return WaitForTweenDone(SlideTotalPanelOut());
            }

            request.OnComplete?.Invoke();
        }

        private void Fail(RewardRequest request, System.Exception ex)
        {
            Debug.LogException(ex, this);
            HidePopup();
            CleanupIcons();
            HideTotalPanelInstantly();
            request.OnComplete?.Invoke();
        }

        private void PlayRewardSound(AudioClip clip)
        {
            if (clip == null || audioSource == null)
                return;
            audioSource.PlayOneShot(clip);
        }

        public void SetPopSoundEnabled(bool enabled)
        {
            playPopSound = enabled;
        }

        private Tween SlideTotalPanelIn()
        {
            if (totalRewardPanel == null)
                return null;
            return totalRewardPanel.DOAnchorPos(panelVisiblePosition, panelSlideDuration)
                .SetEase(Ease.OutCubic)
                .SetUpdate(true);
        }

        private Tween SlideTotalPanelOut()
        {
            if (totalRewardPanel == null)
                return null;
            return totalRewardPanel.DOAnchorPos(panelVisiblePosition + panelSlideOffset, panelSlideDuration)
                .SetEase(Ease.InQuad)
                .SetUpdate(true);
        }

        private void HideTotalPanelInstantly()
        {
            if (totalRewardPanel == null)
                return;
            totalRewardPanel.DOKill(false);
            totalRewardPanel.anchoredPosition = panelVisiblePosition + panelSlideOffset;
        }

        private void PunchTotalSymbol(RewardTypeData data)
        {
            if (data == null)
                return;

            if (playSingularityArriveSound) PlayRewardSound(singularityArriveSound);

            // Replace any punch still running so overlapping arrivals do not fight over the scale.
            if (totalPunch != null && totalPunch.IsActive())
                totalPunch.Kill();

            Sequence punch = DOTween.Sequence().SetUpdate(true);
            if (data.totalArea != null)
                punch.Join(data.totalArea.DOPunchScale(Vector3.one * arrivalPunch, arrivalPunchDuration).SetEase(Ease.OutQuad));
            if (data.totalText != null && data.totalText.RectTransform != null)
                punch.Join(data.totalText.RectTransform.DOPunchScale(Vector3.one * arrivalPunch * 0.8f, arrivalPunchDuration).SetEase(Ease.OutQuad));
            totalPunch = punch;
        }

        private Image CreateSingularity()
        {
            if (singularityPrefab == null || burstArea == null)
                return null;

            Image icon = Instantiate(singularityPrefab, burstArea);
            icon.gameObject.SetActive(true);
            RectTransform rt = icon.rectTransform;
            rt.anchoredPosition = Vector2.zero;
            rt.localRotation = Quaternion.identity;
            rt.sizeDelta = new Vector2(singularityWidth, singularityHeight);
            icon.raycastTarget = false;

            Color c = icon.color;
            c.a = 0f;
            icon.color = c;
            return icon;
        }

        private RectTransform ResolveTotalTarget(RewardTypeData data)
        {
            if (data != null)
            {
                if (data.totalArea != null)
                    return data.totalArea;
                if (data.totalText != null)
                    return data.totalText.RectTransform;
            }
            return null;
        }

        private void HidePopup()
        {
            if (fxCanvasGroup != null)
                fxCanvasGroup.alpha = 0f;

            if (popupCanvasGroup != null)
                popupCanvasGroup.alpha = 0f;

            if (popupRoot != null)
                popupRoot.gameObject.SetActive(false);
        }

        private void CleanupIcons()
        {
            for (int i = spawnedIcons.Count - 1; i >= 0; i--)
            {
                if (spawnedIcons[i] != null)
                {
                    DOTween.Kill(spawnedIcons[i].rectTransform);
                    Destroy(spawnedIcons[i].gameObject);
                }
            }
            spawnedIcons.Clear();
        }

        private void OnDestroy()
        {
            if (totalPunch != null && totalPunch.IsActive())
                totalPunch.Kill();
            CleanupIcons();
        }

        private IEnumerator WaitForTweenDone(Tween tween)
        {
            if (tween == null || !tween.IsActive())
                yield break;

            bool done = false;
            tween.OnComplete(() => done = true);
            if (!tween.IsPlaying())
                tween.Play();

            while (!done && tween.IsActive())
                yield return null;
        }
    }
}