using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using IndianFontCorrector.ConvertLanguage;

public class Subtitles : MonoBehaviour
{

    [SerializeField]
    public TextMeshProUGUI subtitle_TextField;

    [SerializeField]
    public GameObject subtitle_BG_Panel;

    [SerializeField]
    public string subtitle_Text;

    Coroutine currentCoroutine;

    // Start is called before the first frame update
    void Start()
    {
        //subtitle_TextField.text = "";
    }

    // public void showSubtitle(string subtitleText, float subtitleDisplayTime)
    // {
    //     if (currentCoroutine != null)
    //     {
    //         StopCoroutine(currentCoroutine);
    //     }

    //     subtitle_TextField.font = CommonScript.currentFont;

    //     subtitle_BG_Panel.SetActive(false);
    //     subtitle_TextField.color = Color.white;

    //     subtitle_Text = subtitleText;
    //     currentCoroutine = StartCoroutine(subtitleProcess(subtitleText, subtitleDisplayTime));

    // }

    public void showSubtitle(string subtitleText, float subtitleDisplayTime)
  {
      if (currentCoroutine != null)
      {
          StopCoroutine(currentCoroutine);
      }        
      subtitle_TextField.font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
      ConvertLang.SetLanguage(Language.Hindi);
      subtitle_Text = ConvertLang.Convert(subtitleText);
      
      currentCoroutine = StartCoroutine(subtitleProcess(subtitle_Text, subtitleDisplayTime));

  }

