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
    public class Obj2_Level3_Scenario2_IntroPreviewAnimation : IState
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

        public GameObject Scenario_1_fan;
        public GameObject Scenario_2_fan;
        public GameObject Scenario_3_fan;
        public DismantleMechanics dismantleMechanics;

        // pass in any parameters you need in the constructors
        public Obj2_Level3_Scenario2_IntroPreviewAnimation(Obj2_Level3_PlayerController player)
        {
            // Assigns the player controller to this state.
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario2_IntroPreviewAnimation");
            // Finds and assigns the SimplePlayerController.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds and assigns the MonoBehaviour instance.
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds and assigns the AudioLibrary.
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            // Creates a new instance of a custom finder class.
            FindCustom findCustom = new FindCustom();

            // Finds and assigns various UI buttons by name.
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();

            // Finds and assigns the MCQ options parent GameObject.
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            // Finds and assigns the MCQ option buttons.
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            // Finds and assigns the UI position transforms for options.
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            // Finds and assigns the UI position transforms for background elements.
            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            // Finds and assigns the UI background GameObjects.
            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            // Finds and assigns the question panel and text.
            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");

            // Sets the Edge UI background to active and moves it to the visible position.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            // Hides the MCQ options.
            mcqOptionsParent.SetActive(false);

            // Hides all the main control buttons.
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Finds and hides the radio button parent.
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButtonsParent.SetActive(false);

            // Finds and sets the active state for the different fan scenarios.
            Scenario_1_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Normal");
            Scenario_2_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Bent Crack");
            Scenario_3_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Loose Screw");
            Scenario_1_fan.SetActive(false);
            Scenario_2_fan.SetActive(true);
            Scenario_3_fan.SetActive(false);

            dismantleMechanics = GameObject.FindFirstObjectByType<DismantleMechanics>();
            dismantleMechanics.tagSystemController.OriginalUtilityMachineObject = Scenario_2_fan;
            dismantleMechanics.tagSystemController.UtilityMachineObject = Scenario_2_fan;
            dismantleMechanics.tagSystemController.currentMainObject = Scenario_2_fan;
            dismantleMechanics.tagSystemController.currentSelectedPart = null;
            dismantleMechanics.StartProcedure(Scenario_2_fan);


            // Starts the main coroutine for the state's process.
            mono.StartCoroutine(stateProcess());


            // Disables the simple player controller.
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Deactivates Android-specific controls.
            simplePlayerController.AndroidArrowObj.SetActive(false);
           Debug.Log("Android Controls Off!");
#endif

        }

        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            // Clears the text initially.
            text.text = "";

            // Splits the original text into words.
            String[] originalString = originalText.Split(" ");
            // Calculates the time to wait before revealing each word.
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            var numCharsRevealed = 0;
            // Loops through each word and reveals it.
            while (numCharsRevealed < originalString.Length)
            {
                // Appends the next word to the text.
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                ++numCharsRevealed;
                // Waits for the calculated duration.
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }
            
        }

        IEnumerator stateProcess()
        {
            // Finds the animator component.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            // Sets the question text.
            QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";

            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Sets the boolean parameter to trigger the camera animation.
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", true);
            
            // Finds the duration of the animation clip.
            foreach(AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if(clip.name == "Obj2_Lvl3_FanPreviewCameraPosition")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to complete.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the boolean parameter.
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", false);


            // Clears and adds a listener to the Play button.
            PlayButton.onClick.RemoveAllListeners();
            PlayButton.onClick.AddListener(() =>
            {
                // Plays a button click sound and starts the fan preview animation.
                playButtonClickSound();
                mono.StartCoroutine(startFanPreviewAnimation());
            });

            // Makes the Play button visible.
            PlayButton.gameObject.transform.parent.gameObject.SetActive(true);

            //Exit();
        }

        IEnumerator startFanPreviewAnimation()
        {
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Checks the current language.
            if (CommonScript.Languagesstr == "english")
            {
                // Finds and assigns the English audio clip.
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Scenario_Question_Fan_Animation_VO")
                    {
                        audioClip = c;
                    }
                }
                // Plays the audio clip and gets its duration.
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            // Hindi language condition.
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                // Finds and assigns the Hindi audio clip.
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Take a close look at the fan. Identify any areas that appear damaged or out of place.")
                    {
                        audioClip = c;
                    }
                }
                // Plays the audio clip.
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
                //yield return new WaitForSeconds(waitTime);
            }


            // Gets the animator component again.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            // Hides the Play button.
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Animates the Edge UI background to a hidden position.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // Waits for the animation to complete.
            yield return new WaitForSeconds(0.5f);
                        

            audioClip = null;
            float waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the fan animation from P1 to Preview.
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", true);

            // Finds the duration of the animation.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP1toPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to complete.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animation parameter.
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", false);


            // Hides the UI backgrounds.
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);


            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the fan preview animation.
            animator.SetBool("Obj2_Lvl3_FanPreview", true);

            // Finds the duration of the animation.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to complete.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animation parameter.
            animator.SetBool("Obj2_Lvl3_FanPreview", false);




            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the fan animation from Preview back to P1.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", true);

            // Finds the duration of the animation.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewToP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to complete.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animation parameter.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", false);


            // Hides the Next button and shows the All Clear and Fan Preview buttons.
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);

            // Makes the Edge UI background visible and animates it to the visible position.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            // Waits for the animation to complete.
            yield return new WaitForSeconds(0.5f);

            

            // Exits the current state.
            Exit();
        }

        private IEnumerator playVOinSeries()
        {
            // Finds the Subtitles component.
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Checks the language.
            if (CommonScript.Languagesstr == "english")
            {
                // Finds the English audio clip.
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                // Plays the audio clip and shows the corresponding subtitle.
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("In the last module, we observed the following issues while doing visual inspection.", waitTime);
                yield return new WaitForSeconds(waitTime);

                waitTime = 0f;
                // Repeats the process for subsequent audio clips and subtitles.
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5b_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Burn - This could be seen as discoloration, melted component or scorch marks.", waitTime);
                yield return new WaitForSeconds(waitTime);

                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5c_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Crack - This is identified by visible fractures or splits on the fan blades or housing.", waitTime);
                yield return new WaitForSeconds(waitTime);

                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5d_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Bend - Visibly deformation of the fan blade or structure.", waitTime);
                yield return new WaitForSeconds(waitTime);

            }
            // Hindi language condition.
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                // Finds the Hindi audio clip.
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "In the last module, we observed the following issues while doing visual inspection")
                    {
                        audioClip = c;
                    }
                }
                // Plays the audio and shows the subtitle.
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("पिछले मॉड्यूल में, जब हमने पंखे को देखकर जाँच की, तो हमें ये समस्याएँ दिखीं।", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);

                // Repeats the process for subsequent audio clips and subtitles in Hindi.
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Burn - This could be seen as discoloration, melted component or scorch marks.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("जलना - यह रंग बदलने, हिस्सों के पिघलने या जलने के निशान से समझा जा सकता है।", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);

                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Crack - This is identified by visible fractures or splits on the fan blades or housing.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("दरार - यह पंखे की ब्लेड या बॉडी पर साफ दिखाई देने वाली टूट-फूट या दरार से पहचानी जाती है। ", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);

                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Bend - Visibly deformation of the fan blade or structure.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("टेढ़ापन - जब ब्लेड या पंखे का ढाँचा मुड़ा या टेढ़ा दिखे।", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);
            }


        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario2_IntroPreviewAnimation");

            // Transitions the player's state machine to the next state, scenario2Phase1State.
            player.playerStateMachine.Initialize(player.playerStateMachine.scenario2Phase1State);

        }

        public void playButtonClickSound()
        {
            // Starts a coroutine to play the button click sound.
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        IEnumerator playButtonClickSoundAsync()
        {
            // Checks if the button click sound is assigned.
            if (player.ButtonClickSound != null)
            {
                // Plays the button click sound once.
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

        private GameObject FindFirstGameObject(string name)
        {
            // Finds all active and inactive Transform components in the scene.
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            // Iterates through each transform to find a GameObject with a matching name.
            foreach (Transform t in transforms)
            {
                if (t.name == name)
                {
                    // Returns the GameObject if a match is found.
                    return t.gameObject;
                }
            }

            // Returns null if no matching GameObject is found.
            return null;
        }
    }
}