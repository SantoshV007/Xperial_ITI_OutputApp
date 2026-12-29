using System;
using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.Networking;
using UnityEngine.ResourceManagement.AsyncOperations;
using AA = UnityEngine.AddressableAssets.Addressables;

namespace DesignPatterns.Addressables
{
    public class AddressableDownloadManager : MonoBehaviour
    {
        public static AddressableDownloadManager Instance { get; private set; }

        [Header("Status")]
        [SerializeField]
        private bool downloadComplete = false;
        [SerializeField]
        private float downloadProgress = 0f;
        [SerializeField]
        private string downloadStatus = "";

        public event Action OnDownloadComplete;
        public event Action<string> OnDownloadFailed;
        public event Action<float> OnProgressChanged;
        public event Action<string> OnStatusChanged;

        public bool IsDownloadComplete => downloadComplete;
        public float DownloadProgress => downloadProgress;
        public string DownloadStatus => downloadStatus;

        private const string CatalogBaseUrl = "https://santoshv007.github.io/ITI_Xperial_Addressable_Data/Android";
        private const string CatalogFileName = "catalog_0.1.1";
        private const string Label = "Scene_Assets_Data";

        private AsyncOperationHandle downloadHandle;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            StartCoroutine(Initialize());
        }

        private IEnumerator Initialize()
        {
            SetStatus("Initializing...");
            SetProgress(0f);

            Debug.Log("[AddrMgr] Attempting local init...");
            AsyncOperationHandle<IResourceLocator> initHandle = AA.InitializeAsync();
            yield return initHandle;

            if (initHandle.IsValid() && initHandle.Status == AsyncOperationStatus.Succeeded)
            {
                Debug.Log("[AddrMgr] Local catalog found!");
                AA.Release(initHandle);
                yield return DownloadLabel();
                yield break;
            }

            Debug.LogWarning("[AddrMgr] No local catalog, downloading from server...");
            if (initHandle.IsValid()) AA.Release(initHandle);
            yield return DownloadCatalogThenLabel();
        }

        private IEnumerator DownloadCatalogThenLabel()
        {
            SetStatus("Downloading catalog...");
            SetProgress(0.05f);

            string catalogDir = Path.Combine(Application.persistentDataPath, "AddressableCatalog");
            if (!Directory.Exists(catalogDir))
                Directory.CreateDirectory(catalogDir);

            foreach (string ext in new[] { ".bin", ".hash" })
            {
                string fileName = CatalogFileName + ext;
                string url = $"{CatalogBaseUrl}/{fileName}";
                string localPath = Path.Combine(catalogDir, fileName);

                UnityWebRequest request = UnityWebRequest.Get(url);
                yield return request.SendWebRequest();

#if UNITY_2020_1_OR_NEWER
                if (request.result != UnityWebRequest.Result.Success)
#else
                if (request.isNetworkError || request.isHttpError)
#endif
                {
                    Debug.LogError($"[AddrMgr] Failed to download {fileName}: {request.error}");
                    SetStatus("Failed to download catalog");
                    OnDownloadFailed?.Invoke(request.error);
                    yield break;
                }

                File.WriteAllBytes(localPath, request.downloadHandler.data);
                Debug.Log($"[AddrMgr] Saved {fileName} ({request.downloadHandler.data.Length} bytes)");
                request.Dispose();
            }

            Debug.Log("[AddrMgr] Loading catalog...");
            SetStatus("Loading catalog...");
            SetProgress(0.15f);

            string localCatalogPath = Path.Combine(catalogDir, CatalogFileName + ".bin");
            AsyncOperationHandle<IResourceLocator> catalogHandle = AA.LoadContentCatalogAsync(localCatalogPath);
            yield return catalogHandle;

            if (!catalogHandle.IsValid() || catalogHandle.Status != AsyncOperationStatus.Succeeded)
            {
                string err = catalogHandle.IsValid()
                    ? catalogHandle.OperationException?.Message ?? "Unknown"
                    : "Invalid handle";
                Debug.LogError($"[AddrMgr] Catalog load failed: {err}");
                if (catalogHandle.IsValid()) AA.Release(catalogHandle);
                OnDownloadFailed?.Invoke("Catalog load failed");
                yield break;
            }

            Debug.Log($"[AddrMgr] Catalog loaded: {catalogHandle.Result.Keys.Count()} keys");
            // NOTE: Do NOT release catalogHandle here because releasing the catalog locator unloads it,
            // causing subsequent addressable operations (GetDownloadSizeAsync, DownloadDependenciesAsync) to fail with invalid handle.

            yield return DownloadLabel();
        }

        private IEnumerator DownloadLabel()
        {
            Debug.Log($"[AddrMgr] Getting download size for label '{Label}'...");
            SetStatus("Calculating download size...");
            SetProgress(0.2f);

            AsyncOperationHandle<long> sizeHandle = AA.GetDownloadSizeAsync(Label);
            yield return sizeHandle;

            if (!sizeHandle.IsValid() || sizeHandle.Status != AsyncOperationStatus.Succeeded)
            {
                string err = sizeHandle.IsValid()
                    ? sizeHandle.OperationException?.Message ?? "Unknown"
                    : "Invalid handle";
                Debug.LogError($"[AddrMgr] GetDownloadSize failed: {err}");
                if (sizeHandle.IsValid()) AA.Release(sizeHandle);
                Complete();
                yield break;
            }

            long totalBytes = sizeHandle.Result;
            AA.Release(sizeHandle);

            if (totalBytes <= 0)
            {
                Debug.Log("[AddrMgr] Everything is already cached");
                Complete();
                yield break;
            }

            float totalMB = totalBytes / (1024f * 1024f);
            Debug.Log($"[AddrMgr] Need to download {totalMB:F1} MB");
            SetStatus($"Downloading {totalMB:F1} MB...");
            SetProgress(0.3f);

            downloadHandle = AA.DownloadDependenciesAsync(Label);

            while (!downloadHandle.IsDone)
            {
                float progress = Mathf.Lerp(0.3f, 0.95f, downloadHandle.PercentComplete);
                SetProgress(progress);
                yield return null;
            }

            if (!downloadHandle.IsValid() || downloadHandle.Status != AsyncOperationStatus.Succeeded)
            {
                string err = downloadHandle.IsValid()
                    ? downloadHandle.OperationException?.Message ?? "Unknown"
                    : "Invalid handle";
                Debug.LogError($"[AddrMgr] Download failed: {err}");
                if (downloadHandle.IsValid()) AA.Release(downloadHandle);
                OnDownloadFailed?.Invoke(err);
                yield break;
            }

            Debug.Log($"[AddrMgr] Successfully downloaded dependencies for label '{Label}'");
            AA.Release(downloadHandle);
            Complete();
        }

        private void Complete()
        {
            SetProgress(1f);
            SetStatus("Ready");
            downloadComplete = true;
            Debug.Log("[AddrMgr] All done!");
            OnDownloadComplete?.Invoke();
        }

        private void SetProgress(float progress)
        {
            downloadProgress = progress;
            OnProgressChanged?.Invoke(progress);
        }

        private void SetStatus(string status)
        {
            downloadStatus = status;
            OnStatusChanged?.Invoke(status);
            Debug.Log($"[AddrMgr] Status: {status}");
        }
    }
}
