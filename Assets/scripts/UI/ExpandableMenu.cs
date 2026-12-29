using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AA = UnityEngine.AddressableAssets.Addressables;

namespace DesignPatterns.UI
{
    /// <summary>
    /// Manages a list of expandable main buttons. Clicking a main button toggles
    /// its sub-buttons open/closed with DOTween animations. Sub-buttons load scenes
    /// via a loading page that shows progress.
    /// </summary>
    public class ExpandableMenu : MonoBehaviour
    {
        [Header("Buttons")]
        [Tooltip("List of expandable button groups. Each entry defines a main button and its sub-buttons.")]
        [SerializeField]
        private List<ExpandableButtonData> buttons = new List<ExpandableButtonData>();

        [Header("Animations")]
        [Tooltip("Duration of the sub-button container expand/collapse animation.")]
        [SerializeField]
        private float expandDuration = 0.35f;

        [Tooltip("Ease type for the expand/collapse animation.")]
        [SerializeField]
        private Ease expandEase = Ease.OutCubic;

        [Tooltip("Duration of the sub-button fade-in when expanding.")]
        [SerializeField]
        private float subButtonFadeDuration = 0.2f;

        [Tooltip("Stagger delay between each sub-button appearing.")]
        [SerializeField]
        private float subButtonStagger = 0.05f;

        [Tooltip("Scale punch magnitude when a sub-button appears.")]
        [SerializeField]
        private float subButtonPunchScale = 0.15f;

        [Header("Layout")]
        [Tooltip("The content RectTransform inside the ScrollView. Its height is adjusted so all buttons remain scrollable.")]
        [SerializeField]
        private RectTransform scrollViewContent;

        [Tooltip("The ScrollRect component. Used to detect scrolling and reset the idle timer.")]
        [SerializeField]
        private ScrollRect scrollRect;

        [Tooltip("Vertical spacing between main buttons in pixels.")]
        [SerializeField]
        private float mainButtonSpacing = 8f;

        [Tooltip("Vertical spacing between sub-buttons inside a container in pixels.")]
        [SerializeField]
        private float subButtonSpacing = 4f;

        [Header("Sound")]
        [Tooltip("AudioSource used to play button click sounds.")]
        [SerializeField]
        private AudioSource audioSource;

        [Tooltip("Sound played when a main button is toggled open/closed.")]
        [SerializeField]
        private AudioClip toggleSound;

        [Tooltip("Sound played when a sub-button is clicked.")]
        [SerializeField]
        private AudioClip subButtonClickSound;

        [Header("Idle Animation")]
        [Tooltip("Time in seconds of inactivity before idle animations start playing.")]
        [SerializeField]
        private float idleDelay = 5f;

        [Tooltip("Scale multiplier for the punch-in effect (e.g. 0.15 = 15% larger).")]
        [SerializeField]
        private float idlePunchInScale = 0.15f;

        [Tooltip("Scale multiplier for the punch-out effect (e.g. 0.1 = 10% smaller).")]
        [SerializeField]
        private float idlePunchOutScale = 0.1f;

        [Tooltip("Duration of the punch-in animation.")]
        [SerializeField]
        private float idlePunchInDuration = 0.25f;

        [Tooltip("Duration of the punch-out animation.")]
        [SerializeField]
        private float idlePunchOutDuration = 0.3f;

        [Tooltip("Delay between each button's wave animation.")]
        [SerializeField]
        private float idleWaveStagger = 0.12f;

        [Header("Loading")]
        [Tooltip("Reference to the SceneLoadingPage that handles scene loading.")]
        [SerializeField]
        private SceneLoadingPage loadingPage;

        [Header("Module Info Display")]
        [Tooltip("Displays the module number (e.g. MODULE 1) when a sub-button is clicked.")]
        [SerializeField]
        private TextMeshProUGUI moduleNumberText;

        [Tooltip("Displays the main module title (from Title_Text (TMP) child) when a sub-button is clicked.")]
        [SerializeField]
        private TextMeshProUGUI moduleTitleText;

