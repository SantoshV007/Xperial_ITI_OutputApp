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
    public class Obj2_Level3_Scenario3_IntroPreviewAnimation : IState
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

        // pass in any parameters you need in the constructors
        public Obj2_Level3_Scenario3_IntroPreviewAnimation(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario3_IntroPreviewAnimation");
            // Finds the SimplePlayerController component, including inactive objects
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds the Obj2_Level3_PlayerController component, including inactive objects
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds the AudioLibrary component
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            FindCustom findCustom = new FindCustom();

            // Finds and assigns various UI buttons by name
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();

            // Finds and assigns the MCQ options parent GameObject
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            // Finds and assigns MCQ option buttons
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            // Finds and assigns UI position GameObjects
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            // Finds and assigns UI background GameObjects
            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            // Finds and assigns the question panel and text
            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");

            // Activates the Edge UI background and moves it to the visible position
            EdgeUI_BG.SetActive(true);
            // Deactivates the Right Side UI background
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            // Deactivates the MCQ options parent
            mcqOptionsParent.SetActive(false);

            // Deactivates all scenario-related buttons
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(false);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Finds and deactivates the radio buttons parent
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButtonsParent.SetActive(false);

            // Finds and assigns fan models for different scenarios
            Scenario_1_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Normal");
            Scenario_2_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Bent Crack");
            Scenario_3_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Loose Screw");
            // Activates only the fan for the current scenario (Scenario 3)
            Scenario_1_fan.SetActive(false);
            Scenario_2_fan.SetActive(false);
            Scenario_3_fan.SetActive(true);


            // Starts the state process coroutine
            mono.StartCoroutine(stateProcess());


            // Disables the SimplePlayerController
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
            // Disables Android-specific controls if the platform is Android
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
            Debug.Log("Android Controls Off!");
#endif

        }

        // Coroutine to reveal text character by character
        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            // Clears the text initially
            text.text = "";

            // Splits the original text into an array of words
            String[] originalString = originalText.Split(" ");
            // Calculates the time to wait before revealing each word
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            var numCharsRevealed = 0;
            // Loops through each word and adds it to the text
            while (numCharsRevealed < originalString.Length)
            {
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                ++numCharsRevealed;
                // Waits for the calculated duration before revealing the next word
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }
            
        }

        // Coroutine for the main state process
        IEnumerator stateProcess()
        {
            // Finds the Animator component of the "Part_1" GameObject
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            // Sets the question text
            QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";

            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Sets the animator boolean to start the camera animation
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", true);
            
            // Finds the length of the "Obj2_Lvl3_FanPreviewCameraPosition" animation clip
            foreach(AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if(clip.name == "Obj2_Lvl3_FanPreviewCameraPosition")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", false);


            // Removes existing listeners and adds a new one to the Play button
            PlayButton.onClick.RemoveAllListeners();
            PlayButton.onClick.AddListener(() =>
            {
                playButtonClickSound();
                mono.StartCoroutine(startFanPreviewAnimation());
            });

            // Activates the Play button
            PlayButton.gameObject.transform.parent.gameObject.SetActive(true);

            //Exit();
        }

        // Coroutine to start the fan preview animation
        IEnumerator startFanPreviewAnimation()
        {
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Checks the current language and plays the corresponding audio clip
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


            // Finds the Animator component
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            // Deactivates the Play button
            PlayButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Animates the UI background to hide
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            // Waits for the animation to finish
            yield return new WaitForSeconds(0.5f);
                         

            audioClip = null;
            float waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the first fan animation
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", true);

            // Finds the length of the "Obj2_Lvl3_FanP1toPreview" animation clip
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


            // Deactivates both UI backgrounds
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);


            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the second fan animation
            animator.SetBool("Obj2_Lvl3_FanPreview", true);

            // Finds the length of the "Obj2_Lvl3_FanPreview" animation clip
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




            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the third fan animation
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", true);

            // Finds the length of the "Obj2_Lvl3_FanPreviewToP1" animation clip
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


            // Deactivates the Next button and activates the All Clear and Fan Preview buttons
            NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);

            // Activates the Edge UI background and animates it to the visible position
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            // Waits for the animation to finish
            yield return new WaitForSeconds(0.5f);

            

            // Exits the current state
            Exit();
        }

        // Coroutine to play a series of voiceovers with subtitles
        private IEnumerator playVOinSeries()
        {
            // Finds the Subtitles component
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            // Checks the current language and plays the corresponding audio clips and subtitles
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("In the last module, we observed the following issues while doing visual inspection.", waitTime);
                yield return new WaitForSeconds(waitTime);

                waitTime = 0f;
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
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "In the last module, we observed the following issues while doing visual inspection")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("पिछले मॉड्यूल में, जब हमने पंखे को देखकर जाँच की, तो हमें ये समस्याएँ दिखीं।", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);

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
            Debug.Log("Exiting Obj2_Level3_Scenario3_IntroPreviewAnimation");

            // Initializes the player state machine to the next state
            player.playerStateMachine.Initialize(player.playerStateMachine.scenario3Phase1State);

        }

        // Plays a button click sound
        public void playButtonClickSound()
        {
            // Starts the coroutine to play the sound asynchronously
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        // Coroutine to play the button click sound
        IEnumerator playButtonClickSoundAsync()
        {
            if (player.ButtonClickSound != null)
            {
                // Plays the button click sound once
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound);
                // Waits for the duration of the sound
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }

        // Finds the first active or inactive GameObject with a given name
        private GameObject FindFirstGameObject(string name)
        {
            // Finds all transforms in the scene, including inactive ones
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            // Iterates through all transforms to find a matching name
            foreach (Transform t in transforms)
            {
                if (t.name == name)
                {
                    // Returns the found GameObject
                    return t.gameObject;
                }
            }

            // Returns null if no GameObject is found
            return null;
        }
    }
}