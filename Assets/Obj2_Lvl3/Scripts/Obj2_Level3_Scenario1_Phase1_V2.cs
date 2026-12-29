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
using NUnit.Framework.Constraints;

namespace DesignPatterns.State
{
    public class Obj2_Level3_Scenario1_Phase1_V2 : IState
    {
        // Reference to the player controller
        private Obj2_Level3_PlayerController player;
        // UI screen for the introduction
        public GameObject Intro_UIScreen;
        // Video for the introduction
        public GameObject IntroVideo;
        // Reference to the simple player controller
        public SimplePlayerController simplePlayerController;
        // Button for introduction click
        public GameObject Intro_BtnClick;
        // MonoBehaviour reference for coroutines
        MonoBehaviour mono;
        // Video player component
        private VideoPlayer videoPlayer;
        // Transition animation object
        public GameObject TransitionAnimation;
        // Intro transition object
        public GameObject Intro_Transations;
        // Reference to the FPS camera
        private Camera fpsCamera;
        // Audio library for S3
        AudioLibrary audioLibrary_S3;
        // Audio clip for the intro problem statement voiceover
        public AudioClip IntroproblemstatementVO;

        // Button references for the UI
        public Button PlayButton;
        public Button NextButton;
        public Button AllClearButton;
        public Button FanPreviewButton;
        public Button BackButton;
        public Button SubmitButton;

        // Parent object for MCQ options
        public GameObject mcqOptionsParent;
        // MCQ option buttons
        public Button mcqOptionA_Button;
        public Button mcqOptionB_Button;
        public Button mcqOptionC_Button;
        public Button mcqOptionD_Button;
        public Button mcqOptionE_Button;
        public Button mcqOptionF_Button;
        // Positions for showing and hiding UI options
        public GameObject UI_Options_Visible_Position;
        public GameObject UI_Options_Hide_Position;

        // Background UI elements
        public GameObject EdgeUI_BG;
        public GameObject RightSideUI_BG;
        // Positions for showing and hiding background UI
        public GameObject UI_BG_Visible_Position;
        public GameObject UI_BG_Hide_Position;

        // Question panel and text
        public GameObject QuestionPanel;
        public GameObject QuestionText;

        // Parent object for radio buttons
        public GameObject RadioButtonsParent;
        // Radio button toggles
        public Toggle RadioButton1;
        public Toggle RadioButton2;
        public Toggle RadioButton3;
        public Toggle RadioButton4;
        public Toggle RadioButton5;
        public Toggle RadioButton6;

        // Transition image and its positions
        public GameObject TransitionImage;
        public GameObject TransitionFullCoverPoint;
        public GameObject TransitionFullUncoverPoint;

        // Fan objects for different scenarios
        public GameObject Scenario_1_fan;
        public GameObject Scenario_2_fan;
        public GameObject Scenario_3_fan;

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

        public DismantleMechanics dismantleMechanics; // Reference to the DismantleMechanics script.

        public GameObject dismantleMechanicsButtonCanvas;

        private bool prev_isFanMarkingOn = false;

        public GameObject Phase1_UI;
        public GameObject Phase2_UI;

        private float buttonsShowHideTimer = 0.5f;