        private readonly List<bool> expanded = new List<bool>();
        private readonly List<float> originalYPositions = new List<float>();
        private readonly List<Sequence> activeSequences = new List<Sequence>();
        private readonly List<float> cumulativeOffsets = new List<float>();
        private readonly List<float> expandedHeights = new List<float>();
        private readonly List<GameObject> idleAnimTargets = new List<GameObject>();
        private float baseContentHeight;
        private bool isLoading;
        private float lastInteractionTime;
        private bool idleAnimationPlaying;
        private Sequence idleSequence;

        private void Awake()
        {
            lastInteractionTime = Time.unscaledTime;

            if (scrollViewContent != null)
                baseContentHeight = scrollViewContent.sizeDelta.y;

            for (int i = 0; i < buttons.Count; i++)
            {
                expanded.Add(false);
                activeSequences.Add(null);
                cumulativeOffsets.Add(0f);
                expandedHeights.Add(0f);

                if (buttons[i].mainButton != null)
                    idleAnimTargets.Add(buttons[i].mainButton);
            }

            RecalculateBasePositions();

            for (int i = 0; i < buttons.Count; i++)
            {
                if (buttons[i].mainButton != null)
                {
                    RectTransform mainRect = buttons[i].mainButton.GetComponent<RectTransform>();
                    if (mainRect != null)
                        mainRect.anchoredPosition = new Vector2(mainRect.anchoredPosition.x, originalYPositions[i]);
                }

                if (buttons[i].subButtonContainer != null)
                    buttons[i].subButtonContainer.gameObject.SetActive(false);

                SetupSubButtonListeners(i);
            }

            for (int i = 0; i < buttons.Count; i++)
            {
                if (buttons[i].mainButton != null)
                {
                    int index = i;
                    Button btn = buttons[i].mainButton.GetComponent<Button>();
                    if (btn != null)
                        btn.onClick.AddListener(() => OnMainButtonClicked(index));
                }
            }

            if (scrollRect != null)
            {
                EventTrigger trigger = scrollRect.gameObject.GetComponent<EventTrigger>();
                if (trigger == null)
                    trigger = scrollRect.gameObject.AddComponent<EventTrigger>();

                EventTrigger.Entry scrollEntry = new EventTrigger.Entry();
                scrollEntry.eventID = EventTriggerType.Scroll;
                scrollEntry.callback.AddListener((data) => ResetIdleTimer());
                trigger.triggers.Add(scrollEntry);

                EventTrigger.Entry dragEntry = new EventTrigger.Entry();
                dragEntry.eventID = EventTriggerType.Drag;
                dragEntry.callback.AddListener((data) => ResetIdleTimer());
                trigger.triggers.Add(dragEntry);
            }
        }

        private void Start()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = 120;
        }

        private void Update()
        {
            if (idleAnimationPlaying) return;
            if (Time.unscaledTime - lastInteractionTime >= idleDelay)
                StartIdleAnimation();
        }

        private void StartIdleAnimation()
        {
            idleAnimationPlaying = true;

            idleSequence = DOTween.Sequence().SetUpdate(true);

            float punchIn = idlePunchInDuration;
            float punchOut = idlePunchOutDuration;
            float punchTotal = punchIn + punchOut + punchIn;

            for (int i = 0; i < idleAnimTargets.Count; i++)
            {
                if (idleAnimTargets[i] == null) continue;

                float start = idleWaveStagger * i;
                Transform t = idleAnimTargets[i].transform;

                idleSequence.Insert(start, t.DOScale(1f + idlePunchInScale, punchIn).SetEase(Ease.OutQuad));
                idleSequence.Insert(start + punchIn, t.DOScale(1f - idlePunchOutScale, punchOut).SetEase(Ease.InOutQuad));
                idleSequence.Insert(start + punchIn + punchOut, t.DOScale(1f, punchIn).SetEase(Ease.OutQuad));
            }

            float waveEnd = idleWaveStagger * Mathf.Max(0, idleAnimTargets.Count - 1) + punchTotal;
            idleSequence.AppendInterval(waveEnd + 0.1f);

            idleSequence.OnComplete(() =>
            {
                idleAnimationPlaying = false;
                lastInteractionTime = Time.unscaledTime;
            });
        }

