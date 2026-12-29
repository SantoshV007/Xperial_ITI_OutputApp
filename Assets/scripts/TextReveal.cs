using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;

public class TextReveal : MonoBehaviour
{

    [SerializeField]
    TextMeshProUGUI textField;

    [SerializeField]
    float revealDuration;

    [SerializeField]
    public string revealText;

    private void OnEnable()
    {
        StartCoroutine(RevealText(textField, revealDuration, revealText));
    }

    //IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
    //{
    //    text.text = "";
    //
    //    String[] originalString = originalText.Split(" ");
    //    float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
    //    var numCharsRevealed = 1;
    //    text.text += originalString[0];
    //    while (numCharsRevealed < originalString.Length)
    //    {
    //        text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
    //        ++numCharsRevealed;
    //        yield return new WaitForSeconds(revealTimerPerCharacter);
    //    }
    //
    //}

    IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
    {
        text.text = "";

        int totalChars = originalText.Length;
        float revealTimerPerCharacter = totalRevealDuration / Mathf.Max(1, totalChars);

        for (int i = 0; i < totalChars; i++)
        {
            text.text = originalText.Substring(0, i + 1);
            yield return new WaitForSeconds(revealTimerPerCharacter);
        }
    }

}
