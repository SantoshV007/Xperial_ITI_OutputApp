using SFB;
using Suburb;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.IO;
using System;
using TMPro;

// The UploadDataState class handles the functionality for uploading data.
public class UploadDataState : MonoBehaviour
{
    // Private reference to the PlayerController.
    private PlayerController player;


    // Public list to store audio data.
    public List<AudioData> audioDatas;
    // Public list to store video data.
    public List<VideoData> videoDatas;
    // Public reference to the input field for the intro problem text.
    public TMP_InputField introproblemtxt;
    // Public reference to the input field for the enter house text.
    public TMP_InputField enterhousetxt;
    // Public reference to the input field for the intro collider text.
    public TMP_InputField introcollidertxt;
    // Public reference to the input field for the objective ID text.
    public TMP_InputField objectiveidtxt;
    // Public reference to the input field for the state text.
    public TMP_InputField statetxt;
    // Public reference to the text field for the video URL.
    public TMP_Text videoUrltxt;
    // Public reference to the text field for the intro problem voiceover URL.
    public TMP_Text introproblemUrltxt;
    // Public reference to the text field for the enter house voiceover URL.
    public TMP_Text enterhouseUrltxt;

    //public UploadDataState(PlayerController player)
    //{
    //    this.player = player;
    //}
    // Called when the script instance is being loaded.
    private void Start()
    {
        // Calls the method to initialize the upload data screen.
        EnterUploadData();
    }