        private void StopIdleAnimation()
        {
            if (!idleAnimationPlaying) return;

            idleAnimationPlaying = false;
            idleSequence?.Kill();
            idleSequence = null;

            for (int i = 0; i < idleAnimTargets.Count; i++)
            {
                if (idleAnimTargets[i] != null)
                    idleAnimTargets[i].transform.localScale = Vector3.one;
            }
        }

        private void ResetIdleTimer()
        {
            lastInteractionTime = Time.unscaledTime;
            StopIdleAnimation();
        }

        private void RecalculateBasePositions()
        {
            originalYPositions.Clear();

            float currentY = 0f;

            for (int i = 0; i < buttons.Count; i++)
            {
                if (buttons[i].mainButton == null)
                {
                    originalYPositions.Add(currentY);
                    continue;
                }

                RectTransform mainRect = buttons[i].mainButton.GetComponent<RectTransform>();
                if (mainRect == null)
                {
                    originalYPositions.Add(currentY);
                    continue;
                }

                originalYPositions.Add(currentY);
                currentY -= mainRect.sizeDelta.y + mainButtonSpacing;
            }
        }

        private void SetupSubButtonListeners(int buttonIndex)
        {
            ExpandableButtonData data = buttons[buttonIndex];
            if (data.subButtons == null) return;

            for (int j = 0; j < data.subButtons.Length; j++)
            {
                if (data.subButtons[j] == null) continue;

                int subIndex = j;
                Button btn = data.subButtons[j].GetComponent<Button>();
                if (btn != null)
                    btn.onClick.AddListener(() => OnSubButtonClicked(buttonIndex, subIndex));
            }
        }

        private void OnMainButtonClicked(int index)
        {
            if (isLoading) return;
            if (index < 0 || index >= buttons.Count) return;

            ResetIdleTimer();
            PlaySound(toggleSound);

            if (expanded[index])
                CollapseGroup(index);
            else
                ExpandGroup(index);
        }

        private void ExpandGroup(int index)
        {
            ExpandableButtonData data = buttons[index];
            if (data.subButtonContainer == null || data.subButtons == null) return;

            expanded[index] = true;
            data.subButtonContainer.gameObject.SetActive(true);

            activeSequences[index]?.Kill();

            float containerHeight = CalculateContainerHeight(data);
            expandedHeights[index] = containerHeight;

            Sequence seq = DOTween.Sequence();

            data.subButtonContainer.sizeDelta = new Vector2(data.subButtonContainer.sizeDelta.x, 0f);
            seq.Append(data.subButtonContainer.DOSizeDelta(
                new Vector2(data.subButtonContainer.sizeDelta.x, containerHeight),
                expandDuration).SetEase(expandEase));

            for (int i = 0; i < data.subButtons.Length; i++)
            {
                if (data.subButtons[i] == null) continue;

                GameObject sub = data.subButtons[i];
                CanvasGroup cg = GetOrAddCanvasGroup(sub);
                RectTransform subRect = sub.GetComponent<RectTransform>();

                sub.SetActive(true);
                cg.alpha = 0f;
                subRect.localScale = Vector3.one * 0.5f;

                float delay = expandDuration * 0.3f + subButtonStagger * i;

                seq.InsertCallback(delay, () =>
                {
                    cg.alpha = 0f;
                    subRect.localScale = Vector3.one * 0.5f;
                });

                seq.Insert(delay, cg.DOFade(1f, subButtonFadeDuration));
                seq.Insert(delay, subRect.DOScale(Vector3.one, subButtonFadeDuration)
                    .SetEase(Ease.OutBack));
            }

            activeSequences[index] = seq;

            for (int i = 0; i < data.subButtons.Length; i++)
            {
                if (data.subButtons[i] != null && !idleAnimTargets.Contains(data.subButtons[i]))
                    idleAnimTargets.Add(data.subButtons[i]);
            }

            ShiftButtonsBelow(index, true);
        }

