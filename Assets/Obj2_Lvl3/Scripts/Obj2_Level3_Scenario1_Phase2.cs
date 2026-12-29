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


namespace DesignPatterns.State
{
    public class Obj2_Level3_Scenario1_Phase2 : IState
    {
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

        // Constructor to initialize the state with a player reference
        public Obj2_Level3_Scenario1_Phase2(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario1_Phase2");
            // Find the SimplePlayerController in the scene, including inactive objects
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Find the Obj2_Level3_PlayerController in the scene, including inactive objects, and cast to MonoBehaviour
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Find the AudioLibrary in the scene
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            // Instantiate a custom finder object
            FindCustom findCustom = new FindCustom();

            // Find and assign all button components from the active scene
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();

            // Find and assign parent game objects for UI
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            // Find and assign all MCQ option button components
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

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

            // Set initial state of UI backgrounds and move the EdgeUI_BG to its visible position
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            // Hide the MCQ options parent
            mcqOptionsParent.SetActive(false);

            // Hide all scenario buttons
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Find and assign radio button parent and toggle components
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>();
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>();
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>();
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>();
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>();
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>();

            // Activate the radio buttons parent
            RadioButtonsParent.SetActive(true);


            // Find and assign transition image and its positions
            TransitionImage = findCustom.findFirstGameObjectFromActiveScene("TransitionScreen");
            TransitionFullCoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullCover_Point");
            TransitionFullUncoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullUncover_Point");

            // Find and assign fan game objects for different scenarios
            Scenario_1_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Normal");
            Scenario_2_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Bent Crack");

            // Start the main coroutine for state process
            mono.StartCoroutine(stateProcess());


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
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // Wait for the animation to finish
            yield return new WaitForSeconds(0.5f);

            // Deactivate Edge UI, activate RightSide UI, and set button states
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(true);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Update the question text
            QuestionText.GetComponent<TextMeshProUGUI>().text = "Select the appropriate solutions to fix the issue. You may choose more than one if needed.";
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(true);
            BackButton.gameObject.transform.parent.gameObject.SetActive(true);
            mcqOptionsParent.SetActive(false);

            // Start the camera transition coroutine
            mono.StartCoroutine(cameraP1toP2());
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
            mcqOptionsParent.SetActive(true);
            mcqOptionsParent.transform.DOMove(UI_Options_Visible_Position.transform.position, 0.5f);
            // Wait for the animation to finish
            yield return new WaitForSeconds(0.5f);





            // Activate the radio buttons parent
            RadioButtonsParent.SetActive(true);




            // Add listeners to the Back and Submit buttons
            BackButton.onClick.AddListener(() =>
            {
                // Play a click sound and start the coroutine to go to the previous phase
                playButtonClickSound();
                mono.StartCoroutine(gotoPreviousPhase());
            });

            SubmitButton.onClick.AddListener(() =>
            {
                // Play a click sound and start the coroutine to submit the answer
                playButtonClickSound();
                mono.StartCoroutine(submit());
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

            // Enable interaction for MCQ option buttons
            enableMCQOptionButtonsInteraction();


            // Declare variables for audio clip and wait time
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Check the current language and load the appropriate audio clip
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Scenario_Question_MCQSelection_VO")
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
                    if (c.name == "Select the appropriate solution to fix the issue. You may choose more than one if needed.")
                    {
                        audioClip = c;
                    }
                }
                // Play the Hindi audio clip
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
                // Wait for the audio to finish
                yield return new WaitForSeconds(waitTime);
            }




            //Exit();
        }



        // Coroutine to animate the camera from Phase 1 to Phase 2
        public IEnumerator cameraP1toP2()
        {
            // Find the animator component from the "Part_1" game object
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            //AudioClip audioClip = null;
            // Declare a variable for animation duration
            float waitAnimationTime = 0f;
            //float waitTime = 0f;

            // Set the animator boolean to trigger the animation
            animator.SetBool("Obj2_Lvl3_FanP1toP2", true);

            // Iterate through all animation clips to find the duration of the specific animation
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP1toP2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for the animation to complete
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset the animator boolean
            animator.SetBool("Obj2_Lvl3_FanP1toP2", false);
        }

        // Coroutine to animate the camera from Phase 2 to Phase 1
        public IEnumerator cameraP2toP1()
        {
            // Find the animator component from the "Part_1" game object
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            //AudioClip audioClip = null;
            // Declare a variable for animation duration
            float waitAnimationTime = 0f;
            //float waitTime = 0f;

            // Set the animator boolean to trigger the animation
            animator.SetBool("Obj2_Lvl3_FanP2toP1", true);

            // Iterate through all animation clips to find the duration of the specific animation
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP2toP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for the animation to complete
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset the animator boolean
            animator.SetBool("Obj2_Lvl3_FanP2toP1", false);
        }

        // Method to transition to the next scenario
        public void gotoNextScenario()
        {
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
            player.playerStateMachine.Initialize(player.playerStateMachine.scenario1FeedbackState);
            //Exit();
            //player.playerStateMachine.TransitionTo(player.playerStateMachine.introductionState);
        }

