using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using AA = UnityEngine.AddressableAssets.Addressables;

namespace DesignPatterns.UI
{
    /// <summary>
    /// A loading page that shows scene loading progress on a slider.
    /// Supports both Addressables and standard SceneManager loading.
    /// Switches orientation to Left Landscape when loading starts
    /// and back to Portrait when loading finishes.
    /// </summary>
    public class SceneLoadingPage : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("Root GameObject of the loading page. Activated when loading starts.")]
        [SerializeField]
        private GameObject loadingPageRoot;

        [Tooltip("Slider that reflects loading progress (0-1).")]
        [SerializeField]
        private Slider progressBar;

        [Tooltip("Optional text label showing percentage.")]
        [SerializeField]
        private TMPro.TextMeshProUGUI progressText;

        [Header("Loading")]
        [Tooltip("If true, loads scenes via Addressables. If false, uses SceneManager.")]
        [SerializeField]
        private bool useAddressables = true;

        [Header("Animation")]
        [Tooltip("Duration of the loading page fade-in.")]
        [SerializeField]
        private float fadeInDuration = 0.4f;

        [Tooltip("Duration of the loading page fade-out after loading completes.")]
        [SerializeField]
        private float fadeOutDuration = 0.3f;

        [Tooltip("Minimum time in seconds the loading page stays visible. Progress bar fills over this duration even if the scene loads faster.")]
        [SerializeField]
        private float minimumDisplayDuration = 5f;

        [Header("Orientation")]
        [Tooltip("Orientation to set while the target scene is loading.")]
        [SerializeField]
        private ScreenOrientation loadingOrientation = ScreenOrientation.LandscapeLeft;

        [Tooltip("Orientation to restore after the scene has loaded.")]
        [SerializeField]
        private ScreenOrientation defaultOrientation = ScreenOrientation.Portrait;

        private CanvasGroup loadingPageCanvasGroup;
        private bool isLoading;

        private void Awake()
        {
            if (loadingPageRoot != null)
            {
                loadingPageCanvasGroup = loadingPageRoot.GetComponent<CanvasGroup>();
                if (loadingPageCanvasGroup == null)
                    loadingPageCanvasGroup = loadingPageRoot.AddComponent<CanvasGroup>();

                loadingPageCanvasGroup.alpha = 0f;
                loadingPageRoot.SetActive(false);
            }
        }

        /// <summary>
        /// Loads the given scene with a progress bar. Called by ExpandableMenu when a sub-button is clicked.
        /// </summary>
        public void LoadScene(string sceneName)
        {
            if (isLoading || string.IsNullOrEmpty(sceneName)) return;
            StartCoroutine(LoadSceneRoutine(sceneName));
        }

        private IEnumerator LoadSceneRoutine(string sceneName)
        {
            isLoading = true;

            Screen.orientation = loadingOrientation;

            if (loadingPageRoot != null)
                loadingPageRoot.SetActive(true);

            if (loadingPageCanvasGroup != null)
            {
                loadingPageCanvasGroup.alpha = 0f;
                loadingPageCanvasGroup.DOFade(1f, fadeInDuration).SetUpdate(true);
            }

            if (progressBar != null)
                progressBar.value = 0f;

            if (useAddressables)
                yield return LoadSceneAddressable(sceneName);
            else
                yield return LoadSceneStandard(sceneName);

            Screen.orientation = defaultOrientation;
            isLoading = false;
        }

        private IEnumerator LoadSceneAddressable(string sceneName)
        {
            AsyncOperationHandle<SceneInstance> handle = default;
            bool addressableFailed = false;

            try
            {
                handle = AA.LoadSceneAsync(sceneName, LoadSceneMode.Single, false);
            }
            catch (System.Exception ex)
            {
                Debug.LogWarning($"[SceneLoadingPage] Addressables exception for scene '{sceneName}': {ex.Message}. Falling back to standard async load.");
                addressableFailed = true;
            }

            if (!addressableFailed && handle.IsValid())
            {
                float elapsed = 0f;

                while (elapsed < minimumDisplayDuration || !handle.IsDone)
                {
                    elapsed += Time.unscaledDeltaTime;

                    float displayProgress = Mathf.Clamp01(elapsed / minimumDisplayDuration);
                    float loadProgress = handle.PercentComplete;
                    float shownProgress = Mathf.Min(displayProgress, loadProgress);

                    UpdateProgress(shownProgress);

                    if (elapsed >= minimumDisplayDuration && handle.PercentComplete >= 0.9f)
                    {
                        UpdateProgress(1f);
                        break;
                    }

                    yield return null;
                }

                yield return new WaitForSeconds(0.2f);

                if (handle.Status != AsyncOperationStatus.Succeeded)
                {
                    Debug.LogWarning($"[SceneLoadingPage] Failed to load scene '{sceneName}' via Addressables: {handle.OperationException?.Message ?? "Unknown error"}. Falling back to standard async scene load.");
                    if (handle.IsValid()) AA.Release(handle);
                    addressableFailed = true;
                }
                else
                {
                    handle.Result.ActivateAsync();
                    yield return new WaitUntil(() => handle.IsDone);
                }
            }

            if (addressableFailed)
            {
                yield return LoadSceneStandard(sceneName);
            }
        }

        private IEnumerator LoadSceneStandard(string sceneName)
        {
            AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
            if (op == null)
            {
                Debug.LogWarning($"[SceneLoadingPage] Could not load scene '{sceneName}'. Make sure it is added to Build Settings.");
                HideLoadingPage();
                yield break;
            }

            op.allowSceneActivation = false;

            float elapsed = 0f;

            while (elapsed < minimumDisplayDuration || !op.isDone)
            {
                elapsed += Time.unscaledDeltaTime;

                float displayProgress = Mathf.Clamp01(elapsed / minimumDisplayDuration);
                float loadProgress = Mathf.Clamp01(op.progress / 0.9f);
                float shownProgress = Mathf.Min(displayProgress, loadProgress);

                UpdateProgress(shownProgress);

                if (elapsed >= minimumDisplayDuration && op.progress >= 0.9f)
                {
                    UpdateProgress(1f);
                    break;
                }

                yield return null;
            }

            yield return new WaitForSeconds(0.2f);

            op.allowSceneActivation = true;

            yield return new WaitUntil(() => op.isDone);
        }

        private void UpdateProgress(float progress)
        {
            if (progressBar != null)
                progressBar.value = progress;

            if (progressText != null)
                progressText.text = Mathf.RoundToInt(progress * 100f) + "%";
        }

        private void HideLoadingPage()
        {
            Screen.orientation = defaultOrientation;
            isLoading = false;

            if (loadingPageCanvasGroup != null)
            {
                loadingPageCanvasGroup.DOFade(0f, fadeOutDuration).SetUpdate(true)
                    .OnComplete(() =>
                    {
                        if (loadingPageRoot != null)
                            loadingPageRoot.SetActive(false);
                    });
            }
            else
            {
                if (loadingPageRoot != null)
                    loadingPageRoot.SetActive(false);
            }
        }
    }
}
