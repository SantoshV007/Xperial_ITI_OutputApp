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
using IndianFontCorrector.ConvertLanguage;


namespace DesignPatterns.State
{
    public class Obj2_Level3_Scenario5_Phase1_V2 : IState
    {
        public static bool initVOPlayed = false; // Static variable to track if the voice-over has been played.

        // Reference to the main player controller
        private Obj2_Level3_PlayerController player;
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
        //public Button PlayButton;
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
        // Game object for the fan in scenario 4
        public GameObject Scenario_4_fan;

        public GameObject BlurScreens; // Game object for blur screens.

        public GameObject Page1; // Page 1 game object.
        public GameObject Page2; // Page 2 game object.
        public Button EyeViewButton; // Eye view button game object.
        public GameObject eyeViewButton_Group_Parent; // Parent game object for the eye view button.
        public Button eyeViewButton_1; // Eye view button 1.
        public Button eyeViewButton_2; // Eye view button 2.
        public Button eyeViewButton_3; // Eye view button 3.
        public Button eyeViewButton_4; // Eye view button 4.
        private List<Vector3> eyeViewPositionsList = new List<Vector3>(); // List to store eye view positions.
        private List<Vector3> eyeViewRotationsList = new List<Vector3>(); // List to store eye view rotations.
        private GameObject animationCamera;
        private GameObject hand_Anim;

        public GameObject Phase1_UI;
        public GameObject Phase2_UI;

        private float buttonsShowHideTimer = 0.5f;

        private Color normalOptionsColor = new Color(1f, 1f, 1f, 1f);
        private Color selectedOptionsColor = new Color(0.975f, 1f, 0.562f, 1f);

        public Obj2_Level3_PlayerController.QuestionType currentQuestionType; // Current question type.

        // Constructor to initialize the state with a player reference
        public Obj2_Level3_Scenario5_Phase1_V2(Obj2_Level3_PlayerController player)
        {
            this.player = player;
            currentQuestionType = Obj2_Level3_PlayerController.QuestionType.MCQAndToolDragDrop;
            Obj2_Level3_PlayerController.QuestionStartStates.Add(this); // Add this state to the list of question start states.
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario5_Phase1_V2");
            // Find the SimplePlayerController in the scene, including inactive objects
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Find the Obj2_Level3_PlayerController in the scene, including inactive objects, and cast to MonoBehaviour
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Find the AudioLibrary in the scene
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();



            // Instantiate a custom finder object
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("MCQ_UI_V2_Canvas").SetActive(true);
            findCustom.findFirstGameObjectFromActiveScene("UI_BG_Canvas").SetActive(false);
            findCustom.findFirstGameObjectFromActiveScene("UI_BG_Canvas_Design3").SetActive(false);

            // Find and assign all button components from the active scene
            //PlayButton = findCustom.findFirstGameObjectFromActiveScene("Scenario4PlayButton").GetComponent<Button>();
            EyeViewButton = findCustom.findFirstGameObjectFromActiveScene("Scenario4PlayButton").GetComponent<Button>();
            eyeViewButton_Group_Parent = findCustom.findFirstGameObjectFromActiveScene("Scenario4_EyeViewButtons_Group_Parent");
            eyeViewButton_1 = findCustom.findFirstGameObjectFromActiveScene("Scenario4_EyeViewButton_1").GetComponent<Button>();
            eyeViewButton_2 = findCustom.findFirstGameObjectFromActiveScene("Scenario4_EyeViewButton_2").GetComponent<Button>();
            eyeViewButton_3 = findCustom.findFirstGameObjectFromActiveScene("Scenario4_EyeViewButton_3").GetComponent<Button>();
            eyeViewButton_4 = findCustom.findFirstGameObjectFromActiveScene("Scenario4_EyeViewButton_4").GetComponent<Button>();
            // NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("MarkError_Button_V2").GetComponent<Button>();
            // AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("Scenario4AllClearButton").GetComponent<Button>();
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
            QuestionPanel.transform.parent.gameObject.SetActive(true);
            QuestionPanel.SetActive(true);

            // Set initial state of UI backgrounds and move the EdgeUI_BG to its visible position
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            // Hide the MCQ options parent
            mcqOptionsParent.SetActive(false);
            mcqOptionsScenario1Set.SetActive(false);
            mcqOptionsScenario4Set.SetActive(true);

            // Hide all scenario buttons
            EyeViewButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            AllClearButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            SubmitButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);

