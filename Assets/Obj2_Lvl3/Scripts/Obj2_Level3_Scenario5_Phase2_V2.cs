using DG.Tweening;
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
using UnityEngine.EventSystems;
using DesignPatterns.State;
using IndianFontCorrector.ConvertLanguage;

namespace DesignPatterns.State
{
    public class Obj2_Level3_Scenario5_Phase2_V2 : IState
    {
        // Reference to the main player controller
        public Obj2_Level3_PlayerController player;
        // UI screen for the introduction
        public GameObject Intro_UIScreen;
        // Video for the introduction
        public GameObject IntroVideo;
        // Reference to the simple player controller
        public SimplePlayerController simplePlayerController;
        //public AudioSource audioSource;
        // Button click effect for introduction
        public GameObject Intro_BtnClick;
        // MonoBehaviour reference for coroutines
        MonoBehaviour mono;
        // Video player component
        private VideoPlayer videoPlayer;
        // Game object for transition animation
        public GameObject TransitionAnimation;
        // Game object for intro transitions
        public GameObject Intro_Transations;
        //Leve1TemplateData TemplateData;
        // Reference to the first-person camera
        private Camera fpsCamera;
        // Audio library for scenario 3
        AudioLibrary audioLibrary_S3;
        // Audio clip for the intro problem statement voice-over
        public AudioClip IntroproblemstatementVO;

        // Button to play the scenario
        public Button PlayButton;
        // Button to go to the next part of the scenario
        public Button NextButton;
        // Button to indicate everything is clear
        public Button AllClearButton;
        // Button to preview the fan
        public Button FanPreviewButton;
        // Button to go back
        public Button BackButton;
        // Button to submit the answer
        public Button SubmitButton;

        // Parent game object for MCQ options
        public GameObject mcqOptionsParent;
        public GameObject mcqOptionsScenario1Set;
        public GameObject mcqOptionsScenario4Set;
        // Button for MCQ option A
        public Button mcqOptionA_Button;
        // Button for MCQ option B
        public Button mcqOptionB_Button;
        // Button for MCQ option C
        public Button mcqOptionC_Button;
        // Button for MCQ option D
        public Button mcqOptionD_Button;
        // Button for MCQ option E
        public Button mcqOptionE_Button;
        // Button for MCQ option F
        public Button mcqOptionF_Button;

        public Button Tool1_Button;
        public Button Tool2_Button;
        public Button Tool3_Button;
        public Button Tool4_Button;
        public Button Tool5_Button;

        public GameObject toolsDropArea;
        // Position where UI options are visible
        public GameObject UI_Options_Visible_Position;
        // Position where UI options are hidden
        public GameObject UI_Options_Hide_Position;

        // Game object for the background UI on the edge
        public GameObject EdgeUI_BG;
        // Game object for the background UI on the right side
        public GameObject RightSideUI_BG;
        // Position where the UI background is visible
        public GameObject UI_BG_Visible_Position;
        // Position where the UI background is hidden
        public GameObject UI_BG_Hide_Position;

        // Game object for the question panel
        public GameObject QuestionPanel;
        // Game object for the question text
        public GameObject QuestionText;

        public GameObject QuestionInstructionText;

        // Parent game object for radio buttons
        public GameObject RadioButtonsParent;
        // Toggle for radio button 1
        public Toggle RadioButton1;
        // Toggle for radio button 2
        public Toggle RadioButton2;
        // Toggle for radio button 3
        public Toggle RadioButton3;
        // Toggle for radio button 4
        public Toggle RadioButton4;
        // Toggle for radio button 5
        public Toggle RadioButton5;
        // Toggle for radio button 6
        public Toggle RadioButton6;

        // Game object for the transition image
        public GameObject TransitionImage;
        // Point where the transition image fully covers the screen
        public GameObject TransitionFullCoverPoint;
        // Point where the transition image uncovers the screen
        public GameObject TransitionFullUncoverPoint;

        // Game object for the fan in scenario 1
        public GameObject Scenario_1_fan;
        // Game object for the fan in scenario 2
        public GameObject Scenario_2_fan;
        // Game object for the fan in scenario 3
        public GameObject Scenario_3_fan;

        public GameObject BlurScreens; // Game object for blur screens.

        public GameObject Page1; // Page 1 game object.
        public GameObject Page2; // Page 2 game object.

        public GameObject Phase1_UI;
        public GameObject Phase2_UI;

        private float buttonsShowHideTimer = 0.5f;

        // drag helpers
        private GameObject currentDraggedToolGO;
        private Button currentDraggedToolButton;
        private HashSet<Button> usedToolButtons = new HashSet<Button>();
        public RectTransform toolsDropAreaRect;
        public Canvas toolsCanvas;
        private FindCustom findCustom1;
        public Camera animationCamera;
        public bool isDragEnabled;
        private GameObject dropHereIcon;

        // grid layout config for drop area
        private int dropAreaColumns = 5;
        private Vector2 dropCellSpacing = new Vector2(0.1f, 0.1f);
        private Vector2 dropCellSize = Vector2.zero; // if zero, size will be taken from first child

        private Color normalOptionsColor = new Color(1f, 1f, 1f, 1f);
        private Color selectedOptionsColor = new Color(0.975f, 1f, 0.562f, 1f);

        // Constructor to initialize the state with a player reference
        public Obj2_Level3_Scenario5_Phase2_V2(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario5_Phase2_V2");
            // Find the SimplePlayerController in the scene, including inactive objects
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Find the Obj2_Level3_PlayerController in the scene, including inactive objects, and cast to MonoBehaviour
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Find the AudioLibrary in the scene
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            findCustom1 = new FindCustom();
            animationCamera = findCustom1.findFirstGameObjectFromActiveScene("AnimationCamera").GetComponent<Camera>();
            dropHereIcon = findCustom1.findFirstGameObjectFromActiveScene("DropHereIconScenario4_Panel");
            isDragEnabled = false;


            // Instantiate a custom finder object
            FindCustom findCustom = new FindCustom();

            // Find and assign all button components from the active scene
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("Scenario4PlayButton").GetComponent<Button>();
            // NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("MarkError_Button_V2").GetComponent<Button>();
            // AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("AllClear_Button_V2").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();
            SubmitButton.interactable = false;

            Phase1_UI = findCustom.findFirstGameObjectFromActiveScene("MCQ_UI_V2_Canvas");
            Phase2_UI = findCustom.findFirstGameObjectFromActiveScene("UI_BG_Canvas");

            // Find and assign parent game objects for UI
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            mcqOptionsScenario1Set = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQOptions_UI");
            mcqOptionsScenario4Set = findCustom.findFirstGameObjectFromActiveScene("Scenario_4_MCQOptions_UI");
            // Find and assign all MCQ option button components
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_4_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_4_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_4_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_4_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_4_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_4_MCQ_F_Button").GetComponent<Button>();

            Tool1_Button = findCustom.findFirstGameObjectFromActiveScene("Screwdriver_Button").GetComponent<Button>();
            Tool2_Button = findCustom.findFirstGameObjectFromActiveScene("HandPush_Button").GetComponent<Button>();
            Tool3_Button = findCustom.findFirstGameObjectFromActiveScene("Hammer_Button").GetComponent<Button>();
            Tool4_Button = findCustom.findFirstGameObjectFromActiveScene("Multimeter_Button").GetComponent<Button>();
            Tool5_Button = findCustom.findFirstGameObjectFromActiveScene("CleaningCloth_Button").GetComponent<Button>();
            toolsDropArea = findCustom.findFirstGameObjectFromActiveScene("DropAreaScenario4_Panel");
            Tool1_Button.interactable = false;
            Tool2_Button.interactable = false;
            Tool3_Button.interactable = false;
            Tool4_Button.interactable = false;
            Tool5_Button.interactable = false;

            findCustom.findFirstGameObjectFromActiveScene("SolderingIron_Button").SetActive(false);
            findCustom.findFirstGameObjectFromActiveScene("Plier_Button").SetActive(false);
            Tool2_Button.gameObject.SetActive(true);
            Tool3_Button.gameObject.SetActive(true);

            // initialize drag handlers for tools (must be after toolsDropArea is assigned)
            InitializeToolDragHandlers(new[] { Tool1_Button, Tool2_Button, Tool3_Button, Tool4_Button, Tool5_Button });


            // Find and assign positions for UI elements
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            // Find and assign positions for UI background elements
            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            // Find and assign UI background game objects
            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            // Find and assign question panel and text game objects
            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");
            QuestionInstructionText = findCustom.findFirstGameObjectFromActiveScene("Scenario4P2Instruction_Text (TMP)");

            // Set initial state of UI backgrounds and move the EdgeUI_BG to its visible position
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            // Hide the MCQ options parent
            mcqOptionsParent.SetActive(false);
            mcqOptionsScenario1Set.SetActive(false);
            mcqOptionsScenario4Set.SetActive(true);

            // Hide all scenario buttons
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            BackButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            SubmitButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);

