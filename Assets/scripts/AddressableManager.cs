using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using UnityEngine.AddressableAssets.ResourceLocators;
using TMPro;
using UnityEngine.UI;
using Suburb;

// Class responsible for managing Addressable assets, including loading and downloading.
public class AddressableManager : MonoBehaviour
{ 
    // A reference to the Addressable asset.
    public AssetReference assetReference;

    // A reference to the canvas that displays download progress.
    [SerializeField]
    public GameObject downloadProgressCanvas;

    // A reference to the TextMeshProUGUI element for displaying download percentage.
    [SerializeField]
    public TextMeshProUGUI downloadPregressText;

    // A reference to the Slider element for displaying download progress.
    [SerializeField]
    public Slider downloadPregressSlider;

    private void Start()
    {
        // Checks if the language is not set.
        if (CommonScript.Languagesstr=="")
        {
            //LoadAssetFromAddressable(assetReference);
        }
        //GetDataFromServerAddressables("House_Assets");

        
        
    }
    public void LoadAssetFromAddressable(AssetReference assetReference)
    {
        // Logs that asset loading is starting.
        Debug.Log("Asset loading!");

        // Load the asset asynchronously from Addressables (local if bundled locally)
        // Initiates an asynchronous load operation for a GameObject.
        AsyncOperationHandle handle = assetReference.LoadAssetAsync<GameObject>();

        // Starts a coroutine to monitor the download progress.
        StartCoroutine(downloadProgress(handle));

        // Handle the loaded asset
        // Registers a callback to be invoked when the load operation completes.
        handle.Completed += (op) =>
        {
            // Checks if the operation was successful.
            if(op.Status == AsyncOperationStatus.Succeeded)
            {
                // Retrieves the loaded asset from the operation result.
                GameObject loadedAsset = op.Result as GameObject;
                // Instantiates the loaded asset.
                GameObject gm=Instantiate(loadedAsset);
                // Renames the instantiated GameObject.
                gm.name = "House_01";
                // Deactivates the GameObject.
                gm.SetActive(false);
                // Logs success message.
                Debug.Log("Asset loaded and instantiated successfully!");
            }
            else
            {
                // If loading failed, tries to get the data from the server.
                GetDataFromServerAddressables("House_Assets");

                // The following commented-out code block shows alternative ways to handle the Task, which are not currently used.
                //GetDataFromServerAddressables("House_Assets").ContinueWith(task =>
                //{
                //    if (task.IsFaulted)
                //    {
                //        Debug.Log("Failed to load asset. not ok");
                //    }
                //    else if (task.IsCompleted)
                //    {
                //        GameObject loadedAsset = op.Result as GameObject;
                //        GameObject gm = Instantiate(loadedAsset);
                //        gm.name = "House_01";
                //        gm.SetActive(false);
                //        Debug.Log("Asset downloaded and instantiated successfully!");
                //    }
                //});
                //task.Wait();
                //if(task.Status == TaskStatus.RanToCompletion)
                //{
                //    GameObject loadedAsset = op.Result as GameObject;
                //    GameObject gm = Instantiate(loadedAsset);
                //    gm.name = "House_01";
                //    gm.SetActive(false);
                //    Debug.Log("Asset downloaded and instantiated successfully!");
                //}

                // Logs an error if the initial load failed.
                Debug.LogError("Failed to load asset.");
            }
        };
    }

    IEnumerator downloadProgress(AsyncOperationHandle handle)
    {
        // Activates the download progress UI.
        downloadProgressCanvas.SetActive(true);

        // Gets the current download status.
        handle.GetDownloadStatus();

        // Loops while the download is not yet complete.
        while(handle.PercentComplete != 1f)
        {
            // Logs the download progress (commented out).
            //Debug.Log("Addressables download progress: " + handle.PercentComplete + ", " + handle.GetDownloadStatus());

            // Updates the download status.
            handle.GetDownloadStatus();
            // Updates the progress text with the current percentage.
            downloadPregressText.text = ((float)System.Math.Round((handle.PercentComplete * 100f), 2)).ToString() + " %";
            // Updates the slider value.
            downloadPregressSlider.value = handle.PercentComplete;
            
            // Waits for the next frame.
            yield return null;
        }

        // Final update of progress UI after completion.
        handle.GetDownloadStatus();
        downloadPregressText.text = ((float)System.Math.Round((handle.PercentComplete * 100f), 2)).ToString() + " %";
        downloadPregressSlider.value = handle.PercentComplete;

        // Logs completion message.
        Debug.Log("Completed addressables download!");

        // Waits for a short duration.
        yield return new WaitForSeconds(3f);

        // Deactivates the download progress UI.
        downloadProgressCanvas.SetActive(false);

        // Waits for the next frame before ending the coroutine.
        yield return null;
    }

    public async Task GetDataFromServerAddressables(string label)
    {
        // Checks if the label is "House_Assets".
        if (label == "House_Assets")
        {
            // Asynchronously loads the resource locations for the specified label.
            var obj = await Addressables.LoadResourceLocationsAsync(label).Task;

            
            // Iterates through each found resource location.
            foreach (var s in obj)
            {
                // Checks if the resource type is a GameObject.
                if (s.ResourceType == typeof(GameObject))
                {
                    // Logs that a House Asset is being loaded.
                    Debug.Log("Loading House Asset");
                    // Asynchronously loads the GameObject from the location.
                    GameObject loadedAsset = await Addressables.LoadAssetAsync<GameObject>(s).Task;

                    // Checks if the asset was loaded successfully.
                    if (loadedAsset != null)
                    {
                        // Instantiates the loaded asset.
                        GameObject gm = Instantiate(loadedAsset);
                        // Renames the instantiated GameObject.
                        gm.name = "House_01";
                        // Deactivates the GameObject.
                        gm.SetActive(false);
                    }
                }
            }
        }     
    }
}