            BlurScreens = findCustom.findFirstGameObjectFromActiveScene("Fan Blur Canvas");
            Page1 = findCustom.findFirstGameObjectFromActiveScene("Page_1");
            Page2 = findCustom.findFirstGameObjectFromActiveScene("UI_Scenario4P2_Canvas");
            Page2.SetActive(false);
            //EyeViewButton = findCustom.findFirstGameObjectFromActiveScene("MultiViewEye_Button_V2").GetComponent<Button>();
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera");
            hand_Anim = findCustom.findFirstGameObjectFromActiveScene("Hand_Tut_Anim_Scenario4");
            eyeViewPositionsList.Clear();
            eyeViewRotationsList.Clear();
            eyeViewPositionsList.Add(new Vector3(37.503f, 4.601f, 8.972f)); // Eye View Position 1
            eyeViewRotationsList.Add(new Vector3(50.8f, 0f, 0f)); // Eye View Rotation 1
            eyeViewPositionsList.Add(new Vector3(36.953f, 3.437f, 9.629f)); // Eye View Position 2
            eyeViewRotationsList.Add(new Vector3(32.5f, 0f, 0f)); // Eye View Rotation 2
            eyeViewPositionsList.Add(new Vector3(37.4f, 3.33f, 8.35f)); // Eye View Position 3
            eyeViewRotationsList.Add(new Vector3(5f, 0f, 0f)); // Eye View Rotation 3
            eyeViewPositionsList.Add(new Vector3(37.57f, 1.3f, 9.01f)); // Eye View Position 4
            eyeViewRotationsList.Add(new Vector3(-56.3f, 0f, 0f)); // Eye View Rotation 4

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
            Scenario_4_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Bent");
            Scenario_1_fan.SetActive(false);
            Scenario_2_fan.SetActive(false);
            Scenario_3_fan.SetActive(false);
            Scenario_4_fan.SetActive(true);

            findCustom.findFirstGameObjectFromActiveScene("DismantleButtonsCanvas").SetActive(false);
            Phase1_UI.SetActive(false);
            Phase2_UI.SetActive(false);

            eyeViewButton_Group_Parent.SetActive(false);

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
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();

            // Remove all listeners from all buttons to prevent multiple subscriptions
            FanPreviewButton.onClick.RemoveAllListeners();

            NextButton.onClick.RemoveAllListeners();

