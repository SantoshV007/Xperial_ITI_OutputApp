using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using DG.Tweening;
using Unity.VisualScripting;

namespace DesignPatterns.State
{
    public class Obj2_Level2_BladeBendFormativeFanSwitchBoard_Question : IState
    {
        private Obj2_Level2_PlayerController player;
        public GameObject Intro_UIScreen;
        public GameObject IntroVideo;
        public SimplePlayerController simplePlayerController;
        //public AudioSource audioSource;     
        MonoBehaviour mono;
        //Leve1TemplateData TemplateData;
        private Camera fpsCamera;
        AudioLibrary audioLibrary_S3;

        public Button navigationButton;
        public Button workCompletedButton;
        public Button closeCBButton;
        public Button openButton;
        public Button actionButton;
        public Button RepairDoneButton;
        public Button HandButton;

        public Button GototheCircuitBreakerButton;
        public Button GototheFanButton;

        public GameObject ArrowsFanToCB;
        public GameObject ArrowsCBToFan;
        public GameObject fanbent;

        public float waitVOtimer = 0f;
        public float waitVOtimerTarget = 40f;
        public bool waitVObool = false;

        public int waitVONumber = 1;
        public Camera animationCamera;
        public GameObject selectedTool = null;
        public GameObject selectedToolInstance = null;
        public GameObject FullDropAreaForToolBoxEnable;
        public GameObject ScoreScreen;
        public GameObject RecomandationScreen;
        public GameObject LevelCompletedScreen;
        public GameObject RepairDonePopup;
        public GameObject StartRepairTaskPopup;

        public GameObject Regulator_5_CameraUI_Question;
        public GameObject Regulator_4_CameraUI_Question;
        public GameObject Regulator_3_CameraUI_Question;
        public GameObject Regulator_2_CameraUI_Question;
        public GameObject Regulator_1_CameraUI_Question;

        public GameObject CompleteExitPopup;

        private Outline fuseOutline;

        public Button traversalStartButton, nextScoreButton;
        public GameObject traversalPage;


        /// <summary>
        /// Constructor: Initializes the state with the player controller reference.
        /// </summary>
        public Obj2_Level2_BladeBendFormativeFanSwitchBoard_Question(Obj2_Level2_PlayerController player)
        {
            this.player = player;
        }
        /// <summary>
        /// Called when entering this state. Sets up UI, event listeners, and starts the main process coroutine.
        /// </summary>
        public void Enter()
        {
            FindCustom findCustom = new FindCustom();
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera").GetComponent<Camera>();
            fuseOutline = findCustom.findFirstGameObjectFromActiveScene("level.002").GetComponent<Outline>();
            fuseOutline.enabled = false;

            ScoreScreen = findCustom.findFirstGameObjectFromActiveScene("ScoreScreen");
            RecomandationScreen = findCustom.findFirstGameObjectFromActiveScene("RecomandationScreen");
            LevelCompletedScreen = findCustom.findFirstGameObjectFromActiveScene("LevelCompletedScreen");
            findCustom.findFirstGameObjectFromActiveScene("RestartLevel").GetComponent<Button>().onClick.RemoveAllListeners();
            findCustom.findFirstGameObjectFromActiveScene("RestartLevel").GetComponent<Button>().onClick.AddListener(RestartLevel);

            GototheCircuitBreakerButton = findCustom.findFirstGameObjectFromActiveScene("GototheCircuitBreakerButton").GetComponent<Button>();
            GototheCircuitBreakerButton.onClick.RemoveAllListeners();
            GototheCircuitBreakerButton.onClick.AddListener(GotoCBBtn);

            GototheFanButton = findCustom.findFirstGameObjectFromActiveScene("GototheFanButton").GetComponent<Button>();
            GototheFanButton.onClick.RemoveAllListeners();
            GototheFanButton.onClick.AddListener(GotofanBtn);

            GototheCircuitBreakerButton.gameObject.SetActive(false);
            GototheFanButton.gameObject.SetActive(false);

            SimplePlayerController.UserAutoNavigationButton = GototheCircuitBreakerButton;

            navigationButton = findCustom.findFirstGameObjectFromActiveScene("NavigateButton").GetComponent<Button>();
            workCompletedButton = findCustom.findFirstGameObjectFromActiveScene("WorkCompletedButton").GetComponent<Button>();
            closeCBButton = findCustom.findFirstGameObjectFromActiveScene("CloseCBButton").GetComponent<Button>();
            openButton = findCustom.findFirstGameObjectFromActiveScene("OpenButton BladeBendFix").GetComponent<Button>();
            actionButton = findCustom.findFirstGameObjectFromActiveScene("InvisibleSelection BladeBendFix").GetComponent<Button>();
            RepairDoneButton = findCustom.findFirstGameObjectFromActiveScene("RepairDoneButton").GetComponent<Button>();
            HandButton = findCustom.findFirstGameObjectFromActiveScene("HandButton").GetComponent<Button>();
            findCustom.findFirstGameObjectFromActiveScene("NextScoreButton").GetComponent<Button>().onClick.RemoveAllListeners();
            findCustom.findFirstGameObjectFromActiveScene("NextScoreButton").GetComponent<Button>().onClick.AddListener(NextScoreBtn);
            player.feedbackPageNextObjectiveButton = findCustom.findFirstGameObjectFromActiveScene("SIR_ANALYSIS_OK_Button_2").GetComponent<Button>();
            player.feedbackPageNextObjectiveButton.onClick.RemoveAllListeners();
            player.feedbackPageNextObjectiveButton.onClick.AddListener(loadHomeScene);
            player.feedbackPageRetryButton = findCustom.findFirstGameObjectFromActiveScene("Retry_Button_1").GetComponent<Button>();
            player.feedbackPageRetryButton.onClick.RemoveAllListeners();
            player.feedbackPageRetryButton.onClick.AddListener(RestartLevel);
            findCustom.findFirstGameObjectFromActiveScene("ToolsButton").GetComponent<Button>().onClick.RemoveAllListeners();
            findCustom.findFirstGameObjectFromActiveScene("ToolsButton").GetComponent<Button>().onClick.AddListener(SelectToolsBtn);

            StartRepairTaskPopup = findCustom.findFirstGameObjectFromActiveScene("StartRepairTaskPopup");
            StartRepairTaskPopup.transform.GetChild(0).GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
            StartRepairTaskPopup.transform.GetChild(0).GetChild(2).GetComponent<Button>().onClick.AddListener(StartRepairTaskPopupYesBtn);


            RepairDonePopup = findCustom.findFirstGameObjectFromActiveScene("RepairDonePopup");
            RepairDonePopup.transform.GetChild(0).GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
            RepairDonePopup.transform.GetChild(0).GetChild(2).GetComponent<Button>().onClick.AddListener(RepairDoneYesBtn);

            fanbent = findCustom.findFirstGameObjectFromActiveScene("fAN bENT");
            FullDropAreaForToolBoxEnable = findCustom.findFirstGameObjectFromActiveScene("FullDropAreaForToolBoxEnable");
            FullDropAreaForToolBoxEnable.GetComponent<BoxCollider>().enabled = true;
            Regulator_1_CameraUI_Question = findCustom.findFirstGameObjectFromActiveScene("Regulator_1_CameraUI_Question");
            Regulator_2_CameraUI_Question = findCustom.findFirstGameObjectFromActiveScene("Regulator_2_CameraUI_Question");
            Regulator_3_CameraUI_Question = findCustom.findFirstGameObjectFromActiveScene("Regulator_3_CameraUI_Question");
            Regulator_4_CameraUI_Question = findCustom.findFirstGameObjectFromActiveScene("Regulator_4_CameraUI_Question");
            Regulator_5_CameraUI_Question = findCustom.findFirstGameObjectFromActiveScene("Regulator_5_CameraUI_Question");

            CompleteExitPopup = findCustom.findFirstGameObjectFromActiveScene("CompleteExitPopup");
            CompleteExitPopup.SetActive(false);
            CompleteExitPopup.transform.GetChild(0).GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
            CompleteExitPopup.transform.GetChild(0).GetChild(2).GetComponent<Button>().onClick.AddListener(ShowResult);

            ArrowsFanToCB = findCustom.findFirstGameObjectFromActiveScene("Arrows Fan To Circuit Breaker");
            ArrowsCBToFan = findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan");
            ArrowsFanToCB.SetActive(true);
            ArrowsCBToFan.SetActive(false);

            workCompletedButton.onClick.RemoveAllListeners();
            workCompletedButton.onClick.AddListener(workCompleted);
            RepairDoneButton.onClick.RemoveAllListeners();
            RepairDoneButton.onClick.AddListener(RepairDoneBtn);
            HandButton.onClick.RemoveAllListeners();
            HandButton.onClick.AddListener(ClickHandBtn);

            fpsCamera = findCustom.findFirstGameObjectFromActiveScene("FPS Camera").gameObject.GetComponent<Camera>();
            Debug.Log("Entering Obj2_Level2_BladeBendFormativeFanSwitchBoard_Question");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level2_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            traversalPage = findCustom.findFirstGameObjectFromActiveScene("TraversalScreen");
            traversalStartButton = findCustom.findFirstGameObjectFromActiveScene("TraversalStartButton").GetComponent<Button>();
            traversalStartButton.onClick.RemoveAllListeners();
            traversalStartButton.onClick.AddListener(() => mono.StartCoroutine(traversal_Start()));
            nextScoreButton = findCustom.findFirstGameObjectFromActiveScene("NextScoreButton").GetComponent<Button>();


            player.scoreDataUIs.Clear();
            for (int i = 0; i < 8; i++)
            {
                var data = new ScoreDataUI();
                GameObject step = findCustom.findFirstGameObjectFromActiveScene("Step" + (i + 1).ToString());
                data.ScoreTxt = step.transform.Find("ScoreTitle").transform.Find("Text (TMP) (2)").GetComponent<Text>();
                data.ResponseImg = step.transform.Find("ResponseTitle").transform.Find("ResponseIcon").GetComponent<Image>();
                data.StepObj = step;
                player.scoreDataUIs.Add(data);
            }

            if (Obj2_Level2_PlayerController.Traversal_step1_missed || Obj2_Level2_PlayerController.Traversal_step5_missed)
            {
                ShowResult();
                return;
            }

            mono.StartCoroutine(stateProcess());
        }
        /// <summary>
        /// Main coroutine for state entry. Plays the correct animation based on blade state.
        /// </summary>
        IEnumerator stateProcess()
        {
            if (player.isbentbladeState)
            {
                player.isbentbladeState = false;
                mono.StartCoroutine(ToolEnableplayAnimation());
            }
            else
            {
                //mono.StartCoroutine(playVoiceOvers());
                mono.StartCoroutine(playAnimation());
            }

            yield return new WaitForSeconds(1);
        }
        /// <summary>
        /// Plays the introductory animation for the fan or cleaning state.
        /// </summary>
        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;
            if (player.DirtClean)
            {
                animator.SetBool("Obj2_Level2_CleanBentBladeFormativeUIEnable", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level2_CleanBentBladeFormativeUIEnable")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level2_CleanBentBladeFormativeUIEnable", false);
            }
            else
            {
                animator.SetBool("Obj2_Level2_BentBladeFormativeUIEnable", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level2_BentBladeFormativeUIEnable")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level2_BentBladeFormativeUIEnable", false);
            }
            FullDropAreaForToolBoxEnable.SetActive(true);
            navigationButton.onClick.RemoveAllListeners();
            navigationButton.onClick.AddListener(navigate);

