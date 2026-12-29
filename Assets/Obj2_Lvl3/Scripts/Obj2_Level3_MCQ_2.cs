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
    public class Obj2_Level3_MCQ_2 : IState
    {
        private Obj2_Level3_PlayerController player;
        public SimplePlayerController simplePlayerController;
        MonoBehaviour mono;
        private Camera fpsCamera;
        AudioLibrary audioLibrary_S3;
        public AudioClip QuestionVO;

        public Button NoMistake_Btn;
        public Button Submit_Btn;
        public Button Next_Btn;
        public Button Retry_Btn;

        private GameObject MCQsParent;

        private GameObject MCQ_Result;

        private TextMeshProUGUI resultText;

        private GameObject resultCorrectHeader;
        private GameObject resultWrongHeader;

        public GameObject mcqOptionsParent;
        public Toggle mcqOptionA_Btn;
        public Toggle mcqOptionB_Btn;
        public Toggle mcqOptionC_Btn;
        public Toggle mcqOptionD_Btn;

        public GameObject QuestionPanel;
        public GameObject QuestionText;

        // pass in any parameters you need in the constructors
        public Obj2_Level3_MCQ_2(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            // Logs that the state is being entered.
            Debug.Log("Entering Obj2_Level3_MCQ_2");
            // Finds the SimplePlayerController object in the scene.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds the Obj2_Level3_PlayerController object in the scene.
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds the AudioLibrary object in the scene.
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            FindCustom findCustom = new FindCustom();

            // Finds the "MCQ_Canvas" GameObject.
            MCQsParent = findCustom.findFirstGameObjectFromActiveScene("MCQ_Canvas");

            // Finds the "MCQ_Result" child GameObject.
            MCQ_Result = MCQsParent.transform.Find("MCQ_Result").gameObject;

            // Finds the "MCQ_2" child GameObject.
            mcqOptionsParent = MCQsParent.transform.Find("MCQ_2").gameObject;
            // Finds the toggle buttons for each MCQ option.
            mcqOptionA_Btn = mcqOptionsParent.transform.Find("Option_A").Find("Toggle").gameObject.GetComponent<Toggle>();
            mcqOptionB_Btn = mcqOptionsParent.transform.Find("Option_B").Find("Toggle").gameObject.GetComponent<Toggle>();
            mcqOptionC_Btn = mcqOptionsParent.transform.Find("Option_C").Find("Toggle").gameObject.GetComponent<Toggle>();
            mcqOptionD_Btn = mcqOptionsParent.transform.Find("Option_D").Find("Toggle").gameObject.GetComponent<Toggle>();
            
            // Finds the "NoMistake_Btn" and "Submit_Btn".
            NoMistake_Btn = mcqOptionsParent.transform.Find("NoMistake_Btn").GetComponent<Button>();
            Submit_Btn = mcqOptionsParent.transform.Find("Submit_Btn").GetComponent<Button>();

            // Finds the "MCQ_Retry_Btn" and "MCQ_Next_Btn".
            Retry_Btn = findCustom.findFirstGameObjectFromActiveScene("MCQ_Retry_Btn").GetComponent<Button>();
            Next_Btn = findCustom.findFirstGameObjectFromActiveScene("MCQ_Next_Btn").GetComponent<Button>();

            // Finds the text component for the result.
            resultText = findCustom.findFirstGameObjectFromActiveScene("MCQ_Result_Text").GetComponent<TextMeshProUGUI>();

            // Finds the header GameObjects for correct and wrong results.
            resultWrongHeader = findCustom.findFirstGameObjectFromActiveScene("MCQ_Result_WrongHeader");
            resultCorrectHeader = findCustom.findFirstGameObjectFromActiveScene("MCQ_Result_CorrectHeader");


            // Resets the state of the toggle buttons.
            mcqOptionA_Btn.isOn = false;
            mcqOptionB_Btn.isOn = false;
            mcqOptionC_Btn.isOn = false;
            mcqOptionD_Btn.isOn = false;

            // Activates the MCQ UI panels.
            MCQsParent.SetActive(true);
            mcqOptionsParent.SetActive(true);

            // Removes all listeners from the buttons and toggles to prevent multiple subscriptions.
            Submit_Btn.onClick.RemoveAllListeners();
            NoMistake_Btn.onClick.RemoveAllListeners();
            Next_Btn.onClick.RemoveAllListeners();
            Retry_Btn.onClick.RemoveAllListeners();

            mcqOptionA_Btn.onValueChanged.RemoveAllListeners();
            mcqOptionB_Btn.onValueChanged.RemoveAllListeners();
            mcqOptionC_Btn.onValueChanged.RemoveAllListeners();
            mcqOptionD_Btn.onValueChanged.RemoveAllListeners();


            // Starts the coroutine for the state process.
            mono.StartCoroutine(stateProcess());


            // Disables the player controller.
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Deactivates Android controls for non-editor builds.
            simplePlayerController.AndroidArrowObj.SetActive(false);
            // Logs that Android controls are off.
           Debug.Log("Android Controls Off!");
#endif

        }


        IEnumerator stateProcess()
        {
            // Gets the animator component from the MCQ options panel.
            Animator animator = mcqOptionsParent.GetComponent<Animator>();

            // Disables interaction with radio buttons and resets their state.
            disableRadioButtonsInteraction();
            resetRadioButtons();

            // Ensures the UI panels are active.
            MCQsParent.SetActive(true);
            mcqOptionsParent.SetActive(true);

            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Triggers the "In" animation.
            animator.SetTrigger("In");

            // Finds the length of the "MCQ_1_In" animation clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "MCQ_1_In")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish.
            yield return new WaitForSeconds(waitAnimationTime);


            audioClip = null;
            waitTime = 0f;
            // Plays the voiceover based on the selected language.
            if (CommonScript.Languagesstr == "english")
            {
                // Finds the English voiceover clip.
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Scenarios_MCQ_1")
                    {
                        audioClip = c;
                    }
                }
                // Plays the English audio clip.
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                // Waits for the duration of the audio clip.
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                // Finds the Hindi voiceover clip.
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Scenarios_MCQ_1_Hindi")
                    {
                        audioClip = c;
                    }
                }
                // Plays the Hindi audio clip.
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
                // Waits for the duration of the audio clip.
                yield return new WaitForSeconds(waitTime);
            }


            // Removes all listeners again for safety before adding new ones.
            Submit_Btn.onClick.RemoveAllListeners();
            NoMistake_Btn.onClick.RemoveAllListeners();
            Next_Btn.onClick.RemoveAllListeners();
            Retry_Btn.onClick.RemoveAllListeners();

            mcqOptionA_Btn.onValueChanged.RemoveAllListeners();
            mcqOptionB_Btn.onValueChanged.RemoveAllListeners();
            mcqOptionC_Btn.onValueChanged.RemoveAllListeners();
            mcqOptionD_Btn.onValueChanged.RemoveAllListeners();

            // Adds listeners to the toggle buttons to play a sound on value change.
            mcqOptionA_Btn.onValueChanged.AddListener((value) => { playButtonClickSound(); });
            mcqOptionB_Btn.onValueChanged.AddListener((value) => { playButtonClickSound(); });
            mcqOptionC_Btn.onValueChanged.AddListener((value) => { playButtonClickSound(); });
            mcqOptionD_Btn.onValueChanged.AddListener((value) => { playButtonClickSound(); });

            // Adds listeners to the Submit and No Mistake buttons.
            Submit_Btn.onClick.AddListener(() => { playButtonClickSound();});
            Submit_Btn.onClick.AddListener(() => { submit(); });
            NoMistake_Btn.onClick.AddListener(() => { playButtonClickSound(); });
            NoMistake_Btn.onClick.AddListener(() => { noMistake(); });

            // Adds listeners to the Next and Retry buttons.
            Next_Btn.onClick.AddListener(() => { playButtonClickSound();});
            Next_Btn.onClick.AddListener(() => { mono.StartCoroutine(nextQuestion()); });
            Retry_Btn.onClick.AddListener(() => { playButtonClickSound(); });
            Retry_Btn.onClick.AddListener(() => { mono.StartCoroutine(retryQuestion()); });

            // Enables interaction with the radio buttons.
            enableRadioButtonsInteraction();

            //Exit();
        }

        private IEnumerator nextQuestion()
        {
            // Gets the animator component from the MCQ result panel.
            Animator animator = MCQ_Result.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            // Triggers the "Out" animation for the result panel.
            animator.SetTrigger("Out");

            // Finds the length of the "MCQ_Result_In" animation clip (used for the out transition).
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "MCQ_Result_In")
                {
                    waitAnimationTime = clip.length;
                }
            }
            // Waits for the animation to finish.
            yield return new WaitForSeconds(waitAnimationTime);

            // Deactivates the result panel.
            MCQ_Result.SetActive(false);


            // Transitions the player state machine to the next MCQ state.
            player.playerStateMachine.TransitionTo(player.playerStateMachine.MCQ_3);


        }

        private IEnumerator retryQuestion()
        {
            // Gets the animator component from the MCQ result panel.
            Animator animator = MCQ_Result.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            // Triggers the "Out" animation for the result panel.
            animator.SetTrigger("Out");

            // Finds the length of the "MCQ_Result_In" animation clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "MCQ_Result_In")
                {
                    waitAnimationTime = clip.length;
                }
            }
            // Waits for the animation to finish.
            yield return new WaitForSeconds(waitAnimationTime);

            // Deactivates the result panel.
            MCQ_Result.SetActive(false);

            // Re-enters the current state to retry the question.
            Enter();

        }

        private void submit()
        {
            // Checks if only the fourth option is selected for a correct answer.
            if (mcqOptionA_Btn.isOn == false && mcqOptionB_Btn.isOn == false &&
            mcqOptionC_Btn.isOn == false && mcqOptionD_Btn.isOn == true)
            {
                // Calls the correct answer logic.
                correctAnswer();
            }
            else
            {
                // Calls the wrong answer logic.
                wrongAnswer();
            }
        }

        private void noMistake()
        {
            // Calls the wrong answer logic.
            wrongAnswer();
        }

        private IEnumerator transitionToResultPage()
        {
            // Gets the animator component from the MCQ options panel.
            Animator animator = mcqOptionsParent.GetComponent<Animator>();

            

            float waitAnimationTime = 0f;

            // Triggers the "Out" animation for the options panel.
            animator.SetTrigger("Out");

            // Finds the length of the "MCQ_1_In" animation clip (used for the out transition).
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "MCQ_1_In")
                {
                    waitAnimationTime = clip.length;
                }
            }
            // Waits for the animation to finish.
            yield return new WaitForSeconds(waitAnimationTime);


            // Deactivates the options panel and activates the result panel.
            mcqOptionsParent.SetActive(false);
            MCQ_Result.SetActive(true);

            // Gets the animator for the result panel and triggers the "In" animation.
            animator = MCQ_Result.GetComponent<Animator>();
            animator.SetTrigger("In");

            // Finds the length of the "MCQ_Result_In" animation clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "MCQ_Result_In")
                {
                    waitAnimationTime = clip.length;
                }
            }
            // Waits for the animation to finish.
            yield return new WaitForSeconds(waitAnimationTime);


        }

        private void correctAnswer()
        {
            // Displays the correct header and hides the wrong header.
            resultCorrectHeader.SetActive(true);
            resultWrongHeader.SetActive(false);

            // Sets the text and alignment for a correct answer.
            resultText.horizontalAlignment = HorizontalAlignmentOptions.Center;
            resultText.text = "You correctly identified that the technician is using an unsafe ladder!";

            // Starts the transition to the result page.
            mono.StartCoroutine(transitionToResultPage());
        }

        private void wrongAnswer()
        {
            // Hides the correct header and displays the wrong header.
            resultCorrectHeader.SetActive(false);
            resultWrongHeader.SetActive(true);

            // Checks various conditions to determine the appropriate wrong answer text.
            if (mcqOptionD_Btn.isOn == false && (mcqOptionA_Btn.isOn == true || mcqOptionB_Btn.isOn == true || mcqOptionC_Btn.isOn == true))
            {
                // Text for selecting a wrong option, but not the correct one.
                resultText.horizontalAlignment = HorizontalAlignmentOptions.Center;
                resultText.text = "The actual safety mistakes is to use an unsafe ladder!";
            }
            else if (mcqOptionD_Btn.isOn == true && (mcqOptionA_Btn.isOn == true || mcqOptionB_Btn.isOn == true || mcqOptionC_Btn.isOn == true))
            {
                // Text for selecting the correct option along with wrong ones.
                resultText.horizontalAlignment = HorizontalAlignmentOptions.Center;
                resultText.text = "You selected wrong options as well. The actual safety mistakes is to use an unsafe ladder!";
            }
            else if (mcqOptionA_Btn.isOn == false && mcqOptionB_Btn.isOn == false && mcqOptionC_Btn.isOn == false && mcqOptionD_Btn.isOn == false)
            {
                // Text for selecting "no mistake" when there was a mistake.
                resultText.horizontalAlignment = HorizontalAlignmentOptions.Center;
                resultText.text = "There are ladder safety problems — the ladder must stand steady and on firm ground.";
            }
            

            // Starts the transition to the result page.
            mono.StartCoroutine(transitionToResultPage());
        }

        public void gotoNextScenario()
        {

            // Stops the current audio clip.
            audioLibrary_S3.stops3AudioClip();

            // storing answer for first scenario

            // Resets the stored answer variables.
            player.Scenario_2_Answer_MCQOptionA = false;
            player.Scenario_2_Answer_MCQOptionB = false;
            player.Scenario_2_Answer_MCQOptionC = false;
            player.Scenario_2_Answer_MCQOptionD = false;

            // Transitions the state machine to the feedback state for scenario 3.
            player.playerStateMachine.TransitionTo(player.playerStateMachine.scenario3FeedbackState);
        }

        public void enableRadioButtonsInteraction()
        {
            // Enables interaction for all MCQ toggle buttons.
            mcqOptionA_Btn.interactable = true;
            mcqOptionB_Btn.interactable = true;
            mcqOptionC_Btn.interactable = true;
            mcqOptionD_Btn.interactable = true;
        }

        public void disableRadioButtonsInteraction()
        {
            // Disables interaction for all MCQ toggle buttons.
            mcqOptionA_Btn.interactable = false;
            mcqOptionB_Btn.interactable = false;
            mcqOptionC_Btn.interactable = false;
            mcqOptionD_Btn.interactable = false;
        }

        public void resetRadioButtons()
        {
            // Resets all MCQ toggle buttons to be unchecked.
            mcqOptionA_Btn.isOn = false;
            mcqOptionB_Btn.isOn = false;
            mcqOptionC_Btn.isOn = false;
            mcqOptionD_Btn.isOn = false;
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {

           // Checks if any MCQ option is selected.
           if (mcqOptionA_Btn.isOn || mcqOptionB_Btn.isOn || mcqOptionC_Btn.isOn || mcqOptionD_Btn.isOn)
            {

                // Enables the Submit button if an option is selected and it's not already enabled.
                if (Submit_Btn.interactable == false)
                {
                    Submit_Btn.interactable = true;
                }
                // Disables the No Mistake button.
                if(NoMistake_Btn.interactable == true)
                {
                    NoMistake_Btn.interactable = false;
                }
                
            }
            else
            {
                // Disables the Submit button if no option is selected.
                if (Submit_Btn.interactable == true)
                {
                    Submit_Btn.interactable = false;
                }
                // Enables the No Mistake button.
                if (NoMistake_Btn.interactable == false)
                {
                    NoMistake_Btn.interactable = true;
                }

            }

        }

        public void Exit()
        {
            // code that runs when we exit the state
            // Logs that the state is being exited.
            Debug.Log("Exiting Obj2_Level3_MCQ_2");

            //player.playerStateMachine.Initialize(player.playerStateMachine.scenario2Phase2State);

        }

        public void playButtonClickSound()
        {
            // Starts the coroutine to play the button click sound.
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        IEnumerator playButtonClickSoundAsync()
        {
            // Checks if the button click sound is assigned.
            if (player.ButtonClickSound != null)
            {
                // Plays the button click sound effect.
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound);
                // Waits for the duration of the sound.
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                // Logs a warning if the sound is not assigned.
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }

        private GameObject FindFirstGameObject(string name)
        {
            // Finds all Transform components in the scene, including inactive ones.
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            // Iterates through all transforms to find a GameObject by name.
            foreach (Transform t in transforms)
            {
                // Checks if the current transform's name matches the target name.
                if (t.name == name)
                {
                    // Returns the GameObject of the found transform.
                    return t.gameObject;
                }
            }

            // Returns null if no GameObject with the specified name is found.
            return null;
        }
    }
}