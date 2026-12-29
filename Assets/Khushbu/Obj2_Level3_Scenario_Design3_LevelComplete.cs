using DG.Tweening;
using Suburb;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


namespace DesignPatterns.State
{
    public class Obj2_Level3_Scenario_Design3_LevelComplete : IState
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

        public GameObject LevelCompleteUI;
        public UnityEngine.UI.Button NextLevelButton;
        public UnityEngine.UI.Button RetryLevelButton;

        // pass in any parameters you need in the constructors
        public Obj2_Level3_Scenario_Design3_LevelComplete(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario_Design3_Q3_Feedback");
            // Finds the SimplePlayerController object in the scene.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds the Obj2_Level3_PlayerController object in the scene.
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds the AudioLibrary object in the scene.
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            FindCustom findCustom = new FindCustom();


            // Finds and assigns feedback UI elements.

            LevelCompleteUI = findCustom.findFirstGameObjectFromActiveScene("RecomandationScreen");
            NextLevelButton = findCustom.findFirstGameObjectFromActiveScene("NextLevel_Button").GetComponent<UnityEngine.UI.Button>();
            RetryLevelButton = findCustom.findFirstGameObjectFromActiveScene("RetryLevel_Button").GetComponent<UnityEngine.UI.Button>();

            NextLevelButton.onClick.RemoveAllListeners();
            NextLevelButton.onClick.AddListener(nextLevel);
            RetryLevelButton.onClick.RemoveAllListeners();
            RetryLevelButton.onClick.AddListener(retryLevel);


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

            GameObject targetFeedback = null;
            // Assigns the correct feedback message.
            targetFeedback = LevelCompleteUI;

            targetFeedback.SetActive(true);

            // Sets the initial scale of the target feedback.
            //targetFeedback.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            // Waits for a short duration.
            yield return new WaitForSeconds(0.001f);
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Plays the correct or wrong answer sound.

            // Check the current language and load the appropriate audio clip
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "scenario_LevelComplete_summary")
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
                    if (c.name == "scenario_LevelComplete_summary_Hindi")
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
                    if (c.name == "scenario_LevelComplete_summary_Telugu")
                    {
                        audioClip = c;
                    }
                }
                // Play the English audio clip
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            //mono.StartCoroutine(playCorrectAnswerSoundAsync());


            // Activates the feedback message and animates its scale.

            //targetFeedback.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            // Waits for the animation to complete.
            yield return new WaitForSeconds(0.2f);

        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario_1_Feedback");
            audioLibrary_S3.stops3AudioClip();
            // Transitions the state machine to the next question state.
            //player.playerStateMachine.Initialize(player.playerStateMachine.ScenarioDesign3_Phase3);

        }

        private void retryLevel()
        {
            NextLevelButton.onClick.RemoveAllListeners();
            RetryLevelButton.onClick.RemoveAllListeners();
            NextLevelButton.transform.DOScale(Vector3.zero, 0.25f);
            RetryLevelButton.transform.DOScale(Vector3.zero, 0.25f);
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("Login_Canvas")?.SetActive(true);

            SceneManager.LoadScene("Obj2_Level_3");
        }

        private void nextLevel()
        {
            NextLevelButton.onClick.RemoveAllListeners();
            RetryLevelButton.onClick.RemoveAllListeners();
            NextLevelButton.transform.DOScale(Vector3.zero, 0.25f);
            RetryLevelButton.transform.DOScale(Vector3.zero, 0.25f);
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("Login_Canvas")?.SetActive(true);
            SceneManager.LoadSceneAsync("Obj2_Level_2", LoadSceneMode.Single);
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

    }
}