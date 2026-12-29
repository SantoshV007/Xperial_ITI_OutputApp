using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DesignPatterns.Addressables
{
    /// <summary>
    /// Initial loading screen that shows download progress before the main menu.
    /// Listens to AddressableDownloadManager events and transitions when done.
    /// </summary>
    public class InitialLoadingScreen : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("Root of the loading screen. Active during download, hidden after.")]
        [SerializeField]
        private GameObject loadingScreenRoot;

        [Tooltip("Slider showing download progress (0-1).")]
        [SerializeField]
        private Slider progressBar;

        [Tooltip("Text showing download percentage.")]
        [SerializeField]
        private TMPro.TextMeshProUGUI progressText;

        [Tooltip("Text showing status message (e.g. 'Downloading 150 MB...').")]
        [SerializeField]
        private TMPro.TextMeshProUGUI statusText;

        [Header("Animation")]
        [Tooltip("Fade-in duration when loading screen appears.")]
        [SerializeField]
        private float fadeInDuration = 0.5f;

        [Tooltip("Fade-out duration when loading screen disappears.")]
        [SerializeField]
        private float fadeOutDuration = 0.5f;

        [Tooltip("Scene to load after download completes.")]
        [SerializeField]
        private string nextSceneName = "Level_Selector";

        private CanvasGroup canvasGroup;

        private void Awake()
        {
            if (loadingScreenRoot != null)
            {
                canvasGroup = loadingScreenRoot.GetComponent<CanvasGroup>();
                if (canvasGroup == null)
                    canvasGroup = loadingScreenRoot.AddComponent<CanvasGroup>();

                canvasGroup.alpha = 0f;
                loadingScreenRoot.SetActive(true);
            }

            Subscribe();
        }

        private void OnEnable()
        {
            Subscribe();
        }

        private void OnDisable()
        {
            Unsubscribe();
        }

        private bool subscribed = false;

        private void Subscribe()
        {
            if (subscribed) return;
            if (AddressableDownloadManager.Instance != null)
            {
                AddressableDownloadManager.Instance.OnProgressChanged += OnProgressChanged;
                AddressableDownloadManager.Instance.OnStatusChanged += OnStatusChanged;
                AddressableDownloadManager.Instance.OnDownloadComplete += OnDownloadComplete;
                AddressableDownloadManager.Instance.OnDownloadFailed += OnDownloadFailed;
                subscribed = true;
            }
        }

        private void Unsubscribe()
        {
            if (!subscribed) return;
            if (AddressableDownloadManager.Instance != null)
            {
                AddressableDownloadManager.Instance.OnProgressChanged -= OnProgressChanged;
                AddressableDownloadManager.Instance.OnStatusChanged -= OnStatusChanged;
                AddressableDownloadManager.Instance.OnDownloadComplete -= OnDownloadComplete;
                AddressableDownloadManager.Instance.OnDownloadFailed -= OnDownloadFailed;
                subscribed = false;
            }
        }

        private void Start()
        {
            Subscribe();

            if (canvasGroup != null)
                canvasGroup.DOFade(1f, fadeInDuration).SetUpdate(true);

            if (AddressableDownloadManager.Instance != null)
            {
                OnProgressChanged(AddressableDownloadManager.Instance.DownloadProgress);
                OnStatusChanged(AddressableDownloadManager.Instance.DownloadStatus);

                if (AddressableDownloadManager.Instance.IsDownloadComplete)
                {
                    OnDownloadComplete();
                    return;
                }
            }
            else
            {
                if (progressBar != null)
                    progressBar.value = 0f;

                if (progressText != null)
                    progressText.text = "0%";

                if (statusText != null)
                    statusText.text = "Preparing...";
            }
        }

        private void OnProgressChanged(float progress)
        {
            if (progressBar != null)
                progressBar.value = progress;

            if (progressText != null)
                progressText.text = Mathf.RoundToInt(progress * 100f) + "%";
        }

        private void OnStatusChanged(string status)
        {
            if (statusText != null)
                statusText.text = status;
        }

        private void OnDownloadComplete()
        {
            StartCoroutine(TransitionToNextScene());
        }

        private void OnDownloadFailed(string error)
        {
            if (statusText != null)
                statusText.text = "Download failed: " + error + "\nPlease check your connection and restart.";

            Debug.LogError($"[InitialLoadingScreen] Download failed: {error}");
        }

        private IEnumerator TransitionToNextScene()
        {
            yield return new WaitForSeconds(0.5f);

            if (canvasGroup != null)
            {
                canvasGroup.DOFade(0f, fadeOutDuration).SetUpdate(true)
                    .OnComplete(() => LoadNextScene());
            }
            else
            {
                LoadNextScene();
            }
        }

        private void LoadNextScene()
        {
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
        }
    }
}
