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
    public class Obj2_Level3_Scenario_2_Feedback : IState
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
        public Obj2_Level3_Scenario_2_Feedback(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_Scenario_2_Feedback");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            FindCustom findCustom = new FindCustom();

            PlayButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPlayButton").GetComponent<Button>();
            NextButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioNextButton").GetComponent<Button>();
            AllClearButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioAllClearButton").GetComponent<Button>();
            FanPreviewButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioPreviewButton").GetComponent<Button>();
            BackButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioBackButton").GetComponent<Button>();
            SubmitButton = findCustom.findFirstGameObjectFromActiveScene("ScenarioSubmitButton").GetComponent<Button>();

            mcqOptionsParent = findCustom.findFirstGameObjectFromActiveScene("UI_MCQOptions_Canvas");
            mcqOptionA_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_A_Button").GetComponent<Button>();
            mcqOptionB_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_B_Button").GetComponent<Button>();
            mcqOptionC_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_C_Button").GetComponent<Button>();
            mcqOptionD_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_D_Button").GetComponent<Button>();
            mcqOptionE_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_E_Button").GetComponent<Button>();
            mcqOptionF_Button = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_MCQ_F_Button").GetComponent<Button>();

            UI_Options_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Visible_Point");
            UI_Options_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("MCQ_Hide_Point");

            UI_BG_Visible_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Visible_Point");
            UI_BG_Hide_Position = findCustom.findFirstGameObjectFromActiveScene("UI_Hide_Point");

            EdgeUI_BG = findCustom.findFirstGameObjectFromActiveScene("Edge_UI_BG");
            RightSideUI_BG = findCustom.findFirstGameObjectFromActiveScene("RightSide_UI_BG");

            QuestionPanel = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_UI");
            QuestionText = findCustom.findFirstGameObjectFromActiveScene("ScenarioQuestion_Text (TMP)");

            //EdgeUI_BG.SetActive(true);
            //RightSideUI_BG.SetActive(false);
            // Moves the parent of EdgeUI_BG to the visible position instantly.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0f);

            //mcqOptionsParent.SetActive(false);

            //PlayButton.gameObject.transform.parent.gameObject.SetActive(false);
            //NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            //AllClearButton.gameObject.transform.parent.gameObject.SetActive(true);
            //FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            //BackButton.gameObject.transform.parent.gameObject.SetActive(false);
            //SubmitButton.gameObject.transform.parent.gameObject.SetActive(false);

            RadioButtonsParent = findCustom.findFirstGameObjectFromActiveScene("Radio Button Canvas");
            RadioButton1 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 1").GetComponent<Toggle>();
            RadioButton2 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 2").GetComponent<Toggle>();
            RadioButton3 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 3").GetComponent<Toggle>();
            RadioButton4 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 4").GetComponent<Toggle>();
            RadioButton5 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 5").GetComponent<Toggle>();
            RadioButton6 = findCustom.findFirstGameObjectFromActiveScene("Radio Button 6").GetComponent<Toggle>();

            //RadioButtonsParent.SetActive(true);


            TransitionImage = findCustom.findFirstGameObjectFromActiveScene("TransitionScreen");
            TransitionFullCoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullCover_Point");
            TransitionFullUncoverPoint = findCustom.findFirstGameObjectFromActiveScene("TransitionScreenFullUncover_Point");

            ResultPage = findCustom.findFirstGameObjectFromActiveScene("Result_UI");
            Scenario_1_ResultText = findCustom.findFirstGameObjectFromActiveScene("Scenario_1_Result_Text");
            Scenario_2_ResultText = findCustom.findFirstGameObjectFromActiveScene("Scenario_2_Result_Text");

            Scenario_1_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Normal");
            Scenario_2_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Bent Crack");
            Scenario_3_fan = findCustom.findFirstGameObjectFromActiveScene("Fan Loose Screw");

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

            // Starts the coroutine for the state's main process.
            mono.StartCoroutine(stateProcess());


            // Disables the SimplePlayerController.
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Disables Android-specific controls if the platform is Android.
            simplePlayerController.AndroidArrowObj.SetActive(false);
            Debug.Log("Android Controls Off!");
#endif

        }

        // Coroutine to reveal text word by word.
        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            // Clears the text.
            text.text = "";

            // Splits the original text into an array of words.
            String[] originalString = originalText.Split(" ");
            // Calculates the time to wait before revealing each word.
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            var numCharsRevealed = 0;
            // Loops through each word and adds it to the text.
            while (numCharsRevealed < originalString.Length)
            {
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                ++numCharsRevealed;
                // Waits for the calculated time before the next word.
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }

        }

        // Main coroutine for the state's process.
        IEnumerator stateProcess()
        {
            // Gets the Animator component from the "Part_1" GameObject.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Sets a boolean parameter to true to trigger the animation.
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", true);

            // Gets the duration of the animation clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewCameraPosition")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish.
            yield return new WaitForSeconds(waitAnimationTime);
            // Resets the boolean parameter.
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition", false);


            // Starts the coroutine to enable the feedback page.
            mono.StartCoroutine(enableFeedbackPage());

            // Waits for a short period.
            yield return new WaitForSeconds(0.1f);

            // Sets the MCQ options parent to active, moves it to the hide position, then sets it to inactive.
            mcqOptionsParent.SetActive(true);
            mcqOptionsParent.transform.DOMove(UI_Options_Hide_Position.transform.position, 0f);
            yield return new WaitForSeconds(0.1f);
            mcqOptionsParent.SetActive(false);

            //EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            //yield return new WaitForSeconds(0.5f);

            // Sets UI element states.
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

            //mono.StartCoroutine(cameraP2toP1());


            // Resets the radio buttons and MCQ options.
            resetRadioButtons();
            resetMCQOptions();

            // Sets the radio buttons parent to inactive.
            RadioButtonsParent.SetActive(false);

            // Sets the active fan model for the scenario.
            Scenario_1_fan.SetActive(false);
            Scenario_2_fan.SetActive(false);
            Scenario_3_fan.SetActive(true);
            //yield return new WaitForSeconds(0.5f);


            yield return null;
        }

        // Coroutine to handle enabling the feedback page.
        public IEnumerator enableFeedbackPage()
        {
            // Activates the feedback UI and deactivates all individual feedback messages.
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

            // Waits for a short period.
            yield return new WaitForSeconds(0.5f);


            // Checks the player's answers and determines which feedback to show.
            if (player.Scenario_2_Answer_RadioButton1 == false &&
                player.Scenario_2_Answer_RadioButton2 == true &&
                player.Scenario_2_Answer_RadioButton3 == false &&
                player.Scenario_2_Answer_RadioButton4 == true &&
                player.Scenario_2_Answer_RadioButton5 == false &&
                player.Scenario_2_Answer_RadioButton6 == false &&
                player.Scenario_2_Answer_MCQOptionA == true &&
                player.Scenario_2_Answer_MCQOptionB == false &&
                player.Scenario_2_Answer_MCQOptionC == false &&
                player.Scenario_2_Answer_MCQOptionD == false &&
                player.Scenario_2_Answer_MCQOptionE == true &&
                player.Scenario_2_Answer_MCQOptionF == false)
            {
                targetFeedback = Feedback_3;
                isCorrectAnswer = true;
            }
            else if (player.Scenario_2_Answer_RadioButton1 == false &&
                player.Scenario_2_Answer_RadioButton2 == false &&
                player.Scenario_2_Answer_RadioButton3 == false &&
                player.Scenario_2_Answer_RadioButton4 == false &&
                player.Scenario_2_Answer_RadioButton5 == false &&
                player.Scenario_2_Answer_RadioButton6 == false &&
                player.Scenario_2_Answer_MCQOptionA == false &&
                player.Scenario_2_Answer_MCQOptionB == false &&
                player.Scenario_2_Answer_MCQOptionC == false &&
                player.Scenario_2_Answer_MCQOptionD == false &&
                player.Scenario_2_Answer_MCQOptionE == false &&
                player.Scenario_2_Answer_MCQOptionF == false)
            {
                targetFeedback = Feedback_4;
            }
            else if (player.Scenario_2_Answer_RadioButton1 == false &&
                player.Scenario_2_Answer_RadioButton2 == true &&
                player.Scenario_2_Answer_RadioButton3 == false &&
                player.Scenario_2_Answer_RadioButton4 == true &&
                player.Scenario_2_Answer_RadioButton5 == false &&
                player.Scenario_2_Answer_RadioButton6 == false &&
                player.Scenario_2_Answer_MCQOptionA == true &&
                player.Scenario_2_Answer_MCQOptionE == false)
            {
                targetFeedback = Feedback_5;
            }
            else if (player.Scenario_2_Answer_RadioButton1 == false &&
                player.Scenario_2_Answer_RadioButton2 == true &&
                player.Scenario_2_Answer_RadioButton3 == false &&
                player.Scenario_2_Answer_RadioButton4 == true &&
                player.Scenario_2_Answer_RadioButton5 == false &&
                player.Scenario_2_Answer_RadioButton6 == false &&
                player.Scenario_2_Answer_MCQOptionA == false &&
                player.Scenario_2_Answer_MCQOptionE == true)
            {
                targetFeedback = Feedback_6;
            }
            else if (player.Scenario_2_Answer_RadioButton2 == false &&
                player.Scenario_2_Answer_RadioButton4 == true &&
                player.Scenario_2_Answer_MCQOptionA == true)
            {
                targetFeedback = Feedback_7;
            }
            else if (player.Scenario_2_Answer_RadioButton2 == true &&
                player.Scenario_2_Answer_RadioButton4 == false &&
                player.Scenario_2_Answer_MCQOptionE == true)
            {
                targetFeedback = Feedback_8;
            }
            else if ((player.Scenario_2_Answer_RadioButton1 == false &&
                player.Scenario_2_Answer_RadioButton2 == true &&
                player.Scenario_2_Answer_RadioButton3 == false &&
                player.Scenario_2_Answer_RadioButton4 == false &&
                player.Scenario_2_Answer_RadioButton5 == false &&
                player.Scenario_2_Answer_RadioButton6 == false &&
                ((player.Scenario_2_Answer_MCQOptionA ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionB ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionC ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionD ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionE ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionF ? 1 : 0)
                == 1)) ||
                (player.Scenario_2_Answer_RadioButton1 == false &&
                player.Scenario_2_Answer_RadioButton2 == false &&
                player.Scenario_2_Answer_RadioButton3 == false &&
                player.Scenario_2_Answer_RadioButton4 == true &&
                player.Scenario_2_Answer_RadioButton5 == false &&
                player.Scenario_2_Answer_RadioButton6 == false &&
                ((player.Scenario_2_Answer_MCQOptionA ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionB ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionC ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionD ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionE ? 1 : 0) +
                (player.Scenario_2_Answer_MCQOptionF ? 1 : 0)
                == 1)))
            {
                targetFeedback = Feedback_9;
            }
            else
            {
                targetFeedback = Feedback_10;
            }


            // Sets the initial scale of the feedback message to zero.
            targetFeedback.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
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

            // Activates the feedback message and scales it up with a bounce effect.
            targetFeedback.SetActive(true);
            targetFeedback.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.2f);


            // Removes existing listeners from feedback buttons.
            FeedbackClose_Button.onClick.RemoveAllListeners();
            FeedbackRetry_Button.onClick.RemoveAllListeners();

            // Sets the initial scale of the feedback buttons to zero.
            FeedbackClose_Button.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            FeedbackRetry_Button.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            FeedbackExit_Button.transform.DOScale(new Vector3(0f, 0f, 0f), 0f);
            yield return new WaitForSeconds(0.001f);


            // Checks if there are more questions and sets button visibility accordingly.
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


            // Scales the feedback buttons up with a bounce effect.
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
                // Deactivates buttons and restarts the question.
                FeedbackClose_Button.gameObject.SetActive(false);
                FeedbackRetry_Button.gameObject.SetActive(false);
                FeedbackExit_Button.gameObject.SetActive(false);
                playButtonClickSound();
                disableFeedbackPage();
                RestartQuestion();
            });
        }

        // Method to disable the feedback page and all individual feedback messages.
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
        }

        // Method to reset the MCQ options by scaling and coloring them back to their original state.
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

        // Coroutine to transition the camera from position 2 to position 1.
        public IEnumerator cameraP2toP1()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();


            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            animator.SetBool("Obj2_Lvl3_FanP2toP1", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP2toP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Lvl3_FanP2toP1", false);
        }

        // Coroutine to handle the fan preview animation.
        IEnumerator startFanPreviewAnimation()
        {
            // Gets the Animator component.
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            // Disables radio button interaction and the parent GameObject.
            disableRadioButtonsInteraction();
            RadioButtonsParent.SetActive(false);

            // Scales down the FanPreviewButton with a bounce effect and then deactivates it.
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(0, 0, 0), 0.5f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.5f);
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(false);

            // Moves the EdgeUI_BG to the hide position.
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Hide_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f);


            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Triggers the animation for the camera to move to the preview position.
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", true);

            // Gets the duration of the animation clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanP1toPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish and then resets the boolean.
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Lvl3_FanP1toPreview", false);


            // Deactivates UI elements.
            EdgeUI_BG.SetActive(false);
            RightSideUI_BG.SetActive(false);


            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Triggers the fan preview animation.
            animator.SetBool("Obj2_Lvl3_FanPreview", true);

            // Gets the duration of the animation clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreview")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish and then resets the boolean.
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Lvl3_FanPreview", false);




            audioClip = null;
            waitAnimationTime = 0f;
            waitTime = 0f;

            // Triggers the animation for the camera to return to position 1.
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", true);

            // Gets the duration of the animation clip.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewToP1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Waits for the animation to finish and then resets the boolean.
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Lvl3_FanPreviewToP1", false);

            // Activates UI elements and moves the EdgeUI_BG back to the visible position.
            EdgeUI_BG.SetActive(true);
            RightSideUI_BG.SetActive(false);
            EdgeUI_BG.transform.parent.DOMove(UI_BG_Visible_Position.transform.position, 0.5f);
            yield return new WaitForSeconds(0.5f);

            // Activates the radio buttons parent.
            RadioButtonsParent.SetActive(true);


            // Removes all listeners from the FanPreviewButton.
            FanPreviewButton.onClick.RemoveAllListeners();

            // Activates and scales up the FanPreviewButton with a bounce effect.
            FanPreviewButton.gameObject.transform.parent.gameObject.SetActive(true);
            FanPreviewButton.gameObject.transform.parent.gameObject.transform.DOScale(new Vector3(1, 1, 1), 0.5f).SetEase(Ease.InOutBounce);
            yield return new WaitForSeconds(0.5f);

            // Adds a new listener to the FanPreviewButton.
            FanPreviewButton.onClick.AddListener(() =>
            {
                mono.StartCoroutine(startFanPreviewAnimation());
            });


            // Activates the radio buttons parent and enables interaction.
            RadioButtonsParent.SetActive(true);
            enableRadioButtonsInteraction();
        }

        // Method to transition to the next scenario.
        public void gotoNextScenario()
        {
            //player.playerStateMachine.TransitionTo(player.playerStateMachine.introductionState);
        }

        // Method to restart the current question.
        public void RestartQuestion()
        {
            Debug.Log("Exiting Obj2_Level3_Scenario_2_Feedback");

            // Initializes the state machine to the scenario 2 intro preview animation state.
            player.playerStateMachine.Initialize(player.playerStateMachine.scenario2_IntroPreviewAnimation);
            // Resets the radio buttons and MCQ options.
            player.playerStateMachine.scenario1Phase1State.resetRadioButtons();
            player.playerStateMachine.scenario1Phase1State.resetMCQOptions();

            // Resets all answer boolean flags for the current scenario.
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

        // Method to enable interaction for all radio buttons.
        public void enableRadioButtonsInteraction()
        {
            RadioButton1.interactable = true;
            RadioButton2.interactable = true;
            RadioButton3.interactable = true;
            RadioButton4.interactable = true;
            RadioButton5.interactable = true;
            RadioButton6.interactable = true;
        }

        // Method to disable interaction for all radio buttons.
        public void disableRadioButtonsInteraction()
        {
            RadioButton1.interactable = false;
            RadioButton2.interactable = false;
            RadioButton3.interactable = false;
            RadioButton4.interactable = false;
            RadioButton5.interactable = false;
            RadioButton6.interactable = false;
        }

        // Method to reset the state of all radio buttons to be unchecked.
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

            // Checks if any of the radio buttons are selected.
            if (RadioButton1.isOn || RadioButton2.isOn || RadioButton3.isOn || RadioButton4.isOn ||
       RadioButton5.isOn || RadioButton6.isOn)
            {
                // If a radio button is selected, the NextButton is made visible.
                NextButton.gameObject.transform.parent.gameObject.SetActive(true);
            }
            else
            {
                // If no radio button is selected, the NextButton is hidden.
                NextButton.gameObject.transform.parent.gameObject.SetActive(false);
            }

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level3_Scenario_2_Feedback");

            // Transitions the player's state machine to the next question setup state.
            player.playerStateMachine.Initialize(player.SetupNextQuestionState());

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
                // Plays the button click sound.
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

        IEnumerator playCorrectAnswerSoundAsync()
        {
            // Checks if the button click sound is assigned (a possible typo, likely meant to check for CorrectAnswerSound).
            if (player.ButtonClickSound != null)
            {
                // Plays the correct answer sound.
                player.soundEffectAudioSource.PlayOneShot(player.CorrectAnswerSound);
                // Waits for the duration of the button click sound clip (possible typo).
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
            // Checks if the button click sound is assigned (a possible typo, likely meant to check for WrongAnswerSound).
            if (player.ButtonClickSound != null)
            {
                // Plays the wrong answer sound.
                player.soundEffectAudioSource.PlayOneShot(player.WrongAnswerSound);
                // Waits for the duration of the button click sound clip (possible typo).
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
            // Finds all active and inactive Transform components in the scene.
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            // Iterates through each transform to find a GameObject with a matching name.
            foreach (Transform t in transforms)
            {
                // Checks if the name matches.
                if (t.name == name)
                {
                    // Returns the GameObject if a match is found.
                    return t.gameObject;
                }
            }

            // Returns null if no GameObject with the specified name is found.
            return null;
        }
    }
}