        // Coroutine to go back to the previous phase (Phase 1)
        public IEnumerator gotoPreviousPhase()
        {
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


            // Animate MCQ options to their hidden position and then deactivate them
            mcqOptionsParent.SetActive(true);
            mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0.5f);
            // Wait for the animation to complete
            yield return new WaitForSeconds(0.5f);
            mcqOptionsParent.SetActive(false);

            // Animate the Edge UI to its hidden position
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // Wait for the animation to complete
            yield return new WaitForSeconds(0.5f);

            // Set UI and button states for the previous phase
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            // Update the question text for the previous phase
            QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            mcqOptionsParent.SetActive(false);

            // Start the camera transition back to Phase 1
            mono.StartCoroutine(cameraP2toP1());
            // Wait for a short delay
            yield return new WaitForSeconds(0.5f);

            // Animate the Edge UI back to its visible position
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            // Wait for the animation to complete
            yield return new WaitForSeconds(0.5f);


            // Re-enable interaction for radio buttons
            enableRadioButtonsInteraction();


            // Transition the player state machine to the scenario1Phase1State
            player.playerStateMachine.TransitionTo(player.playerStateMachine.scenario1Phase1State);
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
                player.Scenario_1_Answer_MCQOptionA = true;
            }
            else
            {
                player.Scenario_1_Answer_MCQOptionA = false;
            }

            if (mcqOptionB_Button.transform.localScale.x > 1f)
            {
                player.Scenario_1_Answer_MCQOptionB = true;
            }
            else
            {
                player.Scenario_1_Answer_MCQOptionB = false;
            }

            if (mcqOptionC_Button.transform.localScale.x > 1f)
            {
                player.Scenario_1_Answer_MCQOptionC = true;
            }
            else
            {
                player.Scenario_1_Answer_MCQOptionC = false;
            }

            if (mcqOptionD_Button.transform.localScale.x > 1f)
            {
                player.Scenario_1_Answer_MCQOptionD = true;
            }
            else
            {
                player.Scenario_1_Answer_MCQOptionD = false;
            }

            if (mcqOptionE_Button.transform.localScale.x > 1f)
            {
                player.Scenario_1_Answer_MCQOptionE = true;
            }
            else
            {
                player.Scenario_1_Answer_MCQOptionE = false;
            }

            if (mcqOptionF_Button.transform.localScale.x > 1f)
            {
                player.Scenario_1_Answer_MCQOptionF = true;
            }
            else
            {
                player.Scenario_1_Answer_MCQOptionF = false;
            }



            // Check the state of each radio button and store the result
            if (RadioButton1.isOn)
            {
                player.Scenario_1_Answer_RadioButton1 = true;
            }
            else
            {
                player.Scenario_1_Answer_RadioButton1 = false;
            }

            if (RadioButton2.isOn)
            {
                player.Scenario_1_Answer_RadioButton2 = true;
            }
            else
            {
                player.Scenario_1_Answer_RadioButton2 = false;
            }

            if (RadioButton3.isOn)
            {
                player.Scenario_1_Answer_RadioButton3 = true;
            }
            else
            {
                player.Scenario_1_Answer_RadioButton3 = false;
            }

            if (RadioButton4.isOn)
            {
                player.Scenario_1_Answer_RadioButton4 = true;
            }
            else
            {
                player.Scenario_1_Answer_RadioButton4 = false;
            }

            if (RadioButton5.isOn)
            {
                player.Scenario_1_Answer_RadioButton5 = true;
            }
            else
            {
                player.Scenario_1_Answer_RadioButton5 = false;
            }

            if (RadioButton6.isOn)
            {
                player.Scenario_1_Answer_RadioButton6 = true;
            }
            else
            {
                player.Scenario_1_Answer_RadioButton6 = false;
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
            // Disable the button to prevent multiple clicks
            mcqOptionA_Button.interactable = false;

            // Check the current scale to determine if it should be scaled up or down
            if (mcqOptionA_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scale up the button and change its color with a bounce effect
                mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enable the button
            mcqOptionA_Button.interactable = true;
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
                mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enable the button
            mcqOptionB_Button.interactable = true;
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
                mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enable the button
            mcqOptionC_Button.interactable = true;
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
                mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enable the button
            mcqOptionD_Button.interactable = true;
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
                mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enable the button
            mcqOptionE_Button.interactable = true;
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
                mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scale down the button and change its color back to normal
                mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enable the button
            mcqOptionF_Button.interactable = true;
        }


        public void resetMCQOptions()
        {
            // Resets the scale of MCQ option A button to its default size
            mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option A button to white
            mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option B button to its default size
            mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option B button to white
            mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option C button to its default size
            mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option C button to white
            mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option D button to its default size
            mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option D button to white
            mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option E button to its default size
            mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option E button to white
            mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            // Resets the scale of MCQ option F button to its default size
            mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Resets the color of MCQ option F button to white
            mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {


        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario1_Phase2");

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

        private GameObject FindFirstGameObject(string name)
        {
            // Finds all Transform components in the scene, including inactive ones
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            // Iterates through each Transform to find a game object with a matching name
            foreach (Transform t in transforms)
            {
                // If a match is found, returns the game object
                if (t.name == name)
                {
                    return t.gameObject;
                }
            }

            // Returns null if no game object with the name is found
            return null;
        }
    }
}