            AllClearButton.onClick.RemoveAllListeners();
            EyeViewButton.onClick.RemoveAllListeners();
            eyeViewButton_1.onClick.RemoveAllListeners();
            eyeViewButton_2.onClick.RemoveAllListeners();
            eyeViewButton_3.onClick.RemoveAllListeners();
            eyeViewButton_4.onClick.RemoveAllListeners();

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
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.001f);
            RightSideUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.001f);
            // Wait for the animation to finish
            yield return new WaitForSeconds(0.001f);

            // Deactivate Edge UI, activate RightSide UI, and set button states
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(true);

            Phase2_UI.SetActive(true);

            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            if (CommonScript.Languagesstr == "Hindi")
            {
                string HindiText = "सही विकल्प चुनें। यदि कुछ भी करने की आवश्यकता नहीं है, तो No Action पर क्लिक करें।";
                QuestionText.GetComponent<TextMeshProUGUI>().font = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
                ConvertLang.SetLanguage(Language.Hindi);
                QuestionText.GetComponent<TextMeshProUGUI>().text = ConvertLang.Convert(HindiText);
            }
            else
            {
                // Update the question text
                QuestionText.GetComponent<TextMeshProUGUI>().text = "Choose the correct option. If nothing needs to be done, click No Action.";
            }

            SubmitButton.gameObject.transform.parent.gameObject.SetActive(true);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            mcqOptionsParent.SetActive(false);

            // Start the camera transition coroutine
            mono.StartCoroutine(cameraP2Position());
            // Wait for a short delay
            yield return new WaitForSeconds(0.001f);

            // // Animate the RightSide UI to its visible position
            // RightSideUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            // // Wait for the animation to finish
            // yield return new WaitForSeconds(0.5f);

            // Set the MCQ options parent to the hide position instantly
            mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0f);
            // Wait for a short delay
            yield return new WaitForSeconds(0.001f);

            // Activate MCQ options and animate them to their visible position
            mcqOptionsParent.SetActive(true);
            mcqOptionsParent.transform.DOMove(UI_Options_Visible_Position.transform.position, 0.5f);
            // Wait for the animation to finish
            yield return new WaitForSeconds(0.5f);





            // Activate the radio buttons parent
            //RadioButtonsParent.SetActive(true);
            RadioButtonsParent.SetActive(false);




            // Add listeners to the Back and Submit buttons
            // BackButton.onClick.AddListener(() =>
            // {
            //     // Play a click sound and start the coroutine to go to the previous phase
            //     playButtonClickSound();
            //     mono.StartCoroutine(gotoPreviousPhase());
            //     mono.StartCoroutine(hideButtons());
            // });

            SubmitButton.onClick.AddListener(() =>
            {
                // Play a click sound and start the coroutine to submit the answer
                playButtonClickSound();
                mono.StartCoroutine(gotoNextPhaseCoroutine());
                mono.StartCoroutine(hideButtons());
            });

            AllClearButton.onClick.AddListener(() =>
            {
                // Play a click sound and start the coroutine to submit the answer
                playButtonClickSound();
                mono.StartCoroutine(hideButtons());
                gotoNextScenario();
            });

            EyeViewButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                eyeViewChange();
            });

            eyeViewButton_1.onClick.AddListener(() =>
            {
                playButtonClickSound();
                eyeViewChange(0);
            });
            eyeViewButton_2.onClick.AddListener(() =>
            {
                playButtonClickSound();
                eyeViewChange(1);
            });
            eyeViewButton_3.onClick.AddListener(() =>
            {
                playButtonClickSound();
                eyeViewChange(2);
            });
            eyeViewButton_4.onClick.AddListener(() =>
            {
                playButtonClickSound();
                eyeViewChange(3);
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
                if (initVOPlayed == false)
                {
                    foreach (AudioClip c in player.VoiceOverClips)
                    {
                        if (c.name == "Scenario_4_5_Part1_Question_VO") //ScenarioDesign2Q1a
                        {
                            audioClip = c;
                        }
                    }
                    // Play the English audio clip
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    initVOPlayed = true; // Set the flag to true after playing the voice-over for the first time.
                    yield return new WaitForSeconds(waitTime);
                }
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "ScenarioDesign2Q1a") //ScenarioDesign2Q1a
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
                    if (c.name == "ScenarioDesign2Q1a_Hindi")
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
                    if (c.name == "ScenarioDesign2Q1a_Telugu")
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

            EyeViewButton.gameObject.transform.parent.gameObject.SetActive(true);

            mono.StartCoroutine(eyeviewButtonTutAnim());

            yield return new WaitForSeconds(6f);


            mono.StartCoroutine(showButtons());
            // Enable interaction for MCQ option buttons
            enableMCQOptionButtonsInteraction();

            animator.enabled = false;




            //             PlayButton.onClick.RemoveAllListeners(); // Clear previous button listeners.
            //             // Add a new listener to the play button to start the fan preview animation.
            //             PlayButton.onClick.AddListener(() =>
            //             {
            //                 playButtonClickSound(); // Play button click sound.
            //                 mono.StartCoroutine(startFanPreviewAnimation()); // Start the fan preview coroutine.
            //             });

            EyeViewButton.gameObject.transform.parent.gameObject.SetActive(true); // Make the play button visible.


            //Exit();
        }

        private IEnumerator eyeviewButtonTutAnim()
        {
            hand_Anim.transform.DOLocalMove(new Vector3(0f, 0f, 0f), 0f);
            hand_Anim.transform.DOScale(new Vector3(0f, 0f, 0f), 0f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.01f);
            hand_Anim.SetActive(true);
            hand_Anim.transform.DOScale(new Vector3(1f, 1f, 1f), 0.25f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.25f);

            yield return new WaitForSeconds(1f);

            hand_Anim.transform.DOMove(EyeViewButton.transform.position, 0.25f).SetEase(Ease.InOutSine);
            yield return new WaitForSeconds(0.25f);

            yield return new WaitForSeconds(1f);

            hand_Anim.transform.DOScale(new Vector3(0.75f, 0.75f, 0.75f), 0.1f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.1f);

            EyeViewButton.onClick.Invoke();

            hand_Anim.transform.DOScale(new Vector3(1.25f, 1.25f, 1.25f), 0.1f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.1f);

            hand_Anim.transform.DOScale(new Vector3(1f, 1f, 1f), 0.1f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.1f);

            yield return new WaitForSeconds(2f);

            hand_Anim.transform.DOScale(new Vector3(0.75f, 0.75f, 0.75f), 0.1f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.1f);

            EyeViewButton.onClick.Invoke();

            hand_Anim.transform.DOScale(new Vector3(1.25f, 1.25f, 1.25f), 0.1f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.1f);

            hand_Anim.transform.DOScale(new Vector3(1f, 1f, 1f), 0.1f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.1f);

            yield return new WaitForSeconds(0.5f);

            hand_Anim.transform.DOScale(new Vector3(0f, 0f, 0f), 0.25f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.25f);

            hand_Anim.gameObject.SetActive(false);


        }


        private IEnumerator showButtons()
        {
            float popTime = (buttonsShowHideTimer / 3f) * 2f;
            float receedTime = buttonsShowHideTimer / 3f;

            AllClearButton.gameObject.transform.DOScale(new Vector3(0.00065f, 0.00065f, 0.00065f), popTime);
            SubmitButton.gameObject.transform.DOScale(new Vector3(0.00065f, 0.00065f, 0.00065f), popTime);
            yield return new WaitForSeconds(popTime);

            AllClearButton.gameObject.transform.DOScale(new Vector3(0.0005f, 0.0005f, 0.0005f), receedTime);
            SubmitButton.gameObject.transform.DOScale(new Vector3(0.0005f, 0.0005f, 0.0005f), receedTime);
            yield return new WaitForSeconds(receedTime);

        }

        private IEnumerator hideButtons()
        {
            AllClearButton.onClick.RemoveAllListeners();
            SubmitButton.onClick.RemoveAllListeners();

            float popTime = buttonsShowHideTimer / 3f;
            float receedTime = (buttonsShowHideTimer / 3f) * 2f;

            AllClearButton.gameObject.transform.DOScale(new Vector3(0.00065f, 0.00065f, 0.00065f), popTime);
            SubmitButton.gameObject.transform.DOScale(new Vector3(0.00065f, 0.00065f, 0.00065f), popTime);
            yield return new WaitForSeconds(popTime);

            AllClearButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), receedTime);
            SubmitButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), receedTime);
            yield return new WaitForSeconds(receedTime);

        }

        private void eyeViewChange()
        {
            // Vector3 currentPosition = new Vector3((float)Math.Round(animationCamera.transform.position.x, 3), (float)Math.Round(animationCamera.transform.position.y, 3), (float)Math.Round(animationCamera.transform.position.z, 3));
            // Vector3 currentRotation = animationCamera.transform.eulerAngles;
            // Vector3 targetPosition = default;
            // Vector3 targetRotation = default;
            // float animationTime = 0.5f;
            // for (int i = 0; i < eyeViewPositionsList.Count; i++)
            // {
            //     if (currentPosition == eyeViewPositionsList[i])
            //     {
            //         if (i == eyeViewPositionsList.Count - 1)
            //         {
            //             targetPosition = eyeViewPositionsList[0];
            //             targetRotation = eyeViewRotationsList[0];
            //         }
            //         else
            //         {
            //             targetPosition = eyeViewPositionsList[i + 1];
            //             targetRotation = eyeViewRotationsList[i + 1];
            //         }
            //     }
            // }

            // if (targetPosition != default && targetRotation != default)
            // {
            //     animationCamera.transform.DOMove(targetPosition, animationTime).SetEase(Ease.InOutSine);
            //     animationCamera.transform.DORotate(targetRotation, animationTime).SetEase(Ease.InOutSine);
            // }

            if (eyeViewButton_Group_Parent.activeSelf)
            {
                eyeViewButton_Group_Parent.SetActive(false);
            }
            else
            {
                eyeViewButton_Group_Parent.SetActive(true);
            }

        }

        private void eyeViewChange(int viewNumber)
        {
            Vector3 currentPosition = new Vector3((float)Math.Round(animationCamera.transform.position.x, 3), (float)Math.Round(animationCamera.transform.position.y, 3), (float)Math.Round(animationCamera.transform.position.z, 3));
            Vector3 currentRotation = animationCamera.transform.eulerAngles;
            Vector3 targetPosition = default;
            Vector3 targetRotation = default;
            float animationTime = 0.5f;

            targetPosition = eyeViewPositionsList[viewNumber];
            targetRotation = eyeViewRotationsList[viewNumber];


            if (targetPosition != default && targetRotation != default)
            {
                animationCamera.transform.DOMove(targetPosition, animationTime).SetEase(Ease.InOutSine);
                animationCamera.transform.DORotate(targetRotation, animationTime).SetEase(Ease.InOutSine);
            }

        }

        private void eyeViewChangeReset()
        {
            Vector3 currentPosition = animationCamera.transform.position;
            Vector3 currentRotation = animationCamera.transform.eulerAngles;
            Vector3 targetPosition = default;
            Vector3 targetRotation = default;
            float animationTime = 0.5f;
            if (currentPosition != eyeViewPositionsList[0] && currentRotation != eyeViewRotationsList[0])
            {
                targetPosition = eyeViewPositionsList[0];
                targetRotation = eyeViewRotationsList[0];

                animationCamera.transform.DOMove(targetPosition, animationTime).SetEase(Ease.InOutSine);
                animationCamera.transform.DORotate(targetRotation, animationTime).SetEase(Ease.InOutSine);
            }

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

        public IEnumerator cameraP2Position()
        {
            // Find the animator component from the "Part_1" game object
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();


            //AudioClip audioClip = null;
            // Declare a variable for animation duration
            float waitAnimationTime = 0f;
            //float waitTime = 0f;

            // Set the animator boolean to trigger the animation
            animator.SetBool("Obj2_Lvl3_FanP2_Position_V2", true);

            // Iterate through all animation clips to find the duration of the specific animation
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP2_Position_V2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for the animation to complete
            yield return new WaitForSeconds(0.1f);
            // Reset the animator boolean
            animator.SetBool("Obj2_Lvl3_FanP2_Position_V2", false);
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

            EyeViewButton.gameObject.transform.parent.gameObject.SetActive(false); // Hide the play button.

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
            EyeViewButton.gameObject.transform.parent.gameObject.SetActive(true);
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
            resetMCQOptions();
            hideButtons();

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

            // Transition the player state machine to the scenario1FeedbackState
            player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level3_Scenario_5_Feedback_V2);
            //Exit();
            //player.playerStateMachine.TransitionTo(player.playerStateMachine.introductionState);
        }

        public void gotoNextPhase()
        {
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();
            animator.enabled = true;
            // Stop any playing audio
            audioLibrary_S3.stops3AudioClip();

            //dismantleMechanics.markAllSelectedParts();

            EyeViewButton.gameObject.transform.parent.gameObject.SetActive(false); // Hide the play button.
            QuestionPanel.transform.parent.gameObject.SetActive(false);

            // Check the local scale of each MCQ button to determine if it was selected and store the result
            if (mcqOptionA_Button.transform.localScale.x > 1f)
            {
                player.Scenario_5_Answer_MCQOptionA = true;
            }
            else
            {
                player.Scenario_5_Answer_MCQOptionA = false;
            }

            if (mcqOptionB_Button.transform.localScale.x > 1f)
            {
                player.Scenario_5_Answer_MCQOptionB = true;
            }
            else
            {
                player.Scenario_5_Answer_MCQOptionB = false;
            }

            if (mcqOptionC_Button.transform.localScale.x > 1f)
            {
                player.Scenario_5_Answer_MCQOptionC = true;
            }
            else
            {
                player.Scenario_5_Answer_MCQOptionC = false;
            }

            if (mcqOptionD_Button.transform.localScale.x > 1f)
            {
                player.Scenario_5_Answer_MCQOptionD = true;
            }
            else
            {
                player.Scenario_5_Answer_MCQOptionD = false;
            }

            if (mcqOptionE_Button.transform.localScale.x > 1f)
            {
                player.Scenario_5_Answer_MCQOptionE = true;
            }
            else
            {
                player.Scenario_5_Answer_MCQOptionE = false;
            }

            // Initialize the next state
            player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level3_Scenario5_Phase2_V2);
        }

        public IEnumerator gotoNextPhaseCoroutine()
        {
            Phase1_UI.SetActive(false);

            mono.StartCoroutine(hideButtons());
            eyeViewChangeReset();

            yield return new WaitForSeconds(0.5f);



            gotoNextPhase();


        }

        // Coroutine to go back to the previous phase (Phase 1)
        public IEnumerator gotoPreviousPhase()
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

            player.playerStateMachine.obj2_Level3_Scenario4_Phase1_V2.resetMCQOptions();


            // Animate MCQ options to their hidden position and then deactivate them
            mcqOptionsParent.SetActive(true);
            mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0.5f);
            // Wait for the animation to complete
            yield return new WaitForSeconds(0.5f);
            mcqOptionsParent.SetActive(false);

            // Animate the Edge UI to its hidden position
            RightSideUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // Wait for the animation to complete
            yield return new WaitForSeconds(0.5f);

            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("DismantleButtonsCanvas").SetActive(false);
            Phase1_UI.SetActive(true);
            Phase2_UI.SetActive(false);


            // Set UI and button states for the previous phase
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            // Update the question text for the previous phase
            QuestionText.GetComponent<TextMeshProUGUI>().text = "Choose the correct option. If nothing needs to be done, click No Action.";

            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            mcqOptionsParent.SetActive(false);

            // Start the camera transition back to Phase 1
            mono.StartCoroutine(cameraP2toP1());
            // Wait for a short delay
            yield return new WaitForSeconds(1f);

            // Animate the Edge UI back to its visible position
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.001f);
            // Wait for the animation to complete
            yield return new WaitForSeconds(0.001f);


            // Re-enable interaction for radio buttons
            enableRadioButtonsInteraction();
            Page2.SetActive(true);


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

            // Check the local scale of each MCQ button to determine if it was selected and store the result
            if (mcqOptionA_Button.transform.localScale.x > 1f)
            {
                player.Scenario_3_Answer_MCQOptionA = true;
            }
            else
            {
                player.Scenario_3_Answer_MCQOptionA = false;
            }

            if (mcqOptionB_Button.transform.localScale.x > 1f)
            {
                player.Scenario_3_Answer_MCQOptionB = true;
            }
            else
            {
                player.Scenario_3_Answer_MCQOptionB = false;
            }

            if (mcqOptionC_Button.transform.localScale.x > 1f)
            {
                player.Scenario_3_Answer_MCQOptionC = true;
            }
            else
            {
                player.Scenario_3_Answer_MCQOptionC = false;
            }

            if (mcqOptionD_Button.transform.localScale.x > 1f)
            {
                player.Scenario_3_Answer_MCQOptionD = true;
            }
            else
            {
                player.Scenario_3_Answer_MCQOptionD = false;
            }

            if (mcqOptionE_Button.transform.localScale.x > 1f)
            {
                player.Scenario_3_Answer_MCQOptionE = true;
            }
            else
            {
                player.Scenario_3_Answer_MCQOptionE = false;
            }

            if (mcqOptionF_Button.transform.localScale.x > 1f)
            {
                player.Scenario_3_Answer_MCQOptionF = true;
            }
            else
            {
                player.Scenario_3_Answer_MCQOptionF = false;
            }



            // Check the state of each radio button and store the result
            if (RadioButton1.isOn)
            {
                player.Scenario_3_Answer_RadioButton1 = true;
            }
            else
            {
                player.Scenario_3_Answer_RadioButton1 = false;
            }

            if (RadioButton2.isOn)
            {
                player.Scenario_3_Answer_RadioButton2 = true;
            }
            else
            {
                player.Scenario_3_Answer_RadioButton2 = false;
            }

            if (RadioButton3.isOn)
            {
                player.Scenario_3_Answer_RadioButton3 = true;
            }
            else
            {
                player.Scenario_3_Answer_RadioButton3 = false;
            }

            if (RadioButton4.isOn)
            {
                player.Scenario_3_Answer_RadioButton4 = true;
            }
            else
            {
                player.Scenario_3_Answer_RadioButton4 = false;
            }

            if (RadioButton5.isOn)
            {
                player.Scenario_3_Answer_RadioButton5 = true;
            }
            else
            {
                player.Scenario_3_Answer_RadioButton5 = false;
            }

            if (RadioButton6.isOn)
            {
                player.Scenario_3_Answer_RadioButton6 = true;
            }
            else
            {
                player.Scenario_3_Answer_RadioButton6 = false;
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

        // Click handler for MCQ option A
        public void mcqOptionA_Click()
        {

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
            // Resets the scale of MCQ option A button to its default size
            mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionA_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option A button to white
            mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);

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

            // Resets the scale of MCQ option F button to its default size
            mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionF_Button.gameObject.transform.Find("Highlighter").gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option F button to white
            mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(normalOptionsColor, 0.2f).SetEase(Ease.InOutBounce);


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
                AllClearButton.interactable = false;
            }
            else
            {
                SubmitButton.interactable = false;
                AllClearButton.interactable = true;
            }
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {


        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario5_Phase1_V2");
            eyeViewButton_Group_Parent.SetActive(false);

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


    }
}