            if (player.FirstTimeVO)
            {
                player.FirstTimeVO = false;
                waitVOStart();
            }

            waitVONumber = 6;
        }
        /// <summary>
        /// Plays the animation for enabling tools after blade cleaning.
        /// </summary>
        IEnumerator ToolEnableplayAnimation()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            waitVOStop();
            FullDropAreaForToolBoxEnable.SetActive(false);
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            if (player.DirtClean)
            {
                FindFirstGameObject("Part_1").gameObject.GetComponent<Obj2_level2_AnimationEvents>().DisableInteractiveDirtOnBentFan();
            }
            else
            {
                FindFirstGameObject("Part_1").gameObject.GetComponent<Obj2_level2_AnimationEvents>().EnableInteractiveDirtOnBentFan();
            }
            float waitAnimationTime = 0f;
            fanbent.transform.eulerAngles = new Vector3(0f, 180f, 0f);
            animator.SetBool("Obj2_Level2_BentBladeFormativeFanUIEnable", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeFanUIEnable")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeFanUIEnable", false);

        }
        /// <summary>
        /// Handler for the "Work Completed" button. Shows exit popup or plays switch-on VO.
        /// </summary>
        public void workCompleted()
        {

            if (!FindFirstGameObject("SwitchOff_CameraUI_Question").activeSelf)
            {
                mono.StartCoroutine(SwitchONVO());
            }
            else
            {
                audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                waitVOStop();
                CompleteExitPopup.SetActive(true);
            }


        }
        /// <summary>
        /// Displays the result screen and updates score UI.
        /// </summary>
        public void ShowResult()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            CompleteExitPopup.SetActive(false);
            Debug.Log("work complete button click");
            if (player.disconnectPower)
            {
                player.ScoreStep("Step1", 10);
            }


            player.ScoreStep("Step1", 0);
            player.ScoreStep("Step2", 0);
            player.ScoreStep("Step3", 0);
            player.ScoreStep("Step4", 0);
            player.ScoreStep("Step5", 0);
            player.ScoreStep("Step6", 0);
            if (Obj2_Level2_PlayerController.getScoreDatas[0].Scrore == 10 && player.isRepairDone && !player.disconnectPower)
            {
                player.ScoreStep("Step7", 10);
            }
            player.ScoreStep("Step7", 0);
            player.ScoreStep("Step8", 0);

            for (int i = 0; i < Obj2_Level2_PlayerController.getScoreDatas.Count; i++)
            {
                if (Obj2_Level2_PlayerController.getScoreDatas[i].Scrore == 1)
                {
                    Obj2_Level2_PlayerController.getScoreDatas[i].Scrore = 0;
                }
                if (Obj2_Level2_PlayerController.getScoreDatas[i].Scrore == 0)
                {
                    player.scoreDataUIs[i].ResponseImg.sprite = player.WrongSprite;
                }
                else
                {
                    player.scoreDataUIs[i].ResponseImg.sprite = player.CorrectSprite;
                }
                player.scoreDataUIs[i].ScoreTxt.text = Obj2_Level2_PlayerController.getScoreDatas[i].Scrore.ToString();


            }

            //set score card results in text and show score card

            int correctSteps = 0;
            for (int i = 0; i < Obj2_Level2_PlayerController.getScoreDatas.Count; i++)
            {
                if (Obj2_Level2_PlayerController.getScoreDatas[i].Scrore != 0)
                {
                    correctSteps++;
                }
            }

            player.totalCorrectSteps.text = correctSteps.ToString();
            player.totalScore.text = (correctSteps * 10).ToString();
            player.totalMarksEarned.text = (correctSteps * 10).ToString();
            player.totalScorePercentage.text = ((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100).ToString("F1") + "%";
            for (int i = 0; i < Obj2_Level2_PlayerController.getScoreDatas.Count; i++)
            {
                if (player.CircleCorrectIndicators.Count > i)
                {
                    player.CircleCorrectIndicators[i].SetActive(false);
                }
            }
            for (int i = 0; i < correctSteps; i++)
            {
                if (player.CircleCorrectIndicators.Count > i)
                {
                    player.CircleCorrectIndicators[i].SetActive(true);
                }
            }

            nextScoreButton.gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -440f);
            //player.stepRowBGObjs[0].GetComponent<Image>().color = player.stepRowColour1;
            //player.stepRowBGObjs[4].GetComponent<Image>().color = player.stepRowColour1;
            player.errorPanel.SetActive(false);
            player.step1ErrorBorder.SetActive(false);
            player.step5ErrorBorder.SetActive(false);

            foreach (var item in Obj2_Level2_PlayerController.getScoreDatas)
            {
                if (item.ScoreLabelName == "Step1" && item.Scrore == 0)
                {
                    nextScoreButton.gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -504.2f);
                    //player.stepRowBGObjs[0].GetComponent<Image>().color = player.stepErrorColour;
                    player.errorPanel.SetActive(true);
                    player.step1ErrorBorder.SetActive(true);
                }
                if (item.ScoreLabelName == "Step5" && item.Scrore == 0)
                {
                    nextScoreButton.gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, -504.2f);
                    //player.stepRowBGObjs[4].GetComponent<Image>().color = player.stepErrorColour;
                    player.errorPanel.SetActive(true);
                    player.step5ErrorBorder.SetActive(true);
                }
            }

            if (player.step1ErrorBorder.activeSelf == true &&
               player.step5ErrorBorder.activeSelf == true)
            {
                player.criticalErrorsDescriptionTxt.text = "A mistake was made in Step 1 (Taking Safety Measure) and Step 5 (Realigning the bent blade) which are crucial steps. You must complete scenario questions before viewing feedback.";
            }
            else if (player.step1ErrorBorder.activeSelf == true)
            {
                player.criticalErrorsDescriptionTxt.text = "A mistake was made in Step 1 (Taking Safety Measure) which is a crucial step. You must complete scenario questions before viewing feedback.";
            }
            else if (player.step5ErrorBorder.activeSelf == true)
            {
                player.criticalErrorsDescriptionTxt.text = "A mistake was made in Step 5 (Realigning the bent blade) which is a crucial step. You must complete scenario questions before viewing feedback.";
            }

            ScoreScreen.SetActive(true);


            traversalStartButton.gameObject.SetActive(false);
            nextScoreButton.gameObject.SetActive(true);
            foreach (var item in Obj2_Level2_PlayerController.getScoreDatas)
            {
                if (item.ScoreLabelName == "Step1" && item.Scrore == 0 && Obj2_Level2_PlayerController.Traversal_step1_missed_return == false)
                {
                    Obj2_Level2_PlayerController.Traversal_step1_missed = true;
                    traversalStartButton.gameObject.SetActive(true);
                    nextScoreButton.gameObject.SetActive(false);
                }
                if (item.ScoreLabelName == "Step5" && item.Scrore == 0 && Obj2_Level2_PlayerController.Traversal_step5_missed_return == false)
                {
                    Obj2_Level2_PlayerController.Traversal_step5_missed = true;
                    traversalStartButton.gameObject.SetActive(true);
                    nextScoreButton.gameObject.SetActive(false);
                }
            }
            if (Obj2_Level2_PlayerController.Traversal_step1_missed_return)
            {
                Obj2_Level2_PlayerController.Traversal_step1_missed = false;
                Obj2_Level2_PlayerController.Traversal_step1_missed_return = false;
                traversalStartButton.gameObject.SetActive(false);
                nextScoreButton.gameObject.SetActive(true);
                if (Obj2_Level2_PlayerController.Traversal_step5_missed_return == false)
                {
                    nextScoreButton.onClick.Invoke();
                    return;
                }
            }
            if (Obj2_Level2_PlayerController.Traversal_step5_missed_return)
            {
                Obj2_Level2_PlayerController.Traversal_step5_missed = false;
                Obj2_Level2_PlayerController.Traversal_step5_missed_return = false;
                traversalStartButton.gameObject.SetActive(false);
                nextScoreButton.gameObject.SetActive(true);
                nextScoreButton.onClick.Invoke();
            }
            mono.StartCoroutine(ScoreResults());
        }
        /// <summary>
        /// Coroutine to show the score screen and then recommendation screen.
        /// </summary>
        IEnumerator ScoreResults()
        {
            ScoreScreen.SetActive(true);
            if (Obj2_Level2_PlayerController.Traversal_step5_missed || Obj2_Level2_PlayerController.Traversal_step1_missed)
            {
                traversalStartButton.gameObject.SetActive(true);
            }
            else
            {
                yield return new WaitForSeconds(0.001f);
                // mono.StartCoroutine(EnableRecomandationScreen());
            }


        }
        /// <summary>
        /// Coroutine to show recommendation screen and then level completed screen.
        /// </summary>
        IEnumerator EnableRecomandationScreen()
        {
            ScoreScreen.SetActive(false);

            recommendationScreenSetup();

            RecomandationScreen.SetActive(true);
            yield return new WaitForSeconds(10f);
            // RecomandationScreen.SetActive(false);
            // LevelCompletedScreen.SetActive(true);

        }

        public void recommendationScreenSetup()
        {
            int correctSteps = 0;
            for (int i = 0; i < Obj2_Level2_PlayerController.getScoreDatas.Count; i++)
            {
                if (Obj2_Level2_PlayerController.getScoreDatas[i].Scrore != 0)
                {
                    correctSteps++;
                }
            }


            if (player.CircleCorrectIndicators[0].activeSelf == true)
            {
                player.CircleCorrectIndicators_F[0].SetActive(true);
            }
            else
            {
                player.CircleCorrectIndicators_F[0].SetActive(false);
            }
            if (player.CircleCorrectIndicators[1].activeSelf == true)
            {
                player.CircleCorrectIndicators_F[1].SetActive(true);
            }
            else
            {
                player.CircleCorrectIndicators_F[1].SetActive(false);
            }
            if (player.CircleCorrectIndicators[2].activeSelf == true)
            {
                player.CircleCorrectIndicators_F[2].SetActive(true);
            }
            else
            {
                player.CircleCorrectIndicators_F[2].SetActive(false);
            }
            if (player.CircleCorrectIndicators[3].activeSelf == true)
            {
                player.CircleCorrectIndicators_F[3].SetActive(true);
            }
            else
            {
                player.CircleCorrectIndicators_F[3].SetActive(false);
            }
            if (player.CircleCorrectIndicators[4].activeSelf == true)
            {
                player.CircleCorrectIndicators_F[4].SetActive(true);
            }
            else
            {
                player.CircleCorrectIndicators_F[4].SetActive(false);
            }
            if (player.CircleCorrectIndicators[5].activeSelf == true)
            {
                player.CircleCorrectIndicators_F[5].SetActive(true);
            }
            else
            {
                player.CircleCorrectIndicators_F[5].SetActive(false);
            }
            if (player.CircleCorrectIndicators[6].activeSelf == true)
            {
                player.CircleCorrectIndicators_F[6].SetActive(true);
            }
            else
            {
                player.CircleCorrectIndicators_F[6].SetActive(false);
            }
            if (player.CircleCorrectIndicators[7].activeSelf == true)
            {
                player.CircleCorrectIndicators_F[7].SetActive(true);
            }
            else
            {
                player.CircleCorrectIndicators_F[7].SetActive(false);
            }

            player.criticalErrorsDescriptionTxt_F.text = player.criticalErrorsDescriptionTxt.text;
            player.totalCorrectSteps_F.text = player.totalCorrectSteps.text;
            player.totalMarksEarned_F.text = player.totalMarksEarned.text;
            player.totalScorePercentage_F.text = ((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100).ToString("F1") + "%"; ;
            player.totalMarksEarned_F2.text = player.totalMarksEarned.text;
            player.totalScorePercentage_F2.text = ((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100).ToString("F1") + "%"; ;

            if (player.errorPanel.activeSelf == true)
            {
                player.errorPanel_F.SetActive(true);
            }
            else
            {
                player.errorPanel_F.SetActive(false);
            }

            if (player.step1ErrorBorder.activeSelf == true &&
               player.step5ErrorBorder.activeSelf == true)
            {
                player.critocalErrorHeadingTxt_F.text = "CRUCIAL STEP ERROR - STEP 1 AND STEP 5";
                player.criticalErrorsDescriptionTitleTxt_F.text = "FAILED TO DISCONNECT THE CIRCUIT BREAKER AND MISSED OR INCORRECTLY REALIGNED THE BENT BLADE";
                player.criticalErrorsDescriptionTxt_F.text = "Step 1 and 5 are crucial steps. Since a mistake was made in them and you have reviewed the related scenario-based questions, it is recommended to retake the test.";
            }
            else if (player.step1ErrorBorder.activeSelf == true)
            {
                player.critocalErrorHeadingTxt_F.text = "CRUCIAL STEP ERROR - STEP 1";
                player.criticalErrorsDescriptionTitleTxt_F.text = "FAILED TO DISCONNECT THE CIRCUIT BREAKER";
                player.criticalErrorsDescriptionTxt_F.text = "Step 1 is a crucial step. Since a mistake was made in it and you have reviewed the related scenario-based questions, it is recommended to retake the test.";
            }
            else if (player.step5ErrorBorder.activeSelf == true)
            {
                player.critocalErrorHeadingTxt_F.text = "CRUCIAL STEP ERROR - STEP 5";
                player.criticalErrorsDescriptionTitleTxt_F.text = "FAILED TO CORRECTLY REALIGN THE BENT BLADE";
                player.criticalErrorsDescriptionTxt_F.text = "Step 5 is a crucial step. Since a mistake was made in it and you have reviewed the related scenario-based questions, it is recommended to retake the test.";
            }

            if (((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100) < 35f
            )
            {
                player.feebackPageRecommendationTxt.text = "It seems you are not clear with the skills and concepts taught. Please go through the learning session carefully and attempt the test again to strengthen your understanding.";

            }
            else if (((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100) >= 35f &&
            ((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100) <= 59f)
            {
                player.feebackPageRecommendationTxt.text = "You can do much better! It is recommended that you reattempt the test to further improve your learning and scores. A little effort will make a big difference.";

            }
            else if (((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100) >= 60f &&
            ((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100) <= 79f)
            {
                player.feebackPageRecommendationTxt.text = "Good work! You have demonstrated a solid understanding of the content. Consider reviewing any areas where you made mistakes and attempt the test again to aim for an even higher score.";

            }
            else if (((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100) >= 80f &&
            ((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100) <= 100f)
            {
                player.feebackPageRecommendationTxt.text = "Excellent performance! You have shown outstanding mastery of the skills and concepts covered. Keep up the great work and continue to the next objective with confidence.";

            }



            if ((player.step1ErrorBorder.activeSelf == false &&
               player.step5ErrorBorder.activeSelf == false) &&
               ((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100) >= 35f)
            {
                player.feedbackPageRetryButton.interactable = true;
                player.feedbackPageNextObjectiveButton.interactable = true;
            }
            else if ((player.step1ErrorBorder.activeSelf == false &&
               player.step5ErrorBorder.activeSelf == false) &&
               ((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100) < 35f)
            {
                player.feedbackPageRetryButton.interactable = true;
                player.feedbackPageNextObjectiveButton.interactable = false;
            }
            else if ((player.step1ErrorBorder.activeSelf == true ||
               player.step5ErrorBorder.activeSelf == true) &&
               ((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100) >= 35f)
            {
                player.feedbackPageRetryButton.interactable = true;
                player.feedbackPageNextObjectiveButton.interactable = true;
            }
            else if ((player.step1ErrorBorder.activeSelf == true ||
               player.step5ErrorBorder.activeSelf == true) &&
               ((correctSteps / (float)Obj2_Level2_PlayerController.getScoreDatas.Count) * 100) < 35f)
            {
                player.feedbackPageRetryButton.interactable = true;
                player.feedbackPageNextObjectiveButton.interactable = false;
            }



        }

        private void loadHomeScene()
        {
            FindFirstGameObject("Login_Canvas")?.SetActive(true);
            SceneManager.LoadSceneAsync("Level_Selector", LoadSceneMode.Single);
        }

        private IEnumerator traversal_Start()
        {
            traversalStartButton.onClick.RemoveAllListeners();
            traversalStartButton.gameObject.SetActive(false);
            traversalPage.SetActive(true);
            yield return new WaitForSeconds(1f);
            SceneManager.LoadSceneAsync("Obj2_Level_3", LoadSceneMode.Single);
        }

        /// <summary>
        /// Handler for the "Next Score" button. Skips to recommendation screen.
        /// </summary>
        public void NextScoreBtn()
        {
            mono.StopAllCoroutines();
            mono.StartCoroutine(EnableRecomandationScreen());
        }
        /// <summary>
        /// Handler for the "Restart Level" button. Reloads the scene.
        /// </summary>
        public void RestartLevel()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            //player.SelectLanguage(CommonScript.Languagesstr);
            //mono.StartCoroutine(ResetLevelData());
            SceneManager.LoadSceneAsync("Obj2_Level_2");

        }
        /// <summary>
        /// Coroutine to reset level data and UI.
        /// </summary>
        IEnumerator ResetLevelData()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            float waitAnimationTime = 0f;
            fanbent.transform.eulerAngles = new Vector3(0f, 180f, 0f);
            animator.SetBool("Obj2_Level2_BentBladeFormativeResetLevel", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeResetLevel")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeResetLevel", false);
            LevelCompletedScreen.SetActive(false);
            player.SelectLanguage(CommonScript.Languagesstr);
        }
        int ind = 1;
        /// <summary>
        /// Handler for the regulator button. Adjusts fan speed and regulator UI.
        /// </summary>
        public void RegulatorButton()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            if (player.isRegulatorClockwise)
            {
                ind++;
            }
            else
            {
                ind--;
            }
            Regulator_5_CameraUI_Question.SetActive(false);
            Regulator_4_CameraUI_Question.SetActive(false);
            Regulator_3_CameraUI_Question.SetActive(false);
            Regulator_2_CameraUI_Question.SetActive(false);
            Regulator_1_CameraUI_Question.SetActive(false);

            switch (ind)
            {
                case 1:
                    fanbent.GetComponent<FanRotation>().rotationSpeed = 150;
                    Regulator_1_CameraUI_Question.SetActive(true);
                    break;
                case 2:
                    fanbent.GetComponent<FanRotation>().rotationSpeed = 300;
                    Regulator_2_CameraUI_Question.SetActive(true);
                    break;
                case 3:
                    fanbent.GetComponent<FanRotation>().rotationSpeed = 450;
                    Regulator_3_CameraUI_Question.SetActive(true);
                    break;
                case 4:
                    fanbent.GetComponent<FanRotation>().rotationSpeed = 600;
                    Regulator_4_CameraUI_Question.SetActive(true);
                    break;
                case 5:
                    fanbent.GetComponent<FanRotation>().rotationSpeed = 750;
                    Regulator_5_CameraUI_Question.SetActive(true);
                    break;
            }
            if (player.isRegulatorClockwise)
            {
                if (ind >= 5)
                {
                    player.isRegulatorClockwise = false;
                }
            }
            else
            {
                if (ind <= 1)
                {
                    player.isRegulatorClockwise = true;
                }
            }
            if (!fanbent.GetComponent<FanRotation>().isStopping)
            {
                fanbent.GetComponent<FanRotation>().CurrentrotationSpeed = fanbent.GetComponent<FanRotation>().rotationSpeed;
            }
        }
        /// <summary>
        /// Handler for the "Repair Done" button. Shows repair done popup.
        /// </summary>
        public void RepairDoneBtn()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            RepairDonePopup.SetActive(true);
        }
        /// <summary>
        /// Handler for confirming repair completion. Updates score and transitions state.
        /// </summary>
        public void RepairDoneYesBtn()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            RepairDonePopup.SetActive(false);
            player.ScoreStep("Step1", 0);
            player.ScoreStep("Step2", 0);
            player.ScoreStep("Step3", 0);
            if (player.Rulermeasure)
            {
                player.ScoreStep("Step4", 10);
            }
            if (!player.bentBlade)
            {
                player.ScoreStep("Step5", 10);
            }
            if (player.Rulerverify)
            {
                player.ScoreStep("Step6", 10);
            }

            FindFirstGameObject("Dirt_Blade1Animation").gameObject.SetActive(false);
            FindFirstGameObject("Dirt (1)_Blade1Animation").gameObject.SetActive(false);

            FindFirstGameObject("Dirt_Blade2Animation").gameObject.SetActive(false);
            FindFirstGameObject("Dirt (1)_Blade2Animation").gameObject.SetActive(false);

            FindFirstGameObject("Dirt_Blade3Animation").gameObject.SetActive(false);
            FindFirstGameObject("Dirt (1)_Blade3Animation").gameObject.SetActive(false);
            FindFirstGameObject("Dirt (2)_Blade3Animation").gameObject.SetActive(false);


            player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeFanSwitchBoard_Question);
        }
        /// <summary>
        /// Handler for the "Hand" button. Transitions to blade fix state.
        /// </summary>
        public void ClickHandBtn()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFix_Question);
        }
        /// <summary>
        /// Handler for the "Select Tools" button. Shows start repair popup if needed.
        /// </summary>
        public void SelectToolsBtn()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            if (!CompleteExitPopup.activeSelf && !player.isRepairDone)
            {
                StartRepairTaskPopup.SetActive(true);
            }
        }
        /// <summary>
        /// Handler for confirming start repair task. Plays switch-on VO or enables tools.
        /// </summary>
        public void StartRepairTaskPopupYesBtn()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            StartRepairTaskPopup.SetActive(false);
            if (!FindFirstGameObject("SwitchOff_CameraUI_Question").activeSelf)
            {
                mono.StartCoroutine(SwitchONVO());
            }
            else
            {
                audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                if (player.disconnectPower)
                {
                    player.ScoreStep("Step1", 10);
                }
                player.isRepairDone = true;
                mono.StartCoroutine(ToolEnableplayAnimation());
            }
        }
        /// <summary>
        /// Per-frame update logic. Handles raycast-based user interactions and state transitions.
        /// </summary>
        public void Update()
        {
            RaycastHit hit;

            if (fpsCamera == null)
            {
                FindCustom findCustom = new FindCustom();

                fpsCamera = findCustom.findFirstGameObjectFromActiveScene("FPS Camera").gameObject.GetComponent<Camera>();
            }

            if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.TransformDirection(Vector3.down), out hit, 2.3f) && Time.timeScale == 1)
            {
                if (hit.collider.gameObject.name == "FootPrint1 Circuit Breaker Location")
                {
                    waitVOStop();
                    hit.collider.gameObject.SetActive(false);
                    ShowCircuitBreaker();

                }
                else if (hit.collider.gameObject.name == "FootPrint1")
                {
                    waitVOStop();
                    hit.collider.gameObject.SetActive(false);
                    mono.StartCoroutine(stateProcess());
                    simplePlayerController.moveDirection = Vector3.zero;
                    simplePlayerController.Side = "";
                    simplePlayerController.isMove = false;
                    simplePlayerController.isRotate = false;
                    GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;

#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
           Debug.Log("Android Controls Off!");
#endif
                    player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level2_BladeBendFormativeFanSwitchBoard_Question);
                    //Exit();
                }
                Ray ray2;
                RaycastHit hit2;
                ray2 = animationCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray2, out hit2) && Input.GetMouseButtonDown(0))
                {
                    Debug.Log(hit2.collider.name);

                    if (hit2.collider.name == "FanSwitchClickArea_Question")
                    {
                        if (FindFirstGameObject("SwitchOn_CameraUI_Question").activeSelf)
                        {
                            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                            waitVOStop();
                            if (player.disconnectPower)
                            {
                                //player.ScoreStep("Step1", 0);
                                player.ScoreStep("Step2", 10);
                            }
                            else
                            {
                                if (Obj2_Level2_PlayerController.getScoreDatas[0].Scrore == 10 && player.isRepairDone && !player.disconnectPower)
                                {
                                    player.ScoreStep("Step7", 10);
                                }
                                if (Obj2_Level2_PlayerController.getScoreDatas[1].Scrore != 1)
                                {
                                    player.ScoreStep("Step1", 0);
                                    player.ScoreStep("Step2", 0);
                                    player.ScoreStep("Step3", 0);
                                    player.ScoreStep("Step4", 0);
                                    player.ScoreStep("Step5", 0);
                                    player.ScoreStep("Step6", 0);
                                    player.ScoreStep("Step7", 0);
                                    player.ScoreStep("Step8", 10);
                                }

                            }
                            player.NoiseSoundEffectSource.Stop();
                            player.NoiseSoundEffectSource.clip = null;
                            player.NoiseSoundEffectSource.loop = false;
                            FindFirstGameObject("SwitchOff_CameraUI_Question").SetActive(true);
                            FindFirstGameObject("SwitchOn_CameraUI_Question").SetActive(false);
                            fanbent.GetComponent<FanRotation>().isStopping = true;
                        }
                        else if (FindFirstGameObject("SwitchOff_CameraUI_Question").activeSelf)
                        {
                            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                            waitVOStop();
                            FindFirstGameObject("SwitchOff_CameraUI_Question").SetActive(false);
                            FindFirstGameObject("SwitchOn_CameraUI_Question").SetActive(true);
                            if (!player.disconnectPower)
                            {
                                fanbent.GetComponent<FanRotation>().isStopping = false;
                                fanbent.GetComponent<FanRotation>().CurrentrotationSpeed = fanbent.GetComponent<FanRotation>().rotationSpeed;
                                if (player.bentBlade)
                                {
                                    mono.StartCoroutine(playNoiseSound());
                                }
                                if (Obj2_Level2_PlayerController.getScoreDatas[0].Scrore == 10 && player.isRepairDone && !player.disconnectPower)
                                {
                                    player.ScoreStep("Step7", 10);
                                }

                                if (Obj2_Level2_PlayerController.getScoreDatas[1].Scrore != 1)
                                {
                                    player.ScoreStep("Step1", 0);
                                    player.ScoreStep("Step2", 0);
                                    player.ScoreStep("Step3", 0);
                                    player.ScoreStep("Step4", 0);
                                    player.ScoreStep("Step5", 0);
                                    player.ScoreStep("Step6", 0);
                                    player.ScoreStep("Step7", 0);
                                    player.ScoreStep("Step8", 10);
                                }
                            }
                            else
                            {
                                //player.ScoreStep("Step1", 0);
                                player.ScoreStep("Step2", 10);
                            }

                        }
                    }
                    else if (hit2.collider.name == "Regulator_CameraUI_Question_ClickArea")
                    {
                        waitVOStop();
                        RegulatorButton();
                    }
                    //else if (hit2.collider.name == "FullDropAreaForToolBoxEnable")
                    //{
                    //    if (!CompleteExitPopup.activeSelf && !player.isRepairDone)
                    //    {
                    //        player.isRepairDone = true;
                    //        mono.StartCoroutine(ToolEnableplayAnimation());
                    //    }


                    //    Debug.Log(hit2.collider.name);
                    //}
                    else if (hit2.collider.name == "Cleaning Cloth Main ToolBox")
                    {
                        audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                        waitVOStop();
                        player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeCleaningCloth_Question);
                    }
                    else if (hit2.collider.name == "Ruler Main ToolBox")
                    {
                        audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                        waitVOStop();
                        player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeRuler_Question);
                    }
                }

                if (waitVObool == true)
                {
                    waitVOtimer += Time.deltaTime;

                    if (waitVOtimer > waitVOtimerTarget)
                    {
                        waitVOtimer = 0f;
                        playWaitVO();
                    }
                }

            }
        }
        /// <summary>
        /// Coroutine to play fan noise sound effect.
        /// </summary>
        private IEnumerator playNoiseSound()
        {
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.SoundEffectClips)
            {
                if (c.name == "old-fan-sound")
                {
                    audioClip = c;
                }
            }
            player.NoiseSoundEffectSource.clip = audioClip; /// Added time for showing fan moving with noise.
            waitTime = player.NoiseSoundEffectSource.clip.length;
            player.NoiseSoundEffectSource.Play();
            player.NoiseSoundEffectSource.loop = true;
            yield return new WaitForSeconds(waitTime);
            //player.NoiseSoundEffectSource.clip = null;
        }
        /// <summary>
        /// Plays the wait voice-over and starts the timer coroutine.
        /// </summary>
        public void playWaitVO()
        {
            mono.StartCoroutine(remainertimeVO());
            //switch (waitVONumber)
            //{
            //    case 1:
            //        playNavigateWaitVO();
            //        break;
            //    case 2:
            //        mono.StartCoroutine(playOpenCBVO());
            //        break;
            //    case 3:
            //        mono.StartCoroutine(playFlipCBVO());
            //        break;
            //    case 4:
            //        mono.StartCoroutine(playNavigateButtonCBVO());
            //        break;
            //    case 5:
            //        mono.StartCoroutine(playCloseCBVO());
            //        break;
            //    case 6:
            //        mono.StartCoroutine(remainertimeVO());
            //        break;
            //}
        }
        /// <summary>
        /// Coroutine to play remaining time voice-over and show subtitles.
        /// </summary>
        IEnumerator remainertimeVO()
        {
            waitVOStop();

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Fix the issues related to bent blades. Use the tool box to get the required tools to fix them. Use the navigation button to reach the circuit breaker.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Fix the issues related to bent blades. Use the tool box to get the required tools to fix them. Use the navigation button to reach the circuit breaker.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Fix the issues related to bent blades. Use the tool box to get the required tools to fix them. Use the navigation button to reach the circuit breaker.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("टेढ़े ब्लेड की समस्या ठीक करें। आवश्यक टूल्स के लिए टूल बॉक्स का उपयोग करें। सर्किट ब्रेकर तक पहुंचने के लिए नेविगेशन बटन का इस्तेमाल करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Fix the issues related to bent blades. Use the navigation buttons to reach the circuit breaker.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Fix the issues related to bent blades. Use the tool box to get the required tools to fix them. Use the navigation button to reach the circuit breaker.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

        }
        /// <summary>
        /// Coroutine to play switch-off voice-over and show subtitles.
        /// </summary>
        IEnumerator playSwitchOffVO()
        {
            waitVOStop();

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Switch Off the fan first.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Switch Off the fan first.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Switch Off the fan first.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("सबसे पहले पंखा बंद करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Switch Off the fan first.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Switch Off the fan first.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }


        }
        /// <summary>
        /// Starts the wait VO timer.
        /// </summary>
        public void waitVOStart()
        {
            waitVOStop();
            waitVObool = true;
            waitVOtimer = 0f;
        }
        /// <summary>
        /// Stops the wait VO timer.
        /// </summary>
        public void waitVOStop()
        {
            waitVObool = false;
            waitVOtimer = 0f;
        }
        /// <summary>
        /// Handler for the navigation button. Plays appropriate VO or navigates to circuit breaker.
        /// </summary>
        public void navigate()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            waitVOStop();
            if (!FindFirstGameObject("SwitchOff_CameraUI_Question").activeSelf)
            {
                mono.StartCoroutine(SwitchONVO());
            }
            else
            {
                if (!fanbent.GetComponent<FanRotation>().isStopping)
                {
                    mono.StartCoroutine(playSwitchOffVO());
                }
                else
                {
                    mono.StartCoroutine(navigateOnClick());
                }
            }
        }
        /// <summary>
        /// Coroutine to play switch-on voice-over and show subtitles.
        /// </summary>
        IEnumerator SwitchONVO()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Always ensure the switch is turned off before proceeding further.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Always ensure the switch is turned off before proceeding further.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Always ensure the switch is turned off before proceeding further.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("आगे बढ़ने से पहले हमेशा स्विच बंद होना सुनिश्चित करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Always ensure the switch is turned off before proceeding further.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Always ensure the switch is turned off before proceeding further.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            waitVOStop();
            player.NoiseSoundEffectSource.Stop();
            player.NoiseSoundEffectSource.clip = null;
            player.NoiseSoundEffectSource.loop = false;
            FindFirstGameObject("SwitchOff_CameraUI_Question").SetActive(true);
            FindFirstGameObject("SwitchOn_CameraUI_Question").SetActive(false);
            fanbent.GetComponent<FanRotation>().isStopping = true;

        }
        /// <summary>
        /// Coroutine to animate navigation to circuit breaker.
        /// </summary>
        public IEnumerator navigateOnClick()
        {
            FullDropAreaForToolBoxEnable.GetComponent<BoxCollider>().enabled = false;
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            if (player.DirtClean)
            {
                FindFirstGameObject("Part_1").gameObject.GetComponent<Obj2_level2_AnimationEvents>().DisableInteractiveDirtOnBentFan();
            }
            else
            {
                FindFirstGameObject("Part_1").gameObject.GetComponent<Obj2_level2_AnimationEvents>().EnableInteractiveDirtOnBentFan();
            }
            float waitAnimationTime = 0f;
            GototheCircuitBreakerButton.gameObject.SetActive(false);
            GototheFanButton.gameObject.SetActive(false);
            animator.SetBool("Obj2_Level2_BentBladeFormativeUIDisable", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeUIDisable")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeUIDisable", false);
            simplePlayerController.transform.localPosition = new Vector3(36.75f, 1.2f, 9f);
            simplePlayerController.rotationY = 180;
            simplePlayerController.moveDirection = Vector3.zero;
            simplePlayerController.Side = "";
            simplePlayerController.VerticalInput = 0f;
            simplePlayerController.HorizontalInput = 0f;

            simplePlayerController.transform.localRotation = Quaternion.Euler(0, simplePlayerController.rotationY * simplePlayerController.lookSpeed, 0);
            simplePlayerController.isMove = false;
            simplePlayerController.isRotate = false;
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
            simplePlayerController.gameObject.GetComponent<CharacterController>().enabled = true;
            GototheCircuitBreakerButton.gameObject.SetActive(true);
            yield return new WaitForSeconds(0.5f);
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = true;

#if PLATFORM_ANDROID && !UNITY_EDITOR
           simplePlayerController.AndroidArrowObj.SetActive(true);
           Debug.Log("Android Controls On!");
#endif
        }
        /// <summary>
        /// Handler for closing the circuit breaker panel. Starts close panel coroutine.
        /// </summary>
        public void closeCBPanel()
        {
            closeCBButton.onClick.RemoveAllListeners();
            mono.StartCoroutine(closeCBPanelOnClick());
        }
        /// <summary>
        /// Coroutine to animate closing the circuit breaker panel.
        /// </summary>
        public IEnumerator closeCBPanelOnClick()
        {
            waitVOStop();

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            if (player.disconnectPower)
            {
                animator.SetBool("Obj2_Level2_BentBladeFormativeCloseCB_ON", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level2_BentBladeFormativeCloseCB_ON")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level2_BentBladeFormativeCloseCB_ON", false);
            }
            else
            {
                animator.SetBool("Obj2_Level2_BentBladeFormativeCloseCB", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level2_BentBladeFormativeCloseCB")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level2_BentBladeFormativeCloseCB", false);
            }
            simplePlayerController.gameObject.GetComponent<CharacterController>().enabled = false;
            waitVONumber = 4;
            fuseOutline.enabled = false;

            openButton.onClick.RemoveAllListeners();
            openButton.onClick.AddListener(OpenCircuitBreaker);

            //GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = true;

        }
        /// <summary>
        /// Shows the circuit breaker UI and disables player movement.
        /// </summary>
        public void ShowCircuitBreaker()
        {
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
           Debug.Log("Android Controls Off!");
#endif

            mono.StartCoroutine(ShowCircuitBreakerAnimation());
        }
        /// <summary>
        /// Coroutine to animate showing the circuit breaker.
        /// </summary>
        IEnumerator ShowCircuitBreakerAnimation()
        {
            waitVOStop();

            openButton.onClick.RemoveAllListeners();

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;
            GototheCircuitBreakerButton.gameObject.SetActive(false);
            GototheFanButton.gameObject.SetActive(false);
            animator.SetBool("Obj2_Level2_BentBladeFormativeOpenCB", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeOpenCB")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeOpenCB", false);

            openButton.onClick.RemoveAllListeners();
            openButton.onClick.AddListener(OpenCircuitBreaker);

            waitVONumber = 2;

        }

        /// <summary>
        /// Handler for opening the circuit breaker. Starts open animation coroutine.
        /// </summary>
        public void OpenCircuitBreaker()
        {
            mono.StartCoroutine(OpenCircuitBreakerAnimation());
        }
        /// <summary>
        /// Coroutine to animate opening the circuit breaker.
        /// </summary>
        IEnumerator OpenCircuitBreakerAnimation()
        {
            waitVOStop();

            actionButton.onClick.RemoveAllListeners();

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            fuseOutline.enabled = true;

            float waitAnimationTime = 0f;




            if (player.disconnectPower)
            {
                animator.SetBool("Obj2_Level2_BentBladeFormativeSelectCB_ON", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level2_BentBladeFormativeSelectCB_ON")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level2_BentBladeFormativeSelectCB_ON", false);
                actionButton.onClick.RemoveAllListeners();
                actionButton.onClick.AddListener(FlipCircuitBreakerOn);
            }
            else
            {
                animator.SetBool("Obj2_Level2_BentBladeFormativeSelectCB", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level2_BentBladeFormativeSelectCB")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level2_BentBladeFormativeSelectCB", false);
                actionButton.onClick.RemoveAllListeners();
                actionButton.onClick.AddListener(FlipCircuitBreakerOff);
            }
            closeCBButton.onClick.RemoveAllListeners();
            closeCBButton.onClick.AddListener(closeCBPanel);

            navigationButton.onClick.RemoveAllListeners();
            navigationButton.onClick.AddListener(navigateCBExit);

            waitVONumber = 3;

        }
        /// <summary>
        /// Handler for flipping the circuit breaker on. Starts animation coroutine.
        /// </summary>
        public void FlipCircuitBreakerOn()
        {
            mono.StartCoroutine(FlipCircuitBreakerAnimationOn());
        }
        /// <summary>
        /// Coroutine to animate flipping the circuit breaker on.
        /// </summary>
        IEnumerator FlipCircuitBreakerAnimationOn()
        {
            player.disconnectPower = false;
            //if (player.isRepairDone)
            //    player.ScoreStep("Step7", 10);
            waitVOStop();

            navigationButton.onClick.RemoveAllListeners();

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level2_BentBladeFormativeFlipCB_ON", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeFlipCB_ON")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeFlipCB_ON", false);

            closeCBButton.onClick.RemoveAllListeners();
            closeCBButton.onClick.AddListener(closeCBPanel);

            navigationButton.onClick.RemoveAllListeners();
            navigationButton.onClick.AddListener(navigateCBExit);

            waitVONumber = 5;

        }
        /// <summary>
        /// Handler for flipping the circuit breaker off. Starts animation coroutine.
        /// </summary>
        public void FlipCircuitBreakerOff()
        {
            mono.StartCoroutine(FlipCircuitBreakerAnimationOff());
        }
        /// <summary>
        /// Coroutine to animate flipping the circuit breaker off.
        /// </summary>
        IEnumerator FlipCircuitBreakerAnimationOff()
        {
            waitVOStop();
            //player.ScoreStep("Step1", 10);


            navigationButton.onClick.RemoveAllListeners();
            player.disconnectPower = true;
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level2_BentBladeFormativeFlipCB", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeFlipCB")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeFlipCB", false);

            closeCBButton.onClick.RemoveAllListeners();
            closeCBButton.onClick.AddListener(closeCBPanel);

            navigationButton.onClick.RemoveAllListeners();
            navigationButton.onClick.AddListener(navigateCBExit);

            waitVONumber = 5;

        }
        /// <summary>
        /// Handler for navigating back from the circuit breaker. Starts exit animation coroutine.
        /// </summary>
        public void navigateCBExit()
        {
            navigationButton.onClick.RemoveAllListeners();
            mono.StartCoroutine(navigateCBExitAnimation());
        }
        /// <summary>
        /// Coroutine to animate exiting the circuit breaker panel.
        /// </summary>
        IEnumerator navigateCBExitAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level2_BentBladeFormative_CBExit", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormative_CBExit")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormative_CBExit", false);
            simplePlayerController.rotationY = 0;
            simplePlayerController.moveDirection = Vector3.zero;
            simplePlayerController.Side = "";
            simplePlayerController.transform.localPosition = new Vector3(simplePlayerController.transform.localPosition.x, 1f, simplePlayerController.transform.localPosition.z);
            simplePlayerController.transform.localRotation = Quaternion.Euler(0, simplePlayerController.rotationY * simplePlayerController.lookSpeed, 0);
            simplePlayerController.isMove = false;
            simplePlayerController.isRotate = false;
            simplePlayerController.VerticalInput = 0f;
            simplePlayerController.HorizontalInput = 0f;
            simplePlayerController.gameObject.GetComponent<CharacterController>().enabled = false;
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = true;
            yield return new WaitForSeconds(0.5f);
            simplePlayerController.gameObject.GetComponent<CharacterController>().enabled = true;

