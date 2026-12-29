using UnityEngine;
using TMPro;
using IndianFontCorrector.ConvertLanguage;
using Unity.VisualScripting;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ConvertedTextApply : MonoBehaviour
{
    [SerializeField]
    private string HindiText;
    [SerializeField]
    private string TeluguText;

    private TextMeshProUGUI textComponent;
    private void Awake()
    {
        Start();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TextMeshProUGUI textComponent = GetComponent<TextMeshProUGUI>();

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
                textComponent.font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
                ConvertLang.SetLanguage(Language.Hindi);
                textComponent.text = ConvertLang.Convert(RemoveHindiNukta(HindiText));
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

    public string RemoveHindiNukta(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        return input
            .Replace("ड़", "ड")
            .Replace("ढ़", "ढ")
            .Replace("क़", "क")
            .Replace("ख़", "ख")
            .Replace("ग़", "ग")
            .Replace("ज़", "ज")
            .Replace("फ़", "फ")
            .Replace("य़", "य")
            .Replace("ऱ", "र");
    }


}
