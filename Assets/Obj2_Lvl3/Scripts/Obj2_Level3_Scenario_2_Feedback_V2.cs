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
    public class Obj2_Level3_Scenario_2_Feedback_V2 : IState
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

        public GameObject ResultPage;
        public GameObject Scenario_1_ResultText;
        public GameObject Scenario_2_ResultText;

        public GameObject Feedback_UI;
        public GameObject Feedback_1;
        public GameObject Feedback_2;
        public GameObject Feedback_3;
        public GameObject Feedback_4;
        public GameObject Feedback_5;
        public GameObject Feedback_6;
        public GameObject Feedback_6a;
        public GameObject Feedback_7;
        public GameObject Feedback_8;
        public GameObject Feedback_9;
        public GameObject Feedback_10;
        public GameObject Feedback_10a;
        public GameObject Feedback_11;
        public GameObject Feedback_12;
        public GameObject Feedback_13;
        public GameObject Feedback_14;
        public GameObject Feedback_15;
        public Button FeedbackClose_Button;
        public Button FeedbackRetry_Button;
        public Button FeedbackExit_Button;

        public GameObject Scenario_1_fan;
        public GameObject Scenario_2_fan;
        public GameObject Scenario_3_fan;

        public DismantleMechanics dismantleMechanics;

        public GameObject Phase1_UI;
        public GameObject Phase2_UI;


        // pass in any parameters you need in the constructors
        public Obj2_Level3_Scenario_2_Feedback_V2(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario_2_Feedback_V2");
            // Finds the SimplePlayerController object in the scene.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds the Obj2_Level3_PlayerController object in the scene.
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds the AudioLibrary object in the scene.
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            FindCustom findCustom = new FindCustom();

            // Finds and assigns various UI buttons.
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("MarkError_Button_V2").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("AllClear_Button_V2").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();

            // Finds and assigns MCQ UI elements.
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            Phase1_UI = findCustom.findFirstGameObjectFromActiveScene("MCQ_UI_V2_Canvas");
            Phase2_UI = findCustom.findFirstGameObjectFromActiveScene("UI_BG_Canvas");

            // Finds and assigns UI position points.
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            // Finds and assigns background UI position points.
            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            // Finds and assigns background UI GameObjects.
            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            // Finds and assigns question UI elements.
            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");

            QuestionPanel.SetActive(false);

            // Sets the position of the Edge UI background.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            // Finds and assigns radio button UI elements.
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>();
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>();
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>();
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>();
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>();
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>();

            // Finds and assigns transition screen elements.
            TransitionImage = findCustom.findFirstGameObjectFromActiveScene("TransitionScreen");
            TransitionFullCoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullCover_Point");
            TransitionFullUncoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullUncover_Point");

            // Finds and assigns result page elements.
            ResultPage = findCustom.findFirstGameObjectFromActiveScene("Result_UI");
            Scenario_1_ResultText = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_Result_Text");
            Scenario_2_ResultText = findCustom.findFirstGameObjectFromActiveScene("Scenario_2_Result_Text");

            // Finds and assigns fan models for different scenarios.
            Scenario_1_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Normal");
            Scenario_2_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Bent Crack");
            Scenario_3_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Loose Screw");

            dismantleMechanics = GameObject.FindFirstObjectByType<DismantleMechanics>();


            // Finds and assigns feedback UI elements.
            Feedback_UI = findCustom.findFirstGameObjectFromActiveScene("Feedback_UI");
            Feedback_1 = findCustom.findFirstGameObjectFromActiveScene("Feedback_1");
            Feedback_2 = findCustom.findFirstGameObjectFromActiveScene("Feedback_2");
            Feedback_3 = findCustom.findFirstGameObjectFromActiveScene("Feedback_3");
            Feedback_4 = findCustom.findFirstGameObjectFromActiveScene("Feedback_4");
            Feedback_5 = findCustom.findFirstGameObjectFromActiveScene("Feedback_5");
            Feedback_6 = findCustom.findFirstGameObjectFromActiveScene("Feedback_6");
            Feedback_6a = findCustom.findFirstGameObjectFromActiveScene("Feedback_6a");
            Feedback_7 = findCustom.findFirstGameObjectFromActiveScene("Feedback_7");
            Feedback_8 = findCustom.findFirstGameObjectFromActiveScene("Feedback_8");
            Feedback_9 = findCustom.findFirstGameObjectFromActiveScene("Feedback_9");
            Feedback_10 = findCustom.findFirstGameObjectFromActiveScene("Feedback_10");
            Feedback_10a = findCustom.findFirstGameObjectFromActiveScene("Feedback_10a");
            Feedback_11 = findCustom.findFirstGameObjectFromActiveScene("Feedback_11");
            Feedback_12 = findCustom.findFirstGameObjectFromActiveScene("Feedback_12");
            Feedback_13 = findCustom.findFirstGameObjectFromActiveScene("Feedback_13");
            Feedback_14 = findCustom.findFirstGameObjectFromActiveScene("Feedback_14");
            Feedback_15 = findCustom.findFirstGameObjectFromActiveScene("Feedback_15");
            FeedbackClose_Button = findCustom.findFirstGameObjectFromActiveScene("Feedback_Close_Button").GetComponent<Button>();
            FeedbackRetry_Button = findCustom.findFirstGameObjectFromActiveScene("Feedback_Retry_Button").GetComponent<Button>();
            FeedbackExit_Button = findCustom.findFirstGameObjectFromActiveScene("Feedback_Exit_Button").GetComponent<Button>();

            // Starts the state process coroutine.
            mono.StartCoroutine(stateProcess());


            // Disables player controls.
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Disables Android specific controls if on Android platform.
            simplePlayerController.AndroidArrowObj.SetActive(false);
            Debug.Log("Android Controls Off!");
#endif

        }

        // Coroutine to reveal text word by word.
        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            text.text = "";

            String[] originalString = originalText.Split(" ");
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            var numCharsRevealed = 0;
            while (numCharsRevealed < originalString.Length)
            {
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                ++numCharsRevealed;
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }

        }

        // Main coroutine for the state's process.
        IEnumerator stateProcess()
        {
            // Gets the animator from the "Part_1" GameObject.
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("DismantleButtonsCanvas").SetActive(false);
            Phase1_UI.SetActive(false);

            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Sets a boolean in the animator to start an animation.
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition_V2", true);

            // Finds the duration of the "Obj2_Lvl3_FanPreviewCameraPosition" animation.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewCameraPosition_V2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to complete.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition_V2", false);


            // Starts the coroutine to enable the feedback page.
            mono.StartCoroutine(enableFeedbackPage());

            // Waits for a short duration.
            yield return new WaitForSeconds(0.1f);

            // Manages the MCQ options UI.
            mcqOptionsParent.SetActive(true);
            mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0f);
            yield return new WaitForSeconds(0.1f);
            mcqOptionsParent.SetActive(false);

            // Sets the visibility and position of various UI elements.
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);

            Phase2_UI.SetActive(true);

            //FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            //NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            //AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            // Sets the question text.
            QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            mcqOptionsParent.SetActive(false);

            // Resets the radio buttons and MCQ options.
            resetRadioButtons();
            resetMCQOptions();

            // Deactivates the radio button parent GameObject.
            RadioButtonsParent.SetActive(false);

            // Sets the active fan model for the scenario.
            Scenario_1_fan.SetActive(false);
            Scenario_2_fan.SetActive(true);
            Scenario_3_fan.SetActive(false);
            //yield return new WaitForSeconds(0.5f);


            yield return null;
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
            Feedback_6a.SetActive(false);
            Feedback_7.SetActive(false);
            Feedback_8.SetActive(false);
            Feedback_9.SetActive(false);
            Feedback_10.SetActive(false);
            Feedback_10a.SetActive(false);
            Feedback_11.SetActive(false);
            Feedback_12.SetActive(false);
            Feedback_13.SetActive(false);
            Feedback_14.SetActive(false);
            Feedback_15.SetActive(false);

            GameObject targetFeedback = null;
            bool isCorrectAnswer = false;

            // Waits for a short duration.
            yield return new WaitForSeconds(0.5f);


            bool areCorrectPartsSelected = true;
            bool isWrongPartSelected = false;
            string feedbackVoiceOverName = "";

            string bentBladePartName = "full_pakha4";
            string crackBladePartName = "polySurface495 (2)";

            List<string> selectedPartsList = new List<string>();

            FindCustom findCustom = new FindCustom();

            foreach (TagHolder tagHolder in findCustom.FindChildrenWithComponent<TagHolder>(dismantleMechanics.tagSystemController.UtilityMachineObject))
            {
                RuntimeBoundsHighlighterAllChildren highlighter = tagHolder.gameObject.GetComponent<RuntimeBoundsHighlighterAllChildren>();
                if (highlighter != null)
                {
                    if (highlighter.showBounds == true)
                    {
                        selectedPartsList.Add(tagHolder.gameObject.name);
                    }
                    if (tagHolder.isAnswerPart == false && highlighter.showBounds == true)
                    {
                        isWrongPartSelected = true;
                    }
                    if (tagHolder.isAnswerPart == true && highlighter.showBounds == false)
                    {
                        areCorrectPartsSelected = true;
                    }
                }

            }

            if (selectedPartsList.Count == 0)
            {
                areCorrectPartsSelected = false;
            }


            // Checks the player's answers to determine if it's correct.

            // Checks the player's answers and determines which feedback to show.
            if (areCorrectPartsSelected == true &&
                isWrongPartSelected == false &&
                selectedPartsList.Count == 2 &&

                player.Scenario_2_Answer_MCQOptionA == true &&
                player.Scenario_2_Answer_MCQOptionB == false &&
                player.Scenario_2_Answer_MCQOptionC == false &&
                player.Scenario_2_Answer_MCQOptionD == false &&
                player.Scenario_2_Answer_MCQOptionE == true &&
                player.Scenario_2_Answer_MCQOptionF == false)
            {
                targetFeedback = Feedback_3;
                isCorrectAnswer = true;
                feedbackVoiceOverName = "Scenario_Design1Q3correct";
            }
            else if (areCorrectPartsSelected == false &&
                isWrongPartSelected == false &&

                player.Scenario_2_Answer_MCQOptionA == false &&
                player.Scenario_2_Answer_MCQOptionB == false &&
                player.Scenario_2_Answer_MCQOptionC == false &&
                player.Scenario_2_Answer_MCQOptionD == false &&
                player.Scenario_2_Answer_MCQOptionE == false &&
                player.Scenario_2_Answer_MCQOptionF == false)
            {
                targetFeedback = Feedback_4;
                feedbackVoiceOverName = "ScenarioQ3wrong path 1";
            }
            else if (areCorrectPartsSelected == true &&
                isWrongPartSelected == false &&
                selectedPartsList.Count == 2 &&

                player.Scenario_2_Answer_MCQOptionA == true &&
                player.Scenario_2_Answer_MCQOptionE == false)
            {
                targetFeedback = Feedback_5;
                feedbackVoiceOverName = "ScenarioQ3wrong path 2";
            }
            else if (areCorrectPartsSelected == true &&
                isWrongPartSelected == false &&
                selectedPartsList.Count == 2 &&

                player.Scenario_2_Answer_MCQOptionA == false &&
                player.Scenario_2_Answer_MCQOptionE == true)
            {
                targetFeedback = Feedback_6;
                feedbackVoiceOverName = "ScenarioQ3wrong path 3";
            }
            else if (areCorrectPartsSelected == true &&
                isWrongPartSelected == false &&
                selectedPartsList.Count == 2 &&

                (player.Scenario_2_Answer_MCQOptionA == true ||
                player.Scenario_2_Answer_MCQOptionB == true ||
                player.Scenario_2_Answer_MCQOptionC == true ||
                player.Scenario_2_Answer_MCQOptionD == true ||
                player.Scenario_2_Answer_MCQOptionE == true ||
                player.Scenario_2_Answer_MCQOptionF == true))
            {
                targetFeedback = Feedback_6a;
                feedbackVoiceOverName = "Feedback_6a";
            }
            else if (selectedPartsList.Contains(crackBladePartName) == false &&
                selectedPartsList.Contains(bentBladePartName) == true &&
                player.Scenario_2_Answer_MCQOptionA == true)
            {
                targetFeedback = Feedback_7;
                feedbackVoiceOverName = "ScenarioQ3wrong path 4";
            }
            else if (selectedPartsList.Contains(crackBladePartName) == true &&
                selectedPartsList.Contains(bentBladePartName) == false &&
                player.Scenario_2_Answer_MCQOptionE == true)
            {
                targetFeedback = Feedback_8;
                feedbackVoiceOverName = "ScenarioQ3wrong path 5";
            }
            else if ((selectedPartsList.Contains(crackBladePartName) == true &&
                selectedPartsList.Count == 1 &&

                ((player.Scenario_2_Answer_MCQOptionA ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionB ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionC ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionD ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionE ? 0 : 0) +
                (player.Scenario_2_Answer_MCQOptionF ? 1 : 0)
                == 1)) ||
                (selectedPartsList.Contains(bentBladePartName) == true &&
                selectedPartsList.Count == 1 &&

                ((player.Scenario_2_Answer_MCQOptionA ? 0 : 0) +
                (player.Scenario_2_Answer_MCQOptionB ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionC ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionD ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionE ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionF ? 1 : 0)
                == 1)))
            {
                targetFeedback = Feedback_9;
                feedbackVoiceOverName = "ScenarioQ3wrong path 6";
            }
            else if (areCorrectPartsSelected == true &&
                isWrongPartSelected == false &&
                selectedPartsList.Count == 2 &&

                ((player.Scenario_2_Answer_MCQOptionA == false &&
                player.Scenario_2_Answer_MCQOptionE == false) &&
                (player.Scenario_2_Answer_MCQOptionB == true ||
                player.Scenario_2_Answer_MCQOptionC == true ||
                player.Scenario_2_Answer_MCQOptionD == true ||
                player.Scenario_2_Answer_MCQOptionF == true)))
            {
                targetFeedback = Feedback_10a;
                feedbackVoiceOverName = "ScenarioQ3wrong path 7a";
            }
            else
            {
                targetFeedback = Feedback_10;
                feedbackVoiceOverName = "ScenarioQ3wrong path 7";
            }

            // Sets the initial scale of the target feedback.
            targetFeedback.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            // Waits for a short duration.
            yield return new WaitForSeconds(0.001f);

            // Plays the correct or wrong answer sound.
            if (isCorrectAnswer)
            {
                mono.StartCoroutine(playCorrectAnswerSoundAsync());
            }
            else
            {
                mono.StartCoroutine(playWrongAnswerSoundAsync());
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



            AudioClip audioClip = null;
            float waitTime = 0f;
            // Check the current language and load the appropriate audio clip
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == feedbackVoiceOverName)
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
                    if (c.name == feedbackVoiceOverName + "_Hindi")
                    {
                        audioClip = c;
                    }
                }
                // Play the Hindi audio clip
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);

            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == feedbackVoiceOverName + "_Telugu")
                    {
                        audioClip = c;
                    }
                }
                // Play the Hindi audio clip
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);

            }

            // Wait for the audio to finish
            yield return new WaitForSeconds(waitTime);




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

            dismantleMechanics.removeAllPartsMarkings();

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
            Feedback_6a.SetActive(false);
            Feedback_7.SetActive(false);
            Feedback_8.SetActive(false);
            Feedback_9.SetActive(false);
            Feedback_10.SetActive(false);
            Feedback_10a.SetActive(false);
            Feedback_11.SetActive(false);
            Feedback_12.SetActive(false);
            Feedback_13.SetActive(false);
            Feedback_14.SetActive(false);
            Feedback_15.SetActive(false);
        }

        // Resets the scale and color of MCQ option buttons.
        public void resetMCQOptions()
        {

            mcqOptionA_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionA_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            mcqOptionB_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionB_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            mcqOptionC_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionC_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            mcqOptionD_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionD_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            mcqOptionE_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionE_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);

            mcqOptionF_Button.gameObject.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            mcqOptionF_Button.gameObject.GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
        }

        // Coroutine to animate the camera from position 2 to position 1.
        public IEnumerator cameraP2toP1()
        {
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();


            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Sets a boolean in the animator to start the animation.
            animator.SetBool("Obj2_Lvl3_FanP2toP1", true);

            // Finds the duration of the "Obj2_Lvl3_FanP2toP1" animation.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP2toP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to complete.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanP2toP1", false);
        }

        // Coroutine to start the fan preview animation.
        IEnumerator startFanPreviewAnimation()
        {
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();

            // Disables radio button interaction and hides the parent GameObject.
            disableRadioButtonsInteraction();
            RadioButtonsParent.SetActive(false);

            // Animates the scale of the FanPreviewButton to hide it.
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.5f);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Animates the Edge UI background to hide it.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f);


            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Sets a boolean in the animator to start the fan preview animation.
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", true);

            // Finds the duration of the "Obj2_Lvl3_FanP1toPreview" animation.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP1toPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to complete.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", false);


            // Hides the background UI elements.
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);


            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the main fan preview animation.
            animator.SetBool("Obj2_Lvl3_FanPreview", true);

            // Finds the duration of the "Obj2_Lvl3_FanPreview" animation.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to complete.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanPreview", false);




            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the animation to transition back from preview.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", true);

            // Finds the duration of the "Obj2_Lvl3_FanPreviewToP1" animation.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewToP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to complete.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", false);

            // Makes the background UI visible again.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            // Animates the Edge UI background back to its visible position.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f);

            // Makes the radio button parent GameObject visible.
            RadioButtonsParent.SetActive(true);


            // Removes all listeners from the FanPreviewButton.
            FanPreviewButton.onClick.RemoveAllListeners();

            // Makes the FanPreviewButton visible and animates its scale.
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.5f);

            // Adds a new listener to the FanPreviewButton.
            FanPreviewButton.onClick.AddListener(() =>
            {
                mono.StartCoroutine(startFanPreviewAnimation());
            });


            // Makes the radio button parent visible and enables interaction.
            RadioButtonsParent.SetActive(true);
            enableRadioButtonsInteraction();
        }

        // Restarts the current question/scenario.
        public void RestartQuestion()
        {
            Debug.Log("Exiting Obj2_Level3_Scenario_2_Feedback_V2");

            //player.playerStateMachine.obj2_Level3_Scenario1_Phase2_V2.resetMCQOptions();

            // Initializes the state machine to a new state and resets player data.
            player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level3_Scenario2_Phase1_V2);
            //player.playerStateMachine.scenario1Phase1State.resetRadioButtons();


            foreach (TagHolder tagHolder in new FindCustom().FindChildrenWithComponent<TagHolder>(dismantleMechanics.tagSystemController.UtilityMachineObject))
            {
                tagHolder.gameObject.GetComponent<RuntimeBoundsHighlighterAllChildren>().showBounds = false;

            }

            FindCustom findCustom = new FindCustom();
            //findCustom.findFirstGameObjectFromActiveScene("DismantleButtonsCanvas").SetActive(true);
            Phase1_UI.SetActive(true);
            Phase2_UI.SetActive(false);
            dismantleMechanics.MarkedPartsNames.Clear();



            // Resets all scenario answer flags.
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

            //player.playerStateMachine.scenario1Phase1State.enableRadioButtonsInteraction();
        }

        // Method to transition to the next scenario.
        public void gotoNextScenario()
        {
            //player.playerStateMachine.TransitionTo(player.playerStateMachine.introductionState);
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

            // Checks if any radio button is on and activates/deactivates the NextButton accordingly.
            if (RadioButton1.isOn || RadioButton2.isOn || RadioButton3.isOn || RadioButton4.isOn ||
               RadioButton5.isOn || RadioButton6.isOn)
            {
                NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            }

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario_2_Feedback_V2");

            // Transitions the state machine to the next question state.
            player.playerStateMachine.Initialize(player.SetupNextQuestionState());//
            // player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level3_Scenario3_PreviewAnimation_V2);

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

    }
}