#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(true);
           Debug.Log("Android Controls On!");
#endif
            FindCustom findCustom = new FindCustom();
            ArrowsFanToCB = findCustom.findFirstGameObjectFromActiveScene("Arrows Fan To Circuit Breaker");
            ArrowsCBToFan = findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan");
            ArrowsFanToCB.SetActive(false);
            ArrowsCBToFan.SetActive(true);
            GototheFanButton.gameObject.SetActive(true);

            SimplePlayerController.UserAutoNavigationButton = GototheFanButton;
        }
        /// <summary>
        /// Handler for navigating to the fan. Updates player position and UI.
        /// </summary>
        public void GotofanBtn()
        {
#if PLATFORM_ANDROID && !UNITY_EDITOR
           simplePlayerController.AndroidArrowObj.SetActive(false);
            Debug.Log("Android Controls On!");
#endif
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            simplePlayerController.gameObject.GetComponent<CharacterController>().enabled = false;
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
            GototheFanButton.gameObject.SetActive(false);

            mono.StartCoroutine(CBToFanAutoNavigation());


        }
        /// <summary>
        /// Handler for navigating to the circuit breaker. Updates player position and UI.
        /// </summary>
        public void GotoCBBtn()
        {
#if PLATFORM_ANDROID && !UNITY_EDITOR
           simplePlayerController.AndroidArrowObj.SetActive(false);
           Debug.Log("Android Controls On!");
#endif
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            simplePlayerController.gameObject.GetComponent<CharacterController>().enabled = false;
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
            GototheCircuitBreakerButton.gameObject.SetActive(false);

            mono.StartCoroutine(GoToCBAutoNavigation());

        }
        IEnumerator CBToFanAutoNavigation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level2_CBToFanAutoNavigation", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_CBToFanAutoNavigation")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_CBToFanAutoNavigation", false);

            simplePlayerController.transform.localPosition = new Vector3(36.75f, 0.679f, 9f);
            simplePlayerController.rotationY = 0;
            simplePlayerController.moveDirection = Vector3.zero;
            simplePlayerController.Side = "";
            simplePlayerController.isMove = false;
            simplePlayerController.isRotate = false;
            simplePlayerController.VerticalInput = 0f;
            simplePlayerController.HorizontalInput = 0f;
            simplePlayerController.gameObject.GetComponent<CharacterController>().enabled = true;
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = true;

            SimplePlayerController.UserAutoNavigationButton = GototheCircuitBreakerButton;
        }
        IEnumerator GoToCBAutoNavigation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level2_GoToCBAutoNavigation", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_GoToCBAutoNavigation")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_GoToCBAutoNavigation", false);

            simplePlayerController.rotationY = 180;
            simplePlayerController.transform.localPosition = new Vector3(30f, 0.65f, -5.73f);

            simplePlayerController.moveDirection = Vector3.zero;
            simplePlayerController.Side = "";
            simplePlayerController.isMove = false;
            simplePlayerController.isRotate = false;
            simplePlayerController.VerticalInput = 0f;
            simplePlayerController.HorizontalInput = 0f;
            simplePlayerController.gameObject.GetComponent<CharacterController>().enabled = true;
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = true;

            SimplePlayerController.UserAutoNavigationButton = GototheFanButton;
        }
        /// <summary>
        /// Plays navigation wait voice-over.
        /// </summary>
        public void playNavigateWaitVO()
        {
            mono.StartCoroutine(navigateWaitVO());
        }
        /// <summary>
        /// Coroutine to play navigation wait voice-over and show subtitles.
        /// </summary>
        IEnumerator navigateWaitVO()
        {
            waitVObool = false;
            waitVOtimer = 0f;

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line26_GoingToCBWait_1a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Disconnect the power supply first by using the navigation button to reach the circuit breaker.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Disconnect the power supply first by using the navigation button to reach the circuit breaker.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("पहले नेविगेशन बटन से सर्किट ब्रेकर तक जाकर पावर सप्लाई काटें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Disconnect the power supply first by using the navigation button to reach the circuit breaker.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Disconnect the power supply first by using the navigation button to reach the circuit breaker.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

            waitVObool = true;

        }
        /// <summary>
        /// Called when exiting this state. Cleans up and logs exit.
        /// </summary>
        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level2_BladeBendFormativeFanSwitchBoard_Question");

        }
        /// <summary>
        /// Utility method to find a GameObject by name in the scene, including inactive objects.
        /// </summary>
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
