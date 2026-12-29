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
    public class Obj2_Level3_Scenario3_Phase1 : IState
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
        public Obj2_Level3_Scenario3_Phase1(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario3_Phase1");
            // Finds and assigns the SimplePlayerController component.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds and assigns the MonoBehaviour component.
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds and assigns the AudioLibrary component.
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            FindCustom findCustom = new FindCustom();

            // Finds and assigns various UI buttons.
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();

            // Finds and assigns the MCQ options parent.
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            // Finds and assigns MCQ option buttons.
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            // Finds and assigns UI position GameObjects.
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            // Finds and assigns UI background position GameObjects.
            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            // Finds and assigns UI background GameObjects.
            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            // Finds and assigns the question panel and text.
            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");

            // Moves the Edge UI background to the visible position without animation.
            //EdgeUI_BG.SetActive(true);
            //RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            //mcqOptionsParent.SetActive(false);

            //PlayButton.gameObject.transform.parent.gameObject.SetActive(false);
            //NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            //AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            //FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            //BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            //SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Finds and assigns the radio buttons parent and individual toggles.
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>();
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>();
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>();
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>();
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>();
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>();

            //RadioButtonsParent.SetActive(true);


            // Finds and assigns transition screen GameObjects.
            TransitionImage = findCustom.findFirstGameObjectFromActiveScene("TransitionScreen");
            TransitionFullCoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullCover_Point");
            TransitionFullUncoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullUncover_Point");

            // Starts the state process coroutine.
            mono.StartCoroutine(stateProcess());


            // Disables the SimplePlayerController for player movement.
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
            // Disables Android-specific controls if the platform is Android.
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
            Debug.Log("Android Controls Off!");
#endif

        }

        // Coroutine to reveal text word by word.
        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            // Clears the text field.
            text.text = "";

            // Splits the original string into an array of words.
            String[] originalString = originalText.Split(" ");
            // Calculates the time to wait before revealing each word.
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            var numCharsRevealed = 0;
            // Loops through the words and adds them one by one to the text field.
            while (numCharsRevealed < originalString.Length)
            {
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                ++numCharsRevealed;
                // Waits for the calculated time.
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }
            
        }

        // Coroutine for the main state process.
        IEnumerator stateProcess()
        {
            // Finds and assigns the Animator component.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            // Sets the question text.
            QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";

            AudioClip audioClip = null;
            float waitTime = 0f;
            // Plays the corresponding audio clip based on the language.
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Scenario_Question_RadioButtonSelection_VO")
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
                    if (c.name == "You can choose more than one option. If everything looks fine click on all clear.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }


            audioClip = null;
            float waitAnimationTime = 0f;
            waitTime = 0f;

            // Sets the animator boolean to start the camera animation.
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", true);

            // Finds the length of the camera animation clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewCameraPosition")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", false);

            // Activates the radio buttons parent and next button.
            RadioButtonsParent.SetActive(true);
            NextButton.gameObject.transform.parent.gameObject.SetActive(true);

            // Removes all listeners from the buttons.
            FanPreviewButton.onClick.RemoveAllListeners();
            NextButton.onClick.RemoveAllListeners();
            AllClearButton.onClick.RemoveAllListeners();

            // Removes all listeners from the radio toggles.
            RadioButton1.onValueChanged.RemoveAllListeners();
            RadioButton2.onValueChanged.RemoveAllListeners();
            RadioButton3.onValueChanged.RemoveAllListeners();
            RadioButton4.onValueChanged.RemoveAllListeners();
            RadioButton5.onValueChanged.RemoveAllListeners();
            RadioButton6.onValueChanged.RemoveAllListeners();

            //FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(0, 0, 0), 0f).SetEase(Ease.InOutBounce);
            //NextButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(0, 0, 0), 0f).SetEase(Ease.InOutBounce);
            //AllClearButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(0, 0, 0), 0f).SetEase(Ease.InOutBounce);
            //yield return new WaitForSeconds(0.1f);


            //FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            //FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InOutBounce);

            //NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            //NextButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InOutBounce);

            //AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            //AllClearButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InOutBounce);

            //yield return new WaitForSeconds(0.5f);

            // Adds listeners back to the buttons.
            FanPreviewButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                mono.StartCoroutine(startFanPreviewAnimation());
            });

            NextButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                gotoNextPhase();
            });

            AllClearButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                gotoNextScenario();
            });

            // Adds listeners back to the radio toggles to play a sound on value change.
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

            // Enables interaction for the radio buttons.
            enableRadioButtonsInteraction();

            //Exit();
        }

        // Coroutine to start the fan preview animation.
        IEnumerator startFanPreviewAnimation()
        {

            AudioClip audioClip = null;
            float waitTime = 0f;
            // Plays a voice-over based on the language.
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


            // Gets the animator component.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            // Disables interaction and the parent GameObject for radio buttons.
            disableRadioButtonsInteraction();
            RadioButtonsParent.SetActive(false);

            // Animates the FanPreviewButton to scale down and then deactivates it.
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.5f);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Animates the Edge UI background to hide.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f);
                         

            audioClip = null;
            float waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the first fan animation.
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", true);

            // Finds the length of the animation clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP1toPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", false);


            // Deactivates the UI backgrounds.
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);


            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the second fan animation.
            animator.SetBool("Obj2_Lvl3_FanPreview", true);

            // Finds the length of the animation clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanPreview", false);




            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the third fan animation.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", true);

            // Finds the length of the animation clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewToP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", false);

            // Activates the Edge UI background and animates it back to the visible position.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f);
            
            // Activates the radio buttons parent.
            RadioButtonsParent.SetActive(true);


            // Clears listeners from the FanPreviewButton.
            FanPreviewButton.onClick.RemoveAllListeners();
            
            // Activates and animates the FanPreviewButton to scale up.
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.5f);

            // Adds a new listener back to the FanPreviewButton.
            FanPreviewButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                mono.StartCoroutine(startFanPreviewAnimation());
            });


            // Activates the radio buttons parent and enables interaction.
            RadioButtonsParent.SetActive(true);
            enableRadioButtonsInteraction();
        }

        // Transitions to the next scenario (Feedback state).
        public void gotoNextScenario()
        {

            // Stops any currently playing audio.
            audioLibrary_S3.stops3AudioClip();
            
            // storing answer for first scenario
            // Resets the boolean flags for Scenario 2 answers.
            player.Scenario_2_Answer_MCQOptionA = false;
            player.Scenario_2_Answer_MCQOptionB = false;
            player.Scenario_2_Answer_MCQOptionC = false;
            player.Scenario_2_Answer_MCQOptionD = false;
            player.Scenario_2_Answer_MCQOptionE = false;
            player.Scenario_2_Answer_MCQOptionF = false;

            player.Scenario_2_Answer_RadioButton1 = false;
            player.Scenario_2_Answer_RadioButton2 = false;
            player.Scenario_2_Answer_RadioButton3 = false;
            player.Scenario_2_Answer_RadioButton4 = false;
            player.Scenario_2_Answer_RadioButton5 = false;
            player.Scenario_2_Answer_RadioButton6 = false;

            // Transitions the state machine to the scenario 3 feedback state.
            player.playerStateMachine.TransitionTo(player.playerStateMachine.scenario3FeedbackState);
        }

        // Transitions to the next phase of the current scenario.
        public void gotoNextPhase()
        {
            // Stops any currently playing audio.
            audioLibrary_S3.stops3AudioClip();
            // Transitions the state machine to the scenario 3 phase 2 state.
            player.playerStateMachine.TransitionTo(player.playerStateMachine.scenario3Phase2State);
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

        // Resets all radio buttons to an off state.
        public void resetRadioButtons()
        {
            RadioButton1.isOn = false;
            RadioButton2.isOn = false;
            RadioButton3.isOn = false;
            RadioButton4.isOn = false;
            RadioButton5.isOn = false;
            RadioButton6.isOn = false;
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {

            // Checks if any radio button is on.
           if (RadioButton1.isOn || RadioButton2.isOn || RadioButton3.isOn || RadioButton4.isOn ||
                RadioButton5.isOn || RadioButton6.isOn)
            {
                // If a radio button is on, enables the NextButton and disables the AllClearButton.
                if (NextButton.interactable == false)
                {
                    NextButton.interactable = true;
                }
                if(AllClearButton.interactable == true)
                {
                    AllClearButton.interactable = false;
                }
                
            }
            else
            {
                // If no radio buttons are on, disables the NextButton and enables the AllClearButton.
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

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario3_Phase1");

            //player.playerStateMachine.Initialize(player.playerStateMachine.scenario2Phase2State);

        }

        // Plays a button click sound.
        public void playButtonClickSound()
        {
            // Starts the coroutine to play the sound asynchronously.
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        // Coroutine to play the button click sound.
        IEnumerator playButtonClickSoundAsync()
        {
            // Checks if the sound clip is assigned.
            if (player.ButtonClickSound != null)
            {
                // Plays the sound clip once.
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound);
                // Waits for the duration of the sound clip.
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                // Logs a warning if the sound clip is not assigned.
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }

        // Finds the first GameObject with a given name, including inactive ones.
        private GameObject FindFirstGameObject(string name)
        {
            // Gets all Transform components in the scene.
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            // Iterates through the transforms to find a matching name.
            foreach (Transform t in transforms)
            {
                if (t.name == name)
                {
                    // Returns the GameObject of the found Transform.
                    return t.gameObject;
                }
            }

            // Returns null if no GameObject is found.
            return null;
        }
    }
}