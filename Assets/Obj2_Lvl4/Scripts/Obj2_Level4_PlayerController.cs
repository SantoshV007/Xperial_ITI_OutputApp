using DesignPatterns.State;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using IndianFontCorrector.ConvertLanguage;
using UnityEngine.UI;

public class Obj2_Level4_PlayerController : MonoBehaviour
{
    [Header("Audio & Text Data")]
    public List<GetAudioandTextData> getAudioandTextDatas;   // Stores audio and text data for narration/questions

    [Header("UI References")]
    public GameObject ButtonPanel;                          // Reference to panel containing buttons

    [Header("Audio Sources")]
    public AudioSource voiceOverAudioSource;                // Source for voice over audio
    public AudioSource soundEffectAudioSource;              // Source for sound effects
    public AudioSource NoiseSoundEffectSource;              // Source for background noise effects

    public AudioClip ButtonClickSound;                      // Clip for button click sound
    public AudioClip CorrectAnswerSound;                    // Clip for correct answer feedback
    public AudioClip WrongAnswerSound;                      // Clip for wrong answer feedback
    public AudioClip ToolPickSound;                        // Clip for tool pick sound
    public AudioClip ToolDropSound;                        // Clip for tool drop sound
    public AudioClip ToolDragSound;                        // Clip for tool drag sound

    [Header("Animator")]
    public Animator Obj2_Level1_Animator;                   // Animator controlling fan/level animations

    [Header("Audio Clips")]
    public List<AudioClip> VoiceOverClips;                  // English VO clips
    public List<AudioClip> HindiVoiceOverClips;             // Hindi VO clips
    public List<AudioClip> SoundEffectClips;                // Additional sound effect clips
    public List<AudioClip> TeluguVoiceOverClips;            // Telugu VO clips


    [Header("State Flags")]
    public bool DirtClean = false;                          // Track if dirt cleaning step completed
    public bool disconnectPower = false;                    // Track if power disconnected
    public bool bentBlade = true;                           // Track if bent blade exists
    public bool Rulermeasure = false;                       // Track if measurement step done
    public bool checkRulermeasure = false;                  // Track if measurement verification is done
    public bool Rulerverify = false;                        // Track if ruler verification step is complete
    public bool isRegulatorClockwise = true;                // Track regulator direction
    public bool isbentbladeState = false;                   // Flag for bent blade state
    public bool isusebentbladeState = false;                // Flag for bent blade usage state

    public List<GetScoreData> getScoreDatas;                // Stores score data
    public List<ScoreDataUI> scoreDataUIs;                  // Score data UI elements
    public Sprite CorrectSprite;                            // Sprite for correct answer
    public Sprite WrongSprite;                              // Sprite for wrong answer
    public bool FirstTimeVO = true;                         // Tracks if it's the first time playing VO

    public Obj2_Level4_StateMachine playerStateMachine;     // Reference to state machine controlling player states

    public static List<int> QuestionNumberOrderList = new List<int>(); // Randomized order of questions

    public static List<IState> QuestionStartStates = new List<IState>(); // List of question start states

    public static FindCustom findCustom; // Utility for finding GameObjects

    // Flags for Scenario 1 answers
    public bool Scenario_1_Answer_RadioButton1 = false;
    public bool Scenario_1_Answer_RadioButton2 = false;
    public bool Scenario_1_Answer_RadioButton3 = false;
    public bool Scenario_1_Answer_RadioButton4 = false;
    public bool Scenario_1_Answer_RadioButton5 = false;
    public bool Scenario_1_Answer_RadioButton6 = false;
    public bool Scenario_1_Answer_MCQOptionA = false;
    public bool Scenario_1_Answer_MCQOptionB = false;
    public bool Scenario_1_Answer_MCQOptionC = false;
    public bool Scenario_1_Answer_MCQOptionD = false;
    public bool Scenario_1_Answer_MCQOptionE = false;
    public bool Scenario_1_Answer_MCQOptionF = false;

    // Flags for Scenario 2 answers
    public bool Scenario_2_Answer_RadioButton1 = false;
    public bool Scenario_2_Answer_RadioButton2 = false;
    public bool Scenario_2_Answer_RadioButton3 = false;
    public bool Scenario_2_Answer_RadioButton4 = false;
    public bool Scenario_2_Answer_RadioButton5 = false;
    public bool Scenario_2_Answer_RadioButton6 = false;
    public bool Scenario_2_Answer_MCQOptionA = false;
    public bool Scenario_2_Answer_MCQOptionB = false;
    public bool Scenario_2_Answer_MCQOptionC = false;
    public bool Scenario_2_Answer_MCQOptionD = false;
    public bool Scenario_2_Answer_MCQOptionE = false;
    public bool Scenario_2_Answer_MCQOptionF = false;