    // Initializes the UI elements and event listeners for data uploading.
    public void EnterUploadData()
    {
        // Initializes the lists for video and audio data.
        videoDatas = new List<VideoData>();
        audioDatas = new List<AudioData>();

        // Finds and assigns UI components to their respective variables.
        introproblemtxt = FindFirstGameObject("IntroProblemStatementTxt").GetComponent<TMP_InputField>();
        enterhousetxt = FindFirstGameObject("EnterHouseTxt").GetComponent<TMP_InputField>();
        introcollidertxt = FindFirstGameObject("IntroColliderName").GetComponent<TMP_InputField>();
        objectiveidtxt = FindFirstGameObject("objectiveidtxt").GetComponent<TMP_InputField>();
        statetxt = FindFirstGameObject("statetxt").GetComponent<TMP_InputField>();

        // Finds and assigns UI text components.
        videoUrltxt = FindFirstGameObject("VideoUploadName").GetComponent<TMP_Text>();
        introproblemUrltxt = FindFirstGameObject("introproblemVOName").GetComponent<TMP_Text>();
        enterhouseUrltxt = FindFirstGameObject("enterhouseVOName").GetComponent<TMP_Text>();

        // Removes all existing listeners from the buttons.
        FindFirstGameObject("IntroVideoClipBtn").GetComponent<Button>().onClick.RemoveAllListeners();
        FindFirstGameObject("IntroProblemStatementVO").GetComponent<Button>().onClick.RemoveAllListeners();
        FindFirstGameObject("EnterHouseVO").GetComponent<Button>().onClick.RemoveAllListeners();
        FindFirstGameObject("UploadButton").GetComponent<Button>().onClick.RemoveAllListeners();

        // Adds new listeners to the buttons for handling clicks.
        FindFirstGameObject("IntroVideoClipBtn").GetComponent<Button>().onClick.AddListener(() => { VideoUploadBtn(); });
        FindFirstGameObject("IntroProblemStatementVO").GetComponent<Button>().onClick.AddListener(() => { VoiceOverUpload(FindFirstGameObject("introproblemVOName")); });
        FindFirstGameObject("EnterHouseVO").GetComponent<Button>().onClick.AddListener(() => { VoiceOverUpload(FindFirstGameObject("enterhouseVOName")); });
        FindFirstGameObject("UploadButton").GetComponent<Button>().onClick.AddListener(() => { UploadBtn(); });
    }
    // Handles the video file upload button click.
    public void VideoUploadBtn()
    {
        // Defines the allowed file extensions for the file browser.
        var extensions = new[] {
            new ExtensionFilter("Sound Files", "mp4")
            };
        // Opens the file browser to select a video file.
        var paths = StandaloneFileBrowser.OpenFilePanel("Open File", "", extensions, true);
        // Checks if a file was selected.
        if (paths.Length > 0)
        {
            // Displays the URI of the selected file.
            videoUrltxt.text = new System.Uri(paths[0]).AbsoluteUri;
            // Starts a coroutine to handle video data download.
            StartCoroutine(videoData(new System.Uri(paths[0]).AbsoluteUri));
        }
    }
    // Handles the voiceover file upload button click.
    public void VoiceOverUpload(GameObject objectname)
    {
        // Defines the allowed file extensions for the file browser.
        var extensions = new[] {
            new ExtensionFilter("Sound Files", "mp3")
            };
        // Opens the file browser to select an audio file.
        var paths = StandaloneFileBrowser.OpenFilePanel("Open File", "", extensions, true);
        // Checks if a file was selected.
        if (paths.Length > 0)
        {
            // Updates the text field based on the button that was clicked.
            if (objectname.name == "introproblemVOName")
            {
                introproblemUrltxt.text = new System.Uri(paths[0]).AbsoluteUri;
            }
            else if (objectname.name == "enterhouseVOName")
            {
                enterhouseUrltxt.text = new System.Uri(paths[0]).AbsoluteUri;
            }
            // Starts a coroutine to handle audio data download.
            StartCoroutine(audioData(new System.Uri(paths[0]).AbsoluteUri));
        }
    }
    // Coroutine to download video data from a URL.
    IEnumerator videoData(string url)
    {
        // Creates a UnityWebRequest to get the video data.
        UnityWebRequest www = UnityWebRequest.Get(url);

        // Sends the request and waits for it to complete.
        yield return www.SendWebRequest();

        // Checks for successful download.
        if (www.result == UnityWebRequest.Result.Success)
        {
            // Adds the downloaded video data to the list.
            videoDatas.Add(new VideoData { videofileData = www.downloadHandler.data });
            //videofileData = www.downloadHandler.data;
        }
    }
    // Coroutine to download audio data from a URL.
    IEnumerator audioData(string url)
    {
        // Creates a UnityWebRequest to get the audio data.
        UnityWebRequest www = UnityWebRequest.Get(url);

        // Sends the request and waits for it to complete.
        yield return www.SendWebRequest();

        // Checks for successful download.
        if (www.result == UnityWebRequest.Result.Success)
        {
            // Adds the downloaded audio data to the list.
            audioDatas.Add(new AudioData { audiofileData = www.downloadHandler.data });
        }
    }
    // Handles the upload button click.
    public void UploadBtn()
    {
        // Starts the coroutine to upload the files.
        StartCoroutine(Uploadfile());
    }
    // Coroutine to upload files to a server.
    private IEnumerator Uploadfile()
    {
        // Creates a UnityWebRequest for the upload.
        UnityWebRequest request = new UnityWebRequest("https://api.arithmate.com/xperial-level-one-template-data/upload", UnityWebRequest.kHttpVerbPOST);
        // Creates a new WWWForm to hold the data.
        WWWForm form = new WWWForm();
        // Adds each video file to the form.
        for (int i = 0; i < videoDatas.Count; i++)
        {
            form.AddBinaryData("videos", videoDatas[i].videofileData, "video" + i + ".mp4", "video/mp4");
        }
        // Adds an empty field if there are no videos.
        if (videoDatas.Count == 0)
        {
            form.AddField("videos", "");
        }
        // Adds text fields to the form.
        form.AddField("userId", "123"); // Add an extra field, e.g., user ID
        form.AddField("objective_id", objectiveidtxt.text);
        form.AddField("state", statetxt.text);
        form.AddField("colider", introcollidertxt.text);
        //form.AddField("dataFiles[0][text_key]", "introproblemtxt");
        //form.AddField("dataFiles[0][text_value]", introproblemtxt.text);
        //form.AddField("dataFiles[0][mp3_key]", "introproblem_vo");
        //form.AddBinaryData("dataFiles", audioDatas[0].audiofileData, "introproblem.mp3", "audio/mp3");


        //form.AddField("dataFiles[1][text_key]", "enterhousetxt");
        //form.AddField("dataFiles[1][text_value]", enterhousetxt.text);
        //form.AddField("dataFiles[1][mp3_key]", "enterhous_vo");
        //string audiofileName = Path.GetFileName(filePath);
        //form.AddBinaryData("dataFiles", audioDatas[1].audiofileData, "enterhouse.mp3", "audio/mp3");
        // Sets the form data as the request body.
        request.uploadHandler = new UploadHandlerRaw(form.data);
        // Sets the download handler for the response.
        request.downloadHandler = new DownloadHandlerBuffer();
        // Sets the headers for the multipart form.
        foreach (var header in form.headers)
        {
            request.SetRequestHeader(header.Key, header.Value);
        }
        // Creates a certificate handler to accept all certificates.
        var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
        request.certificateHandler = cert;
        // Sends the request and waits for it to complete.
        yield return request.SendWebRequest();
        // Checks for errors in the request.
        if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
        {
            // Logs an error if the upload fails.
            Debug.LogError("Error uploading video: " + request.error);
        }
        else
        {
            //FindFirstGameObject("UploadDataScreen").SetActive(false);
            // Logs a success message if the upload is successful.
            Debug.Log("Video uploaded successfully! Response: " + request.downloadHandler.text);
        }
    }