            BlurScreens = findCustom.findFirstGameObjectFromActiveScene("Fan Blur Canvas");
            Page1 = findCustom.findFirstGameObjectFromActiveScene("Page_1");
            Page2 = findCustom.findFirstGameObjectFromActiveScene("UI_Scenario4P2_Canvas");
            Page2.SetActive(true);

            // Find and assign radio button parent and toggle components
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>();
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>();
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>();
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>();
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>();
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>();

            // Activate the radio buttons parent
            //RadioButtonsParent.SetActive(true);


            // Find and assign transition image and its positions
            TransitionImage = findCustom.findFirstGameObjectFromActiveScene("TransitionScreen");
            TransitionFullCoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullCover_Point");
            TransitionFullUncoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullUncover_Point");

            // Find and assign fan game objects for different scenarios
            Scenario_1_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Normal");
            Scenario_2_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Bent Crack");
            Scenario_3_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Loose Screw");
            Scenario_1_fan.SetActive(false);
            Scenario_2_fan.SetActive(false);
            Scenario_3_fan.SetActive(true);

            findCustom.findFirstGameObjectFromActiveScene("DismantleButtonsCanvas").SetActive(false);
            Phase1_UI.SetActive(false);
            Phase2_UI.SetActive(false);

            // Start the main coroutine for state process
            mono.StartCoroutine(stateProcess());

            resetMCQOptions();
            // Disable the SimplePlayerController
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
            // Disable Android-specific controls if the platform is Android
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
            Debug.Log("Android Controls Off!");
#endif

        }

        // Coroutine to reveal text character by character
        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            // Clear the text initially
            text.text = "";