    // Flags for Scenario 3 answers
    public bool Scenario_3_Answer_RadioButton1 = false;
    public bool Scenario_3_Answer_RadioButton2 = false;
    public bool Scenario_3_Answer_RadioButton3 = false;
    public bool Scenario_3_Answer_RadioButton4 = false;
    public bool Scenario_3_Answer_RadioButton5 = false;
    public bool Scenario_3_Answer_RadioButton6 = false;
    public bool Scenario_3_Answer_MCQOptionA = false;
    public bool Scenario_3_Answer_MCQOptionB = false;
    public bool Scenario_3_Answer_MCQOptionC = false;
    public bool Scenario_3_Answer_MCQOptionD = false;
    public bool Scenario_3_Answer_MCQOptionE = false;
    public bool Scenario_3_Answer_MCQOptionF = false;

    // Flags for Scenario 4 answers
    public bool Scenario_4_Answer_Tool_Screwdriver = false;
    public bool Scenario_4_Answer_Tool_SolderingIron = false;
    public bool Scenario_4_Answer_Tool_Plier = false;
    public bool Scenario_4_Answer_Tool_Multimeter = false;
    public bool Scenario_4_Answer_Tool_CleaningCloth = false;
    public bool Scenario_4_Answer_MCQOptionA = false;
    public bool Scenario_4_Answer_MCQOptionB = false;
    public bool Scenario_4_Answer_MCQOptionC = false;
    public bool Scenario_4_Answer_MCQOptionD = false;
    public bool Scenario_4_Answer_MCQOptionE = false;
    public bool Scenario_4_Answer_MCQOptionF = false;

    // Flags for generic MCQ Scenarios
    public bool Scenario_MCQ1_Answer_MCQOptionA = false;
    public bool Scenario_MCQ1_Answer_MCQOptionB = false;
    public bool Scenario_MCQ1_Answer_MCQOptionC = false;
    public bool Scenario_MCQ1_Answer_MCQOptionD = false;

    public bool Scenario_MCQ2_Answer_MCQOptionA = false;
    public bool Scenario_MCQ2_Answer_MCQOptionB = false;
    public bool Scenario_MCQ2_Answer_MCQOptionC = false;
    public bool Scenario_MCQ2_Answer_MCQOptionD = false;

    public bool Scenario_MCQ3_Answer_MCQOptionA = false;
    public bool Scenario_MCQ3_Answer_MCQOptionB = false;
    public bool Scenario_MCQ3_Answer_MCQOptionC = false;
    public bool Scenario_MCQ3_Answer_MCQOptionD = false;


    public bool Scenario_Design3_Answer_MCQOptionA = false;
    public bool Scenario_Design3_Answer_MCQOptionB = false;
    public bool Scenario_Design3_Answer_MCQOptionC = false;
    public bool Scenario_Design3_Answer_MCQOptionD = false;


    public enum QuestionType
    {
        PartSelectionAndMCQ,
        MCQAndToolDragDrop,
        MCQOnly

    }

    private void Awake()
    {
        // Initialize state machine with this controller
        playerStateMachine = new Obj2_Level4_StateMachine(this);
    }

    private void Start()
    {
        FindCustom.SceneNameOfRegisteredGameObjects = "";

        // Prevent screen from sleeping during gameplay
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        // Enable multitouch input
        Input.multiTouchEnabled = true;

        // Select language if already set
        if (CommonScript.Languagesstr == "")
        {
            CommonScript.Languagesstr = "english";
        }

        SelectLanguage(CommonScript.Languagesstr);


        findCustom = new FindCustom();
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
        CommonScript.Languagesstr = language;
        ButtonPanel?.SetActive(false);   // Hide button panel
        getScoreDatas.Clear();           // Clear score data

        // Initialize default scoring data
        for (int i = 0; i < 8; i++)
        {
            GetScoreData scoreData = new GetScoreData
            {
                ScoreLabelName = "Step" + (i + 1).ToString(),
                Scrore = 1
            };
            getScoreDatas.Add(scoreData);
        }
        FirstTimeVO = true;  // Mark first time VO flag
        playerStateMachine.Initialize(playerStateMachine.introductionState); // Initialize intro state
    }


    private void Update()
    {
        // Update state machine per frame
        playerStateMachine?.Update();
    }

    // Called when inspection state 1 is completed
    public void inspectionState_1Completed()
    {
        Debug.Log("Change State");
    }

    // Determines next question state based on randomized order
    // public IState SetupNextQuestionState()
    // {
    //     if (QuestionNumberOrderList.Count == 0)
    //     {
    //         return null; // No more questions available
    //     }

    //     if (QuestionNumberOrderList[0] == 1)
    //     {
    //         QuestionNumberOrderList.RemoveAt(0);
    //         return playerStateMachine.introPreviewAnimation;
    //     }
    //     else if (QuestionNumberOrderList[0] == 2)
    //     {
    //         QuestionNumberOrderList.RemoveAt(0);
    //         return playerStateMachine.scenario2_IntroPreviewAnimation;
    //     }
    //     else if (QuestionNumberOrderList[0] == 3)
    //     {
    //         QuestionNumberOrderList.RemoveAt(0);
    //         return playerStateMachine.scenario3_IntroPreviewAnimation;
    //     }

    //     return null; // No matching state found
    // }




}
