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
    public class Obj2_Level3_Scenario_Design3_Q2_Feedback : IState
    {
        private Obj2_Level3_PlayerController player;
        public GameObject Intro_UIScreen;
        public GameObject IntroVideo;
        public SimplePlayerController simplePlayerController;
        //public AudioSource audioSource;
        public GameObject Intro_BtnClick;
        MonoBehaviour mono;
        public GameObject TransitionAnimation;
        public GameObject Intro_Transations;
        //Leve1TemplateData TemplateData;
        private Camera fpsCamera;
        AudioLibrary audioLibrary_S3;
        public AudioClip IntroproblemstatementVO;

        public GameObject Feedback_UI;
        public GameObject Feedback_1;
        public GameObject Feedback_2;
        public GameObject Feedback_3;
        public GameObject Feedback_4;
        public GameObject Feedback_5;
        public GameObject Feedback_6;
        public GameObject Feedback_7;
        public GameObject Feedback_8;
        public GameObject Feedback_9;
        public GameObject Feedback_10;
        public GameObject Feedback_11;
        public GameObject Feedback_12;
        public GameObject Feedback_13;
        public GameObject Feedback_14;
        public GameObject Feedback_15;
        public GameObject Feedback_16;
        public GameObject Feedback_17;
        public GameObject Feedback_18;
        public GameObject Feedback_19;
        public GameObject Feedback_20;
        public GameObject Feedback_21;
        public Button FeedbackClose_Button;
        public Button FeedbackRetry_Button;
        public Button FeedbackExit_Button;


        // pass in any parameters you need in the constructors
        public Obj2_Level3_Scenario_Design3_Q2_Feedback(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario_Design3_Q2_Feedback");
            // Finds the SimplePlayerController object in the scene.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds the Obj2_Level3_PlayerController object in the scene.
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds the AudioLibrary object in the scene.
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            FindCustom findCustom = new FindCustom();


            // Finds and assigns feedback UI elements.
            Feedback_UI = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_UI");
            Feedback_1 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_1");
            Feedback_2 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_2");
            Feedback_3 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_3");
            Feedback_4 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_4");
            Feedback_5 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_5");
            Feedback_6 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_6");
            Feedback_7 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_7");
            Feedback_8 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_8");
            Feedback_9 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_9");
            Feedback_10 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_10");
            Feedback_11 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_11");
            Feedback_12 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_12");
            Feedback_13 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_13");
            Feedback_14 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_14");
            Feedback_15 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_15");
            Feedback_16 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_16");
            Feedback_17 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_17");
            Feedback_18 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_18");
            Feedback_19 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_19");
            Feedback_20 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_20");
            Feedback_21 = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_21");
            FeedbackClose_Button = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_Close_Button").GetComponent<Button>();
            FeedbackRetry_Button = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_Retry_Button").GetComponent<Button>();
            FeedbackExit_Button = findCustom.findFirstGameObjectFromActiveScene("Design3Feedback_Exit_Button").GetComponent<Button>();


            mono.StartCoroutine(enableFeedbackPage());


            // Disables player controls.
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Disables Android specific controls if on Android platform.
            simplePlayerController.AndroidArrowObj.SetActive(false);
            Debug.Log("Android Controls Off!");
#endif

        }

        // Coroutine to enable and display the feedback page.
        public IEnumerator enableFeedbackPage()
        {
            // Sets the feedback UI to active and all individual feedback messages to inactive.
            Feedback_UI.SetActive(true);
            Feedback_1.SetActive(false);
            Feedback_2.SetActive(false);
            Feedback_3.SetActive(false);
            Feedback_4.SetActive(false);
            Feedback_5.SetActive(false);
            Feedback_6.SetActive(false);
            Feedback_7.SetActive(false);
            Feedback_8.SetActive(false);
            Feedback_9.SetActive(false);
            Feedback_10.SetActive(false);
            Feedback_11.SetActive(false);
            Feedback_12.SetActive(false);
            Feedback_13.SetActive(false);
            Feedback_14.SetActive(false);
            Feedback_15.SetActive(false);
            Feedback_16.SetActive(false);
            Feedback_17.SetActive(false);
            Feedback_18.SetActive(false);
            Feedback_19.SetActive(false);
            Feedback_20.SetActive(false);
            Feedback_21.SetActive(false);
            GameObject targetFeedback = null;
            bool isCorrectAnswer = false;

            // Waits for a short duration.
            yield return new WaitForSeconds(0.5f);

            // Checks the player's answers to determine if it's correct.
            if (player.Scenario_Design3_Answer_MCQOptionA == false &&
                player.Scenario_Design3_Answer_MCQOptionB == false &&
                player.Scenario_Design3_Answer_MCQOptionC == false &&
                player.Scenario_Design3_Answer_MCQOptionD == true)
            {
                // Assigns the correct feedback message.
                targetFeedback = Feedback_18;
                isCorrectAnswer = true;
            }
            else if (player.Scenario_Design3_Answer_MCQOptionA == false &&
                player.Scenario_Design3_Answer_MCQOptionB == false &&
                player.Scenario_Design3_Answer_MCQOptionC == false &&
                player.Scenario_Design3_Answer_MCQOptionD == false)
            {
                // Assigns the incorrect feedback message.
                targetFeedback = Feedback_19;
            }
            else if (player.Scenario_Design3_Answer_MCQOptionD == true &&
               (player.Scenario_Design3_Answer_MCQOptionB == true ||
               player.Scenario_Design3_Answer_MCQOptionC == true ||
               player.Scenario_Design3_Answer_MCQOptionA == true))
            {
                // Assigns the incorrect feedback message.
                targetFeedback = Feedback_20;
            }
            else if (player.Scenario_Design3_Answer_MCQOptionD == false &&
               (player.Scenario_Design3_Answer_MCQOptionB == true ||
               player.Scenario_Design3_Answer_MCQOptionC == true ||
               player.Scenario_Design3_Answer_MCQOptionA == true))
            {
                // Assigns the incorrect feedback message.
                targetFeedback = Feedback_21;
            }

            // Sets the initial scale of the target feedback.
            targetFeedback.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            // Waits for a short duration.
            yield return new WaitForSeconds(0.001f);
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Plays the correct or wrong answer sound.
            if (isCorrectAnswer)
            {
                // Check the current language and load the appropriate audio clip
                if (CommonScript.Languagesstr == "english")
                {
                    foreach (AudioClip c in player.VoiceOverClips)
                    {
                        if (c.name == "Design3_Q2correct")
                        {
                            audioClip = c;
                        }
                    }
                    // Play the English audio clip
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                }
                else if (CommonScript.Languagesstr == "Hindi")
                {
                    foreach (AudioClip c in player.HindiVoiceOverClips)
                    {
                        if (c.name == "Design3_Q2correct_Hindi")
                        {
                            audioClip = c;
                        }
                    }
                    // Play the English audio clip
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                }
                else if (CommonScript.Languagesstr == "Telugu")
                {
                    foreach (AudioClip c in player.TeluguVoiceOverClips)
                    {
                        if (c.name == "Design3_Q2correct_Telugu")
                        {
                            audioClip = c;
                        }
                    }
                    // Play the English audio clip
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                }
                //mono.StartCoroutine(playCorrectAnswerSoundAsync());
            }
            else
            {
                if (CommonScript.Languagesstr == "english")
                {
                    string nameVO = "";
                    if (targetFeedback.name == Feedback_19.name)
                    {
                        nameVO = "Design3Q2wrongpath3";
                    }
                    else if (targetFeedback.name == Feedback_20.name)
                    {
                        nameVO = "Design3Q2wrongpath2";
                    }
                    else if (targetFeedback.name == Feedback_21.name)
                    {
                        nameVO = "Design3Q2wrongpath1";
                    }
                    foreach (AudioClip c in player.VoiceOverClips)
                    {
                        if (c.name == nameVO)
                        {
                            audioClip = c;
                        }
                    }
                    // Play the English audio clip
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                }
                else if (CommonScript.Languagesstr == "Hindi")
                {
                    string nameVO = "";
                    if (targetFeedback.name == Feedback_19.name)
                    {
                        nameVO = "Design3Q2wrongpath3_Hindi";
                    }
                    else if (targetFeedback.name == Feedback_20.name)
                    {
                        nameVO = "Design3Q2wrongpath2_Hindi";
                    }
                    else if (targetFeedback.name == Feedback_21.name)
                    {
                        nameVO = "Design3Q2wrongpath1_Hindi";
                    }
                    foreach (AudioClip c in player.HindiVoiceOverClips)
                    {
                        if (c.name == nameVO)
                        {
                            audioClip = c;
                        }
                    }
                    // Play the English audio clip
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                }
                else if (CommonScript.Languagesstr == "Telugu")
                {
                    string nameVO = "";
                    if (targetFeedback.name == Feedback_19.name)
                    {
                        nameVO = "Design3Q2wrongpath3_Telugu";
                    }
                    else if (targetFeedback.name == Feedback_20.name)
                    {
                        nameVO = "Design3Q2wrongpath2_Telugu";
                    }
                    else if (targetFeedback.name == Feedback_21.name)
                    {
                        nameVO = "Design3Q2wrongpath1_Telugu";
                    }
                    foreach (AudioClip c in player.TeluguVoiceOverClips)
                    {
                        if (c.name == nameVO)
                        {
                            audioClip = c;
                        }
                    }
                    // Play the English audio clip
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                }
                //mono.StartCoroutine(playWrongAnswerSoundAsync());
            }

            // Activates the feedback message and animates its scale.
            targetFeedback.SetActive(true);
            targetFeedback.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Waits for the animation to complete.
            yield return new WaitForSeconds(0.2f);


            // Removes all existing listeners from the feedback buttons.
            FeedbackClose_Button.onClick.RemoveAllListeners();
            FeedbackRetry_Button.onClick.RemoveAllListeners();

            // Sets the initial scale of the feedback buttons.
            FeedbackClose_Button.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            FeedbackRetry_Button.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            FeedbackExit_Button.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            // Waits for a short duration.
            yield return new WaitForSeconds(0.001f);


            // Manages the visibility of the feedback buttons based on the question order list.
            if (Obj2_Level3_PlayerController.QuestionNumberOrderList.Count > 0)
            {
                FeedbackClose_Button.gameObject.SetActive(true);
            }
            else
            {
                FeedbackClose_Button.gameObject.SetActive(false);
                FeedbackExit_Button.gameObject.SetActive(true);
            }
            FeedbackRetry_Button.gameObject.SetActive(true);

            yield return new WaitForSeconds(waitTime);
            // Animates the scale of the feedback buttons.
            FeedbackClose_Button.transform.DOScale(new Vector3(0.001f, 0.001f, 0.001f), 0.2f).SetEase(Ease.InOutBounce);
            FeedbackRetry_Button.transform.DOScale(new Vector3(0.001f, 0.001f, 0.001f), 0.2f).SetEase(Ease.InOutBounce);
            if (Obj2_Level3_PlayerController.QuestionNumberOrderList.Count == 0)
            {
                FeedbackExit_Button.transform.DOScale(new Vector3(0.001f, 0.001f, 0.001f), 0.2f).SetEase(Ease.InOutBounce);
            }
            // Waits for the animation to complete.
            yield return new WaitForSeconds(0.2f);

            // Adds listeners to the feedback buttons.
            FeedbackClose_Button.onClick.AddListener(() =>
            {
                FeedbackClose_Button.gameObject.SetActive(false);
                FeedbackRetry_Button.gameObject.SetActive(false);
                FeedbackExit_Button.gameObject.SetActive(false);
                playButtonClickSound();
                disableFeedbackPage();
                Exit();
            });

            FeedbackRetry_Button.onClick.AddListener(() =>
            {
                FeedbackClose_Button.gameObject.SetActive(false);
                FeedbackRetry_Button.gameObject.SetActive(false);
                FeedbackExit_Button.gameObject.SetActive(false);
                playButtonClickSound();
                disableFeedbackPage();
                RestartQuestion();
            });
        }

        // Deactivates all feedback UI elements.
        public void disableFeedbackPage()
        {
            Feedback_UI.SetActive(false);
            Feedback_1.SetActive(false);
            Feedback_2.SetActive(false);
            Feedback_3.SetActive(false);
            Feedback_4.SetActive(false);
            Feedback_5.SetActive(false);
            Feedback_6.SetActive(false);
            Feedback_7.SetActive(false);
            Feedback_8.SetActive(false);
            Feedback_9.SetActive(false);
            Feedback_10.SetActive(false);
            Feedback_11.SetActive(false);
            Feedback_12.SetActive(false);
            Feedback_13.SetActive(false);
            Feedback_14.SetActive(false);
            Feedback_15.SetActive(false);
            Feedback_16.SetActive(false);
            Feedback_17.SetActive(false);
            Feedback_18.SetActive(false);
            Feedback_19.SetActive(false);
            Feedback_20.SetActive(false);
            Feedback_21.SetActive(false);
        }

        public void RestartQuestion()
        {
            Debug.Log("Exiting Obj2_Level3_Scenario_Design3_Q2_Feedback");
            audioLibrary_S3.stops3AudioClip();
            // Initializes the state machine to a new state and resets player data.
            player.playerStateMachine.Initialize(player.playerStateMachine.ScenarioDesign3_Phase2);
        }

        // Method to transition to the next scenario.
        public void gotoNextScenario()
        {
            //player.playerStateMachine.TransitionTo(player.playerStateMachine.introductionState);
        }


        // per-frame logic, include condition to transition to a new state
        public void Update()
        {

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario_Design3_Q2_Feedback");
            audioLibrary_S3.stops3AudioClip();
            // Transitions the state machine to the next question state.
            //player.playerStateMachine.Initialize(player.playerStateMachine.ScenarioDesign3_Phase3);
            player.playerStateMachine.Initialize(player.SetupNextQuestionState());

        }

        // Plays the button click sound.
        public void playButtonClickSound()
        {
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        // Coroutine to play the button click sound asynchronously.
        IEnumerator playButtonClickSoundAsync()
        {
            if (player.ButtonClickSound != null)
            {
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound);
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }

        // Coroutine to play the correct answer sound asynchronously.
        IEnumerator playCorrectAnswerSoundAsync()
        {
            if (player.ButtonClickSound != null)
            {
                player.soundEffectAudioSource.PlayOneShot(player.CorrectAnswerSound);
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                Debug.LogWarning("Correct answer Sound is not assigned in the player controller.");
            }
        }

        // Coroutine to play the wrong answer sound asynchronously.
        IEnumerator playWrongAnswerSoundAsync()
        {
            if (player.ButtonClickSound != null)
            {
                player.soundEffectAudioSource.PlayOneShot(player.WrongAnswerSound);
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                Debug.LogWarning("Wrong answer Sound is not assigned in the player controller.");
            }
        }

        // Finds the first GameObject with a specific name, including inactive ones.
        private GameObject FindFirstGameObject(string name)
        {
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            foreach (Transform t in transforms)
            {
                if (t.name == name)
                {
                    return t.gameObject;
                }
            }

            return null;
        }
    }
}