    public void showSubtitle(string subtitleText, float subtitleDisplayTime, bool showBG)
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
        }
        subtitle_BG_Panel.SetActive(false);
        
        ConvertLang.SetLanguage(Language.Hindi);
        subtitleText = ConvertLang.Convert(subtitleText);
        subtitle_Text = subtitleText;
        currentCoroutine = StartCoroutine(subtitleProcess(subtitleText, subtitleDisplayTime, showBG));

    }

    IEnumerator subtitleProcess(string subtitleText, float subtitleDisplayTime)
    {
        subtitle_TextField.color = Color.white;

        subtitle_TextField.overrideColorTags = true;
        int fps = 30;
        float fadeIncrement = 255 / fps;
        float fadeTime = 0.1f;
        float elapsed = 0;
        float timePerFrame = fadeTime / fps;
        subtitle_TextField.text = subtitleText;
        Color32 fadeColour = subtitle_TextField.color;
        //fadeColour.a = 0f;
        fadeColour = new Color32(fadeColour.r, fadeColour.g, fadeColour.b, 0);
        subtitle_TextField.color = fadeColour;

        while (elapsed <= fadeTime)
        {
            //fadeColour.a += fadeIncrement;
            int a = fadeColour.a + (int)fadeIncrement;
            fadeColour = new Color32(fadeColour.r, fadeColour.g, fadeColour.b, (byte)a);
            subtitle_TextField.color = fadeColour;
            elapsed += timePerFrame;
            yield return new WaitForSeconds(timePerFrame * Time.deltaTime);
        }
        fadeColour = new Color32(fadeColour.r, fadeColour.g, fadeColour.b, 255);
        subtitle_TextField.color = fadeColour;

        yield return new WaitForSeconds(subtitleDisplayTime - 0.2f);

        elapsed = 0f;
        fadeColour.a = 1;
        subtitle_TextField.color = fadeColour;

        while (elapsed <= fadeTime)
        {
            //fadeColour.a -= fadeIncrement;
            int a = fadeColour.a - (int)fadeIncrement;
            fadeColour = new Color32(fadeColour.r, fadeColour.g, fadeColour.b, (byte)a);
            subtitle_TextField.color = fadeColour;
            elapsed += timePerFrame;
            yield return new WaitForSeconds(timePerFrame * Time.deltaTime);
        }

        fadeColour = new Color32(fadeColour.r, fadeColour.g, fadeColour.b, 0);
        subtitle_TextField.color = fadeColour;

    }

    IEnumerator subtitleProcess(string subtitleText, float subtitleDisplayTime, bool showBGPanel)
    {
        if (showBGPanel)
        {
            subtitle_TextField.color = Color.white;
            StartCoroutine(showBG());
        }

        subtitle_TextField.overrideColorTags = true;
        int fps = 30;
        float fadeIncrement = 255 / fps;
        float fadeTime = 0.1f;
        float elapsed = 0;
        float timePerFrame = fadeTime / fps;
        subtitle_TextField.text = subtitleText;
        Color32 fadeColour = subtitle_TextField.color;
        //fadeColour.a = 0f;
        fadeColour = new Color32(fadeColour.r, fadeColour.g, fadeColour.b, 0);
        subtitle_TextField.color = fadeColour;

        while (elapsed <= fadeTime)
        {
            //fadeColour.a += fadeIncrement;
            int a = fadeColour.a + (int)fadeIncrement;
            fadeColour = new Color32(fadeColour.r, fadeColour.g, fadeColour.b, (byte)a);
            subtitle_TextField.color = fadeColour;
            elapsed += timePerFrame;
            yield return new WaitForSeconds(timePerFrame * Time.deltaTime);
        }
        fadeColour = new Color32(fadeColour.r, fadeColour.g, fadeColour.b, 255);
        subtitle_TextField.color = fadeColour;

        yield return new WaitForSeconds(subtitleDisplayTime - 0.2f);

        elapsed = 0f;
        fadeColour.a = 1;
        subtitle_TextField.color = fadeColour;

        while (elapsed <= fadeTime)
        {
            //fadeColour.a -= fadeIncrement;
            int a = fadeColour.a - (int)fadeIncrement;
            fadeColour = new Color32(fadeColour.r, fadeColour.g, fadeColour.b, (byte)a);
            subtitle_TextField.color = fadeColour;
            elapsed += timePerFrame;
            yield return new WaitForSeconds(timePerFrame * Time.deltaTime);
        }

        fadeColour = new Color32(fadeColour.r, fadeColour.g, fadeColour.b, 0);
        subtitle_TextField.color = fadeColour;

        if (showBGPanel)
        {
            StartCoroutine(removeBG());
            subtitle_TextField.color = Color.white;
        }

        subtitle_TextField.text = "";

    }

    IEnumerator showBG()
    {
        subtitle_BG_Panel.SetActive(true);

        float elapsedTime = 0f;
        float waitTime = 0.1f;        
        float currentDirtAplha = subtitle_BG_Panel.GetComponent<Image>().color.a;
        float targetDirtAlpha = 1f;
        Color tempColor = subtitle_BG_Panel.GetComponent<Image>().color;
        while (elapsedTime < waitTime)
        {            
            tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
            subtitle_BG_Panel.GetComponent<Image>().color = tempColor;
            elapsedTime += Time.deltaTime;

            yield return null;
        }

        tempColor = subtitle_BG_Panel.GetComponent<Image>().color;
        tempColor.a = 1f;
        subtitle_BG_Panel.GetComponent<Image>().color = tempColor;

    }

    IEnumerator removeBG()
    {
        float elapsedTime = 0f;
        float waitTime = 0.1f;
        float currentDirtAplha = subtitle_BG_Panel.GetComponent<Image>().color.a;
        float targetDirtAlpha = 0f;
        Color tempColor = subtitle_BG_Panel.GetComponent<Image>().color;
        while (elapsedTime < waitTime)
        {
            tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
            subtitle_BG_Panel.GetComponent<Image>().color = tempColor;
            elapsedTime += Time.deltaTime;

            yield return null;
        }
        tempColor = subtitle_BG_Panel.GetComponent<Image>().color;
        tempColor.a = 0f;
        subtitle_BG_Panel.GetComponent<Image>().color = tempColor;

        subtitle_BG_Panel.SetActive(false);

    }

}