        private void CollapseGroup(int index)
        {
            ExpandableButtonData data = buttons[index];
            if (data.subButtonContainer == null) return;

            expanded[index] = false;

            ShiftButtonsBelow(index, false);

            activeSequences[index]?.Kill();

            Sequence seq = DOTween.Sequence();

            for (int i = data.subButtons.Length - 1; i >= 0; i--)
            {
                if (data.subButtons[i] == null || !data.subButtons[i].activeSelf) continue;

                CanvasGroup cg = GetOrAddCanvasGroup(data.subButtons[i]);
                RectTransform subRect = data.subButtons[i].GetComponent<RectTransform>();

                float delay = subButtonStagger * (data.subButtons.Length - 1 - i);

                seq.Insert(delay, cg.DOFade(0f, subButtonFadeDuration * 0.5f));
                seq.Insert(delay, subRect.DOScale(Vector3.one * 0.5f, subButtonFadeDuration * 0.5f)
                    .SetEase(Ease.InQuad));
            }

            float totalCollapseDelay = subButtonStagger * data.subButtons.Length;
            seq.AppendInterval(totalCollapseDelay);
            seq.Append(data.subButtonContainer.DOSizeDelta(
                new Vector2(data.subButtonContainer.sizeDelta.x, 0f),
                expandDuration * 0.5f).SetEase(Ease.InCubic));

            seq.OnComplete(() =>
            {
                data.subButtonContainer.gameObject.SetActive(false);
                for (int i = 0; i < data.subButtons.Length; i++)
                {
                    if (data.subButtons[i] != null)
                        idleAnimTargets.Remove(data.subButtons[i]);
                }
            });

            activeSequences[index] = seq;
        }

        private void OnSubButtonClicked(int buttonIndex, int subIndex)
        {
            if (isLoading) return;

            ResetIdleTimer();

            ExpandableButtonData data = buttons[buttonIndex];
            if (data.subButtons == null || subIndex >= data.subButtons.Length) return;

            UpdateModuleInfoDisplay(buttonIndex);

            if (data.sceneNames == null || subIndex >= data.sceneNames.Length) return;

            string sceneName = data.sceneNames[subIndex];
            if (string.IsNullOrEmpty(sceneName)) return;

            PlaySound(subButtonClickSound);
            isLoading = true;

            if (loadingPage != null)
                loadingPage.LoadScene(sceneName);
            else
                StartCoroutine(FallbackLoadScene(sceneName));
        }

        private void UpdateModuleInfoDisplay(int buttonIndex)
        {
            // Field 1: Module number like "MODULE 1" (buttonIndex is 0-based).
            if (moduleNumberText != null)
                moduleNumberText.text = $"Module {buttonIndex + 1}".ToUpperInvariant();

            // Field 2: Title from main module button's child "Title_Text (TMP)".
            if (moduleTitleText != null)
            {
                string title = GetMainButtonTitle(buttonIndex);
                moduleTitleText.text = title.ToUpperInvariant();
            }
        }

        private string GetMainButtonTitle(int buttonIndex)
        {
            if (buttonIndex < 0 || buttonIndex >= buttons.Count) return string.Empty;

            GameObject mainButton = buttons[buttonIndex].mainButton;
            if (mainButton == null) return string.Empty;

            // Try direct child first, then recursive search in case it is nested deeper.
            Transform titleTransform = mainButton.transform.Find("Title_Text (TMP)")
                ?? FindChildRecursive(mainButton.transform, "Title_Text (TMP)");

            if (titleTransform != null)
            {
                TextMeshProUGUI tmp = titleTransform.GetComponent<TextMeshProUGUI>();
                if (tmp != null)
                    return tmp.text ?? string.Empty;
            }

            return string.Empty;
        }

