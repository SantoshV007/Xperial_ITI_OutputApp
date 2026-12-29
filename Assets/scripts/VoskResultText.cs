using UnityEngine;
using UnityEngine.UI;

public class VoskResultText : MonoBehaviour
{
    public VoskSpeechToText VoskSpeechToText;
    public InputField ResultText;

    void Awake()
    {
        VoskSpeechToText.OnTranscriptionResult += OnTranscriptionResult;
    }

    private void OnTranscriptionResult(string obj)
    {
        Debug.Log(obj);
        var result = new RecognitionResult(obj);
        float confidence = 0.0f;
        for (int i = 0; i < result.Phrases.Length; i++)
        {
            if (result.Phrases[i].Confidence > confidence)
            {
                confidence = result.Phrases[i].Confidence;

                ResultText.text += result.Phrases[i].Text;
            }


        }



    }
}
