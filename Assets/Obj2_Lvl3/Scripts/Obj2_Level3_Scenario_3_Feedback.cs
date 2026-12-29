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
    public class Obj2_Level3_Scenario_3_Feedback : IState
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
        public GameObject Feedback_7;
        public GameObject Feedback_8;
        public GameObject Feedback_9;
        public GameObject Feedback_10;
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


        // pass in any parameters you need in the constructors
        public Obj2_Level3_Scenario_3_Feedback(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario_3_Feedback");
            // Finds the SimplePlayerController object in the scene.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds the Obj2_Level3_PlayerController object in the scene.
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds the AudioLibrary object in the scene.
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            FindCustom findCustom = new FindCustom();

            // Finds and assigns various UI buttons.
            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();

            // Finds and assigns the MCQ options parent GameObject and its child buttons.
            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            // Finds and assigns UI position markers.
            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            // Finds and assigns UI background position markers.
            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            // Finds and assigns UI background GameObjects.
            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            // Finds and assigns the question panel and text.
            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");

            // Sets the position of the Edge UI background.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            // Finds and assigns the radio buttons parent GameObject and its child toggles.
            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>();
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>();
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>();
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>();
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>();
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>();


            // Finds and assigns transition screen GameObjects.
            TransitionImage = findCustom.findFirstGameObjectFromActiveScene("TransitionScreen");
            TransitionFullCoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullCover_Point");
            TransitionFullUncoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullUncover_Point");

            // Finds and assigns result page GameObjects.
            ResultPage = findCustom.findFirstGameObjectFromActiveScene("Result_UI");
            Scenario_1_ResultText = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_Result_Text");
            Scenario_2_ResultText = findCustom.findFirstGameObjectFromActiveScene("Scenario_2_Result_Text");

            // Finds and assigns fan model GameObjects.
            Scenario_1_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Normal");
            Scenario_2_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Bent Crack");
            Scenario_3_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Loose Screw");

            // Finds and assigns feedback UI GameObjects and buttons.
            Feedback_UI = findCustom.findFirstGameObjectFromActiveScene("Feedback_UI");
            Feedback_1 = findCustom.findFirstGameObjectFromActiveScene("Feedback_1");
            Feedback_2 = findCustom.findFirstGameObjectFromActiveScene("Feedback_2");
            Feedback_3 = findCustom.findFirstGameObjectFromActiveScene("Feedback_3");
            Feedback_4 = findCustom.findFirstGameObjectFromActiveScene("Feedback_4");
            Feedback_5 = findCustom.findFirstGameObjectFromActiveScene("Feedback_5");
            Feedback_6 = findCustom.findFirstGameObjectFromActiveScene("Feedback_6");
            Feedback_7 = findCustom.findFirstGameObjectFromActiveScene("Feedback_7");
            Feedback_8 = findCustom.findFirstGameObjectFromActiveScene("Feedback_8");
            Feedback_9 = findCustom.findFirstGameObjectFromActiveScene("Feedback_9");
            Feedback_10 = findCustom.findFirstGameObjectFromActiveScene("Feedback_10");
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


            // Disables the SimplePlayerController.
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Disables Android-specific controls.
            simplePlayerController.AndroidArrowObj.SetActive(false);
            Debug.Log("Android Controls Off!");
#endif

        }

        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            // Clears the text.
            text.text = "";

            // Splits the original text into words.
            String[] originalString = originalText.Split(" ");
            // Calculates the duration to reveal each word.
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            var numCharsRevealed = 0;
            // Loops through and reveals each word one by one.
            while (numCharsRevealed < originalString.Length)
            {
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                ++numCharsRevealed;
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }

        }

        IEnumerator stateProcess()
        {
            // Gets the animator component from the "Part_1" GameObject.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Starts the camera animation for fan preview.
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", true);

            // Finds the animation clip length.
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


            // Starts the coroutine to enable the feedback page.
            mono.StartCoroutine(enableFeedbackPage());

            // Waits for a short duration.
            yield return new WaitForSeconds(0.1f);

            // Shows and then hides the MCQ options parent.
            mcqOptionsParent.SetActive(true);
            mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0f);
            yield return new WaitForSeconds(0.1f);
            mcqOptionsParent.SetActive(false);

            // Sets active state for various UI elements.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            // Sets the question text.
            QuestionText.GetComponent<TextMeshProUGUI>().text = "You can choose more than one option. If everything looks fine, click on \"All Clear\".";
            SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);
            BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            mcqOptionsParent.SetActive(false);

            // Resets the radio buttons and MCQ options.
            resetRadioButtons();
            resetMCQOptions();

            // Deactivates the radio buttons parent.
            RadioButtonsParent.SetActive(false);

            // Sets the active fan scenario.
            Scenario_1_fan.SetActive(false);
            Scenario_2_fan.SetActive(false);
            Scenario_3_fan.SetActive(true);

            // Returns null to end the coroutine.
            yield return null;
        }

        public IEnumerator enableFeedbackPage()
        {
            // Sets all feedback UI GameObjects to inactive initially.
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

            GameObject targetFeedback = null;
            bool isCorrectAnswer = false;

            // Waits for a short duration.
            yield return new WaitForSeconds(0.5f);


            // Checks the player's answers to determine the correct feedback.
            // Correct answer feedback (Feedback_11).
            if (player.Scenario_3_Answer_RadioButton1 == true &&
                player.Scenario_3_Answer_RadioButton2 == false &&
                player.Scenario_3_Answer_RadioButton3 == false &&
                player.Scenario_3_Answer_RadioButton4 == false &&
                player.Scenario_3_Answer_RadioButton5 == false &&
                player.Scenario_3_Answer_RadioButton6 == false &&
                player.Scenario_3_Answer_MCQOptionA == false &&
                player.Scenario_3_Answer_MCQOptionB == true &&
                player.Scenario_3_Answer_MCQOptionC == false &&
                player.Scenario_3_Answer_MCQOptionD == false &&
                player.Scenario_3_Answer_MCQOptionE == false &&
                player.Scenario_3_Answer_MCQOptionF == false)
            {
                targetFeedback = Feedback_11;
                isCorrectAnswer = true;
            }
            // Feedback for no selection (Feedback_12).
            else if (player.Scenario_3_Answer_RadioButton1 == false &&
                player.Scenario_3_Answer_RadioButton2 == false &&
                player.Scenario_3_Answer_RadioButton3 == false &&
                player.Scenario_3_Answer_RadioButton4 == false &&
                player.Scenario_3_Answer_RadioButton5 == false &&
                player.Scenario_3_Answer_RadioButton6 == false &&
                player.Scenario_3_Answer_MCQOptionA == false &&
                player.Scenario_3_Answer_MCQOptionB == false &&
                player.Scenario_3_Answer_MCQOptionC == false &&
                player.Scenario_3_Answer_MCQOptionD == false &&
                player.Scenario_3_Answer_MCQOptionE == false &&
                player.Scenario_3_Answer_MCQOptionF == false)
            {
                targetFeedback = Feedback_12;
            }
            // Feedback for incorrect combination (Feedback_13).
            else if (player.Scenario_3_Answer_RadioButton1 == true &&
                player.Scenario_3_Answer_RadioButton2 == false &&
                player.Scenario_3_Answer_RadioButton3 == false &&
                player.Scenario_3_Answer_RadioButton4 == false &&
                player.Scenario_3_Answer_RadioButton5 == false &&
                player.Scenario_3_Answer_RadioButton6 == false &&
                (player.Scenario_3_Answer_MCQOptionA == true ||
                player.Scenario_3_Answer_MCQOptionB == true ||
                player.Scenario_3_Answer_MCQOptionC == true ||
                player.Scenario_3_Answer_MCQOptionD == true ||
                player.Scenario_3_Answer_MCQOptionE == true ||
                player.Scenario_3_Answer_MCQOptionF == true))
            {
                targetFeedback = Feedback_13;
            }
            // Feedback for incorrect combination (Feedback_14).
            else if ((player.Scenario_3_Answer_RadioButton1 == true ||
                player.Scenario_3_Answer_RadioButton2 == true ||
                player.Scenario_3_Answer_RadioButton3 == true ||
                player.Scenario_3_Answer_RadioButton4 == true ||
                player.Scenario_3_Answer_RadioButton5 == true ||
                player.Scenario_3_Answer_RadioButton6 == true) &&
                player.Scenario_3_Answer_MCQOptionA == false &&
                player.Scenario_3_Answer_MCQOptionB == true &&
                player.Scenario_3_Answer_MCQOptionC == false &&
                player.Scenario_3_Answer_MCQOptionD == false &&
                player.Scenario_3_Answer_MCQOptionE == false &&
                player.Scenario_3_Answer_MCQOptionF == false)
            {
                targetFeedback = Feedback_14;
            }
            // General incorrect feedback (Feedback_15).
            else
            {
                targetFeedback = Feedback_15;
            }


            // Sets the initial scale of the target feedback.
            targetFeedback.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            yield return new WaitForSeconds(0.001f);

            // Plays a sound based on the answer correctness.
            if (isCorrectAnswer)
            {
                mono.StartCoroutine(playCorrectAnswerSoundAsync());
            }
            else
            {
                mono.StartCoroutine(playWrongAnswerSoundAsync());
            }

            // Animates the feedback UI to appear.
            targetFeedback.SetActive(true);
            targetFeedback.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.2f);


            // Removes all listeners from the feedback buttons.
            FeedbackClose_Button.onClick.RemoveAllListeners();
            FeedbackRetry_Button.onClick.RemoveAllListeners();

            // Sets initial scale of feedback buttons to zero.
            FeedbackClose_Button.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            FeedbackRetry_Button.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            FeedbackExit_Button.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            yield return new WaitForSeconds(0.001f);

            // Activates buttons based on the question order list count.
            if (Obj2_Level3_PlayerController.QuestionNumberOrderList.Count > 0)
            {
                FeedbackClose_Button.gameObject.SetActive(true);
            }
            else
            {
                FeedbackClose_Button.gameObject.SetActive(false);
                FeedbackExit_Button.gameObject.SetActive(true);
            }
            // Always activates the retry button.
            FeedbackRetry_Button.gameObject.SetActive(true);


            // Animates the feedback buttons to appear.
            FeedbackClose_Button.transform.DOScale(new Vector3(0.001f, 0.001f, 0.001f), 0.2f).SetEase(Ease.InOutBounce);
            FeedbackRetry_Button.transform.DOScale(new Vector3(0.001f, 0.001f, 0.001f), 0.2f).SetEase(Ease.InOutBounce);
            if (Obj2_Level3_PlayerController.QuestionNumberOrderList.Count == 0)
            {
                FeedbackExit_Button.transform.DOScale(new Vector3(0.001f, 0.001f, 0.001f), 0.2f).SetEase(Ease.InOutBounce);
            }
            yield return new WaitForSeconds(0.2f);

            // Adds listeners to the feedback buttons.
            FeedbackClose_Button.onClick.AddListener(() =>
            {
                // Deactivates buttons and transitions to the next state.
                FeedbackClose_Button.gameObject.SetActive(false);
                FeedbackRetry_Button.gameObject.SetActive(false);
                FeedbackExit_Button.gameObject.SetActive(false);
                playButtonClickSound();
                disableFeedbackPage();
                Exit();
            });

            FeedbackRetry_Button.onClick.AddListener(() =>
            {
                // Deactivates buttons, disables feedback, and restarts the question.
                FeedbackClose_Button.gameObject.SetActive(false);
                FeedbackRetry_Button.gameObject.SetActive(false);
                FeedbackExit_Button.gameObject.SetActive(false);
                playButtonClickSound();
                disableFeedbackPage();
                RestartQuestion();
            });
        }

        public void disableFeedbackPage()
        {
            // Sets all feedback UI GameObjects to inactive.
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
        }

        public void resetMCQOptions()
        {
            // Resets the scale and color of all MCQ option buttons.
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

        public IEnumerator cameraP2toP1()
        {
            // Gets the animator component from the "Part_1" GameObject.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Starts the camera animation to transition from P2 to P1.
            animator.SetBool("Obj2_Lvl3_FanP2toP1", true);

            // Finds the animation clip length.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP2toP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the animator boolean.
            animator.SetBool("Obj2_Lvl3_FanP2toP1", false);
        }

        IEnumerator startFanPreviewAnimation()
        {
            // Gets the animator component from the "Part_1" GameObject.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            // Disables radio button interaction.
            disableRadioButtonsInteraction();
            // Deactivates the radio buttons parent.
            RadioButtonsParent.SetActive(false);

            // Hides the fan preview button with an animation.
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.5f);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Hides the edge UI background with an animation.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f);


            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Starts the camera animation for P1 to Preview.
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", true);

            // Finds the animation clip length.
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


            // Deactivates UI backgrounds.
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);


            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Starts the fan preview animation.
            animator.SetBool("Obj2_Lvl3_FanPreview", true);

            // Finds the animation clip length.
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

            // Starts the animation to transition from Preview to P1.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", true);

            // Finds the animation clip length.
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

            // Shows the edge UI background with an animation.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f);

            // Activates the radio buttons parent.
            RadioButtonsParent.SetActive(true);


            // Removes all listeners from the fan preview button.
            FanPreviewButton.onClick.RemoveAllListeners();

            // Shows the fan preview button with an animation.
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.5f);

            // Adds a listener to the fan preview button.
            FanPreviewButton.onClick.AddListener(() =>
            {
                mono.StartCoroutine(startFanPreviewAnimation());
            });


            // Activates the radio buttons parent and enables their interaction.
            RadioButtonsParent.SetActive(true);
            enableRadioButtonsInteraction();
        }

        public void gotoNextScenario()
        {
            // Transitions to the next state (commented out).
            //player.playerStateMachine.TransitionTo(player.playerStateMachine.introductionState);
        }

        public void RestartQuestion()
        {
            Debug.Log("Exiting Obj2_Level3_Scenario_3_Feedback");

            // Initializes the state machine to the scenario 3 intro preview animation state.
            player.playerStateMachine.Initialize(player.playerStateMachine.scenario3_IntroPreviewAnimation);
            // Resets radio buttons and MCQ options.
            player.playerStateMachine.scenario1Phase1State.resetRadioButtons();
            player.playerStateMachine.scenario1Phase1State.resetMCQOptions();

            // Resets the player's stored answers for scenario 3.
            player.Scenario_3_Answer_MCQOptionA = false;
            player.Scenario_3_Answer_MCQOptionB = false;
            player.Scenario_3_Answer_MCQOptionC = false;
            player.Scenario_3_Answer_MCQOptionD = false;
            player.Scenario_3_Answer_MCQOptionE = false;
            player.Scenario_3_Answer_MCQOptionF = false;
            player.Scenario_3_Answer_RadioButton1 = false;
            player.Scenario_3_Answer_RadioButton2 = false;
            player.Scenario_3_Answer_RadioButton3 = false;
            player.Scenario_3_Answer_RadioButton4 = false;
            player.Scenario_3_Answer_RadioButton5 = false;
            player.Scenario_3_Answer_RadioButton6 = false;

            //player.playerStateMachine.scenario1Phase1State.enableRadioButtonsInteraction();
        }

        public void enableRadioButtonsInteraction()
        {
            // Enables interaction for all radio buttons.
            RadioButton1.interactable = true;
            RadioButton2.interactable = true;
            RadioButton3.interactable = true;
            RadioButton4.interactable = true;
            RadioButton5.interactable = true;
            RadioButton6.interactable = true;
        }

        public void disableRadioButtonsInteraction()
        {
            // Disables interaction for all radio buttons.
            RadioButton1.interactable = false;
            RadioButton2.interactable = false;
            RadioButton3.interactable = false;
            RadioButton4.interactable = false;
            RadioButton5.interactable = false;
            RadioButton6.interactable = false;
        }

        public void resetRadioButtons()
        {
            // Sets all radio button toggles to off.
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
            // Activates or deactivates the Next button based on whether any radio button is selected.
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
            Debug.Log("Exiting Obj2_Level3_Scenario_3_Feedback");

            // Initializes the state machine to the next question setup state.
            player.playerStateMachine.Initialize(player.SetupNextQuestionState());

        }

        public void playButtonClickSound()
        {
            // Starts the coroutine to play the button click sound.
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        IEnumerator playButtonClickSoundAsync()
        {
            // Plays the button click sound if it's assigned.
            if (player.ButtonClickSound != null)
            {
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound);
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                // Logs a warning if the sound is not assigned.
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }

        IEnumerator playCorrectAnswerSoundAsync()
        {
            // Checks if the correct answer sound is assigned.
            if (player.ButtonClickSound != null)
            {
                // Plays the correct answer sound effect.
                player.soundEffectAudioSource.PlayOneShot(player.CorrectAnswerSound);
                // Waits for the duration of the button click sound.
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                // Logs a warning if the sound is not assigned.
                Debug.LogWarning("Correct answer Sound is not assigned in the player controller.");
            }
        }

        IEnumerator playWrongAnswerSoundAsync()
        {
            // Checks if the button click sound is assigned.
            if (player.ButtonClickSound != null)
            {
                // Plays the wrong answer sound effect.
                player.soundEffectAudioSource.PlayOneShot(player.WrongAnswerSound);
                // Waits for the duration of the button click sound.
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                // Logs a warning if the sound is not assigned.
                Debug.LogWarning("Wrong answer Sound is not assigned in the player controller.");
            }
        }

        private GameObject FindFirstGameObject(string name)
        {
            // Gets all Transform components in the scene, including inactive ones.
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            // Iterates through all transforms to find a GameObject by name.
            foreach (Transform t in transforms)
            {
                // Checks if the current transform's name matches the target name.
                if (t.name == name)
                {
                    // Returns the GameObject associated with the found transform.
                    return t.gameObject;
                }
            }

            // Returns null if no GameObject with the specified name is found.
            return null;
        }
    }
}
