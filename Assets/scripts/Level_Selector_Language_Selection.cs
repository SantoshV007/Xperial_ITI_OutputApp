using UnityEngine;
using IndianFontCorrector.ConvertLanguage;
using TMPro;
using Unity.VisualScripting;

public class Level_Selector_Language_Selection : MonoBehaviour
{
    [SerializeField]
    private GameObject ButtonPanel; // Panel containing language selection buttons

    void Start()
    {
        // Check if a language has already been selected
        if (CommonScript.Languagesstr != "")
        {
            ButtonPanel?.SetActive(false);   // Hide button panel if language is already selected
            SelectLanguage(CommonScript.Languagesstr); // Set the previously selected language
        }
    }

    public void SelectLanguage(string language)
    {
        switch (language)
        {
            case "Hindi":
                // Load Hindi font and set language
                CommonScript.currentFont = Resources.Load<TMP_FontAsset>("HindiFonts/NotoSansDevanagari-Regular SDF");
                ConvertLang.SetLanguage(Language.Hindi);
                break;
            case "Telugu":
                // Load Telugu font and set language
                CommonScript.currentFont = Resources.Load<TMP_FontAsset>("TeluguFonts/NotoSansTelugu-Regular SDF");
                ConvertLang.SetLanguage(Language.Telugu);
                break;
        }

        FindCustom findCustom = new FindCustom();

        // Sets the quality level of the game. The value is taken from a dropdown UI element.
        QualitySettings.SetQualityLevel(findCustom.findFirstGameObjectFromActiveScene("GameQualitySelectionDropdown").GetComponent<TMP_Dropdown>().value, true);

        CommonScript.Languagesstr = language;
        ButtonPanel?.SetActive(false);   // Hide button panel



    }
}