        // Constructor to initialize the state with a player controller
        public Obj2_Level3_Scenario1_Phase1_V2(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        // Method called when the state is entered
        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario1_Phase1_V2");
            // Find the SimplePlayerController in the scene
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Find the MonoBehaviour to run coroutines
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Find the AudioLibrary
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            // Create a new FindCustom instance
            FindCustom findCustom = new FindCustom();

            // Find and assign UI buttons by name
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            // NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("MarkError_Button_V2").GetComponent<Button>();

            // AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("AllClear_Button_V2").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();
            AllClearButton.interactable = true;
            NextButton.interactable = false;
            Phase1_UI = findCustom.findFirstGameObjectFromActiveScene("MCQ_UI_V2_Canvas");
            Phase2_UI = findCustom.findFirstGameObjectFromActiveScene("UI_BG_Canvas");

            // Find and assign MCQ option parents and buttons
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            // Find and assign UI position GameObjects
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            // Find and assign UI background GameObjects
            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            // if (CommonScript.Languagesstr == "Telugu")
            // {
            //     // Find and assign question panel and text game objects
            //     QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI_Telugu");

            // }
            // else
            {
                // Find and assign question panel and text game objects
                QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
                QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");
            }

            QuestionPanel.SetActive(true);

            // Set initial UI states
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            mcqOptionsParent.SetActive(false);

            // Set button parent active states
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);
            // NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            BlurScreens = findCustom.findFirstGameObjectFromActiveScene("Fan Blur Canvas");
            Page1 = findCustom.findFirstGameObjectFromActiveScene("Page_1");
            Page2 = findCustom.findFirstGameObjectFromActiveScene("Page_2");
            EyeViewButton = findCustom.findFirstGameObjectFromActiveScene("MultiViewEye_Button_V2").GetComponent<Button>();
            eyeViewButton_Group_Parent = findCustom.findFirstGameObjectFromActiveScene("EyeViewButtons_Group_Parent_V2");
            eyeViewButton_1 = findCustom.findFirstGameObjectFromActiveScene("EyeViewButton_1_V2").GetComponent<Button>();
            eyeViewButton_2 = findCustom.findFirstGameObjectFromActiveScene("EyeViewButton_2_V2").GetComponent<Button>();
            eyeViewButton_3 = findCustom.findFirstGameObjectFromActiveScene("EyeViewButton_3_V2").GetComponent<Button>();
            eyeViewButton_4 = findCustom.findFirstGameObjectFromActiveScene("EyeViewButton_4_V2").GetComponent<Button>();
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera");
            hand_Anim = findCustom.findFirstGameObjectFromActiveScene("Hand_Tut_Anim");
            eyeViewPositionsList.Clear();
            eyeViewRotationsList.Clear();
            eyeViewPositionsList.Add(new Vector3(36.691f, 2.041f, 9.171f)); // Eye View Position 1
            eyeViewRotationsList.Add(new Vector3(-45f, 0f, 0f)); // Eye View Rotation 1
            eyeViewPositionsList.Add(new Vector3(36.691f, 3.033f, 8.866f)); // Eye View Position 2
            eyeViewRotationsList.Add(new Vector3(-10f, 0f, 0f)); // Eye View Rotation 2
            eyeViewPositionsList.Add(new Vector3(36.825f, 3.46f, 9.909f)); // Eye View Position 3
            eyeViewRotationsList.Add(new Vector3(49f, -22.5f, 0f)); // Eye View Rotation 3
            eyeViewPositionsList.Add(new Vector3(36.691f, 4.22f, 9.171f)); // Eye View Position 4
            eyeViewRotationsList.Add(new Vector3(49f, 0f, 0f)); // Eye View Rotation 4
            EyeViewButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);

            findCustom.findFirstGameObjectFromActiveScene("Question_V2").SetActive(false);
            Page2.SetActive(true);
            findCustom.findFirstGameObjectFromActiveScene("DismantleButtonsCanvas").SetActive(false);
            Phase1_UI.SetActive(true);
            Phase2_UI.SetActive(false);

            // Find and assign radio button parents and toggles
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>();
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>();
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>();
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>();
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>();
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>();

            //RadioButtonsParent.SetActive(true);


            // Find and assign transition image and points
            TransitionImage = findCustom.findFirstGameObjectFromActiveScene("TransitionScreen");
            TransitionFullCoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullCover_Point");
            TransitionFullUncoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullUncover_Point");

            // Find and assign fan GameObjects
            Scenario_1_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Normal");
            Scenario_2_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Bent Crack");
            Scenario_3_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Loose Screw");
            Scenario_1_fan.SetActive(true); // Activate the first fan scenario.
            Scenario_2_fan.SetActive(false); // Deactivate other fan scenarios.
            Scenario_3_fan.SetActive(false);

            dismantleMechanicsButtonCanvas = findCustom.findFirstGameObjectFromActiveScene("DismantleButtonsCanvas");

