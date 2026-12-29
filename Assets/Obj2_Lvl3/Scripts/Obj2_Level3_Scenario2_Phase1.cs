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
    public class Obj2_Level3_Scenario2_Phase1 : IState
    {
        private Obj2_Level3_PlayerController player;
        public GameObject Intro_UIScreen;
        public GameObject IntroVideo;
        public SimplePlayerController simplePlayerController;
        //public AudioSource audioSource;
        public GameObject Intro_BtnClick;
        MonoBehaviour mono;
        private VideoPlayer videoPlayer;
        public GameObject TransitionAnimation;
        public GameObject Intro_Transations;
        //Leve1TemplateData TemplateData;
        private Camera fpsCamera;
        AudioLibrary audioLibrary_S3;
        public AudioClip IntroproblemstatementVO;

        public Button PlayButton;
        public Button NextButton;
        public Button AllClearButton;
        public Button FanPreviewButton;
        public Button BackButton;
        public Button SubmitButton;

        public GameObject mcqOptionsParent;
        public Button mcqOptionA_Button;
        public Button mcqOptionB_Button;
        public Button mcqOptionC_Button;
        public Button mcqOptionD_Button;
        public Button mcqOptionE_Button;
        public Button mcqOptionF_Button;
        public GameObject UI_Options_Visible_Position;
        public GameObject UI_Options_Hide_Position;

        public GameObject EdgeUI_BG;
        public GameObject RightSideUI_BG;
        public GameObject UI_BG_Visible_Position;
        public GameObject UI_BG_Hide_Position;

        public GameObject QuestionPanel;
        public GameObject QuestionText;

        public GameObject RadioButtonsParent;
        public Toggle RadioButton1;
        public Toggle RadioButton2;
        public Toggle RadioButton3;
        public Toggle RadioButton4;
        public Toggle RadioButton5;
        public Toggle RadioButton6;

        public GameObject TransitionImage;
        public GameObject TransitionFullCoverPoint;
        public GameObject TransitionFullUncoverPoint;

        // pass in any parameters you need in the constructors
        public Obj2_Level3_Scenario2_Phase1(Obj2_Level3_PlayerController player)
        {
            // Assigns the player controller instance to the local variable
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            // Logs a message when the state is entered
            Debug.Log("Entering Obj2_Level3_Scenario2_Phase1");
            // Finds the SimplePlayerController component, including inactive objects
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds the Obj2_Level3_PlayerController component, including inactive objects, and assigns it to the MonoBehaviour variable
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds the AudioLibrary component
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            // Creates a new instance of FindCustom to find game objects
            FindCustom findCustom = new FindCustom();

            // Finds and assigns the Play button
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            // Finds and assigns the Next button
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            // Finds and assigns the All Clear button
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            // Finds and assigns the Fan Preview button
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            // Finds and assigns the Back button
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            // Finds and assigns the Submit button
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();

            // Finds and assigns the parent object for MCQ options
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            // Finds and assigns MCQ option A button
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            // Finds and assigns MCQ option B button
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            // Finds and assigns MCQ option C button
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            // Finds and assigns MCQ option D button
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            // Finds and assigns MCQ option E button
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            // Finds and assigns MCQ option F button
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            // Finds and assigns the visible position for UI options
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            // Finds and assigns the hidden position for UI options
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            // Finds and assigns the visible position for UI backgrounds
            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            // Finds and assigns the hidden position for UI backgrounds
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            // Finds and assigns the Edge UI background
            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            // Finds and assigns the Right Side UI background
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            // Finds and assigns the Question Panel
            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            // Finds and assigns the Question Text
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");

            // Immediately moves the parent of the Edge UI background to the visible position
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            // Finds and assigns the Radio Buttons parent object
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            // Finds and assigns Radio Button 1
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>();
            // Finds and assigns Radio Button 2
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>();
            // Finds and assigns Radio Button 3
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>();
            // Finds and assigns Radio Button 4
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>();
            // Finds and assigns Radio Button 5
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>();
            // Finds and assigns Radio Button 6
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>();

            // Finds and assigns the Transition Image
            TransitionImage = findCustom.findFirstGameObjectFromActiveScene("TransitionScreen");
            // Finds and assigns the Full Cover Point for the transition screen
            TransitionFullCoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullCover_Point");
            // Finds and assigns the Full Uncover Point for the transition screen
            TransitionFullUncoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullUncover_Point");

            // Starts the state process coroutine
            mono.StartCoroutine(stateProcess());


            // Disables the SimplePlayerController component
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Deactivates Android-specific controls
            simplePlayerController.AndroidArrowObj.SetActive(false);
            // Logs a message indicating Android controls are off
           Debug.Log("Android Controls Off!");
#endif

        }

        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            // Clears the text field
            text.text = "";

            // Splits the original string into an array of words
            String[] originalString = originalText.Split(" ");
            // Calculates the time to wait before revealing each word
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            // Initializes a counter for revealed characters
            var numCharsRevealed = 0;
            // Loop that continues until all words have been revealed
            while (numCharsRevealed < originalString.Length)
            {
                // Appends the next word to the text field with a space
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                // Increments the counter
                ++numCharsRevealed;
                // Waits for the calculated duration before the next word is revealed
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }
            
        }

        IEnumerator stateProcess()
        {
            // Finds the animator component on the "Part_1" game object
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            // Sets the text of the question panel
            QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";

            // Initializes variables for audio and timing
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Checks if the current language is English
            if (CommonScript.Languagesstr == "english")
            {
                // Finds the correct English audio clip
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Scenario_Question_RadioButtonSelection_VO")
                    {
                        audioClip = c;
                    }
                }
                // Plays the English audio clip and gets its duration
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            // Checks if the current language is Hindi
            else if (CommonScript.Languagesstr == "Hindi")
            {
                // Resets audio and time variables
                audioClip = null;
                waitTime = 0f;
                // Finds the correct Hindi audio clip
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "You can choose more than one option. If everything looks fine click on all clear.")
                    {
                        audioClip = c;
                    }
                }
                // Plays the Hindi audio clip and gets its duration
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
                // Waits for the duration of the audio clip
                yield return new WaitForSeconds(waitTime);
            }

            // Initializes animation and timing variables
            audioClip = null;
            float waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the "Obj2_Lvl3_FanPreviewCameraPosition" animation
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", true);

            // Finds the length of the animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewCameraPosition")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", false);

            // Activates the RadioButtonsParent
            RadioButtonsParent.SetActive(true);
            // Activates the parent of the Next button
            NextButton.gameObject.transform.parent.gameObject.SetActive(true);

            // Removes all existing listeners from the buttons
            FanPreviewButton.onClick.RemoveAllListeners();
            NextButton.onClick.RemoveAllListeners();
            AllClearButton.onClick.RemoveAllListeners();

            // Removes all existing listeners from the radio buttons
            RadioButton1.onValueChanged.RemoveAllListeners();
            RadioButton2.onValueChanged.RemoveAllListeners();
            RadioButton3.onValueChanged.RemoveAllListeners();
            RadioButton4.onValueChanged.RemoveAllListeners();
            RadioButton5.onValueChanged.RemoveAllListeners();
            RadioButton6.onValueChanged.RemoveAllListeners();

            // Adds a listener to the FanPreviewButton to play a sound and start the animation coroutine
            FanPreviewButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                mono.StartCoroutine(startFanPreviewAnimation());
            });

            // Adds a listener to the NextButton to play a sound and transition to the next phase
            NextButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                gotoNextPhase();
            });

            // Adds a listener to the AllClearButton to play a sound and transition to the next scenario
            AllClearButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                gotoNextScenario();
            });

            // Adds listeners to all radio buttons to play a sound on value change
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

            // Enables interaction for all radio buttons
            enableRadioButtonsInteraction();

            //Exit();
        }

        IEnumerator startFanPreviewAnimation()
        {

            // Initializes audio and time variables
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Checks if the current language is English
            if (CommonScript.Languagesstr == "english")
            {
                // Finds the correct English audio clip
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Scenario_Question_Fan_Animation_VO")
                    {
                        audioClip = c;
                    }
                }
                // Plays the English audio clip and gets its duration
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            // Checks if the current language is Hindi
            else if (CommonScript.Languagesstr == "Hindi")
            {
                // Resets audio and time variables
                audioClip = null;
                waitTime = 0f;
                // Finds the correct Hindi audio clip
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Take a close look at the fan. Identify any areas that appear damaged or out of place.")
                    {
                        audioClip = c;
                    }
                }
                // Plays the Hindi audio clip and gets its duration
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
                //yield return new WaitForSeconds(waitTime);
            }


            // Finds the animator component on the "Part_1" game object
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            // Disables interaction with radio buttons
            disableRadioButtonsInteraction();
            // Deactivates the parent of the radio buttons
            RadioButtonsParent.SetActive(false);

            // Scales the FanPreviewButton down to 0 over 0.5 seconds
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.InOutBounce);
            // Waits for 0.5 seconds
            yield return new WaitForSeconds(0.5f);
            // Deactivates the FanPreviewButton's parent object
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Moves the Edge UI background to a hidden position over 0.5 seconds
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // Waits for 0.5 seconds
            yield return new WaitForSeconds(0.5f);
                        

            // Initializes animation and timing variables
            audioClip = null;
            float waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the "Obj2_Lvl3_FanP1toPreview" animation
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", true);

            // Finds the length of the animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP1toPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", false);


            // Deactivates the Edge UI background
            EdgeUI_BG.SetActive(false);
            // Deactivates the Right Side UI background
            RightSideUI_BG.SetActive(false);


            // Initializes animation and timing variables
            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the "Obj2_Lvl3_FanPreview" animation
            animator.SetBool("Obj2_Lvl3_FanPreview", true);

            // Finds the length of the animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean
            animator.SetBool("Obj2_Lvl3_FanPreview", false);




            // Initializes animation and timing variables
            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the "Obj2_Lvl3_FanPreviewToP1" animation
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", true);

            // Finds the length of the animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewToP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", false);

            // Activates the Edge UI background
            EdgeUI_BG.SetActive(true);
            // Deactivates the Right Side UI background
            RightSideUI_BG.SetActive(false);
            // Moves the Edge UI background to a visible position over 0.5 seconds
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            // Waits for 0.5 seconds
            yield return new WaitForSeconds(0.5f);
            
            // Activates the RadioButtonsParent
            RadioButtonsParent.SetActive(true);


            // Removes all existing listeners from the FanPreviewButton
            FanPreviewButton.onClick.RemoveAllListeners();
            
            // Activates the parent of the FanPreviewButton
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            // Scales the FanPreviewButton up to its normal size over 0.5 seconds
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InOutBounce);
            // Waits for 0.5 seconds
            yield return new WaitForSeconds(0.5f);

            // Adds a listener to the FanPreviewButton to play a sound and start the animation coroutine
            FanPreviewButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                mono.StartCoroutine(startFanPreviewAnimation());
            });


            // Activates the RadioButtonsParent
            RadioButtonsParent.SetActive(true);
            // Enables interaction for all radio buttons
            enableRadioButtonsInteraction();
        }

        public void gotoNextScenario()
        {

            // Stops any currently playing S3 audio clips
            audioLibrary_S3.stops3AudioClip();
            
            // storing answer for first scenario

            // Resets the answer variables for Scenario 2
            player.Scenario_2_Answer_MCQOptionA = false;
            player.Scenario_2_Answer_MCQOptionB = false;
            player.Scenario_2_Answer_MCQOptionC = false;
            player.Scenario_2_Answer_MCQOptionD = false;
            player.Scenario_2_Answer_MCQOptionE = false;
            player.Scenario_2_Answer_MCQOptionF = false;

            // Resets the answer variables for the radio buttons
            player.Scenario_2_Answer_RadioButton1 = false;
            player.Scenario_2_Answer_RadioButton2 = false;
            player.Scenario_2_Answer_RadioButton3 = false;
            player.Scenario_2_Answer_RadioButton4 = false;
            player.Scenario_2_Answer_RadioButton5 = false;
            player.Scenario_2_Answer_RadioButton6 = false;

            // Transitions the player's state machine to the scenario2FeedbackState
            player.playerStateMachine.TransitionTo(player.playerStateMachine.scenario2FeedbackState);
        }

        public void gotoNextPhase()
        {
            // Stops any currently playing S3 audio clips
            audioLibrary_S3.stops3AudioClip();
            // Transitions the player's state machine to the scenario2Phase2State
            player.playerStateMachine.TransitionTo(player.playerStateMachine.scenario2Phase2State);
        }

        public void enableRadioButtonsInteraction()
        {
            // Enables interaction for RadioButton1
            RadioButton1.interactable = true;
            // Enables interaction for RadioButton2
            RadioButton2.interactable = true;
            // Enables interaction for RadioButton3
            RadioButton3.interactable = true;
            // Enables interaction for RadioButton4
            RadioButton4.interactable = true;
            // Enables interaction for RadioButton5
            RadioButton5.interactable = true;
            // Enables interaction for RadioButton6
            RadioButton6.interactable = true;
        }

        public void disableRadioButtonsInteraction()
        {
            // Disables interaction for RadioButton1
            RadioButton1.interactable = false;
            // Disables interaction for RadioButton2
            RadioButton2.interactable = false;
            // Disables interaction for RadioButton3
            RadioButton3.interactable = false;
            // Disables interaction for RadioButton4
            RadioButton4.interactable = false;
            // Disables interaction for RadioButton5
            RadioButton5.interactable = false;
            // Disables interaction for RadioButton6
            RadioButton6.interactable = false;
        }

        public void resetRadioButtons()
        {
            // Unchecks RadioButton1
            RadioButton1.isOn = false;
            // Unchecks RadioButton2
            RadioButton2.isOn = false;
            // Unchecks RadioButton3
            RadioButton3.isOn = false;
            // Unchecks RadioButton4
            RadioButton4.isOn = false;
            // Unchecks RadioButton5
            RadioButton5.isOn = false;
            // Unchecks RadioButton6
            RadioButton6.isOn = false;
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {

            // Checks if any of the radio buttons are selected
            if (RadioButton1.isOn || RadioButton2.isOn || RadioButton3.isOn || RadioButton4.isOn ||
               RadioButton5.isOn || RadioButton6.isOn)
            {
                // If the Next button is not interactable, make it interactable
                if (NextButton.interactable == false)
                {
                    NextButton.interactable = true;
                }
                // If the All Clear button is interactable, make it non-interactable
                if(AllClearButton.interactable == true)
                {
                    AllClearButton.interactable = false;
                }
                
            }
            else
            {
                // If the Next button is interactable, make it non-interactable
                if (NextButton.interactable == true)
                {
                    NextButton.interactable = false;
                }
                // If the All Clear button is not interactable, make it interactable
                if (AllClearButton.interactable == false)
                {
                    AllClearButton.interactable = true;
                }

            }

        }

        public void Exit()
        {
            // code that runs when we exit the state
            // Logs a message when the state is exited
            Debug.Log("Exiting Obj2_Level3_Scenario2_Phase1");

            //player.playerStateMachine.Initialize(player.playerStateMachine.scenario2Phase2State);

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