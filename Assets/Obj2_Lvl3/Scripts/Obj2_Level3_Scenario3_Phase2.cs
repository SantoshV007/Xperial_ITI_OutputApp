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
    // Defines the second phase of a state in a Unity application, likely for an interactive fan repair simulation.
    public class Obj2_Level3_Scenario3_Phase2 : IState
    {
        // Reference to the player controller object.
        private Obj2_Level3_PlayerController player;
        // Game object for the introduction UI screen.
        public GameObject Intro_UIScreen;
        // Game object for the introduction video.
        public GameObject IntroVideo;
        // Reference to a simple player controller script.
        public SimplePlayerController simplePlayerController;
        // Game object for the intro button click.
        public GameObject Intro_BtnClick;
        // Reference to a MonoBehaviour to run coroutines.
        MonoBehaviour mono;
        // Video player component.
        private VideoPlayer videoPlayer;
        // Game object for a transition animation.
        public GameObject TransitionAnimation;
        // Game object for intro transitions.
        public GameObject Intro_Transations;
        // Reference to the main camera.
        private Camera fpsCamera;
        // Audio library for scenario 3.
        AudioLibrary audioLibrary_S3;
        // Audio clip for the intro problem statement voice-over.
        public AudioClip IntroproblemstatementVO;

        // UI button for playing a scenario.
        public Button PlayButton;
        // UI button for moving to the next part.
        public Button NextButton;
        // UI button for "All Clear" option.
        public Button AllClearButton;
        // UI button for fan preview.
        public Button FanPreviewButton;
        // UI button for going back.
        public Button BackButton;
        // UI button for submitting answers.
        public Button SubmitButton;

        // Parent game object for MCQ options.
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
        // Transform for the visible position of the MCQ options UI.
        public GameObject UI_Options_Visible_Position;
        // Transform for the hidden position of the MCQ options UI.
        public GameObject UI_Options_Hide_Position;

        // Game object for the edge UI background.
        public GameObject EdgeUI_BG;
        // Game object for the right-side UI background.
        public GameObject RightSideUI_BG;
        // Transform for the visible position of the UI background.
        public GameObject UI_BG_Visible_Position;
        // Transform for the hidden position of the UI background.
        public GameObject UI_BG_Hide_Position;

        // Game object for the question panel.
        public GameObject QuestionPanel;
        // Game object for the question text.
        public GameObject QuestionText;

        // Parent game object for radio buttons.
        public GameObject RadioButtonsParent;
        // Toggle for radio button 1.
        public Toggle RadioButton1;
        // Toggle for radio button 2.
        public Toggle RadioButton2;
        // Toggle for radio button 3.
        public Toggle RadioButton3;
        // Toggle for radio button 4.
        public Toggle RadioButton4;
        // Toggle for radio button 5.
        public Toggle RadioButton5;
        // Toggle for radio button 6.
        public Toggle RadioButton6;

        // Game object for the transition image.
        public GameObject TransitionImage;
        // Transform for the fully covered transition point.
        public GameObject TransitionFullCoverPoint;
        // Transform for the fully uncovered transition point.
        public GameObject TransitionFullUncoverPoint;

        // Constructor for the state, taking the player controller as a parameter.
        public Obj2_Level3_Scenario3_Phase2(Obj2_Level3_PlayerController player)
        {
            // Assigns the player controller.
            this.player = player;
        }

        // Method called when the state is entered.
        public void Enter()
        {
            // Logs a message indicating the state has been entered.
            Debug.Log("Entering Obj2_Level3_Scenario3_Phase2");
            // Finds and assigns the SimplePlayerController.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds and assigns a MonoBehaviour instance.
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds and assigns the AudioLibrary.
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            // Creates a new instance of a custom finder class.
            FindCustom findCustom = new FindCustom();

            // Finds and assigns various UI buttons.
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();

            // Finds and assigns the parent of the MCQ options.
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            // Finds and assigns the MCQ option buttons.
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            // Finds and assigns the UI positions for the MCQ options.
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            // Finds and assigns the UI positions for the backgrounds.
            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            // Finds and assigns the UI background game objects.
            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            // Finds and assigns the question panel and text.
            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");

            // Sets the active state and position of the UI backgrounds.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            // Deactivates the MCQ options parent.
            mcqOptionsParent.SetActive(false);

            // Deactivates the parent game objects of various buttons.
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Finds and assigns the radio buttons.
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>();
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>();
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>();
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>();
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>();
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>();

            // Activates the radio buttons parent.
            RadioButtonsParent.SetActive(true);


            // Finds and assigns the transition image and points.
            TransitionImage = findCustom.findFirstGameObjectFromActiveScene("TransitionScreen");
            TransitionFullCoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullCover_Point");
            TransitionFullUncoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullUncover_Point");

            // Starts the main coroutine for the state's process.
            mono.StartCoroutine(stateProcess());


            // Disables the SimplePlayerController script.
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
            // Conditional compilation for Android platform.
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Deactivates Android-specific UI controls.
            simplePlayerController.AndroidArrowObj.SetActive(false);
            // Logs a message for debugging.
            Debug.Log("Android Controls Off!");
#endif

        }

        // Coroutine to reveal text character by character.
        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            // Clears the text.
            text.text = "";

            // Splits the original string into an array of words.
            String[] originalString = originalText.Split(" ");
            // Calculates the reveal duration per character.
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            // Initializes the number of characters revealed.
            var numCharsRevealed = 0;
            // Loops until all characters are revealed.
            while (numCharsRevealed < originalString.Length)
            {
                // Appends the next word to the text.
                text.text += " " + originalString[numCharsRevealed];
                // Increments the character count.
                ++numCharsRevealed;
                // Waits for a short duration before revealing the next word.
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }
            
        }

        // The main coroutine for the state's logic.
        IEnumerator stateProcess()
        {
            // Removes all listeners from various buttons to prevent multiple subscriptions.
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

            // Disables interaction for radio buttons.
            disableRadioButtonsInteraction();
            // Disables interaction for MCQ option buttons.
            disableMCQOptionButtonsInteraction();

            // Hides the edge UI with a movement animation.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // Waits for the animation to complete.
            yield return new WaitForSeconds(0.5f);

            // Deactivates the edge UI and activates the right-side UI.
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(true);
            // Deactivates the parent objects of several buttons.
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Sets the text for the question.
            QuestionText.GetComponent<TextMeshProUGUI>().text = "Select the appropriate solutions to fix the issue. You may choose more than one if needed.";
            // Activates the submit and back buttons.
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(true);
            BackButton.gameObject.transform.parent.gameObject.SetActive(true);
            // Deactivates the MCQ options parent.
            mcqOptionsParent.SetActive(false);

            // Starts the camera transition coroutine.
            mono.StartCoroutine(cameraP1toP2());
            // Waits for a short duration.
            yield return new WaitForSeconds(0.5f);

            // Reveals the right-side UI with a movement animation.
            RightSideUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            // Waits for the animation to complete.
            yield return new WaitForSeconds(0.5f);

            // Moves the MCQ options to the hidden position instantly.
            mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0f);
            // Waits for a short duration.
            yield return new WaitForSeconds(0.1f);

            // Activates the MCQ options parent and reveals them with a movement animation.
            mcqOptionsParent.SetActive(true);
            mcqOptionsParent.transform.DOMove(UI_Options_Visible_Position.transform.position, 0.5f);
            // Waits for the animation to complete.
            yield return new WaitForSeconds(0.5f);





            // Activates the radio buttons parent.
            RadioButtonsParent.SetActive(true);




            // Adds a listener to the Back button to call the gotoPreviousPhase coroutine.
            BackButton.onClick.AddListener(() =>
            {
                // Plays a button click sound.
                playButtonClickSound();
                // Starts the coroutine to go back to the previous phase.
                mono.StartCoroutine(gotoPreviousPhase());
            });

            // Adds a listener to the Submit button to call the submit coroutine.
            SubmitButton.onClick.AddListener(() =>
            {
                // Plays a button click sound.
                playButtonClickSound();
                // Starts the coroutine to submit the answers.
                mono.StartCoroutine(submit());
            });


            // Adds listeners to all MCQ option buttons to handle their clicks.
            mcqOptionA_Button.onClick.AddListener(() =>
            {
                // Plays a button click sound.
                playButtonClickSound();
                // Calls the click handler for option A.
                mcqOptionA_Click();
            });
            mcqOptionB_Button.onClick.AddListener(() =>
            {
                // Plays a button click sound.
                playButtonClickSound();
                // Calls the click handler for option B.
                mcqOptionB_Click();
            });
            mcqOptionC_Button.onClick.AddListener(() =>
            {
                // Plays a button click sound.
                playButtonClickSound();
                // Calls the click handler for option C.
                mcqOptionC_Click();
            });
            mcqOptionD_Button.onClick.AddListener(() =>
            {
                // Plays a button click sound.
                playButtonClickSound();
                // Calls the click handler for option D.
                mcqOptionD_Click();
            });
            mcqOptionE_Button.onClick.AddListener(() =>
            {
                // Plays a button click sound.
                playButtonClickSound();
                // Calls the click handler for option E.
                mcqOptionE_Click();
            });
            mcqOptionF_Button.onClick.AddListener(() =>
            {
                // Plays a button click sound.
                playButtonClickSound();
                // Calls the click handler for option F.
                mcqOptionF_Click();
            });

            // Enables interaction for MCQ option buttons.
            enableMCQOptionButtonsInteraction();


            // Declares variables for the audio clip and wait time.
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Checks the current language setting.
            if (CommonScript.Languagesstr == "english")
            {
                // Iterates through the English voice-over clips.
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    // Finds the specific audio clip by name.
                    if (c.name == "Scenario_Question_MCQSelection_VO")
                    {
                        // Assigns the found clip.
                        audioClip = c;
                    }
                }
                // Plays the audio clip and gets its duration.
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            // Checks for the Hindi language setting.
            else if (CommonScript.Languagesstr == "Hindi")
            {
                // Resets audio clip and wait time.
                audioClip = null;
                waitTime = 0f;
                // Iterates through the Hindi voice-over clips.
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    // Finds the specific audio clip by name.
                    if (c.name == "Select the appropriate solution to fix the issue. You may choose more than one if needed.")
                    {
                        // Assigns the found clip.
                        audioClip = c;
                    }
                }
                // Plays the audio clip and gets its duration.
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                // Waits for the audio clip to finish.
                yield return new WaitForSeconds(waitTime);
            }
            
        }

        

        

        // Coroutine for the camera transition from phase 1 to phase 2.
        public IEnumerator cameraP1toP2()
        {
            // Finds the animator component on the "Part_1" game object.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            // Declares variables for audio clip and animation time.
            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Sets the animator boolean to trigger the transition.
            animator.SetBool("Obj2_Lvl3_FanP1toP2", true);

            // Iterates through the animation clips to find the duration of the transition animation.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                // Checks if the clip name matches the transition.
                if (clip.name == "Obj2_Lvl3_FanP1toP2")
                {
                    // Assigns the clip length to the waiting variable.
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the duration of the animation.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanP1toP2", false);
        }

        // Coroutine for the camera transition from phase 2 to phase 1.
        public IEnumerator cameraP2toP1()
        {
            // Finds the animator component on the "Part_1" game object.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            // Declares variables for audio clip and animation time.
            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Sets the animator boolean to trigger the transition.
            animator.SetBool("Obj2_Lvl3_FanP2toP1", true);

            // Iterates through the animation clips to find the duration of the transition animation.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                // Checks if the clip name matches the transition.
                if (clip.name == "Obj2_Lvl3_FanP2toP1")
                {
                    // Assigns the clip length to the waiting variable.
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the duration of the animation.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanP2toP1", false);
        }

        // Method to transition to the next scenario.
        public void gotoNextScenario()
        {
            // Transitions the player state machine to the next state (scenario3FeedbackState).
            player.playerStateMachine.TransitionTo(player.playerStateMachine.scenario3FeedbackState);
        }

        // Coroutine to transition back to the previous phase.
        public IEnumerator gotoPreviousPhase()
        {
            // Removes all listeners from various buttons.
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

            // Disables interaction for radio buttons.
            disableRadioButtonsInteraction();


            // Hides the MCQ options with a movement animation.
            mcqOptionsParent.SetActive(true);
            mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0.5f);
            // Waits for the animation to complete.
            yield return new WaitForSeconds(0.5f);
            // Deactivates the MCQ options parent.
            mcqOptionsParent.SetActive(false);

            // Hides the UI background with a movement animation.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // Waits for the animation to complete.
            yield return new WaitForSeconds(0.5f);

            // Activates the edge UI and deactivates the right-side UI.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            // Activates the parent objects of several buttons.
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            // Sets the question text for the previous phase.
            QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";
            // Deactivates the submit and back buttons.
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            // Deactivates the MCQ options parent.
            mcqOptionsParent.SetActive(false);

            // Starts the camera transition back to phase 1.
            mono.StartCoroutine(cameraP2toP1());
            // Waits for a short duration.
            yield return new WaitForSeconds(0.5f);

            // Reveals the UI background with a movement animation.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            // Waits for the animation to complete.
            yield return new WaitForSeconds(0.5f);


            // Enables interaction for radio buttons.
            enableRadioButtonsInteraction();


            // Transitions the player state machine to the previous state.
            player.playerStateMachine.TransitionTo(player.playerStateMachine.scenario3Phase1State);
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

        // Resets all radio buttons to an unchecked state.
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
            // Stops any currently playing audio clip.
            audioLibrary_S3.stops3AudioClip();
            
            // Checks the scale of each MCQ button to determine if it was selected.
            // A scale greater than 1.0 indicates selection.
            if (mcqOptionA_Button.transform.localScale.x > 1f)
            {
                // Stores the selection state in the player controller.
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


            // Checks the state of each radio button and stores the result.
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


            // Removes all listeners from various buttons again to prepare for the next state.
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

            // Disables interaction for radio buttons.
            disableRadioButtonsInteraction();


            // Transitions to the next scenario.
            gotoNextScenario();

            // Waits for the end of the frame.
            yield return null;
        }

        // Handles the click event for MCQ option A.
        public void mcqOptionA_Click()
        {
            // Disables the button temporarily.
            mcqOptionA_Button.interactable = false;

            // Checks the current scale of the button.
            if (mcqOptionA_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scales the button up and changes its color if not already selected.
                mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scales the button back down and resets its color if already selected.
                mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enables the button.
            mcqOptionA_Button.interactable = true;
        }

        // Handles the click event for MCQ option B.
        public void mcqOptionB_Click()
        {
            // Disables the button temporarily.
            mcqOptionB_Button.interactable = false;

            // Checks the current scale of the button.
            if (mcqOptionB_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scales the button up and changes its color if not already selected.
                mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scales the button back down and resets its color if already selected.
                mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enables the button.
            mcqOptionB_Button.interactable = true;
        }

        // Handles the click event for MCQ option C.
        public void mcqOptionC_Click()
        {
            // Disables the button temporarily.
            mcqOptionC_Button.interactable = false;

            // Checks the current scale of the button.
            if (mcqOptionC_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scales the button up and changes its color if not already selected.
                mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scales the button back down and resets its color if already selected.
                mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }

            // Re-enables the button.
            mcqOptionC_Button.interactable = true;
        }

        // Handles the click event for MCQ option D.
        public void mcqOptionD_Click()
        {
            // Disables the button temporarily.
            mcqOptionD_Button.interactable = false;
            // Checks the current scale of the button.
            if (mcqOptionD_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scales the button up and changes its color if not already selected.
                mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scales the button back down and resets its color if already selected.
                mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enables the button.
            mcqOptionD_Button.interactable = true;
        }

        // Handles the click event for MCQ option E.
        public void mcqOptionE_Click()
        {
            // Disables the button temporarily.
            mcqOptionE_Button.interactable = false;
            // Checks the current scale of the button.
            if (mcqOptionE_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scales the button up and changes its color if not already selected.
                mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scales the button back down and resets its color if already selected.
                mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enables the button.
            mcqOptionE_Button.interactable = true;
        }

        // Handles the click event for MCQ option F.
        public void mcqOptionF_Click()
        {
            // Disables the button temporarily.
            mcqOptionF_Button.interactable = false;
            // Checks the current scale of the button.
            if (mcqOptionF_Button.gameObject.transform.localScale.x == 1f)
            {
                // Scales the button up and changes its color if not already selected.
                mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(new Color(0.96f, 0.57f, 0.57f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            else
            {
                // Scales the button back down and resets its color if already selected.
                mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
                mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            }
            // Re-enables the button.
            mcqOptionF_Button.interactable = true;
        }

        // Method for per-frame logic (currently empty).
        public void Update()
        {
            

        }

        // Method called when the state is exited.
        public void Exit()
        {
            // Logs a message indicating the state has been exited.
            Debug.Log("Exiting Obj2_Level3_Scenario3_Phase2");

            // No action specified.
        }

        // Method to play a button click sound.
        public void playButtonClickSound()
        {
            // Starts a coroutine to play the sound asynchronously.
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        // Coroutine to handle playing the button click sound.
        IEnumerator playButtonClickSoundAsync()
        {
            // Checks if the button click sound is assigned.
            if (player.ButtonClickSound != null)
            {
                // Plays the sound once.
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound);
                // Waits for the duration of the sound clip.
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                // Logs a warning if the sound is not assigned.
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }

        // A private helper method to find a game object by name.
        private GameObject FindFirstGameObject(string name)
        {
            // Gets all transforms in the scene, including inactive ones.
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            // Iterates through the transforms.
            foreach (Transform t in transforms)
            {
                // Checks if the transform's name matches the target name.
                if (t.name == name)
                {
                    // Returns the game object if a match is found.
                    return t.gameObject;
                }
            }

            // Returns null if no matching game object is found.
            return null;
        }
    }
}