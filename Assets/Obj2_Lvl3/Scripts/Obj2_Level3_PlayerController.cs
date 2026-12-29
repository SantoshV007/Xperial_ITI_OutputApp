using DesignPatterns.State;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;
using IndianFontCorrector.ConvertLanguage;
using UnityEngine.UI;

public class Obj2_Level3_PlayerController : MonoBehaviour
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

    public Obj2_Level3_StateMachine playerStateMachine;     // Reference to state machine controlling player states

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

    // Flags for Scenario 5 answers
    public bool Scenario_5_Answer_Tool_Screwdriver = false;
    public bool Scenario_5_Answer_Tool_HandPush = false;
    public bool Scenario_5_Answer_Tool_Hammer = false;
    public bool Scenario_5_Answer_Tool_Multimeter = false;
    public bool Scenario_5_Answer_Tool_CleaningCloth = false;
    public bool Scenario_5_Answer_MCQOptionA = false;
    public bool Scenario_5_Answer_MCQOptionB = false;
    public bool Scenario_5_Answer_MCQOptionC = false;
    public bool Scenario_5_Answer_MCQOptionD = false;
    public bool Scenario_5_Answer_MCQOptionE = false;
    public bool Scenario_5_Answer_MCQOptionF = false;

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
        playerStateMachine = new Obj2_Level3_StateMachine(this);
    }

    private void Start()
    {
        FindCustom.SceneNameOfRegisteredGameObjects = "";

        // Prevent screen from sleeping during gameplay
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        // Enable multitouch input
        Input.multiTouchEnabled = true;
        // Select language if already set


        // Generate randomized order of questions
        QuestionNumberOrderList = GetRandomQuestionOrder();

        QuestionStartStates = BuildNonConsecutiveQuestionOrder(QuestionStartStates, playerStateMachine.obj2_Level3_Scenario5_Phase1_V2, playerStateMachine.ScenarioDesign3_Phase3);

        if (Obj2_Level2_PlayerController.Traversal_step1_missed || Obj2_Level2_PlayerController.Traversal_step5_missed)
        {
            QuestionStartStates = BuildTraversalQuestionOrder();
            if (Obj2_Level2_PlayerController.Traversal_step1_missed)
            {
                Obj2_Level2_PlayerController.Traversal_step1_missed_return = true;
            }
            if (Obj2_Level2_PlayerController.Traversal_step5_missed)
            {
                Obj2_Level2_PlayerController.Traversal_step5_missed_return = true;
            }


        }

        Debug.Log("Final Question Start State Order: " + string.Join(", ", QuestionStartStates.Select(s => s.GetType().Name)));

        findCustom = new FindCustom();

        if (CommonScript.Languagesstr != "")
        {
            SelectLanguage(CommonScript.Languagesstr);
        }
    }

    public List<IState> BuildTraversalQuestionOrder()
    {
        var list = new List<IState>();

        if (Obj2_Level2_PlayerController.Traversal_step5_missed)
        {
            list.Add(playerStateMachine.obj2_Level3_Scenario5_Phase1_V2);
        }
        if (Obj2_Level2_PlayerController.Traversal_step1_missed)
        {
            list.Add(playerStateMachine.ScenarioDesign3_Phase1);
            list.Add(playerStateMachine.ScenarioDesign3_Phase2);
            list.Add(playerStateMachine.ScenarioDesign3_Phase3);
        }
        list.Add(playerStateMachine.obj2_Level3_TraversalReturn);
        return list;
    }

    // Returns randomized question order for scenarios
    public List<int> GetRandomQuestionOrder()
    {
        List<int> numbers = new List<int> { 1, 2, 3 };
        System.Random rng = new System.Random();
        int n = numbers.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            int value = numbers[k];
            numbers[k] = numbers[n];
            numbers[n] = value;
        }

        return numbers;
    }

    public List<IState> GetNonConsecutiveQuestionStates()
    {
        List<IState> questionStates = new List<IState>
        {
            playerStateMachine.introPreviewAnimation,
            playerStateMachine.scenario2_IntroPreviewAnimation,
            playerStateMachine.scenario3_IntroPreviewAnimation
        };



        return questionStates;
    }

    public List<IState> BuildNonConsecutiveQuestionOrder(List<IState> candidates, IState startState = null, IState finalState = null, int attempts = 100)
    {
        if (candidates == null) candidates = new List<IState>();
        // exclude nulls and finalState if present in candidates
        var pool = candidates.Where(s => s != null && !object.ReferenceEquals(s, finalState) && !object.ReferenceEquals(s, startState)).ToList();
        var rnd = new System.Random();

        // helper: extract the enum/value name from `currentQuestionType` (field or property)
        string GetKey(IState s)
        {
            if (s == null) return "__null__";
            var t = s.GetType();
            var prop = t.GetProperty("currentQuestionType", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.IgnoreCase);
            if (prop != null)
            {
                var v = prop.GetValue(s);
                if (v != null) return v.ToString();
            }
            var fld = t.GetField("currentQuestionType", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.IgnoreCase);
            if (fld != null)
            {
                var v = fld.GetValue(s);
                if (v != null) return v.ToString();
            }
            // fallback to type name
            return t.Name;
        }

        // attempt to greedily build sequence preferring largest remaining groups but avoiding previous key
        for (int attempt = 0; attempt < attempts; attempt++)
        {
            // shuffle input each attempt
            var shuffled = pool.OrderBy(_ => rnd.Next()).ToList();

            // build groups
            var groups = new Dictionary<string, Queue<IState>>();
            foreach (var st in shuffled)
            {
                var k = GetKey(st);
                if (!groups.TryGetValue(k, out var q)) { q = new Queue<IState>(); groups[k] = q; }
                q.Enqueue(st);
            }

            var result = new List<IState>();
            string prevKey = null;
            bool stuck = false;

            while (groups.Count > 0)
            {
                // pick group with highest remaining count whose key != prevKey
                var selectable = groups
                    .Where(g => g.Key != prevKey)
                    .OrderByDescending(g => g.Value.Count)
                    .ToList();

                if (selectable.Count == 0)
                {
                    // no group can be placed without repeating prevKey -> stuck this attempt
                    stuck = true;
                    break;
                }

                var chosenKey = selectable[0].Key;
                var qChosen = groups[chosenKey];
                var state = qChosen.Dequeue();
                result.Add(state);
                prevKey = chosenKey;

                if (qChosen.Count == 0)
                    groups.Remove(chosenKey);
            }

            if (!stuck)
            {
                // prepend startState (if any) attempting to avoid adjacency
                if (startState != null)
                {
                    var startKey = GetKey(startState);
                    if (result.Count == 0 || GetKey(result.First()) != startKey)
                    {
                        result.Insert(0, startState);
                    }
                    else
                    {
                        // try to find an index from 0..Count-1 to move to start so startKey != next
                        int swapIdx = -1;
                        for (int i = 0; i < result.Count; i++)
                        {
                            if (GetKey(result[i]) != startKey)
                            {
                                swapIdx = i;
                                break;
                            }
                        }
                        if (swapIdx != -1)
                        {
                            var item = result[swapIdx];
                            result.RemoveAt(swapIdx);
                            result.Insert(0, item);
                            result.Insert(0, startState);
                        }
                        else
                        {
                            // cannot avoid adjacency, still prepend startState
                            result.Insert(0, startState);
                        }
                    }
                }

                // append finalState (if any) attempting to avoid adjacency
                if (finalState != null)
                {
                    var finalKey = GetKey(finalState);
                    if (result.Count == 0 || GetKey(result.Last()) != finalKey)
                    {
                        result.Add(finalState);
                    }
                    else
                    {
                        // try to find an index from end-1..0 to move to end so finalKey != previous
                        int swapIdx = -1;
                        for (int i = result.Count - 1; i >= 0; i--)
                        {
                            if (GetKey(result[i]) != finalKey)
                            {
                                swapIdx = i;
                                break;
                            }
                        }
                        if (swapIdx != -1)
                        {
                            var item = result[swapIdx];
                            result.RemoveAt(swapIdx);
                            result.Add(item);
                            result.Add(finalState);
                        }
                        else
                        {
                            // cannot avoid adjacency, still append finalState
                            result.Add(finalState);
                        }
                    }
                }


                return result;
            }
            // else retry
        }

        // fallback: best-effort greedy without retries
        {
            var groups = new Dictionary<string, Queue<IState>>();
            foreach (var st in pool) { var k = GetKey(st); if (!groups.TryGetValue(k, out var q)) { q = new Queue<IState>(); groups[k] = q; } q.Enqueue(st); }
            var result = new List<IState>();
            string prevKey = null;
            while (groups.Count > 0)
            {
                var selectable = groups.Where(g => g.Key != prevKey).OrderByDescending(g => g.Value.Count).ToList();
                if (selectable.Count == 0)
                {
                    // forced to take any remaining (will create adjacency)
                    selectable = groups.OrderByDescending(g => g.Value.Count).ToList();
                }
                var chosenKey = selectable[0].Key;
                var state = groups[chosenKey].Dequeue();
                result.Add(state);
                prevKey = chosenKey;
                if (groups[chosenKey].Count == 0) groups.Remove(chosenKey);
            }

            // prepend startState (if any) attempting to avoid adjacency
            if (startState != null)
            {
                var startKey = GetKey(startState);
                if (result.Count == 0 || GetKey(result.First()) != startKey)
                {
                    result.Insert(0, startState);
                }
                else
                {
                    // try to find an index from 0..Count-1 to move to start so startKey != next
                    int swapIdx = -1;
                    for (int i = 0; i < result.Count; i++)
                    {
                        if (GetKey(result[i]) != startKey)
                        {
                            swapIdx = i;
                            break;
                        }
                    }
                    if (swapIdx != -1)
                    {
                        var item = result[swapIdx];
                        result.RemoveAt(swapIdx);
                        result.Insert(0, item);
                        result.Insert(0, startState);
                    }
                    else
                    {
                        // cannot avoid adjacency, still prepend startState
                        result.Insert(0, startState);
                    }
                }
            }

            if (finalState != null) result.Add(finalState);


            return result;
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

    // Updates score for a given step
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

    public IState SetupNextQuestionState()
    {
        if (QuestionStartStates.Count == 0)
        {
            return null; // No more questions available
        }

        IState nextState = QuestionStartStates[0];
        QuestionStartStates.RemoveAt(0);
        return nextState;
    }



}