            // Split the original text into an array of words
            String[] originalString = originalText.Split(" ");
            // Calculate the reveal time per word
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            // Counter for revealed words
            var numCharsRevealed = 0;
            // Loop while there are words to reveal
            while (numCharsRevealed < originalString.Length)
            {
                // Add the next word to the text
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                // Increment the counter
                ++numCharsRevealed;
                // Wait for a short duration before revealing the next word
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }

        }

        // Main coroutine for the state's process flow
        IEnumerator stateProcess()
        {
            if (CommonScript.Languagesstr == "english")
            {

                if (player.Scenario_5_Answer_MCQOptionA)
                {
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = "Re-align the bent blade.";
                }
                else if (player.Scenario_5_Answer_MCQOptionB)
                {
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = "Tighten the loose screws.";
                }
                else if (player.Scenario_5_Answer_MCQOptionC)
                {
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = "Replace the blade.";
                }
                else if (player.Scenario_5_Answer_MCQOptionD)
                {
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = "Replace the fan.";
                }
                else if (player.Scenario_5_Answer_MCQOptionE)
                {
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = "Fix the crack blade.";
                }
                else
                {
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = "";
                }

            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                if (player.Scenario_5_Answer_MCQOptionA)
                {
                    string HindiText = "मुड़ी हुई ब्लेड को सीधा करें";
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
                    ConvertLang.SetLanguage(Language.Hindi);
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = ConvertLang.Convert(HindiText);
                }
                else if (player.Scenario_5_Answer_MCQOptionB)
                {
                    string HindiText = "ढीले स्क्रू को कसें";
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
                    ConvertLang.SetLanguage(Language.Hindi);
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = ConvertLang.Convert(HindiText);
                }
                else if (player.Scenario_5_Answer_MCQOptionC)
                {
                    string HindiText = "ब्लेड बदलें";
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
                    ConvertLang.SetLanguage(Language.Hindi);
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = ConvertLang.Convert(HindiText);
                }
                else if (player.Scenario_5_Answer_MCQOptionD)
                {
                    string HindiText = "पंखा बदलें";
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
                    ConvertLang.SetLanguage(Language.Hindi);
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = ConvertLang.Convert(HindiText);
                }
                else if (player.Scenario_5_Answer_MCQOptionE)
                {
                    string HindiText = "ब्लेड की दरार ठीक करें";
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
                    ConvertLang.SetLanguage(Language.Hindi);
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = ConvertLang.Convert(HindiText);
                }
                else
                {
                    QuestionInstructionText.GetComponent<TextMeshProUGUI>().text = "";
                }
            }
            resetToolDragSystem();


            // Remove all listeners from all buttons to prevent multiple subscriptions
            FanPreviewButton.onClick.RemoveAllListeners();

            NextButton.onClick.RemoveAllListeners();

            AllClearButton.onClick.RemoveAllListeners();

            BackButton.onClick.RemoveAllListeners();
            SubmitButton.onClick.RemoveAllListeners();

            mcqOptionA_Button.onClick.RemoveAllListeners();
            mcqOptionB_Button.onClick.RemoveAllListeners();
            mcqOptionC_Button.onClick.RemoveAllListeners();
            mcqOptionD_Button.onClick.RemoveAllListeners();
            mcqOptionE_Button.onClick.RemoveAllListeners();
            mcqOptionF_Button.onClick.RemoveAllListeners();

            // Disable interaction for radio buttons and MCQ options
            disableRadioButtonsInteraction();
            disableMCQOptionButtonsInteraction();

            // Animate the Edge UI to its hidden position
            //EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.001f);
            //RightSideUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.001f);
            // Wait for the animation to finish
            yield return new WaitForSeconds(0.001f);

            // Deactivate Edge UI, activate RightSide UI, and set button states
            // EdgeUI_BG.SetActive(false);
            // RightSideUI_BG.SetActive(true);

            Phase2_UI.SetActive(true);

            // FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            // NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            // AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Update the question text
            // QuestionText.GetComponent<TextMeshProUGUI>().text = "Select the appropriate solutions to fix the issue. You may choose more than one if needed.";
            // SubmitButton.gameObject.transform.parent.gameObject.SetActive(true);
            // BackButton.gameObject.transform.parent.gameObject.SetActive(true);
            // mcqOptionsParent.SetActive(false);

            // Start the camera transition coroutine
            ///mono.StartCoroutine(cameraP1toP2());
            // Wait for a short delay
            yield return new WaitForSeconds(0.5f);

            // Animate the RightSide UI to its visible position
            RightSideUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            // Wait for the animation to finish
            yield return new WaitForSeconds(0.5f);

            // Set the MCQ options parent to the hide position instantly
            mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0f);
            // Wait for a short delay
            yield return new WaitForSeconds(0.1f);

            // Activate MCQ options and animate them to their visible position
            // mcqOptionsParent.SetActive(true);
            // mcqOptionsParent.transform.DOMove(UI_Options_Visible_Position.transform.position, 0.5f);
            // // Wait for the animation to finish
            // yield return new WaitForSeconds(0.5f);





            // Activate the radio buttons parent
            //RadioButtonsParent.SetActive(true);
            // RadioButtonsParent.SetActive(false);




            // Add listeners to the Back and Submit buttons
            BackButton.onClick.AddListener(() =>
            {
                // Play a click sound and start the coroutine to go to the previous phase
                playButtonClickSound();
                mono.StartCoroutine(gotoPreviousPhase());
                mono.StartCoroutine(hideButtons());
            });

            SubmitButton.onClick.AddListener(() =>
            {
                // Play a click sound and start the coroutine to submit the answer
                playButtonClickSound();
                mono.StartCoroutine(submit());
                mono.StartCoroutine(hideButtons());
            });


            // Add listeners to all MCQ option buttons
            mcqOptionA_Button.onClick.AddListener(() =>
            {
                // Play a click sound and call the click handler for option A
                playButtonClickSound();
                mcqOptionA_Click();
            });
            mcqOptionB_Button.onClick.AddListener(() =>
            {
                // Play a click sound and call the click handler for option B
                playButtonClickSound();
                mcqOptionB_Click();
            });
            mcqOptionC_Button.onClick.AddListener(() =>
            {
                // Play a click sound and call the click handler for option C
                playButtonClickSound();
                mcqOptionC_Click();
            });
            mcqOptionD_Button.onClick.AddListener(() =>
            {
                // Play a click sound and call the click handler for option D
                playButtonClickSound();
                mcqOptionD_Click();
            });
            mcqOptionE_Button.onClick.AddListener(() =>
            {
                // Play a click sound and call the click handler for option E
                playButtonClickSound();
                mcqOptionE_Click();
            });
            mcqOptionF_Button.onClick.AddListener(() =>
            {
                // Play a click sound and call the click handler for option F
                playButtonClickSound();
                mcqOptionF_Click();
            });






            // Declare variables for audio clip and wait time
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Check the current language and load the appropriate audio clip
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "ScenarioDesign2Q1b")
                    {
                        audioClip = c;
                    }
                }
                // Play the English audio clip
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "ScenarioDesign2Q1b_Hindi")
                    {
                        audioClip = c;
                    }
                }
                // Play the Hindi audio clip
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);

            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "ScenarioDesign2Q1b_Telugu")
                    {
                        audioClip = c;
                    }
                }
                // Play the Hindi audio clip
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);

            }

            // Wait for the audio to finish
            yield return new WaitForSeconds(waitTime);

            mono.StartCoroutine(showButtons());
            isDragEnabled = true;
            // Enable interaction for MCQ option buttons
            //enableMCQOptionButtonsInteraction();



            //             PlayButton.onClick.RemoveAllListeners(); // Clear previous button listeners.
            //             // Add a new listener to the play button to start the fan preview animation.
            //             PlayButton.onClick.AddListener(() =>
            //             {
            //                 playButtonClickSound(); // Play button click sound.
            //                 mono.StartCoroutine(startFanPreviewAnimation()); // Start the fan preview coroutine.
            //             });

            //             PlayButton.gameObject.transform.parent.gameObject.SetActive(true); // Make the play button visible.


            //Exit();
        }


        private IEnumerator showButtons()
        {
            float popTime = (buttonsShowHideTimer / 3f) * 2f;
            float receedTime = buttonsShowHideTimer / 3f;

            BackButton.gameObject.transform.parent.gameObject.SetActive(true);
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(true);

            BackButton.gameObject.transform.DOScale(new Vector3(0.00065f, 0.00065f, 0.00065f), popTime);
            SubmitButton.gameObject.transform.DOScale(new Vector3(0.00065f, 0.00065f, 0.00065f), popTime);
            yield return new WaitForSeconds(popTime);

            BackButton.gameObject.transform.DOScale(new Vector3(0.0005f, 0.0005f, 0.0005f), receedTime);
            SubmitButton.gameObject.transform.DOScale(new Vector3(0.0005f, 0.0005f, 0.0005f), receedTime);
            yield return new WaitForSeconds(receedTime);

            SubmitButton.interactable = true;
            BackButton.interactable = true;

            Tool1_Button.interactable = true;
            Tool2_Button.interactable = true;
            Tool3_Button.interactable = true;
            Tool4_Button.interactable = true;
            Tool5_Button.interactable = true;

        }

        private IEnumerator hideButtons()
        {
            BackButton.onClick.RemoveAllListeners();
            SubmitButton.onClick.RemoveAllListeners();

            float popTime = buttonsShowHideTimer / 3f;
            float receedTime = (buttonsShowHideTimer / 3f) * 2f;

            BackButton.gameObject.transform.DOScale(new Vector3(0.00065f, 0.00065f, 0.00065f), popTime);
            SubmitButton.gameObject.transform.DOScale(new Vector3(0.00065f, 0.00065f, 0.00065f), popTime);
            yield return new WaitForSeconds(popTime);

            BackButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), receedTime);
            SubmitButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), receedTime);
            yield return new WaitForSeconds(receedTime);

        }

        // Coroutine to animate the camera from Phase 1 to Phase 2
        public IEnumerator cameraP1toP2()
        {
            // Find the animator component from the "Part_1" game object
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();


            //AudioClip audioClip = null;
            // Declare a variable for animation duration
            float waitAnimationTime = 0f;
            //float waitTime = 0f;

            // Set the animator boolean to trigger the animation
            animator.SetBool("Obj2_Lvl3_FanP1toP2_V2", true);

            // Iterate through all animation clips to find the duration of the specific animation
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP1toP2_V2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for the animation to complete
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset the animator boolean
            animator.SetBool("Obj2_Lvl3_FanP1toP2_V2", false);
        }

        // Coroutine to animate the camera from Phase 2 to Phase 1
        public IEnumerator cameraP2toP1()
        {
            // Find the animator component from the "Part_1" game object
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();


            //AudioClip audioClip = null;
            // Declare a variable for animation duration
            float waitAnimationTime = 0f;
            //float waitTime = 0f;

            // Set the animator boolean to trigger the animation
            animator.SetBool("Obj2_Lvl3_FanP2toP1_V2", true);

            // Iterate through all animation clips to find the duration of the specific animation
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP2toP1_V2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for the animation to complete
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset the animator boolean
            animator.SetBool("Obj2_Lvl3_FanP2toP1_V2", false);
        }

        IEnumerator startFanPreviewAnimation()
        {
            bool submitInteractionState = SubmitButton.interactable;
            SubmitButton.interactable = false;
            yield return new WaitForSeconds(0.001f);
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Check the language setting to play the correct voice-over.
            if (CommonScript.Languagesstr == "english")
            {
                // Find and play the English audio clip.
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Scenario_Question_Fan_Animation_VO")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                // Find and play the Hindi audio clip.
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Take a close look at the fan. Identify any areas that appear damaged or out of place.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
                //yield return new WaitForSeconds(waitTime);
            }

            FindCustom findCustom = new FindCustom();
            // Find the animator for the fan.
            Animator animator = findCustom.findFirstGameObjectFromActiveScene("Part_1").gameObject.GetComponent<Animator>();

            PlayButton.gameObject.transform.parent.gameObject.SetActive(false); // Hide the play button.

            // Animate the UI background to hide.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f); // Wait for the animation to finish.


            audioClip = null;
            float waitAnimationTime = 0f;
            waitTime = 0f;

            // Trigger the animation to transition from point 1 to preview.
            animator.SetBool("Obj2_Lvl3_FanP2toPreview_V2", true);

            // Get the length of the animation clip to wait.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP2toPreview_V2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime); // Wait for the animation to finish.
            animator.SetBool("Obj2_Lvl3_FanP2toPreview_V2", false); // Stop the animation.


            EdgeUI_BG.SetActive(false); // Hide the edge UI background.
            RightSideUI_BG.SetActive(false); // Hide the right side UI background.


            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Trigger the fan preview animation.
            animator.SetBool("Obj2_Lvl3_FanPreview", true);

            // Get the length of the animation clip to wait.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime); // Wait for the animation to finish.
            animator.SetBool("Obj2_Lvl3_FanPreview", false); // Stop the animation.




            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Trigger the animation to transition from preview back to point 1.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP2_V2", true);

            // Get the length of the animation clip to wait.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewToP2_V2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime); // Wait for the animation to finish.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP2_V2", false); // Stop the animation.


            // Show the appropriate buttons for the next phase.
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            //FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);


            // Animate the UI background to become visible.
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(true);
            RightSideUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f); // Wait for the animation to finish.

            // Re-enable interaction for MCQ option buttons.    
            PlayButton.gameObject.transform.parent.gameObject.SetActive(true);
            SubmitButton.interactable = submitInteractionState;


        }

        // Method to transition to the next scenario
        public void gotoNextScenario()
        {
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();
            animator.enabled = true;
            // Remove all listeners from all buttons
            FanPreviewButton.onClick.RemoveAllListeners();

            NextButton.onClick.RemoveAllListeners();

            AllClearButton.onClick.RemoveAllListeners();

            BackButton.onClick.RemoveAllListeners();
            SubmitButton.onClick.RemoveAllListeners();

            mcqOptionA_Button.onClick.RemoveAllListeners();
            mcqOptionB_Button.onClick.RemoveAllListeners();
            mcqOptionC_Button.onClick.RemoveAllListeners();
            mcqOptionD_Button.onClick.RemoveAllListeners();
            mcqOptionE_Button.onClick.RemoveAllListeners();
            mcqOptionF_Button.onClick.RemoveAllListeners();

            // Disable interaction for radio buttons
            disableRadioButtonsInteraction();

            // Transition the player state machine to the scenario1FeedbackState
            player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level3_Scenario_5_Feedback_V2);
            //Exit();
            //player.playerStateMachine.TransitionTo(player.playerStateMachine.introductionState);
        }

        // Coroutine to go back to the previous phase (Phase 1)
        public IEnumerator gotoPreviousPhase()
        {
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();
            animator.enabled = true;
            isDragEnabled = false;
            // Remove all listeners from all buttons
            FanPreviewButton.onClick.RemoveAllListeners();

            NextButton.onClick.RemoveAllListeners();

            AllClearButton.onClick.RemoveAllListeners();

            BackButton.onClick.RemoveAllListeners();
            SubmitButton.onClick.RemoveAllListeners();

            mcqOptionA_Button.onClick.RemoveAllListeners();
            mcqOptionB_Button.onClick.RemoveAllListeners();
            mcqOptionC_Button.onClick.RemoveAllListeners();
            mcqOptionD_Button.onClick.RemoveAllListeners();
            mcqOptionE_Button.onClick.RemoveAllListeners();
            mcqOptionF_Button.onClick.RemoveAllListeners();

            // Disable interaction for radio buttons
            disableRadioButtonsInteraction();

            player.Scenario_5_Answer_MCQOptionA = false;
            player.Scenario_5_Answer_MCQOptionB = false;
            player.Scenario_5_Answer_MCQOptionC = false;
            player.Scenario_5_Answer_MCQOptionD = false;
            player.Scenario_5_Answer_MCQOptionE = false;
            player.Scenario_5_Answer_MCQOptionF = false;

            player.Scenario_5_Answer_Tool_Screwdriver = false;
            player.Scenario_5_Answer_Tool_HandPush = false;
            player.Scenario_5_Answer_Tool_Hammer = false;
            player.Scenario_5_Answer_Tool_Multimeter = false;
            player.Scenario_5_Answer_Tool_CleaningCloth = false;

            player.playerStateMachine.obj2_Level3_Scenario5_Phase1_V2.resetMCQOptions();



            // Animate MCQ options to their hidden position and then deactivate them
            // mcqOptionsParent.SetActive(true);
            // mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0.5f);
            // // Wait for the animation to complete
            // yield return new WaitForSeconds(0.5f);
            yield return new WaitForSeconds(0.001f);
            // mcqOptionsParent.SetActive(false);

            // // Animate the Edge UI to its hidden position
            // RightSideUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // // Wait for the animation to complete
            // yield return new WaitForSeconds(0.5f);

            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("DismantleButtonsCanvas").SetActive(false);
            // Phase1_UI.SetActive(true);
            // Phase2_UI.SetActive(false);


            // // Set UI and button states for the previous phase
            // EdgeUI_BG.SetActive(false);
            // RightSideUI_BG.SetActive(false);
            // FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            // NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            // AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            // // Update the question text for the previous phase
            // QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";
            // SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);
            // BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            // mcqOptionsParent.SetActive(false);

            // // Start the camera transition back to Phase 1
            // mono.StartCoroutine(cameraP2toP1());
            // // Wait for a short delay
            // yield return new WaitForSeconds(1f);

            // // Animate the Edge UI back to its visible position
            // EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.001f);
            // // Wait for the animation to complete
            // yield return new WaitForSeconds(0.001f);


            // Re-enable interaction for radio buttons
            //enableRadioButtonsInteraction();
            //Page2.SetActive(true);


            // Transition the player state machine to the scenario1Phase1State
            player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level3_Scenario5_Phase1_V2);
        }

        // Method to enable interaction for radio buttons
        public void enableRadioButtonsInteraction()
        {
            RadioButton1.interactable = true;
            RadioButton2.interactable = true;
            RadioButton3.interactable = true;
            RadioButton4.interactable = true;
            RadioButton5.interactable = true;
            RadioButton6.interactable = true;
        }

        // Method to disable interaction for radio buttons
        public void disableRadioButtonsInteraction()
        {
            RadioButton1.interactable = false;
            RadioButton2.interactable = false;
            RadioButton3.interactable = false;
            RadioButton4.interactable = false;
            RadioButton5.interactable = false;
            RadioButton6.interactable = false;
        }

        // Method to enable interaction for MCQ option buttons
        public void enableMCQOptionButtonsInteraction()
        {
            mcqOptionA_Button.interactable = true;
            mcqOptionB_Button.interactable = true;
            mcqOptionC_Button.interactable = true;
            mcqOptionD_Button.interactable = true;
            mcqOptionE_Button.interactable = true;
            mcqOptionF_Button.interactable = true;
        }

        // Method to disable interaction for MCQ option buttons
        public void disableMCQOptionButtonsInteraction()
        {
            mcqOptionA_Button.interactable = false;
            mcqOptionB_Button.interactable = false;
            mcqOptionC_Button.interactable = false;
            mcqOptionD_Button.interactable = false;
            mcqOptionE_Button.interactable = false;
            mcqOptionF_Button.interactable = false;
        }

        // Method to reset the state of all radio buttons
        public void resetRadioButtons()
        {
            RadioButton1.isOn = false;
            RadioButton2.isOn = false;
            RadioButton3.isOn = false;
            RadioButton4.isOn = false;
            RadioButton5.isOn = false;
            RadioButton6.isOn = false;
        }

        // Coroutine to handle the submission of answers
        public IEnumerator submit()
        {
            // Check all answers selected and store them.
            // storing answer for first scenario

            // Stop any currently playing audio clip
            audioLibrary_S3.stops3AudioClip();

            isDragEnabled = false;

            // // Check the local scale of each MCQ button to determine if it was selected and store the result
            // if (mcqOptionA_Button.transform.localScale.x > 1f)
            // {
            //     player.Scenario_4_Answer_MCQOptionA = true;
            // }
            // else
            // {
            //     player.Scenario_4_Answer_MCQOptionA = false;
            // }

            // if (mcqOptionB_Button.transform.localScale.x > 1f)
            // {
            //     player.Scenario_4_Answer_MCQOptionB = true;
            // }
            // else
            // {
            //     player.Scenario_4_Answer_MCQOptionB = false;
            // }

            // if (mcqOptionC_Button.transform.localScale.x > 1f)
            // {
            //     player.Scenario_4_Answer_MCQOptionC = true;
            // }
            // else
            // {
            //     player.Scenario_4_Answer_MCQOptionC = false;
            // }

            // if (mcqOptionD_Button.transform.localScale.x > 1f)
            // {
            //     player.Scenario_4_Answer_MCQOptionD = true;
            // }
            // else
            // {
            //     player.Scenario_4_Answer_MCQOptionD = false;
            // }

            // if (mcqOptionE_Button.transform.localScale.x > 1f)
            // {
            //     player.Scenario_4_Answer_MCQOptionE = true;
            // }
            // else
            // {
            //     player.Scenario_4_Answer_MCQOptionE = false;
            // }

            player.Scenario_5_Answer_Tool_Screwdriver = false;
            player.Scenario_5_Answer_Tool_HandPush = false;
            player.Scenario_5_Answer_Tool_Hammer = false;
            player.Scenario_5_Answer_Tool_Multimeter = false;
            player.Scenario_5_Answer_Tool_CleaningCloth = false;

            foreach (Transform childTool in toolsDropArea.transform)
            {
                // if (childTool.name.ToLower().Contains("Screwdriver".ToLower()))
                // {
                //     player.Scenario_4_Answer_Tool_Screwdriver = true;
                // }
                // else if (childTool.name.ToLower().Contains("SolderingIron".ToLower()))
                // {
                //     player.Scenario_4_Answer_Tool_SolderingIron = true;
                // }
                // else if (childTool.name.ToLower().Contains("Plier".ToLower()))
                // {
                //     player.Scenario_4_Answer_Tool_Plier = true;
                // }
                // else if (childTool.name.ToLower().Contains("Multimeter".ToLower()))
                // {
                //     player.Scenario_4_Answer_Tool_Multimeter = true;
                // }
                // else if (childTool.name.ToLower().Contains("CleaningCloth".ToLower()))
                // {
                //     player.Scenario_4_Answer_Tool_CleaningCloth = true;
                // }
                if (childTool.name == "ToolDrag_Screwdriver_Button")
                {
                    player.Scenario_5_Answer_Tool_Screwdriver = true;
                }
                else if (childTool.name == "ToolDrag_HandPush_Button")
                {
                    player.Scenario_5_Answer_Tool_HandPush = true;
                }
                else if (childTool.name == "ToolDrag_Hammer_Button")
                {
                    player.Scenario_5_Answer_Tool_Hammer = true;
                }
                else if (childTool.name == "ToolDrag_Multimeter_Button")
                {
                    player.Scenario_5_Answer_Tool_Multimeter = true;
                }
                else if (childTool.name == "ToolDrag_CleaningCloth_Button")
                {
                    player.Scenario_5_Answer_Tool_CleaningCloth = true;
                }
            }



            // Transition from phase 2 to phase 1 for next scenario

            // Remove all listeners from all buttons
            FanPreviewButton.onClick.RemoveAllListeners();

            NextButton.onClick.RemoveAllListeners();

            AllClearButton.onClick.RemoveAllListeners();

            BackButton.onClick.RemoveAllListeners();
            SubmitButton.onClick.RemoveAllListeners();

            mcqOptionA_Button.onClick.RemoveAllListeners();
            mcqOptionB_Button.onClick.RemoveAllListeners();
            mcqOptionC_Button.onClick.RemoveAllListeners();
            mcqOptionD_Button.onClick.RemoveAllListeners();
            mcqOptionE_Button.onClick.RemoveAllListeners();
            mcqOptionF_Button.onClick.RemoveAllListeners();

            // Disable interaction for radio buttons
            disableRadioButtonsInteraction();

            // The following commented-out code block seems to be a transition to a new scenario, which is handled by gotoNextScenario()
            // It's a duplicate of the logic in that method.
            //TransitionImage.SetActive(false);
            //TransitionImage.transform.DOMove(TransitionFullUncoverPoint.transform.position, 0f);
            //yield return new WaitForSeconds(0.1f);
            //TransitionImage.SetActive(true);
            //TransitionImage.transform.DOMove(TransitionFullCoverPoint.transform.position, 0.5f);
            //yield return new WaitForSeconds(0.5f);

            //mcqOptionsParent.SetActive(true);
            //mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0f);
            //yield return new WaitForSeconds(0.1f);
            //mcqOptionsParent.SetActive(false);

            //EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            //yield return new WaitForSeconds(0.5f);

            //EdgeUI_BG.SetActive(true);
            //RightSideUI_BG.SetActive(false);
            //FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            //NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            //AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            //QuestionText.GetComponent<TextMeshProUGUI>().text = "Identify and select any part(s) of the fan that appear to be damaged or out of place. If everything looks fine, click on 'All Clear'.";
            //SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);
            //BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            //mcqOptionsParent.SetActive(false);

            //mono.StartCoroutine(cameraP2toP1());
            //resetRadioButtons();
            //resetMCQOptions();

            //RadioButtonsParent.SetActive(false);

            //Scenario_1_fan.SetActive(false);
            //Scenario_2_fan.SetActive(true);
            //yield return new WaitForSeconds(0.5f);

            //TransitionImage.transform.DOMove(TransitionFullUncoverPoint.transform.position, 0.5f);
            //yield return new WaitForSeconds(0.5f);
            //TransitionImage.SetActive(false);

            //EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            //yield return new WaitForSeconds(0.5f);

            // Call the method to go to the next scenario


            gotoNextScenario();

            // Return null to end the coroutine
            yield return null;
        }

        public void resetToolDragSystem()
        {
            if (dropHereIcon != null)
            {
                dropHereIcon.SetActive(true);
            }
            foreach (Transform childTool in toolsDropArea.transform)
            {
                GameObject.Destroy(childTool.gameObject);
            }

            Tool1_Button.gameObject.GetComponent<Image>().enabled = true;
            Tool2_Button.gameObject.GetComponent<Image>().enabled = true;
            Tool3_Button.gameObject.GetComponent<Image>().enabled = true;
            Tool4_Button.gameObject.GetComponent<Image>().enabled = true;
            Tool5_Button.gameObject.GetComponent<Image>().enabled = true;
            // Tool1_Button.interactable = true;
            // Tool2_Button.interactable = true;
            // Tool3_Button.interactable = true;
            // Tool4_Button.interactable = true;
            // Tool5_Button.interactable = true;

            player.Scenario_5_Answer_Tool_Screwdriver = false;
            player.Scenario_5_Answer_Tool_HandPush = false;
            player.Scenario_5_Answer_Tool_Hammer = false;
            player.Scenario_5_Answer_Tool_Multimeter = false;
            player.Scenario_5_Answer_Tool_CleaningCloth = false;

            currentDraggedToolButton = null;
            currentDraggedToolGO = null;
            usedToolButtons.Clear();

            // clear event triggers so re-initialization won't stack listeners
            ResetToolDragHandlers();
            toolDragHandlersInitialized = false;
            InitializeToolDragHandlers(new[] { Tool1_Button, Tool2_Button, Tool3_Button, Tool4_Button, Tool5_Button });
        }

        // Click handler for MCQ option A
        public void mcqOptionA_Click()
        {
            // Disable the button to prevent multiple clicks
            mcqOptionA_Button.interactable = false;

            // Check the current scale to determine if it should be scaled up or down
            if (mcqOptionA_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scale up the button and change its color with a bounce effect
                mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionA_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(selectedOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionA_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enable the button
            mcqOptionA_Button.interactable = true;

            mono.StartCoroutine(submitButton_InteractableCheck());
        }

        // Click handler for MCQ option B
        public void mcqOptionB_Click()
        {
            // Disable the button to prevent multiple clicks
            mcqOptionB_Button.interactable = false;

            // Check the current scale to determine if it should be scaled up or down
            if (mcqOptionB_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scale up the button and change its color with a bounce effect
                mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionB_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(selectedOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionB_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enable the button
            mcqOptionB_Button.interactable = true;

            mono.StartCoroutine(submitButton_InteractableCheck());
        }

        // Click handler for MCQ option C
        public void mcqOptionC_Click()
        {
            // Disable the button to prevent multiple clicks
            mcqOptionC_Button.interactable = false;

            // Check the current scale to determine if it should be scaled up or down
            if (mcqOptionC_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scale up the button and change its color with a bounce effect
                mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionC_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(selectedOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionC_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enable the button
            mcqOptionC_Button.interactable = true;

            mono.StartCoroutine(submitButton_InteractableCheck());
        }

        // Click handler for MCQ option D
        public void mcqOptionD_Click()
        {
            // Disable the button to prevent multiple clicks
            mcqOptionD_Button.interactable = false;
            // Check the current scale to determine if it should be scaled up or down
            if (mcqOptionD_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scale up the button and change its color with a bounce effect
                mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionD_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(selectedOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionD_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enable the button
            mcqOptionD_Button.interactable = true;

            mono.StartCoroutine(submitButton_InteractableCheck());
        }

        // Click handler for MCQ option E
        public void mcqOptionE_Click()
        {
            // Disable the button to prevent multiple clicks
            mcqOptionE_Button.interactable = false;
            // Check the current scale to determine if it should be scaled up or down
            if (mcqOptionE_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scale up the button and change its color with a bounce effect
                mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionE_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(selectedOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionE_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enable the button
            mcqOptionE_Button.interactable = true;

            mono.StartCoroutine(submitButton_InteractableCheck());
        }

        // Click handler for MCQ option F
        public void mcqOptionF_Click()
        {
            // Disable the button to prevent multiple clicks
            mcqOptionF_Button.interactable = false;
            // Check the current scale to determine if it should be scaled up or down
            if (mcqOptionF_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scale up the button and change its color with a bounce effect
                mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionF_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(selectedOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionF_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enable the button
            mcqOptionF_Button.interactable = true;

            mono.StartCoroutine(submitButton_InteractableCheck());
        }


        public void resetMCQOptions()
        {
            // Resets the scale of MCQ option A button to its default size
            mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionA_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option A button to white
            mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option B button to its default size
            mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionB_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option B button to white
            mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option C button to its default size
            mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionC_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option C button to white
            mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option D button to its default size
            mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionD_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option D button to white
            mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option E button to its default size
            mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionE_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option E button to white
            mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option F button to its default size
            mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionF_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option F button to white
            mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);

            mono.StartCoroutine(submitButton_InteractableCheck());
        }

        private IEnumerator submitButton_InteractableCheck()
        {
            yield return new WaitForSeconds(0.25f);
            // Check if at least one MCQ option is selected
            bool isAnyMCQOptionSelected = (mcqOptionA_Button.transform.localScale.x > 1f) ||
                                          (mcqOptionB_Button.transform.localScale.x > 1f) ||
                                          (mcqOptionC_Button.transform.localScale.x > 1f) ||
                                          (mcqOptionD_Button.transform.localScale.x > 1f) ||
                                          (mcqOptionE_Button.transform.localScale.x > 1f) ||
                                          (mcqOptionF_Button.transform.localScale.x > 1f);
            if (isAnyMCQOptionSelected)
            {
                SubmitButton.interactable = true;
            }
            else
            {
                SubmitButton.interactable = false;
            }
        }

        // Call after toolsDropArea and tool Buttons are assigned
        private bool toolDragHandlersInitialized = false;

        // Call after toolsDropArea and tool Buttons are assigned
        private void InitializeToolDragHandlers(IEnumerable<Button> toolButtons)
        {
            if (toolDragHandlersInitialized)
                return;

            if (toolsDropArea == null)
            {
                Debug.LogWarning("toolsDropArea not assigned in Scenario4_Phase2_V2");
                return;
            }

            toolsDropAreaRect = toolsDropArea.GetComponent<RectTransform>();
            toolsCanvas = toolsDropArea.GetComponentInParent<Canvas>();

            if (toolButtons == null)
                return;

            foreach (var btn in toolButtons)
            {
                if (btn == null) continue;

                // remove any existing pointer entries for this button to avoid duplicates
                var etExisting = btn.gameObject.GetComponent<EventTrigger>();
                if (etExisting != null && etExisting.triggers != null && etExisting.triggers.Count > 0)
                {
                    etExisting.triggers.RemoveAll(e =>
                        e.eventID == EventTriggerType.PointerDown ||
                        e.eventID == EventTriggerType.Drag ||
                        e.eventID == EventTriggerType.PointerUp);
                }

                AddEventTrigger(btn);
            }

            toolDragHandlersInitialized = true;
        }

        private void ResetToolDragHandlers()
        {
            toolDragHandlersInitialized = false;

            // Clear triggers on known tool buttons if present
            var toolButtons = new[] { Tool1_Button, Tool2_Button, Tool3_Button, Tool4_Button, Tool5_Button };
            foreach (var btn in toolButtons)
            {
                if (btn == null) continue;
                var et = btn.gameObject.GetComponent<EventTrigger>();
                if (et != null && et.triggers != null && et.triggers.Count > 0)
                    et.triggers.RemoveAll(e =>
                        e.eventID == EventTriggerType.PointerDown ||
                        e.eventID == EventTriggerType.Drag ||
                        e.eventID == EventTriggerType.PointerUp);
            }
        }

        private void AddEventTrigger(Button btn)
        {
            if (btn == null) return;

            EventTrigger et = btn.gameObject.GetComponent<EventTrigger>();
            if (et == null) et = btn.gameObject.AddComponent<EventTrigger>();

            // remove existing matching entries just in case
            et.triggers.RemoveAll(e =>
                e.eventID == EventTriggerType.PointerDown ||
                e.eventID == EventTriggerType.Drag ||
                e.eventID == EventTriggerType.PointerUp);

            var entryDown = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
            entryDown.callback.RemoveAllListeners();
            entryDown.callback.AddListener((data) => OnToolPointerDown((PointerEventData)data, btn));
            et.triggers.Add(entryDown);

            var entryDrag = new EventTrigger.Entry { eventID = EventTriggerType.Drag };
            entryDrag.callback.RemoveAllListeners();
            entryDrag.callback.AddListener((data) => OnToolDrag((PointerEventData)data));
            et.triggers.Add(entryDrag);

            var entryUp = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            entryUp.callback.RemoveAllListeners();
            entryUp.callback.AddListener((data) => OnToolPointerUp((PointerEventData)data));
            et.triggers.Add(entryUp);
        }

        private void OnToolPointerDown(PointerEventData data, Button btn)
        {
            mono.StartCoroutine(playToolPickSoundAsync());

            if (isDragEnabled == false) return;

            if (btn == null) return;
            if (usedToolButtons.Contains(btn)) return; // already used once

            // hide original button image while dragging
            var btnImg = btn.gameObject.GetComponent<UnityEngine.UI.Image>();
            if (btnImg != null) btnImg.enabled = false;

            currentDraggedToolButton = btn;

            // create drag image
            GameObject inst = new GameObject("ToolDrag_" + btn.name, typeof(RectTransform), typeof(CanvasRenderer), typeof(UnityEngine.UI.Image));
            var rt = inst.GetComponent<RectTransform>();
            var img = inst.GetComponent<UnityEngine.UI.Image>();
            var srcImg = btn.GetComponent<UnityEngine.UI.Image>();
            if (srcImg != null) img.sprite = srcImg.sprite;
            img.preserveAspect = true;
            img.raycastTarget = false;

            // size & initial scale (small for world-space canvas)
            if (srcImg != null && srcImg.sprite != null)
                rt.sizeDelta = new Vector2(srcImg.sprite.rect.width, srcImg.sprite.rect.height) * 0.5f;
            else
                rt.sizeDelta = new Vector2(100, 100);
            rt.localScale = new Vector3(0.025f, 0.025f, 0.025f);
            rt.localEulerAngles = new Vector3(0f, 0f, 0f);


            // determine camera to convert screen -> world
            Camera cam = (toolsCanvas != null) ? toolsCanvas.worldCamera : Camera.main;
            cam = animationCamera;

            // try to compute a world position inside the drop area's rectangle (preferred)
            Vector3 worldPos = Vector3.zero; // <-- initialize to avoid "use of unassigned local variable"
            bool got = false;
            if (toolsDropAreaRect != null)
            {
                got = RectTransformUtility.ScreenPointToWorldPointInRectangle(toolsDropAreaRect, data.position, cam, out worldPos);
            }

            if (!got && cam != null)
            {
                // fallback: compute a reasonable z distance (distance from camera to drop area or 1)
                float z = 1f;
                if (toolsDropAreaRect != null) z = Mathf.Abs(cam.transform.InverseTransformPoint(toolsDropAreaRect.position).z);
                worldPos = cam.ScreenToWorldPoint(new Vector3(data.position.x, data.position.y, z));
                got = true;
            }

            // place the instantiated rect at the computed world position and parent it while preserving world position
            if (got)
            {
                rt.position = worldPos;
                Transform parentTransform = toolsDropAreaRect != null ? (Transform)toolsDropAreaRect : (toolsCanvas != null ? toolsCanvas.transform : null);
                if (parentTransform != null)
                    inst.transform.SetParent(parentTransform, true); // keep world position
            }
            else
            {
                // as a last resort parent to canvas root (if available)
                if (toolsCanvas != null)
                    inst.transform.SetParent(toolsCanvas.transform, false);
            }

            // pop-in animation
            rt.localScale = Vector3.zero;
            rt.DOScale(new Vector3(0.025f, 0.025f, 0.025f), 0.05f).SetEase(Ease.OutBack).SetUpdate(true);
            rt.localEulerAngles = new Vector3(0f, 0f, 0f);

            currentDraggedToolGO = inst;
        }

        private void OnToolDrag(PointerEventData data)
        {
            if (isDragEnabled == false) return;

            if (currentDraggedToolGO == null) return;
            UpdateDraggedToolPosition(data.position);
        }

        // private void OnToolPointerUp(PointerEventData data)
        // {
        //     if (isDragEnabled == false) return;

        //     if (currentDraggedToolGO == null || currentDraggedToolButton == null) return;

        //     // capture references for closures
        //     var draggedGO = currentDraggedToolGO;
        //     var draggedBtn = currentDraggedToolButton;

        //     bool droppedOnPanel = false;
        //     Camera cam = (toolsCanvas != null) ? toolsCanvas.worldCamera : Camera.main;
        //     cam = animationCamera;

        //     if (toolsDropAreaRect != null)
        //         droppedOnPanel = RectTransformUtility.RectangleContainsScreenPoint(toolsDropAreaRect, data.position, cam);


        //     RectTransform rt = draggedGO.GetComponent<RectTransform>();

        //     if (droppedOnPanel)
        //     {
        //         mono.StartCoroutine(playToolDropSoundAsync());
        //         if (dropHereIcon != null)
        //         {
        //             dropHereIcon.SetActive(false);
        //         }               

        //         // Parent into drop area using local coords (false) so child's localPosition/anchoredPosition is in drop-area space.
        //         // Do NOT preserve world position (true) — that caused the item to end up at an unexpected world/local coordinate.
        //         draggedGO.transform.SetParent(toolsDropAreaRect, false);

        //         // mark used and disable original permanently
        //         var img = draggedGO.GetComponent<UnityEngine.UI.Image>();
        //         if (img != null) img.raycastTarget = true;
        //         usedToolButtons.Add(draggedBtn);
        //         if (draggedBtn != null) draggedBtn.interactable = false;
        //         var btnImg = draggedBtn?.gameObject.GetComponent<UnityEngine.UI.Image>();
        //         if (btnImg != null) btnImg.enabled = false;

        //         // rearrange all placed tools into centered grid (this animates every child into correct local positions)
        //         RearrangeToolsInDropArea(true);

        //         // clear live references
        //         if (currentDraggedToolGO == draggedGO) currentDraggedToolGO = null;
        //         if (currentDraggedToolButton == draggedBtn) currentDraggedToolButton = null;
        //     }
        //     else
        //     {
        //         // cancelled: scale down and destroy, then restore original button
        //         rt.DOKill();
        //         rt.localEulerAngles = new Vector3(0f, 0f, 0f);
        //         rt.DOScale(Vector3.zero, 0.15f).SetEase(Ease.InBack).SetUpdate(true).OnComplete(() =>
        //         {
        //             GameObject.Destroy(draggedGO);
        //             if (draggedBtn != null)
        //             {
        //                 var btnImg = draggedBtn.gameObject.GetComponent<UnityEngine.UI.Image>();
        //                 if (btnImg != null) btnImg.enabled = true;
        //             }
        //             // clear live references
        //             if (currentDraggedToolGO == draggedGO) currentDraggedToolGO = null;
        //             if (currentDraggedToolButton == draggedBtn) currentDraggedToolButton = null;
        //         });
        //     }

        //     // do NOT null currentDraggedToolGO/currentDraggedToolButton here — they are cleared in OnComplete
        // }

        private void OnToolPointerUp(PointerEventData data)
        {
            if (isDragEnabled == false) return;

            if (currentDraggedToolGO == null || currentDraggedToolButton == null) return;

            // capture references for closures
            var draggedGO = currentDraggedToolGO;
            var draggedBtn = currentDraggedToolButton;

            bool droppedOnPanel = false;
            Camera cam = (toolsCanvas != null) ? toolsCanvas.worldCamera : Camera.main;
            cam = animationCamera;

            if (toolsDropAreaRect != null)
                droppedOnPanel = RectTransformUtility.RectangleContainsScreenPoint(toolsDropAreaRect, data.position, cam);

            RectTransform rt = draggedGO.GetComponent<RectTransform>();

            if (droppedOnPanel)
            {
                mono.StartCoroutine(playToolDropSoundAsync());
                if (dropHereIcon != null)
                {
                    dropHereIcon.SetActive(false);
                }

                // Parent into drop area using local coords (false) so child's anchoredPosition is in drop-area space.
                draggedGO.transform.SetParent(toolsDropAreaRect, false);

                // mark used and disable original permanently
                var img = draggedGO.GetComponent<UnityEngine.UI.Image>();
                if (img != null) img.raycastTarget = true;
                usedToolButtons.Add(draggedBtn);
                if (draggedBtn != null) draggedBtn.interactable = false;
                var btnImg = draggedBtn?.gameObject.GetComponent<UnityEngine.UI.Image>();
                if (btnImg != null) btnImg.enabled = false;

                // add DroppedToolComponent so this placed instance is draggable later
                var comp = draggedGO.GetComponent<DroppedToolComponentScenario5>();
                if (comp == null)
                {
                    comp = draggedGO.AddComponent<DroppedToolComponentScenario5>();
                    comp.Init(this, draggedBtn);
                }

                // rearrange all placed tools into centered grid (this animates every child into correct local positions)
                RearrangeToolsInDropArea(true);

                // clear live references
                if (currentDraggedToolGO == draggedGO) currentDraggedToolGO = null;
                if (currentDraggedToolButton == draggedBtn) currentDraggedToolButton = null;
            }
            else
            {
                // cancelled: scale down and destroy, then restore original button
                rt.DOKill();
                rt.localEulerAngles = new Vector3(0f, 0f, 0f);
                rt.DOScale(Vector3.zero, 0.15f).SetEase(Ease.InBack).SetUpdate(true).OnComplete(() =>
                {
                    GameObject.Destroy(draggedGO);
                    if (draggedBtn != null)
                    {
                        var btnImg = draggedBtn.gameObject.GetComponent<UnityEngine.UI.Image>();
                        if (btnImg != null) btnImg.enabled = true;
                        draggedBtn.interactable = true;
                    }
                    // clear live references
                    if (currentDraggedToolGO == draggedGO) currentDraggedToolGO = null;
                    if (currentDraggedToolButton == draggedBtn) currentDraggedToolButton = null;
                });
            }

            // do NOT null currentDraggedToolGO/currentDraggedToolButton here — they are cleared in OnComplete or after placement
        }

        // public helper to restore the original button when a dropped instance is returned/deleted
        public void RestoreDroppedToolToButton(Button btn)
        {
            if (btn == null) return;
            usedToolButtons.Remove(btn);
            var img = btn.gameObject.GetComponent<UnityEngine.UI.Image>();
            if (img != null) img.enabled = true;
            btn.interactable = true;
        }

        // public wrapper to rearrange (used by DroppedToolComponent)
        public void RearrangeTools()
        {
            RearrangeToolsInDropArea(true);
        }

        // public helpers to set/clear live drag refs for consistency
        public void BeginDraggingPlacedTool(GameObject go, Button btn)
        {
            currentDraggedToolGO = go;
            currentDraggedToolButton = btn;
        }

        public void EndDraggingPlacedTool()
        {
            currentDraggedToolGO = null;
            currentDraggedToolButton = null;
        }

        private void UpdateDraggedToolPosition(Vector2 screenPos)
        {
            if (isDragEnabled == false) return;

            if (currentDraggedToolGO == null || toolsDropAreaRect == null) return;
            Camera cam = (toolsCanvas != null) ? toolsCanvas.worldCamera : Camera.main;
            RectTransform rt = currentDraggedToolGO.GetComponent<RectTransform>();
            rt.localEulerAngles = new Vector3(0f, 0f, 0f);

            cam = animationCamera;

            // Project into drop area local space; if that fails, fallback to camera world projection using the drop area's depth
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(toolsDropAreaRect, screenPos, cam, out Vector2 localPoint))
            {
                rt.DOKill();
                rt.DOLocalMove(localPoint, 0.06f).SetEase(Ease.Linear).SetUpdate(true);
            }
            else if (cam != null)
            {
                float z = 1f;
                if (toolsDropAreaRect != null) z = Mathf.Abs(cam.transform.InverseTransformPoint(toolsDropAreaRect.position).z);
                Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, z));
                rt.DOKill();
                rt.DOMove(worldPos, 0.06f).SetEase(Ease.Linear).SetUpdate(true);
            }
        }

        private void RearrangeToolsInDropArea(bool animate = true)
        {
            if (toolsDropAreaRect == null) return;

            int count = toolsDropAreaRect.childCount;
            if (count == 0) return;

            int cols = Mathf.Max(1, dropAreaColumns);
            int rows = Mathf.CeilToInt((float)count / cols);

            // Compute per-child scaled sizes and choose uniform cell size = max child size (unless dropCellSize explicitly set)
            float maxW = 0f;
            float maxH = 0f;
            for (int i = 0; i < count; i++)
            {
                RectTransform childRt = toolsDropAreaRect.GetChild(i) as RectTransform;
                if (childRt == null) continue;
                Vector2 rectSize = childRt.rect.size;
                // use localScale because children are positioned in parent's local space; use absolute to be safe
                Vector2 scaled = new Vector2(rectSize.x * Mathf.Abs(childRt.localScale.x), rectSize.y * Mathf.Abs(childRt.localScale.y));
                maxW = Mathf.Max(maxW, scaled.x);
                maxH = Mathf.Max(maxH, scaled.y);
            }

            float cellW = (dropCellSize.x > 0f) ? dropCellSize.x : (maxW > 0f ? maxW : 100f);
            float cellH = (dropCellSize.y > 0f) ? dropCellSize.y : (maxH > 0f ? maxH : 100f);

            // account for spacing (still in local units)
            float totalW = cols * cellW + (cols - 1) * dropCellSpacing.x;
            float totalH = rows * cellH + (rows - 1) * dropCellSpacing.y;

            // place children left->right, top->bottom centered in drop area
            for (int i = 0; i < count; i++)
            {
                Transform t = toolsDropAreaRect.GetChild(i);
                RectTransform rt = t as RectTransform;
                if (rt == null) continue;

                int r = i / cols;
                int c = i % cols;

                float x = -totalW * 0.5f + (cellW * 0.5f) + c * (cellW + dropCellSpacing.x);
                float y = totalH * 0.5f - (cellH * 0.5f) - r * (cellH + dropCellSpacing.y);
                Vector3 targetLocal = new Vector3(x, y, 0f);

                // ensure pivot is center for consistent placement
                rt.pivot = new Vector2(0.5f, 0.5f);

                if (animate)
                    rt.DOLocalMove(targetLocal, 0.1f).SetEase(Ease.OutCubic).SetUpdate(true);
                else
                    rt.localPosition = targetLocal;
            }
        }


        // per-frame logic, include condition to transition to a new state
        public void Update()
        {


        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario5_Phase2_V2");

            //player.playerStateMachine.Initialize(player.playerStateMachine.scenario2PreviewAnimationState);

        }

        public void playButtonClickSound()
        {
            // Starts a coroutine to play the button click sound
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        IEnumerator playButtonClickSoundAsync()
        {
            // Checks if a button click sound is assigned
            if (player.ButtonClickSound != null)
            {
                // Plays the button click sound once
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound);
                // Waits for the duration of the sound clip to finish
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                // Logs a warning if the sound is not assigned
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }

        IEnumerator playToolPickSoundAsync()
        {
            if (player.ButtonClickSound != null)
            {
                player.soundEffectAudioSource.PlayOneShot(player.ToolPickSound);
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }

        IEnumerator playToolDropSoundAsync()
        {
            if (player.ButtonClickSound != null)
            {
                player.soundEffectAudioSource.PlayOneShot(player.ToolDropSound);
                yield return new WaitForSeconds(player.ToolDropSound.length);
            }
            else
            {
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }


    }
}


// Dropped-tool behaviour component: attached to placed tool instances so they can be re-dragged and removed
public class DroppedToolComponentScenario5 : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    private Obj2_Level3_Scenario5_Phase2_V2 parentState;
    private Obj2_Level3_PlayerController player;
    private Button sourceButton;
    private RectTransform rt;
    private Camera cam;
    private Canvas canvas;
    private bool isDragging;

    public void Init(Obj2_Level3_Scenario5_Phase2_V2 parent, Button src)
    {
        parentState = parent;
        this.player = parentState.player;
        sourceButton = src;
        rt = GetComponent<RectTransform>();
        canvas = parentState != null ? parentState.toolsCanvas : null;
        cam = (canvas != null) ? canvas.worldCamera : (parentState != null ? parentState.animationCamera : Camera.main);

        // ensure centered anchors/pivot so anchoredPosition matches visual center
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (parentState == null || parentState.isDragEnabled == false) return;

        isDragging = true;
        // let parent know a placed tool drag started
        parentState.BeginDraggingPlacedTool(gameObject, sourceButton);
        // bring to front
        rt.SetAsLastSibling();

        // kill any running tweens to allow immediate manual move
        rt.DOKill();
        StartCoroutine(playToolPickSoundAsync());
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDragging || parentState == null || parentState.toolsDropAreaRect == null) return;

        // move using drop-area local coordinates so position stays consistent
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentState.toolsDropAreaRect, eventData.position, cam, out Vector2 localPoint))
        {
            rt.anchoredPosition = localPoint;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (parentState == null) return;

        isDragging = false;
        bool droppedOnPanel = false;
        Camera useCam = (parentState.toolsCanvas != null) ? parentState.toolsCanvas.worldCamera : (parentState.animationCamera != null ? parentState.animationCamera : Camera.main);

        if (parentState.toolsDropAreaRect != null)
            droppedOnPanel = RectTransformUtility.RectangleContainsScreenPoint(parentState.toolsDropAreaRect, eventData.position, useCam);

        if (droppedOnPanel)
        {
            // just rearrange placed tools
            parentState.EndDraggingPlacedTool();
            parentState.RearrangeTools();
            StartCoroutine(playToolDropSoundAsync());
        }
        else
        {
            // dragged out -> animate back to its original button then restore and destroy this instance
            // compute source button center in drop-area local coords
            RectTransform btnRt = sourceButton != null ? sourceButton.GetComponent<RectTransform>() : null;
            Vector2 targetLocal = Vector2.zero;
            bool haveTarget = false;
            if (btnRt != null)
            {
                Vector2 screenPt = RectTransformUtility.WorldToScreenPoint(useCam, btnRt.position);
                if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentState.toolsDropAreaRect, screenPt, useCam, out Vector2 localPt))
                {
                    targetLocal = localPt;
                    haveTarget = true;
                }
            }

            // if we have a target, animate to it; otherwise just scale down and destroy
            if (haveTarget)
            {
                rt.DOKill();
                rt.DOAnchorPos(targetLocal, 0.25f).SetEase(Ease.InBack).SetUpdate(true).OnComplete(() =>
                {
                    StartCoroutine(playToolDropSoundAsync());
                    // restore original button state
                    parentState.RestoreDroppedToolToButton(sourceButton);
                    // remove this placed instance
                    Destroy(gameObject);
                    parentState.RearrangeTools();
                    parentState.EndDraggingPlacedTool();
                });
            }
            else
            {
                rt.DOKill();
                rt.DOScale(Vector3.zero, 0.15f).SetEase(Ease.InBack).SetUpdate(true).OnComplete(() =>
                {
                    StartCoroutine(playToolDropSoundAsync());
                    parentState.RestoreDroppedToolToButton(sourceButton);
                    Destroy(gameObject);
                    parentState.RearrangeTools();
                    parentState.EndDraggingPlacedTool();
                });
            }
        }
    }

    IEnumerator playToolPickSoundAsync()
    {
        if (player.ButtonClickSound != null)
        {
            player.soundEffectAudioSource.PlayOneShot(player.ToolPickSound);
            yield return new WaitForSeconds(player.ButtonClickSound.length);
        }
        else
        {
            Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
        }
    }

    IEnumerator playToolDropSoundAsync()
    {
        if (player.ButtonClickSound != null)
        {
            player.soundEffectAudioSource.PlayOneShot(player.ToolDropSound);
            yield return new WaitForSeconds(player.ToolDropSound.length);
        }
        else
        {
            Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
        }
    }

}
