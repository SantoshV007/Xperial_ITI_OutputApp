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
    public class Obj2_Level3_Scenario2_Phase2 : IState
    {
        // Reference to the player controller.
        private Obj2_Level3_PlayerController player;
        // The main UI screen for the intro.
        public GameObject Intro_UIScreen;
        // The video object for the intro.
        public GameObject IntroVideo;
        // Reference to the simple player controller script.
        public SimplePlayerController simplePlayerController;
        //public AudioSource audioSource;
        // Button click sound effect for the intro.
        public GameObject Intro_BtnClick;
        // A MonoBehaviour reference to start coroutines.
        MonoBehaviour mono;
        // Reference to the VideoPlayer component.
        private VideoPlayer videoPlayer;
        // The transition animation game object.
        public GameObject TransitionAnimation;
        // The intro transition game object.
        public GameObject Intro_Transations;
        //Leve1TemplateData TemplateData;
        // Reference to the main camera.
        private Camera fpsCamera;
        // Audio library for sound effects.
        AudioLibrary audioLibrary_S3;
        // Audio clip for the intro problem statement.
        public AudioClip IntroproblemstatementVO;

        // Button to play the scenario.
        public Button PlayButton;
        // Button to go to the next part of the scenario.
        public Button NextButton;
        // Button to indicate everything is clear.
        public Button AllClearButton;
        // Button to preview the fan animation.
        public Button FanPreviewButton;
        // Button to go back to the previous phase.
        public Button BackButton;
        // Button to submit the selected answers.
        public Button SubmitButton;

        // Parent GameObject for the MCQ options.
        public GameObject mcqOptionsParent;
        // Button for MCQ option A.
        public Button mcqOptionA_Button;
        // Button for MCQ option B.
        public Button mcqOptionB_Button;
        // Button for MCQ option C.
        public Button mcqOptionC_Button;
        // Button for MCQ option D.
        public Button mcqOptionD_Button;
        // Button for MCQ option E.
        public Button mcqOptionE_Button;
        // Button for MCQ option F.
        public Button mcqOptionF_Button;
        // Position where the UI options are visible.
        public GameObject UI_Options_Visible_Position;
        // Position where the UI options are hidden.
        public GameObject UI_Options_Hide_Position;

        // Background UI for the edge of the screen.
        public GameObject EdgeUI_BG;
        // Background UI for the right side of the screen.
        public GameObject RightSideUI_BG;
        // Position where the background UI is visible.
        public GameObject UI_BG_Visible_Position;
        // Position where the background UI is hidden.
        public GameObject UI_BG_Hide_Position;

        // Panel for the question text.
        public GameObject QuestionPanel;
        // Text component for the question.
        public GameObject QuestionText;

        // Parent GameObject for the radio buttons.
        public GameObject RadioButtonsParent;
        // Toggle for Radio Button 1.
        public Toggle RadioButton1;
        // Toggle for Radio Button 2.
        public Toggle RadioButton2;
        // Toggle for Radio Button 3.
        public Toggle RadioButton3;
        // Toggle for Radio Button 4.
        public Toggle RadioButton4;
        // Toggle for Radio Button 5.
        public Toggle RadioButton5;
        // Toggle for Radio Button 6.
        public Toggle RadioButton6;

        // Image for the transition screen.
        public GameObject TransitionImage;
        // Position to fully cover the screen with the transition image.
        public GameObject TransitionFullCoverPoint;
        // Position to fully uncover the screen with the transition image.
        public GameObject TransitionFullUncoverPoint;

        // pass in any parameters you need in the constructors
        public Obj2_Level3_Scenario2_Phase2(Obj2_Level3_PlayerController player)
        {
            // Assign the player controller reference.
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario2_Phase2");
            // Find the simple player controller in the scene.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Find the Obj2_Level3_PlayerController MonoBehaviour to start coroutines.
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Find the AudioLibrary.
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            // Create an instance of the custom find class.
            FindCustom findCustom = new FindCustom();

            // Find and assign all the UI buttons.
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();

            // Find and assign the MCQ UI elements.
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            // Find and assign the UI positions.
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            // Find and assign the background UI elements.
            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            // Find and assign the question UI elements.
            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");

            // Set the initial active state and position of the UI backgrounds.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            // Hide the MCQ options initially.
            mcqOptionsParent.SetActive(false);

            // Hide all scenario buttons initially.
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Find and assign the radio button UI elements.
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>();
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>();
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>();
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>();
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>();
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>();

            // Set radio buttons to active.
            RadioButtonsParent.SetActive(true);


            // Find and assign transition screen elements.
            TransitionImage = findCustom.findFirstGameObjectFromActiveScene("TransitionScreen");
            TransitionFullCoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullCover_Point");
            TransitionFullUncoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullUncover_Point");

            // Start the main state process coroutine.
            mono.StartCoroutine(stateProcess());


            // Disable the simple player controller to prevent movement.
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
// Preprocessor directive for Android platform.
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Hide Android-specific UI controls.
            simplePlayerController.AndroidArrowObj.SetActive(false);
            Debug.Log("Android Controls Off!");
#endif

        }

        // Coroutine to reveal text word by word.
        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            // Clear the text initially.
            text.text = "";

            // Split the original string into an array of words.
            String[] originalString = originalText.Split(" ");
            // Calculate the delay between each word.
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            // Initialize a counter for revealed words.
            var numCharsRevealed = 0;
            // Loop until all words are revealed.
            while (numCharsRevealed < originalString.Length)
            {
                // Append the next word to the text.
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                // Increment the counter.
                ++numCharsRevealed;
                // Wait for the calculated delay.
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }
            
        }

        // Main coroutine for the state's process flow.
        IEnumerator stateProcess()
        {
            // Remove all listeners from all buttons to prevent duplicate calls.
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

            // Disable interaction for radio buttons and MCQ options.
            disableRadioButtonsInteraction();
            disableMCQOptionButtonsInteraction();

            // Animate the Edge UI background to hide position.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // Wait for the animation to complete.
            yield return new WaitForSeconds(0.5f);

            // Switch the active state of the background UIs.
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(true);
            // Hide specific buttons.
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Update the question text.
            QuestionText.GetComponent<TextMeshProUGUI>().text = "Select the appropriate solutions to fix the issue. You may choose more than one if needed.";
            // Show the submit and back buttons.
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(true);
            BackButton.gameObject.transform.parent.gameObject.SetActive(true);
            // Hide MCQ options.
            mcqOptionsParent.SetActive(false);

            // Start the camera animation from P1 to P2.
            mono.StartCoroutine(cameraP1toP2());
            // Wait for a short duration.
            yield return new WaitForSeconds(0.5f);

            // Animate the RightSide UI background to a visible position.
            RightSideUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            // Wait for the animation to complete.
            yield return new WaitForSeconds(0.5f);

            // Set the initial position of the MCQ options to the hide position.
            mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0f);
            // Wait for a short duration.
            yield return new WaitForSeconds(0.1f);

            // Activate the MCQ options parent and animate it to a visible position.
            mcqOptionsParent.SetActive(true);
            mcqOptionsParent.transform.DOMove(UI_Options_Visible_Position.transform.position, 0.5f);
            // Wait for the animation to complete.
            yield return new WaitForSeconds(0.5f);





            // Activate the radio buttons parent.
            RadioButtonsParent.SetActive(true);




            // Add listeners to the buttons for their click actions.
            BackButton.onClick.AddListener(() =>
            {
                // Play a sound and start the coroutine to go to the previous phase.
                playButtonClickSound();
                mono.StartCoroutine(gotoPreviousPhase());
            });

            SubmitButton.onClick.AddListener(() =>
            {
                // Play a sound and start the coroutine to submit answers.
                playButtonClickSound();
                mono.StartCoroutine(submit());
            });


            mcqOptionA_Button.onClick.AddListener(() =>
            {
                // Play a sound and call the click function for option A.
                playButtonClickSound();
                mcqOptionA_Click();
            });
            mcqOptionB_Button.onClick.AddListener(() =>
            {
                // Play a sound and call the click function for option B.
                playButtonClickSound();
                mcqOptionB_Click();
            });
            mcqOptionC_Button.onClick.AddListener(() =>
            {
                // Play a sound and call the click function for option C.
                playButtonClickSound();
                mcqOptionC_Click();
            });
            mcqOptionD_Button.onClick.AddListener(() =>
            {
                // Play a sound and call the click function for option D.
                playButtonClickSound();
                mcqOptionD_Click();
            });
            mcqOptionE_Button.onClick.AddListener(() =>
            {
                // Play a sound and call the click function for option E.
                playButtonClickSound();
                mcqOptionE_Click();
            });
            mcqOptionF_Button.onClick.AddListener(() =>
            {
                // Play a sound and call the click function for option F.
                playButtonClickSound();
                mcqOptionF_Click();
            });

            // Enable interaction for the MCQ option buttons.
            enableMCQOptionButtonsInteraction();


            // Initialize audio clips and wait times.
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Check the current language setting.
            if (CommonScript.Languagesstr == "english")
            {
                // Find the English audio clip.
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Scenario_Question_MCQSelection_VO")
                    {
                        audioClip = c;
                    }
                }
                // Play the audio and get its length.
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                // Find the Hindi audio clip.
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    // Note: The audio clip name here is a full sentence, which might be a typo.
                    if (c.name == "Select the appropriate solution to fix the issue. You may choose more than one if needed.")
                    {
                        audioClip = c;
                    }
                }
                // Play the audio and get its length.
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
                // Wait for the audio to finish.
                yield return new WaitForSeconds(waitTime);
            }

            

            //Exit();
        }

        

        

        // Coroutine to animate the camera from P1 to P2.
        public IEnumerator cameraP1toP2()
        {
            // Get the animator component from the "Part_1" GameObject.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            // Initialize audio clip and wait times.
            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Set the animation boolean to true to trigger the animation.
            animator.SetBool("Obj2_Lvl3_FanP1toP2", true);

            // Loop through all animation clips to find the duration of the target clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP1toP2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for the duration of the animation.
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset the animation boolean.
            animator.SetBool("Obj2_Lvl3_FanP1toP2", false);
        }

        // Coroutine to animate the camera from P2 to P1.
        public IEnumerator cameraP2toP1()
        {
            // Get the animator component from the "Part_1" GameObject.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            // Initialize audio clip and wait times.
            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Set the animation boolean to true to trigger the animation.
            animator.SetBool("Obj2_Lvl3_FanP2toP1", true);

            // Loop through all animation clips to find the duration of the target clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP2toP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for the duration of the animation.
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset the animation boolean.
            animator.SetBool("Obj2_Lvl3_FanP2toP1", false);
        }

        // Function to transition to the next scenario.
        public void gotoNextScenario()
        {
            // Transition the state machine to the scenario2FeedbackState.
            player.playerStateMachine.TransitionTo(player.playerStateMachine.scenario2FeedbackState);
        }

        // Coroutine to transition back to the previous phase.
        public IEnumerator gotoPreviousPhase()
        {
            // Remove all listeners from all buttons.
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

            // Disable radio button interaction.
            disableRadioButtonsInteraction();


            // Animate MCQ options to the hide position.
            mcqOptionsParent.SetActive(true);
            mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0.5f);
            // Wait for the animation to complete.
            yield return new WaitForSeconds(0.5f);
            // Hide the MCQ options parent.
            mcqOptionsParent.SetActive(false);

            // Animate the background UI to hide position.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // Wait for the animation to complete.
            yield return new WaitForSeconds(0.5f);

            // Set the active state of the background UIs.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            // Show specific buttons for the previous phase.
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            // Update the question text for the previous phase.
            QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";
            // Hide the submit and back buttons.
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Hide the MCQ options.
            mcqOptionsParent.SetActive(false);

            // Start the camera animation from P2 to P1.
            mono.StartCoroutine(cameraP2toP1());
            // Wait for a short duration.
            yield return new WaitForSeconds(0.5f);

            // Animate the background UI to the visible position.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            // Wait for the animation to complete.
            yield return new WaitForSeconds(0.5f);


            // Enable interaction for radio buttons.
            enableRadioButtonsInteraction();


            // Transition the state machine to the previous state.
            player.playerStateMachine.TransitionTo(player.playerStateMachine.scenario2Phase1State);
        }

        // Enables interaction for all radio buttons.
        public void enableRadioButtonsInteraction()
        {
            RadioButton1.interactable = true;
            RadioButton2.interactable = true;
            RadioButton3.interactable = true;
            RadioButton4.interactable = true;
            RadioButton5.interactable = true;
            RadioButton6.interactable = true;
        }

        // Disables interaction for all radio buttons.
        public void disableRadioButtonsInteraction()
        {
            RadioButton1.interactable = false;
            RadioButton2.interactable = false;
            RadioButton3.interactable = false;
            RadioButton4.interactable = false;
            RadioButton5.interactable = false;
            RadioButton6.interactable = false;
        }

        // Enables interaction for all MCQ option buttons.
        public void enableMCQOptionButtonsInteraction()
        {
            mcqOptionA_Button.interactable = true;
            mcqOptionB_Button.interactable = true;
            mcqOptionC_Button.interactable = true;
            mcqOptionD_Button.interactable = true;
            mcqOptionE_Button.interactable = true;
            mcqOptionF_Button.interactable = true;
        }

        // Disables interaction for all MCQ option buttons.
        public void disableMCQOptionButtonsInteraction()
        {
            mcqOptionA_Button.interactable = false;
            mcqOptionB_Button.interactable = false;
            mcqOptionC_Button.interactable = false;
            mcqOptionD_Button.interactable = false;
            mcqOptionE_Button.interactable = false;
            mcqOptionF_Button.interactable = false;
        }

        // Resets the state of all radio buttons to not selected.
        public void resetRadioButtons()
        {
            RadioButton1.isOn = false;
            RadioButton2.isOn = false;
            RadioButton3.isOn = false;
            RadioButton4.isOn = false;
            RadioButton5.isOn = false;
            RadioButton6.isOn = false;
        }

        // Coroutine to handle the submission of answers.
        public IEnumerator submit()
        {
            // Check all answers selected and store them.
            // storing answer for first scenario

            // Stop any currently playing audio.
            audioLibrary_S3.stops3AudioClip();
            

            // Check the scale of each MCQ button to determine if it was selected and store the result.
            if (mcqOptionA_Button.transform.localScale.x > 1f)
            {
                player.Scenario_2_Answer_MCQOptionA = true;
            }
            else
            {
                player.Scenario_2_Answer_MCQOptionA = false;
            }

            if (mcqOptionB_Button.transform.localScale.x > 1f)
            {
                player.Scenario_2_Answer_MCQOptionB = true;
            }
            else
            {
                player.Scenario_2_Answer_MCQOptionB = false;
            }

            if (mcqOptionC_Button.transform.localScale.x > 1f)
            {
                player.Scenario_2_Answer_MCQOptionC = true;
            }
            else
            {
                player.Scenario_2_Answer_MCQOptionC = false;
            }

            if (mcqOptionD_Button.transform.localScale.x > 1f)
            {
                player.Scenario_2_Answer_MCQOptionD = true;
            }
            else
            {
                player.Scenario_2_Answer_MCQOptionD = false;
            }

            if (mcqOptionE_Button.transform.localScale.x > 1f)
            {
                player.Scenario_2_Answer_MCQOptionE = true;
            }
            else
            {
                player.Scenario_2_Answer_MCQOptionE = false;
            }

            if (mcqOptionF_Button.transform.localScale.x > 1f)
            {
                player.Scenario_2_Answer_MCQOptionF = true;
            }
            else
            {
                player.Scenario_2_Answer_MCQOptionF = false;
            }



            // Check the state of each radio button and store the result.
            if (RadioButton1.isOn)
            {
                player.Scenario_2_Answer_RadioButton1 = true;
            }
            else
            {
                player.Scenario_2_Answer_RadioButton1 = false;
            }

            if (RadioButton2.isOn)
            {
                player.Scenario_2_Answer_RadioButton2 = true;
            }
            else
            {
                player.Scenario_2_Answer_RadioButton2 = false;
            }

            if (RadioButton3.isOn)
            {
                player.Scenario_2_Answer_RadioButton3 = true;
            }
            else
            {
                player.Scenario_2_Answer_RadioButton3 = false;
            }

            if (RadioButton4.isOn)
            {
                player.Scenario_2_Answer_RadioButton4 = true;
            }
            else
            {
                player.Scenario_2_Answer_RadioButton4 = false;
            }

            if (RadioButton5.isOn)
            {
                player.Scenario_2_Answer_RadioButton5 = true;
            }
            else
            {
                player.Scenario_2_Answer_RadioButton5 = false;
            }

            if (RadioButton6.isOn)
            {
                player.Scenario_2_Answer_RadioButton6 = true;
            }
            else
            {
                player.Scenario_2_Answer_RadioButton6 = false;
            }


            // Transition from phase 2 to phase 1 for next scenario

            // Remove all listeners from buttons again.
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

            // Disable radio button interaction.
            disableRadioButtonsInteraction();


            //mcqOptionsParent.SetActive(true);
            //mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0.5f);
            //yield return new WaitForSeconds(0.5f);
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
            //yield return new WaitForSeconds(0.5f);

            //EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            //yield return new WaitForSeconds(0.5f);

            // Transition to the next scenario.
            gotoNextScenario();

            // Return a null value to signal the end of the coroutine.
            yield return null;
        }

        // Handles the click event for MCQ Option A.
        public void mcqOptionA_Click()
        {
            // Disable the button to prevent multiple clicks.
            mcqOptionA_Button.interactable = false;

            // Check the current scale to determine if the button is selected or not.
            if (mcqOptionA_Button.gameObject.transform.localScale.x == 1f)
            {
                // Animate the button to a larger scale and change its color.
                mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Animate the button back to its original scale and color.
                mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enable the button after the animation.
            mcqOptionA_Button.interactable = true;
        }

        // Handles the click event for MCQ Option B.
        public void mcqOptionB_Click()
        {
            // Disable the button.
            mcqOptionB_Button.interactable = false;

            // Check the current scale.
            if (mcqOptionB_Button.gameObject.transform.localScale.x == 1f)
            {
                // Animate the button to a larger scale and change its color.
                mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Animate the button back to its original scale and color.
                mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enable the button.
            mcqOptionB_Button.interactable = true;
        }

        // Handles the click event for MCQ Option C.
        public void mcqOptionC_Click()
        {
            // Disable the button.
            mcqOptionC_Button.interactable = false;

            // Check the current scale.
            if (mcqOptionC_Button.gameObject.transform.localScale.x == 1f)
            {
                // Animate the button to a larger scale and change its color.
                mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Animate the button back to its original scale and color.
                mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enable the button.
            mcqOptionC_Button.interactable = true;
        }

        // Handles the click event for MCQ Option D.
        public void mcqOptionD_Click()
        {
            // Disable the button.
            mcqOptionD_Button.interactable = false;
            // Check the current scale.
            if (mcqOptionD_Button.gameObject.transform.localScale.x == 1f)
            {
                // Animate the button to a larger scale and change its color.
                mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Animate the button back to its original scale and color.
                mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enable the button.
            mcqOptionD_Button.interactable = true;
        }

        // Handles the click event for MCQ Option E.
        public void mcqOptionE_Click()
        {
            // Disable the button.
            mcqOptionE_Button.interactable = false;
            // Check the current scale.
            if (mcqOptionE_Button.gameObject.transform.localScale.x == 1f)
            {
                // Animate the button to a larger scale and change its color.
                mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Animate the button back to its original scale and color.
                mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enable the button.
            mcqOptionE_Button.interactable = true;
        }

        // Handles the click event for MCQ Option F.
        public void mcqOptionF_Click()
        {
            // Disable the button.
            mcqOptionF_Button.interactable = false;
            // Check the current scale.
            if (mcqOptionF_Button.gameObject.transform.localScale.x == 1f)
            {
                // Animate the button to a larger scale and change its color.
                mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Animate the button back to its original scale and color.
                mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enable the button.
            mcqOptionF_Button.interactable = true;
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario2_Phase2");

            //player.playerStateMachine.Initialize(player.playerStateMachine.animation2);

        }

        // Plays the button click sound.
        public void playButtonClickSound()
        {
            // Start the coroutine to play the sound asynchronously.
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        // Coroutine to play the button click sound.
        IEnumerator playButtonClickSoundAsync()
        {
            // Check if a sound is assigned.
            if (player.ButtonClickSound != null)
            {
                // Play the sound once.
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound);
                // Wait for the duration of the sound clip.
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                // Log a warning if the sound is not assigned.
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }

        // A helper function to find the first GameObject with a specific name, including inactive ones.
        private GameObject FindFirstGameObject(string name)
        {
            // Get all transforms in the scene.
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            // Iterate through the transforms.
            foreach (Transform t in transforms)
            {
                // Check if the transform's name matches the target name.
                if (t.name == name)
                {
                    // Return the found GameObject.
                    return t.gameObject;
                }
            }

            // Return null if no GameObject is found.
            return null;
        }
    }
}