            dismantleMechanics = GameObject.FindFirstObjectByType<DismantleMechanics>(); // Start dismantle procedure on the active fan.
            dismantleMechanics.tagSystemController.UtilityMachineObject = Scenario_1_fan;
            dismantleMechanics.tagSystemController.currentMainObject = Scenario_1_fan;
            dismantleMechanics.tagSystemController.currentSelectedPart = Scenario_1_fan;
            dismantleMechanics.StartProcedure(Scenario_1_fan);
            dismantleMechanics.DismantleButton.gameObject.SetActive(true);
            dismantleMechanicsButtonCanvas.SetActive(false);
            dismantleMechanics.DismantleButton.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            prev_isFanMarkingOn = dismantleMechanics.isPartMarkingOn;

            eyeViewButton_Group_Parent.SetActive(false);


            // Start the main state process coroutine
            mono.StartCoroutine(stateProcess());


            // Disable player movement
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Disable Android-specific controls
            simplePlayerController.AndroidArrowObj.SetActive(false);
            Debug.Log("Android Controls Off!");
#endif

        }

        // Coroutine to reveal text character by character
        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            // Clear the text first
            text.text = "";

            // Split the text into words
            String[] originalString = originalText.Split(" ");
            // Calculate reveal duration per word
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            var numCharsRevealed = 0;
            // Loop through each word and add it to the text
            while (numCharsRevealed < originalString.Length)
            {
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                ++numCharsRevealed;
                // Wait for the calculated duration before revealing the next word
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }

        }

        // Main coroutine for the state's process
        IEnumerator stateProcess()
        {
            // Get the animator component
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();
            // if (CommonScript.Languagesstr == "Telugu")
            // {
            //     QuestionPanel.transform.GetChild(0).gameObject.SetActive(false);
            //     QuestionPanel.transform.GetChild(1).gameObject.SetActive(true);
            // }
            // else
            {
                if (CommonScript.Languagesstr == "Hindi")
                {
                    // Set the question text
                    QuestionText.GetComponent<TextMeshProUGUI>().text = "आप एक से अधिक विकल्प चुन सकते हैं। यदि सब कुछ ठीक लगता है, तो \"सब क्लियर\" पर क्लिक करें।";
                }
                else
                {
                    // Set the question text
                    QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";
                }

            }


            // Variables for audio
            AudioClip audioClip = null;
            float waitTime = 0f;
            // // Check language settings to play appropriate voiceover
            // if (CommonScript.Languagesstr == "english")
            // {
            //     foreach (AudioClip c in player.VoiceOverClips)
            //     {
            //         if (c.name == "Scenario-Design1Q")
            //         {
            //             audioClip = c;
            //         }
            //     }
            //     waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            // }
            // else if (CommonScript.Languagesstr == "Hindi")
            // {
            //     audioClip = null;
            //     waitTime = 0f;
            //     foreach (AudioClip c in player.HindiVoiceOverClips)
            //     {
            //         if (c.name == "Scenario-Design1Q_Hindi")
            //         {
            //             audioClip = c;
            //         }
            //     }
            //     waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //     //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);

            // }
            // else if (CommonScript.Languagesstr == "Telugu")
            // {
            //     foreach (AudioClip c in player.TeluguVoiceOverClips)
            //     {
            //         if (c.name == "Scenario-Design1Q_Telugu")
            //         {
            //             audioClip = c;
            //         }
            //     }
            //     waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            // }


            // Set up animation variables
            audioClip = null;
            float waitAnimationTime = 0f;


            // Trigger the camera animation
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition_V2", true);

            // Find the length of the animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewCameraPosition_V2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for the animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset the animation boolean
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition_V2", false);

            // Activate UI elements
            //RadioButtonsParent.SetActive(true);
            NextButton.gameObject.transform.parent.gameObject.SetActive(true);

            // Clear all previous listeners from buttons
            FanPreviewButton.onClick.RemoveAllListeners();
            NextButton.onClick.RemoveAllListeners();
            AllClearButton.onClick.RemoveAllListeners();
            EyeViewButton.onClick.RemoveAllListeners();
            eyeViewButton_1.onClick.RemoveAllListeners();
            eyeViewButton_2.onClick.RemoveAllListeners();
            eyeViewButton_3.onClick.RemoveAllListeners();
            eyeViewButton_4.onClick.RemoveAllListeners();

            // Clear listeners from radio buttons
            RadioButton1.onValueChanged.RemoveAllListeners();
            RadioButton2.onValueChanged.RemoveAllListeners();
            RadioButton3.onValueChanged.RemoveAllListeners();
            RadioButton4.onValueChanged.RemoveAllListeners();
            RadioButton5.onValueChanged.RemoveAllListeners();
            RadioButton6.onValueChanged.RemoveAllListeners();


            // Add new listeners to buttons
            FanPreviewButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                mono.StartCoroutine(startFanPreviewAnimation());
            });

            NextButton.onClick.AddListener(() =>
            {
                mono.StartCoroutine(gotoNextPhaseCoroutine());
                playButtonClickSound();
                //player.playerStateMachine.Initialize(player.playerStateMachine.scenario1Phase2State);
                //Exit();
            });

            AllClearButton.onClick.AddListener(() =>
            {
                mono.StartCoroutine(gotoNextScenario());
                playButtonClickSound();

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

            // Add listeners to radio buttons to play sound on click
            RadioButton1.onValueChanged.AddListener((value) =>
            {
                playButtonClickSound();
            });

            RadioButton2.onValueChanged.AddListener((value) =>
            {
                playButtonClickSound();
            });

            RadioButton3.onValueChanged.AddListener((value) =>
            {
                playButtonClickSound();
            });

            RadioButton4.onValueChanged.AddListener((value) =>
            {
                playButtonClickSound();
            });

            RadioButton5.onValueChanged.AddListener((value) =>
            {
                playButtonClickSound();
            });

            RadioButton6.onValueChanged.AddListener((value) =>
            {
                playButtonClickSound();
            });

            yield return new WaitForSeconds(waitTime);

            // Enable interaction for radio buttons
            enableRadioButtonsInteraction();


            dismantleMechanics.isPartMarkingOn = true;
            prev_isFanMarkingOn = dismantleMechanics.isPartMarkingOn;
            Page1.SetActive(false);
            Page2.SetActive(true);

            animator.enabled = false;

            mono.StartCoroutine(showButtons());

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
            float popTime = buttonsShowHideTimer;//(buttonsShowHideTimer / 3f) * 2f;
            float receedTime = buttonsShowHideTimer / 3f;

            dismantleMechanicsButtonCanvas.SetActive(true);

            EyeViewButton.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), popTime).SetEase(Ease.InOutBounce);

            yield return new WaitForSeconds(popTime);

            mono.StartCoroutine(eyeviewButtonTutAnim());

            yield return new WaitForSeconds(6f);

            AllClearButton.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), popTime).SetEase(Ease.InOutBounce);
            NextButton.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), popTime).SetEase(Ease.InOutBounce);
            dismantleMechanics.DismantleButton.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), popTime).SetEase(Ease.InOutBounce);

            yield return new WaitForSeconds(popTime);

            // AllClearButton.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), receedTime);
            // NextButton.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), receedTime);
            // yield return new WaitForSeconds(receedTime);

        }

        private IEnumerator hideButtons()
        {
            NextButton.onClick.RemoveAllListeners();
            AllClearButton.onClick.RemoveAllListeners();

            float popTime = buttonsShowHideTimer / 3f;
            float receedTime = buttonsShowHideTimer;//(buttonsShowHideTimer / 3f) * 2f;

            // AllClearButton.gameObject.transform.DOScale(new Vector3(0.00065f, 0.00065f, 0.00065f), popTime);
            // NextButton.gameObject.transform.DOScale(new Vector3(0.00065f, 0.00065f, 0.00065f), popTime);
            // yield return new WaitForSeconds(popTime);

            AllClearButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), receedTime).SetEase(Ease.InOutBounce);
            NextButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), receedTime).SetEase(Ease.InOutBounce);
            dismantleMechanics.DismantleButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), receedTime).SetEase(Ease.InOutBounce);
            EyeViewButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), receedTime).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(receedTime);

            dismantleMechanicsButtonCanvas.SetActive(false);

        }

        private void updatePageUIWithDismantleState()
        {
            if (prev_isFanMarkingOn != dismantleMechanics.isPartMarkingOn)
            {
                prev_isFanMarkingOn = dismantleMechanics.isPartMarkingOn;
                if (dismantleMechanics.isPartMarkingOn == true)
                {
                    showPageUI();
                }
                else
                {
                    hidePageUI();
                }
            }
        }

        private void hidePageUI()
        {
            AllClearButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), buttonsShowHideTimer / 2f).SetEase(Ease.InOutBounce);
            NextButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), buttonsShowHideTimer / 2f).SetEase(Ease.InOutBounce);
            EyeViewButton.gameObject.transform.DOScale(new Vector3(0f, 0f, 0f), buttonsShowHideTimer / 2f).SetEase(Ease.InOutBounce);
        }

        private void showPageUI()
        {
            AllClearButton.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), buttonsShowHideTimer / 2f).SetEase(Ease.InOutBounce);
            NextButton.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), buttonsShowHideTimer / 2f).SetEase(Ease.InOutBounce);
            EyeViewButton.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), buttonsShowHideTimer / 2f).SetEase(Ease.InOutBounce);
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

        // Coroutine to handle the fan preview animation
        IEnumerator startFanPreviewAnimation()
        {

            // Variables for audio
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Check language settings to play appropriate voiceover
            if (CommonScript.Languagesstr == "english")
            {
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
            else if (CommonScript.Languagesstr == "Telugu")
            {
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Scenario_Question_Fan_Animation_VO")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            // Get the animator component
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();

            // Deactivate radio buttons
            RadioButtonsParent.SetActive(false);

            // Animate button scale to hide it
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.5f);
            // Deactivate the button GameObject
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Animate UI background to hide it
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f);

            // Set up animation variables
            audioClip = null;
            float waitAnimationTime = 0f;
            waitTime = 0f;

            // Trigger fan preview animation
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", true);

            // Find the length of the animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP1toPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset animation boolean
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", false);


            // Deactivate UI backgrounds
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);


            // Set up second animation variables
            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Trigger fan preview loop animation
            animator.SetBool("Obj2_Lvl3_FanPreview", true);

            // Find the length of the animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset animation boolean
            animator.SetBool("Obj2_Lvl3_FanPreview", false);




            // Set up third animation variables
            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Trigger transition back from preview
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", true);

            // Find the length of the animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewToP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset animation boolean
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", false);

            // Reactivate UI backgrounds and animate them into view
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f);

            // Reactivate radio buttons
            RadioButtonsParent.SetActive(true);


            // Clear old listener and add a new one for the fan preview button
            FanPreviewButton.onClick.RemoveAllListeners();

            // Reactivate fan preview button and animate it into view
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.5f);

            FanPreviewButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                mono.StartCoroutine(startFanPreviewAnimation());
            });


            // Ensure radio buttons are active
            RadioButtonsParent.SetActive(true);
        }

        // Method to transition to the next phase
        public void gotoNextPhase()
        {
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();
            animator.enabled = true;
            // Stop any playing audio
            audioLibrary_S3.stops3AudioClip();

            //dismantleMechanics.markAllSelectedParts();

            Exit();

            // Initialize the next state
            player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level3_Scenario1_Phase2_V2);
        }

        public IEnumerator gotoNextPhaseCoroutine()
        {
            dismantleMechanics.isPartMarkingOn = false;

            Phase1_UI.SetActive(false);

            mono.StartCoroutine(hideButtons());

            dismantleMechanics.ResetSelectedPartPosition();
            dismantleMechanics.ResetSelectedPartRotation();
            dismantleMechanics.DismantleZoomReset();

            eyeViewChangeReset();
            yield return new WaitForSeconds(0.5f);

            dismantleMechanicsButtonCanvas.SetActive(false);

            TagHolder ApplianceTagHolder = dismantleMechanics.tagSystemController.UtilityMachineObject.gameObject.GetComponent<TagHolder>();

            while (ApplianceTagHolder.isDismantled == true)
            {
                if (dismantleMechanics.AssembleButton.interactable == true &&
                dismantleMechanics.AssembleButton.gameObject.activeInHierarchy == true)
                {
                    dismantleMechanics.AssembleButton.onClick.Invoke();
                }
                yield return null;
            }
            //yield return new WaitForSeconds(1f);
            while (dismantleMechanics.isApplianceIsolated == true)
            {
                yield return null;
            }
            gotoNextPhase();
        }

        // Coroutine to transition to the next scenario
        public IEnumerator gotoNextScenario()
        {
            dismantleMechanics.isPartMarkingOn = false;

            Phase1_UI.SetActive(false);
            Phase2_UI.SetActive(false);

            mono.StartCoroutine(hideButtons());

            dismantleMechanics.ResetSelectedPartPosition();
            dismantleMechanics.ResetSelectedPartRotation();
            dismantleMechanics.DismantleZoomReset();

            eyeViewChangeReset();
            yield return new WaitForSeconds(0.5f);

            dismantleMechanicsButtonCanvas.SetActive(false);

            TagHolder ApplianceTagHolder = dismantleMechanics.tagSystemController.UtilityMachineObject.gameObject.GetComponent<TagHolder>();

            while (ApplianceTagHolder.isDismantled == true)
            {
                if (dismantleMechanics.AssembleButton.interactable == true &&
                dismantleMechanics.AssembleButton.gameObject.activeInHierarchy == true)
                {
                    dismantleMechanics.AssembleButton.onClick.Invoke();
                }
                yield return null;
            }
            //yield return new WaitForSeconds(1f);
            while (dismantleMechanics.isApplianceIsolated == true)
            {
                yield return null;
            }


            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();
            animator.enabled = true;

            //Debug.Log("Exiting Obj2_Level3_Scenario1_Phase1-1");
            // Stop any playing audio
            audioLibrary_S3.stops3AudioClip();
            //Debug.Log("Exiting Obj2_Level3_Scenario1_Phase1-2");

            // Reset player's answers for the current scenario
            player.Scenario_1_Answer_MCQOptionA = false;
            player.Scenario_1_Answer_MCQOptionB = false;
            player.Scenario_1_Answer_MCQOptionC = false;
            player.Scenario_1_Answer_MCQOptionD = false;
            player.Scenario_1_Answer_MCQOptionE = false;
            player.Scenario_1_Answer_MCQOptionF = false;

            player.Scenario_1_Answer_RadioButton1 = false;
            player.Scenario_1_Answer_RadioButton2 = false;
            player.Scenario_1_Answer_RadioButton3 = false;
            player.Scenario_1_Answer_RadioButton4 = false;
            player.Scenario_1_Answer_RadioButton5 = false;
            player.Scenario_1_Answer_RadioButton6 = false;





            // animation for next scenario transition

            // Remove all listeners from buttons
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

            // Disable radio button interaction
            mono.StartCoroutine(disableRadioButtonsInteraction());

            //Debug.Log("Exiting Obj2_Level3_Scenario1_Phase1-3");

            // The following code is commented out and seems to be for a different transition
            // It's not currently being used.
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


            Debug.Log("Exiting Obj2_Level3_Scenario1_Phase1_V2");

            // Remove all listeners from buttons again
            FanPreviewButton.onClick.RemoveAllListeners();
            NextButton.onClick.RemoveAllListeners();
            AllClearButton.onClick.RemoveAllListeners();


            // Initialize the next state, which is a feedback state
            player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level3_Scenario_1_Feedback_V2);

            yield return null;

        }

        // public IEnumerator gotoNextScenarioCoroutine()
        // {
        //     Phase1_UI.SetActive(false);

        //     TagHolder ApplianceTagHolder = dismantleMechanics.tagSystemController.UtilityMachineObject.gameObject.GetComponent<TagHolder>();

        //     while(ApplianceTagHolder.isDismantled == true)
        //     {
        //         if(dismantleMechanics.AssembleButton.interactable == true &&
        //         dismantleMechanics.AssembleButton.gameObject.activeInHierarchy == true)
        //         {
        //             dismantleMechanics.AssembleButton.onClick.Invoke();
        //         }
        //         yield return null;
        //     }
        //     yield return new WaitForSeconds(1f);
        //     gotoNextScenario();
        // }

        // Method to enable interaction for all radio buttons
        public void enableRadioButtonsInteraction()
        {
            RadioButton1.interactable = true;
            RadioButton2.interactable = true;
            RadioButton3.interactable = true;
            RadioButton4.interactable = true;
            RadioButton5.interactable = true;
            RadioButton6.interactable = true;
        }

        // Coroutine to disable interaction for all radio buttons
        public IEnumerator disableRadioButtonsInteraction()
        {
            RadioButton1.interactable = false;
            RadioButton2.interactable = false;
            RadioButton3.interactable = false;
            RadioButton4.interactable = false;
            RadioButton5.interactable = false;
            RadioButton6.interactable = false;

            yield return null;
        }

        // Method to reset all radio button toggles to off
        public void resetRadioButtons()
        {
            RadioButton1.isOn = false;
            RadioButton2.isOn = false;
            RadioButton3.isOn = false;
            RadioButton4.isOn = false;
            RadioButton5.isOn = false;
            RadioButton6.isOn = false;
        }

        // Method to reset the appearance of MCQ option buttons
        public void resetMCQOptions()
        {

            // Animate scale and color back to their original state
            mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
        }

        // Coroutine to handle a camera transition
        public IEnumerator cameraP2toP1()
        {
            // Get the animator component
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();


            // Variables for audio and animation time
            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Trigger the animation
            animator.SetBool("Obj2_Lvl3_FanP2toP1_V2", true);

            // Find the length of the animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP2toP1_V2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset the animation boolean
            animator.SetBool("Obj2_Lvl3_FanP2toP1_V2", false);
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            // Check if any radio button is toggled on
            // if (RadioButton1.isOn || RadioButton2.isOn || RadioButton3.isOn || RadioButton4.isOn ||
            //     RadioButton5.isOn || RadioButton6.isOn)
            // {
            //     // If a radio button is on, enable the Next button and disable the All Clear button
            //     if (NextButton.interactable == false)
            //     {
            //         NextButton.interactable = true;
            //     }
            //     if (AllClearButton.interactable == true)
            //     {
            //         AllClearButton.interactable = false;
            //     }

            // }
            // else
            // {
            //     // If no radio buttons are on, disable the Next button and enable the All Clear button
            //     if (NextButton.interactable == true)
            //     {
            //         NextButton.interactable = false;
            //     }
            //     if (AllClearButton.interactable == false)
            //     {
            //         AllClearButton.interactable = true;
            //     }

            // }

            CheckForMarkedParts();

            updatePageUIWithDismantleState();




        }

        public void CheckForMarkedParts()
        {

            if (dismantleMechanics.MarkedPartsNames.Count > 0)
            {
                if (NextButton.interactable == false)
                {
                    NextButton.interactable = true;
                }
                if (AllClearButton.interactable == true)
                {
                    AllClearButton.interactable = false;
                }
            }
            else
            {
                if (NextButton.interactable == true)
                {
                    NextButton.interactable = false;
                }
                if (AllClearButton.interactable == false)
                {
                    AllClearButton.interactable = true;
                }
            }
        }

        // Method called when the state is exited
        public void Exit()
        {
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("Question_V2").SetActive(false);
            dismantleMechanics.isPartMarkingOn = false;
            Page2.SetActive(false);
            eyeViewButton_Group_Parent.SetActive(false);

            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario1_Phase1_V2");

            //player.playerStateMachine.Initialize(player.playerStateMachine.scenario1Phase2State);

        }

        // Method to play the button click sound
        public void playButtonClickSound()
        {
            // Start the coroutine to play the sound
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        // Coroutine to play the button click sound asynchronously
        IEnumerator playButtonClickSoundAsync()
        {
            // Check if the sound clip is assigned
            if (player.ButtonClickSound != null)
            {
                // Play the sound once
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound);
                // Wait for the sound to finish
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                // Log a warning if the sound is not assigned
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }


    }
}