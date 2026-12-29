using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

// This class is responsible for tracking and sending user data to a server.
public class UserTrackController : MonoBehaviour
{
    // Public method to start the coroutine for setting checkpoint status.
    public void checkpointstatusSet(checkpointstatus checkpointstatus)
    {
        // Starts the coroutine.
        StartCoroutine(checkpointstatusSets(checkpointstatus));
    }
    // Coroutine to send a POST request to set a checkpoint's status.
    public IEnumerator checkpointstatusSets(checkpointstatus checkpointstatus)
    {
        // Retrieves the user token from PlayerPrefs.
        string token = PlayerPrefs.GetString("Token");
        // Converts the checkpointstatus object to a JSON string.
        string json = JsonUtility.ToJson(checkpointstatus);

        // Creates a certificate handler to accept all certificates.
        var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
        // Creates a UnityWebRequest for a POST request to the specified URL.
        UnityWebRequest www = UnityWebRequest.Post(CommonScript.URL + "checkpoint-status/set", json, "application/json");
        // Sets the request header for content type.
        www.SetRequestHeader("Content-Type", "application/json");
        // Sets the authorization header with the user token.
        www.SetRequestHeader("Authorization", "Bearer " + token);
        // Assigns the certificate handler to the request.
        www.certificateHandler = cert;
        // Sends the web request and waits for its completion.
        yield return www.SendWebRequest();

        // Disposes of the certificate handler to free up resources.
        cert?.Dispose();

        // Checks if the request was successful.
        if (www.result != UnityWebRequest.Result.Success)
        {
            // Logs the error if the request failed.
            Debug.Log(www.error);
        }
        else
        {
            // Logs the response text if the request was successful.
            Debug.Log(www.downloadHandler.text);
        }
    }
    // Public method to start the coroutine for tracking user checkpoints.
    public void Usertrack(userTrackPoint userTrackPoint)
    {
        // Starts the coroutine.
        StartCoroutine(Usertracks(userTrackPoint));
    }
    // Coroutine to send a POST request to track a user's checkpoint.
    public IEnumerator Usertracks(userTrackPoint userTrackPoint)
    {
        // Retrieves the user token from PlayerPrefs.
        string token = PlayerPrefs.GetString("Token");
        // Converts the userTrackPoint object to a JSON string.
        string json = JsonUtility.ToJson(userTrackPoint);

        // Creates a certificate handler to accept all certificates.
        var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
        // Creates a UnityWebRequest for a POST request to the specified URL.
        UnityWebRequest www = UnityWebRequest.Post(CommonScript.URL + "user-checkpoints/track", json, "application/json");
        // Sets the request header for content type.
        www.SetRequestHeader("Content-Type", "application/json");
        // Sets the authorization header with the user token.
        www.SetRequestHeader("Authorization", "Bearer " + token);
        // Assigns the certificate handler to the request.
        www.certificateHandler = cert;
        // Sends the web request and waits for its completion.
        yield return www.SendWebRequest();

        // Disposes of the certificate handler to free up resources.
        cert?.Dispose();

        // Checks if the request was successful.
        if (www.result != UnityWebRequest.Result.Success)
        {
            // Logs the error if the request failed.
            Debug.Log(www.error);
        }
        else
        {
            // Logs the response text if the request was successful.
            Debug.Log(www.downloadHandler.text);
        }
    }
}
// Class to define the structure of a checkpoint status object.
public class checkpointstatus
{
    // Public string for the user ID.
    public string user_id;
    // Public string for the level.
    public string level;
    // Public string for the checkpoint.
    public string checkpoint;
    // Public string for the checkpoint's status.
    public string checkpoint_status;
}
// Class to define the structure of a user tracking point object.
public class userTrackPoint
{
    // Public string for the user ID.
    public string user_id;
    // Public string for the level.
    public string level;
    // Public string for the checkpoint.
    public string checkpoint;
    // Public list of strings for question data.
    public List<string> question_data;
    // Public list of strings for user answers.
    public List<string> user_answer;
    // Public boolean to flag if the answer was correct.
    public bool correct_answer_flag;
    // Public boolean to flag the traversal status.
    public bool traversal_status;
    // Public string for the attempt count.
    public string attempt_count;
}