        private static Transform FindChildRecursive(Transform parent, string childName)
        {
            foreach (Transform child in parent)
            {
                if (child.name == childName)
                    return child;

                Transform found = FindChildRecursive(child, childName);
                if (found != null)
                    return found;
            }
            return null;
        }

        private IEnumerator FallbackLoadScene(string sceneName)
        {
            bool loadedViaAddressables = false;
            AsyncOperationHandle<SceneInstance> handle = default;

            try
            {
                handle = AA.LoadSceneAsync(sceneName, LoadSceneMode.Single, true);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[ExpandableMenu] Failed to start Addressable load for '{sceneName}': {ex.Message}");
            }

            if (handle.IsValid())
            {
                yield return handle;

                if (handle.Status == AsyncOperationStatus.Succeeded)
                {
                    loadedViaAddressables = true;
                }
                else
                {
                    Debug.LogWarning($"[ExpandableMenu] Addressable load failed for '{sceneName}': {handle.OperationException?.Message}. Retrying via SceneManager.LoadSceneAsync.");
                    if (handle.IsValid()) AA.Release(handle);
                }
            }

            if (!loadedViaAddressables)
            {
                AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
                if (op == null)
                {
                    Debug.LogError($"[ExpandableMenu] Failed to load scene '{sceneName}' via SceneManager as well. Ensure scene is added to Build Settings.");
                    isLoading = false;
                    yield break;
                }

                while (!op.isDone)
                    yield return null;
            }

            isLoading = false;
        }

        private float CalculateContainerHeight(ExpandableButtonData data)
        {
            if (data.subButtons == null || data.subButtons.Length == 0) return 0f;

            float totalHeight = 0f;

            for (int i = 0; i < data.subButtons.Length; i++)
            {
                if (data.subButtons[i] == null) continue;
                RectTransform subRect = data.subButtons[i].GetComponent<RectTransform>();
                if (subRect != null)
                    totalHeight += subRect.sizeDelta.y;
            }

            totalHeight += subButtonSpacing * (data.subButtons.Length - 1);

            return totalHeight;
        }

        private void ShiftButtonsBelow(int changedIndex, bool expand)
        {
            float delta = expand ? expandedHeights[changedIndex] : -expandedHeights[changedIndex];

            for (int i = changedIndex + 1; i < buttons.Count; i++)
                cumulativeOffsets[i] += delta;

            if (!expand)
                expandedHeights[changedIndex] = 0f;

            RecalculateAllPositions();
        }

        private void RecalculateAllPositions()
        {
            float totalExpandedHeight = 0f;
            for (int i = 0; i < buttons.Count; i++)
                totalExpandedHeight += expandedHeights[i];

            if (scrollViewContent != null)
            {
                float targetHeight = baseContentHeight + totalExpandedHeight;
                scrollViewContent.DOSizeDelta(
                    new Vector2(scrollViewContent.sizeDelta.x, targetHeight),
                    expandDuration).SetEase(expandEase).SetUpdate(true);
            }

            for (int i = 0; i < buttons.Count; i++)
            {
                if (buttons[i].mainButton == null) continue;

                RectTransform mainRect = buttons[i].mainButton.GetComponent<RectTransform>();
                if (mainRect == null) continue;

                float targetY = originalYPositions[i] - cumulativeOffsets[i];
                mainRect.DOAnchorPosY(targetY, expandDuration).SetEase(expandEase).SetUpdate(true);
            }
        }

        private CanvasGroup GetOrAddCanvasGroup(GameObject go)
        {
            CanvasGroup cg = go.GetComponent<CanvasGroup>();
            if (cg == null)
                cg = go.AddComponent<CanvasGroup>();
            return cg;
        }

        private void PlaySound(AudioClip clip)
        {
            if (clip == null || audioSource == null) return;
            audioSource.PlayOneShot(clip);
        }
    }
}
