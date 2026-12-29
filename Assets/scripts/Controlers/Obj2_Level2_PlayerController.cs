using DesignPatterns.State;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using IndianFontCorrector.ConvertLanguage;
using UnityEngine.UI;

public class Obj2_Level2_PlayerController : MonoBehaviour
{
    public static bool Traversal_step1_missed = false;
    public static bool Traversal_step1_missed_return = false;
    public static bool Traversal_step5_missed = false;
    public static bool Traversal_step5_missed_return = false;

    [Header("Audio & Text Data")]
    public List<GetAudioandTextData> getAudioandTextDatas;

    [Header("UI References")]
    public GameObject ButtonPanel;

    [Header("Audio Sources")]
    public AudioSource voiceOverAudioSource;

    public AudioSource NoiseSoundEffectSource;

    [Header("Animator")]
    public Animator Obj2_Level1_Animator;

    [Header("Audio Clips")]
    public List<AudioClip> VoiceOverClips;
    public List<AudioClip> HindiVoiceOverClips;

    public List<AudioClip> TeluguVoiceOverClips;
    public List<AudioClip> SoundEffectClips;

    [Header("State Flags")]
    public bool DirtClean = false;
    public bool disconnectPower = false;
    public bool bentBlade = true;
    public bool Rulermeasure = false;
    public bool checkRulermeasure = false;
    public bool Rulerverify = false;
    public bool isRegulatorClockwise = true;
    public bool isbentbladeState = false;
    public bool isusebentbladeState = false;
    public bool isRepairDone = false;

    public static List<GetScoreData> getScoreDatas;
    public List<ScoreDataUI> scoreDataUIs;
    public Sprite CorrectSprite;
    public Sprite WrongSprite;

    public Text totalCorrectSteps;
    public Text totalScorePercentage;
    public Text totalMarksEarned;
    public Text totalScore;
    public GameObject errorPanel;
    public Text criticalErrorsDescriptionTxt;

    public List<GameObject> CircleCorrectIndicators;

    public List<GameObject> stepRowBGObjs;

    public GameObject step1ErrorBorder;
    public GameObject step5ErrorBorder;

    public Color stepRowColour1;
    public Color stepRowColour2;

    public Color stepErrorColour;

    [Header("Feedback Page References")]
    public Text totalCorrectSteps_F;
    public Text totalScorePercentage_F;
    public Text totalMarksEarned_F;
    public Text totalScorePercentage_F2;
    public Text totalMarksEarned_F2;
    public Text totalScore_F;
    public GameObject errorPanel_F;
    public Text criticalErrorsDescriptionTxt_F;
    public Text criticalErrorsDescriptionTitleTxt_F;
    public Text critocalErrorHeadingTxt_F;
    public Text feebackPageRecommendationTxt;
    public Button feedbackPageNextObjectiveButton;
    public Button feedbackPageRetryButton;

    public List<GameObject> CircleCorrectIndicators_F;




    public bool FirstTimeVO = true;

    public Obj2_Level2_StateMachine playerStateMachine;

    private void Awake()
    {
        playerStateMachine = new Obj2_Level2_StateMachine(this);
    }

    private void Start()
    {
        FindCustom.SceneNameOfRegisteredGameObjects = "";

        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Input.multiTouchEnabled = true;
        if (CommonScript.Languagesstr != "")
        {
            SelectLanguage(CommonScript.Languagesstr);
        }
    }

    /// <summary>
    /// Sets the language and initializes the state machine.
    /// </summary>
    /// <param name="language">Language string ("Hindi", "Telugu", etc.)</param>
    public void SelectLanguage(string language)
    {
        switch (language)
        {
            case "Hindi":
                CommonScript.currentFont = Resources.Load<TMP_FontAsset>("HindiFonts/NotoSansDevanagari-Regular SDF");
                ConvertLang.SetLanguage(Language.Hindi);
                break;
            case "Telugu":
                CommonScript.currentFont = Resources.Load<TMP_FontAsset>("TeluguFonts/NotoSansTelugu-Regular SDF");
                ConvertLang.SetLanguage(Language.Telugu);
                break;
        }
        CommonScript.Languagesstr = language;
        ButtonPanel?.SetActive(false);
        if (getScoreDatas == null)
        {
            getScoreDatas = new List<GetScoreData>();
        }
        else
        {
            if (Obj2_Level2_PlayerController.Traversal_step1_missed_return == false && Obj2_Level2_PlayerController.Traversal_step5_missed_return == false)
            {
                getScoreDatas.Clear();
            }

        }

        if (Obj2_Level2_PlayerController.Traversal_step1_missed_return == false && Obj2_Level2_PlayerController.Traversal_step5_missed_return == false)
        {
            for (int i = 0; i < 8; i++)
            {
                GetScoreData scoreData = new GetScoreData
                {
                    ScoreLabelName = "Step" + (i + 1).ToString(),
                    Scrore = 1
                };
                getScoreDatas.Add(scoreData);
            }
        }
        FirstTimeVO = true;
        playerStateMachine.Initialize(playerStateMachine.introductionState);
    }
    public void ScoreStep(string scorelabelname, int scrore = 0)
    {
        foreach (var item in getScoreDatas)
        {
            if (item.ScoreLabelName == scorelabelname && item.Scrore == 1)
            {
                item.Scrore = scrore;
            }
        }
    }
    private void Update()
    {
        playerStateMachine?.Update();
    }

    public void inspectionState_1Completed()
    {
        Debug.Log("Change State");
    }

    /// <summary>
    /// Finds the first GameObject in the scene with the specified name.
    /// </summary>
    /// <param name="name">The name of the GameObject to find.</param>
    /// <returns>The found GameObject, or null if not found.</returns>
    public static GameObject FindFirstGameObject(string name)
    {
        foreach (var t in GameObject.FindObjectsOfType<Transform>(true))
        {
            if (t.name == name)
                return t.gameObject;
        }
        return null;
    }
}
[System.Serializable]
public class GetScoreData
{
    public string ScoreLabelName;
    public int Scrore;
}
[System.Serializable]
public class ScoreDataUI
{
    public Text ScoreTxt;
    public Image ResponseImg;
    public GameObject StepObj;
}