    // Contains per-frame logic for this state.
    public void Update()
    {
        //Actions related to this state to be done here
    }

    // Called when exiting this state.
    public void Exit()
    {
        // Logs a message when the state is exited.
        Debug.Log("Exiting UploadDataScript");
    }
    // Helper method to find a GameObject by name.
    private GameObject FindFirstGameObject(string name)
    {
        // Gets all transforms in the scene, including inactive ones.
        Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

        // Iterates through each transform.
        foreach (Transform t in transforms)
        {
            // Checks if the transform's name matches the provided name.
            if (t.name == name)
            {
                // Returns the GameObject if a match is found.
                return t.gameObject;
            }
        }

        // Returns null if no GameObject with the specified name is found.
        return null;
    }
}

// Serializable class to hold audio file data.
[System.Serializable]
public class AudioData
{
    // Byte array to store the audio file data.
    public byte[] audiofileData;
    // String for a text key.
    public string text_key;
    // String for a text value.
    public string text_value;
    // String for an mp3 key.
    public string mp3_key;

}
// Serializable class to hold video file data.
[System.Serializable]
public class VideoData
{
    // Byte array to store the video file data.
    public byte[] videofileData;
}
// Serializable class to hold object-specific data.
[System.Serializable]
public class objectData
{
    // String for a text key.
    public string text_key;
    // String for a text value.
    public string text_value;
    // String for an mp3 key.
    public string mp3_key;
    // String for an mp3 value.
    public string mp3_value;
    // String for an object ID.
    public string _id;
}
// Serializable class to represent the file data structure.
[System.Serializable]
public class fileData
{
    // String for the file ID.
    public string _id;
    // String for the objective ID.
    public string objective_id;
    // String for the level name.
    public string levelname;
    // String for the language.
    public string language;
    // String for the state.
    public string state;
    // String for the collider.
    public string colider;
    // List of video objects.
    public List<Video> video;
    // List of object data.
    public List<objectData> data;
    // Boolean to indicate status.
    public bool status;
    // DateTime for creation time.
    public DateTime created_at;
    // DateTime for last update time.
    public DateTime updated_at;
    // Integer for version.
    public int __v;
}
// Serializable class to represent the overall response structure from the API.
[System.Serializable]
public class Level1TemplateDataUpload
{
    // Boolean to indicate success.
    public bool success;
    // List of file data.
    public List<fileData> data;
}
// Serializable class to represent a video link and ID.
[System.Serializable]
public class Video
{
    // String for the video link.
    public string link;
    // String for the video ID.
    public string _id;
}