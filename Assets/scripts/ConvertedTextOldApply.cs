using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IndianFontCorrector.ConvertLanguage;

[RequireComponent(typeof(Text))]
public class ConvertedTextOldApply : MonoBehaviour
{
    [SerializeField]
    private string HindiText;
    [SerializeField]
    private string TeluguText;

    private Text textComponent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        Start();
    }
    void Start()
    {
        Text textComponent = GetComponent<Text>();

        Language currentLanguage = Language.English;

        if (CommonScript.Languagesstr == "english")
        {
            currentLanguage = Language.English;
        }
        else if (CommonScript.Languagesstr == "Hindi")
        {
            currentLanguage = Language.Hindi;
        }

        switch (currentLanguage)
        {
            case Language.Hindi:
                textComponent.font = (Font)Resources.Load("HindiFonts/Noto-Sans-Devanagari-Regular");
                ConvertLang.SetLanguage(Language.Hindi);
                textComponent.text = ConvertLang.Convert(HindiText);
                break;
            case Language.Telugu:
                textComponent.text = TeluguText;
                break;
        }
    }

    private void OnEnable()
    {
        Start();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
