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
using DG.Tweening;


namespace DesignPatterns.State
{
    public class Obj2_Level1_CrackFix_ToolSelection_Question : IState
    {
        private Obj2_Level1_PlayerController player;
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

        public Button navigationButton;
        public Button openButton;
        public Button actionButton;
        public Button nextButton;
        public Button workCompletedButton;

        public GameObject ArrowsFanToCB;
        public GameObject ArrowsCBToFan;

        public GameObject questionPanel;

        public GameObject placedToolsParent;
        public GameObject epoxyPlacedTool;
        public GameObject supergluePlacedTool;
        public GameObject screwdriverPlacedTool;
        public GameObject woodgluePlacedTool;
        public GameObject fevicolPlacedTool;
        public GameObject paintBucketAndBrushPlacedTool;

        public GameObject epoxyToolBox;
        public GameObject superglueToolBox;
        public GameObject screwdriverToolBox;
        public GameObject woodglueToolBox;
        public GameObject fevicolToolBox;
        public GameObject paintBucketAndBrushToolBox;


        public Button submitButton;
        public int attemptNumber;

        public GameObject selectedTool = null;
        public GameObject selectedToolInstance = null;
        public bool isCorrectTool;
        public bool isInteractionRunning = false;
        public bool selectedEpoxy;
        public bool selectedSuperGlue;

        public Camera animationCamera;

        public GameObject toolDropArea;

        // pass in any parameters you need in the constructors
        public Obj2_Level1_CrackFix_ToolSelection_Question(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            FindCustom findCustom = new FindCustom();

            navigationButton = findCustom.findFirstGameObjectFromActiveScene("NavigateButton").GetComponent<Button>();
            workCompletedButton = findCustom.findFirstGameObjectFromActiveScene("WorkCompletedButton").GetComponent<Button>();
            openButton = findCustom.findFirstGameObjectFromActiveScene("OpenButton BladeBendFix").GetComponent<Button>();
            actionButton = findCustom.findFirstGameObjectFromActiveScene("InvisibleSelection BladeBendFix").GetComponent<Button>();
            nextButton = findCustom.findFirstGameObjectFromActiveScene("NextButton").GetComponent<Button>();
            submitButton = findCustom.findFirstGameObjectFromActiveScene("SubmitButton_CrackFix_1").GetComponent<Button>();
            questionPanel = findCustom.findFirstGameObjectFromActiveScene("QuestionPanel");
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera").GetComponent<Camera>();
            toolDropArea = findCustom.findFirstGameObjectFromActiveScene("DropAreaForToolSelection_CrackFix");

            placedToolsParent = findCustom.findFirstGameObjectFromActiveScene("CrackFix_PlacedTools_ToolSelection_Question");
            epoxyPlacedTool = findCustom.findFirstGameObjectFromActiveScene("Epoxy_PlacedTool_ToolSelection");
            supergluePlacedTool = findCustom.findFirstGameObjectFromActiveScene("SuperGlue_PlacedTool_ToolSelection");
            screwdriverPlacedTool = findCustom.findFirstGameObjectFromActiveScene("Screwdriver_PlacedTool_ToolSelection");
            woodgluePlacedTool = findCustom.findFirstGameObjectFromActiveScene("WoodGlue_PlacedTool_ToolSelection");
            fevicolPlacedTool = findCustom.findFirstGameObjectFromActiveScene("Fevicol_Main_PlacedTool_ToolSelection");
            paintBucketAndBrushPlacedTool = findCustom.findFirstGameObjectFromActiveScene("PaintBucketAndBrush_PlacedTool_ToolSelection");

            epoxyToolBox = findCustom.findFirstGameObjectFromActiveScene("Epoxy_Main_ToolBox_Animation");
            superglueToolBox = findCustom.findFirstGameObjectFromActiveScene("SuperGlueMain_ToolBox_Animation");
            screwdriverToolBox = findCustom.findFirstGameObjectFromActiveScene("Screwdriver_Main_ToolBox_Animation");
            woodglueToolBox = findCustom.findFirstGameObjectFromActiveScene("WoodGlue_Main_ToolBox_Animation");
            fevicolToolBox = findCustom.findFirstGameObjectFromActiveScene("Fevicol_Main_ToolBox_Animation");
            paintBucketAndBrushToolBox = findCustom.findFirstGameObjectFromActiveScene("PaintBucketAndBrush_Main_ToolBox_Animation");

            ArrowsFanToCB = findCustom.findFirstGameObjectFromActiveScene("Arrows Fan To Circuit Breaker");
            ArrowsCBToFan = findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan");
            ArrowsFanToCB.SetActive(false);
            ArrowsCBToFan.SetActive(true);

            selectedTool = null;
            selectedToolInstance = null;

            attemptNumber = 0;

            navigationButton.onClick.RemoveAllListeners();
            nextButton.onClick.RemoveAllListeners();
            workCompletedButton.onClick.RemoveAllListeners();
            workCompletedButton.onClick.AddListener(workCompleted);

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_CrackFix_ToolSelection_Question");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
           Debug.Log("Android Controls Off!");
#endif

            mono.StartCoroutine(stateProcess());
        }



        IEnumerator stateProcess()
        {
            questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "Drag the correct material from the toolbox to fix the cracks.";

            mono.StartCoroutine(playVoiceOvers());
            mono.StartCoroutine(playAnimation());
            yield return new WaitForSeconds(1);
        }

        public void workCompleted()
        {
            mono.StartCoroutine(playWorkCompletedVO());
        }

        IEnumerator playWorkCompletedVO()
        {
            workCompletedButton.onClick.RemoveAllListeners();

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "Line25_WorkCompletedWait_1a_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("You need to click this button only when you have fixed the bent blade.", waitTime);
            yield return new WaitForSeconds(waitTime);

            workCompletedButton.onClick.AddListener(workCompleted);


        }

        IEnumerator cleaningAnimation()
        {
            FindCustom findCustom = new FindCustom();
            GameObject clothMain = findCustom.findFirstGameObjectFromActiveScene("Cleaning Cloth Main ToolBox");
            GameObject clothInstance = GameObject.Instantiate(clothMain);
            GameObject blade1Point1 = findCustom.findFirstGameObjectFromActiveScene("Blade1 Cleaning Cloth AnimationPoint1");
            GameObject blade1Point2 = findCustom.findFirstGameObjectFromActiveScene("Blade1 Cleaning Cloth AnimationPoint2");
            GameObject blade1Point3 = findCustom.findFirstGameObjectFromActiveScene("Blade1 Cleaning Cloth AnimationPoint3");
            GameObject blade1Point4 = findCustom.findFirstGameObjectFromActiveScene("Blade1 Cleaning Cloth AnimationPoint4");
            GameObject blade2Point1 = findCustom.findFirstGameObjectFromActiveScene("Blade2 Cleaning Cloth AnimationPoint1");
            GameObject blade2Point2 = findCustom.findFirstGameObjectFromActiveScene("Blade2 Cleaning Cloth AnimationPoint2");
            GameObject blade2Point3 = findCustom.findFirstGameObjectFromActiveScene("Blade2 Cleaning Cloth AnimationPoint3");
            GameObject blade2Point4 = findCustom.findFirstGameObjectFromActiveScene("Blade2 Cleaning Cloth AnimationPoint4");
            GameObject blade3Point1 = findCustom.findFirstGameObjectFromActiveScene("Blade3 Cleaning Cloth AnimationPoint1");
            GameObject blade3Point2 = findCustom.findFirstGameObjectFromActiveScene("Blade3 Cleaning Cloth AnimationPoint2");
            GameObject blade3Point3 = findCustom.findFirstGameObjectFromActiveScene("Blade3 Cleaning Cloth AnimationPoint3");
            GameObject blade3Point4 = findCustom.findFirstGameObjectFromActiveScene("Blade3 Cleaning Cloth AnimationPoint4");

            SpriteRenderer blade1Dirt1 = findCustom.findFirstGameObjectFromActiveScene("DirtParent1_Interactive").transform.Find("Dirt").gameObject.GetComponent<SpriteRenderer>();
            SpriteRenderer blade1Dirt2 = findCustom.findFirstGameObjectFromActiveScene("DirtParent1_Interactive").transform.Find("Dirt (1)").gameObject.GetComponent<SpriteRenderer>();
            SpriteRenderer blade2Dirt1 = findCustom.findFirstGameObjectFromActiveScene("DirtParent2_Interactive").transform.Find("Dirt").gameObject.GetComponent<SpriteRenderer>();
            SpriteRenderer blade2Dirt2 = findCustom.findFirstGameObjectFromActiveScene("DirtParent2_Interactive").transform.Find("Dirt (1)").gameObject.GetComponent<SpriteRenderer>();
            SpriteRenderer blade3Dirt1 = findCustom.findFirstGameObjectFromActiveScene("DirtParent3_Interactive").transform.Find("Dirt").gameObject.GetComponent<SpriteRenderer>();
            SpriteRenderer blade3Dirt2 = findCustom.findFirstGameObjectFromActiveScene("DirtParent3_Interactive").transform.Find("Dirt (1)").gameObject.GetComponent<SpriteRenderer>();

            clothInstance.transform.eulerAngles = clothMain.transform.eulerAngles;
            clothInstance.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            clothInstance.transform.GetChild(0).localPosition = new Vector3(0.044f, -0.153f, -0.116f);
            clothInstance.transform.GetChild(0).localPosition = new Vector3(0f, -0.098f, -0.055f);
            clothInstance.transform.GetChild(0).localEulerAngles = new Vector3(0f, 0f, 0f);
            
            Color tempColor1 = blade1Dirt1.color;
            tempColor1.a = 1f;
            blade1Dirt1.color = tempColor1;
            tempColor1 = blade1Dirt2.color;
            tempColor1.a = 1f;
            blade1Dirt2.color = tempColor1;

            tempColor1 = blade2Dirt1.color;
            tempColor1.a = 1f;
            blade2Dirt1.color = tempColor1;
            tempColor1 = blade2Dirt2.color;
            tempColor1.a = 1f;
            blade2Dirt2.color = tempColor1;

            tempColor1 = blade3Dirt1.color;
            tempColor1.a = 1f;
            blade3Dirt1.color = tempColor1;
            tempColor1 = blade3Dirt2.color;
            tempColor1.a = 1f;
            blade3Dirt2.color = tempColor1;


            clothInstance.SetActive(true);
            clothInstance.transform.GetChild(0).gameObject.SetActive(true);
            clothMain.transform.GetChild(0).gameObject.SetActive(false);

            float elapsedTime = 0f;
            float waitTime = 0.5f;
            Vector3 currentPos = clothInstance.transform.position;
            Vector3 Gotoposition = blade1Point1.transform.position;
            Vector3 currentRot = clothInstance.transform.eulerAngles;
            Vector3 GotoRotation = blade1Point1.transform.eulerAngles;
            float currentDirtAplha;
            float targetDirtAlpha;
            Color tempColor;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade1Point2.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade1Point2.transform.eulerAngles;
            currentDirtAplha = blade1Dirt1.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade1Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade1Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade1Point1.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade1Point1.transform.eulerAngles;
            currentDirtAplha = blade1Dirt1.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade1Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade1Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade1Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade1Point3.transform.eulerAngles;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade1Point4.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade1Point4.transform.eulerAngles;
            currentDirtAplha = blade1Dirt2.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade1Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade1Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade1Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade1Point3.transform.eulerAngles;
            currentDirtAplha = blade1Dirt2.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade1Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade1Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }


            ////////

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point1.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point1.transform.eulerAngles;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point2.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point2.transform.eulerAngles;
            currentDirtAplha = blade2Dirt1.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade2Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade2Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point1.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point1.transform.eulerAngles;
            currentDirtAplha = blade2Dirt1.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade2Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade2Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point3.transform.eulerAngles;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point4.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point4.transform.eulerAngles;
            currentDirtAplha = blade2Dirt2.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade2Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade2Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade2Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade2Point3.transform.eulerAngles;
            currentDirtAplha = blade2Dirt2.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade2Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade2Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }
            

            ////////

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point1.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point1.transform.eulerAngles;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point2.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point2.transform.eulerAngles;
            currentDirtAplha = blade3Dirt1.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade3Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade3Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point1.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point1.transform.eulerAngles;
            currentDirtAplha = blade3Dirt1.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade3Dirt1.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade3Dirt1.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point3.transform.eulerAngles;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point4.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point4.transform.eulerAngles;
            currentDirtAplha = blade3Dirt2.color.a;
            targetDirtAlpha = 0.5f;
            tempColor = blade3Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade3Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            elapsedTime = 0f;
            waitTime = 0.5f;
            currentPos = clothInstance.transform.position;
            Gotoposition = blade3Point3.transform.position;
            currentRot = clothInstance.transform.eulerAngles;
            GotoRotation = blade3Point3.transform.eulerAngles;
            currentDirtAplha = blade3Dirt2.color.a;
            targetDirtAlpha = 0f;
            tempColor = blade3Dirt2.color;
            while (elapsedTime < waitTime)
            {
                clothInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                clothInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                tempColor.a = Mathf.Lerp(currentDirtAplha, targetDirtAlpha, (elapsedTime / waitTime));
                blade3Dirt2.color = tempColor;
                elapsedTime += Time.deltaTime;

                yield return null;
            }


            clothInstance.SetActive(false);
            clothMain.transform.GetChild(0).gameObject.SetActive(true);

            GameObject.Destroy(clothInstance);

            isInteractionRunning = true;

        }


        IEnumerator PromptHandAnimation()
        {
            FindCustom findCustom = new FindCustom();
            GameObject clothMain = findCustom.findFirstGameObjectFromActiveScene("Cleaning Cloth Main ToolBox");
            GameObject clothInstance = GameObject.Instantiate(clothMain);
            
            GameObject hand1Point0 = findCustom.findFirstGameObjectFromActiveScene("Cleaning Cloth Hand AnimationPoint0");
            GameObject hand1Point1 = findCustom.findFirstGameObjectFromActiveScene("Cleaning Cloth Hand AnimationPoint1");
            GameObject hand1Point2 = findCustom.findFirstGameObjectFromActiveScene("Cleaning Cloth Hand AnimationPoint2");

            GameObject handInstance = GameObject.Instantiate(hand1Point0.gameObject.transform.GetChild(0).gameObject);

            GameObject clothPoint1 = findCustom.findFirstGameObjectFromActiveScene("Cleaning Cloth PromptAnimationPoint1");
            GameObject clothPoint2 = findCustom.findFirstGameObjectFromActiveScene("Cleaning Cloth PromptAnimationPoint2");
            

            handInstance.transform.position = hand1Point0.gameObject.transform.GetChild(0).gameObject.transform.position;
            handInstance.transform.eulerAngles = hand1Point0.gameObject.transform.GetChild(0).gameObject.transform.eulerAngles;
            handInstance.transform.localScale = hand1Point0.gameObject.transform.GetChild(0).gameObject.transform.lossyScale;

            clothInstance.transform.position = clothPoint1.transform.position;
            clothInstance.transform.eulerAngles = clothMain.transform.eulerAngles;
            clothInstance.transform.localScale = clothMain.transform.lossyScale;
            clothInstance.transform.GetChild(0).localPosition = Vector3.zero;
            clothInstance.transform.GetChild(0).localEulerAngles = clothPoint1.transform.GetChild(0).localEulerAngles;

            clothMain.transform.GetChild(0).gameObject.SetActive(false);
            handInstance.SetActive(true);
            clothInstance.SetActive(true);
            clothInstance.transform.GetChild(0).gameObject.SetActive(true);

            float elapsedTime = 0f;
            float waitTime = 1f;
            Vector3 currentPos = handInstance.transform.position;
            Vector3 Gotoposition = hand1Point1.transform.position;
            Vector3 currentRot = handInstance.transform.eulerAngles;
            Vector3 GotoRotation = hand1Point1.transform.eulerAngles;
            Vector3 currentPosCloth;
            Vector3 GotopositionCloth;
            Vector3 currentRotCloth;
            Vector3 GotoRotationCloth;
            while (elapsedTime < waitTime)
            {
                handInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                //handInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            yield return new WaitForSeconds(0.5f);

            elapsedTime = 0f;
            waitTime = 1f;
            currentPos = handInstance.transform.position;
            Gotoposition = hand1Point2.transform.position;
            currentRot = handInstance.transform.eulerAngles;
            GotoRotation = hand1Point2.transform.eulerAngles;
            currentPosCloth = clothInstance.transform.position;
            GotopositionCloth = clothPoint2.transform.position;
            currentRotCloth = clothInstance.transform.eulerAngles;
            GotoRotationCloth = clothPoint2.transform.eulerAngles;
            while (elapsedTime < waitTime)
            {
                handInstance.transform.position = Vector3.Lerp(currentPos, Gotoposition, (elapsedTime / waitTime));
                //handInstance.transform.eulerAngles = Vector3.Lerp(currentRot, GotoRotation, (elapsedTime / waitTime));
                clothInstance.transform.position = Vector3.Lerp(currentPosCloth, GotopositionCloth, (elapsedTime / waitTime));
                //clothInstance.transform.eulerAngles = Vector3.Lerp(currentRotCloth, GotoRotationCloth, (elapsedTime / waitTime));
                elapsedTime += Time.deltaTime;

                yield return null;
            }

            yield return new WaitForSeconds(0.5f);

            GameObject.Destroy(handInstance);
            GameObject.Destroy(clothInstance);

            mono.StartCoroutine(cleaningAnimation());

        }


        IEnumerator playVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_Intro_ToolSelection_Question")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //subtitles.showSubtitle("To test if the fan is working fine, we will connect the power supply to the fan again.", waitTime);
            yield return new WaitForSeconds(waitTime);

            submitButton.onClick.RemoveAllListeners();
            submitButton.onClick.AddListener(pressedSubmit);



        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
                        
            float waitAnimationTime = 0f;
            
            animator.SetBool("Obj2_Level1_CrackFix_ToolSelection_Question_Intro", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_ToolSelection_Question_Intro")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_ToolSelection_Question_Intro", false);

            toolDropArea.SetActive(true);
            isInteractionRunning = true;
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {

            RaycastHit hit;

            if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.TransformDirection(Vector3.down), out hit, 2.3f))
            {
                
                if (hit.collider.gameObject.name == "FootPrint1")
                {

                    hit.collider.gameObject.SetActive(false);
                    mono.StartCoroutine(stateProcess());
                    GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
           Debug.Log("Android Controls Off!");
#endif
                }
            }

            if (isInteractionRunning)
            {
                Ray ray2;
                RaycastHit hit2;
                ray2 = animationCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray2, out hit2) && Input.GetMouseButtonDown(0))
                {
                    Debug.Log(hit2.collider.name);

                    if (hit2.collider.name == "Epoxy_Main_ToolBox_Animation" || hit2.collider.name == "SuperGlueMain_ToolBox_Animation"
                        || hit2.collider.name == "Screwdriver_Main_ToolBox_Animation" || hit2.collider.name == "WoodGlue_Main_ToolBox_Animation"
                        || hit2.collider.name == "Fevicol_Main_ToolBox_Animation" || hit2.collider.name == "PaintBucketAndBrush_Main_ToolBox_Animation")
                    {
                        
                        selectedTool = hit2.collider.gameObject;
                        selectedToolInstance = GameObject.Instantiate(selectedTool);
                        selectedToolInstance.transform.position = selectedTool.transform.position;
                        selectedToolInstance.transform.eulerAngles = selectedTool.transform.eulerAngles;
                        selectedToolInstance.transform.localScale = selectedTool.transform.lossyScale;
                        selectedTool.SetActive(false);
                    }

                }

                Ray ray3;
                RaycastHit hit3;
                ray3 = animationCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray3, out hit3) && Input.GetMouseButtonUp(0))
                {
                    isCorrectTool = false;
                    
                    resetToolBox();
                    selectedTool.SetActive(false);

                    if (selectedToolInstance != null && hit3.collider.name == "DropAreaForToolSelection_CrackFix")
                    {
                        if (selectedTool.name == "Epoxy_Main_ToolBox_Animation" || selectedTool.name == "SuperGlueMain_ToolBox_Animation")
                        {
                            isCorrectTool = true;

                            selectedEpoxy = false;
                            selectedSuperGlue = false;
                            if(selectedTool.name == "Epoxy_Main_ToolBox_Animation")
                            {
                                selectedEpoxy = true;
                            }
                            else if (selectedTool.name == "SuperGlueMain_ToolBox_Animation")
                            {
                                selectedSuperGlue = true;
                            }

                        }
                        Debug.Log("Condition met for answer checking.");
                        toolPlaced();
                    }

                    GameObject.Destroy(selectedToolInstance);
                    if (selectedTool != null && hit3.collider.name != "DropAreaForToolSelection_CrackFix")
                    {
                        selectedTool.SetActive(true);
                        selectedTool = null;
                        selectedToolInstance = null;
                    }

                    

                }

                if (selectedToolInstance != null && Input.GetMouseButton(0))
                {
                    selectedToolInstance.transform.position = animationCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, animationCamera.WorldToScreenPoint(selectedToolInstance.transform.position).z));
                }

            }


        }

        public void navigate()
        {
            mono.StartCoroutine(navigateOnClick());
        }

        public IEnumerator navigateOnClick()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormativeUIDisable", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeUIDisable")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeUIDisable", false);



        }

        public void ShowCircuitBreaker()
        {
            mono.StartCoroutine(ShowCircuitBreakerAnimation());
        }

        IEnumerator ShowCircuitBreakerAnimation()
        {
            openButton.onClick.RemoveAllListeners();
            
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormativeOpenCB", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeOpenCB")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeOpenCB", false);

            openButton.onClick.RemoveAllListeners();
            openButton.onClick.AddListener(OpenCircuitBreaker);

        }

        public void OpenCircuitBreaker()
        {
            mono.StartCoroutine(OpenCircuitBreakerAnimation());
        }

        IEnumerator OpenCircuitBreakerAnimation()
        {
            actionButton.onClick.RemoveAllListeners();

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormativeSelectCB", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeSelectCB")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeSelectCB", false);

            actionButton.onClick.RemoveAllListeners();
            actionButton.onClick.AddListener(FlipCircuitBreaker);

        }

        public void FlipCircuitBreaker()
        {
            mono.StartCoroutine(FlipCircuitBreakerAnimation());
        }

        IEnumerator FlipCircuitBreakerAnimation()
        {
            navigationButton.onClick.RemoveAllListeners();

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormativeFlipCB", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeFlipCB")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeFlipCB", false);

            navigationButton.onClick.RemoveAllListeners();
            navigationButton.onClick.AddListener(navigateCBExit);

        }


        public void navigateCBExit()
        {
            mono.StartCoroutine(navigateCBExitAnimation());
        }

        IEnumerator navigateCBExitAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormative_CBExit", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormative_CBExit")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormative_CBExit", false);
        }

        public void pressedNext()
        {
            Exit();
        }


        public void toolPlaced()
        {
            placedToolsParent.SetActive(true);

            epoxyPlacedTool.SetActive(false);
            supergluePlacedTool.SetActive(false);
            screwdriverPlacedTool.SetActive(false);
            woodgluePlacedTool.SetActive(false);
            fevicolPlacedTool.SetActive(false);
            paintBucketAndBrushPlacedTool.SetActive(false);


            if (selectedTool.name == "Epoxy_Main_ToolBox_Animation")
            {                
                epoxyPlacedTool.SetActive(true);
                epoxyToolBox.SetActive(false);
            }
            else if (selectedTool.name == "SuperGlueMain_ToolBox_Animation")
            {
                supergluePlacedTool.SetActive(true);
                superglueToolBox.SetActive(false);
            }
            else if (selectedTool.name == "Screwdriver_Main_ToolBox_Animation")
            {
                screwdriverPlacedTool.SetActive(true);
                screwdriverToolBox.SetActive(false);
            }
            else if (selectedTool.name == "WoodGlue_Main_ToolBox_Animation")
            {
                woodgluePlacedTool.SetActive(true);
                woodglueToolBox.SetActive(false);
            }
            else if (selectedTool.name == "Fevicol_Main_ToolBox_Animation")
            {
                fevicolPlacedTool.SetActive(true);
                fevicolToolBox.SetActive(false);
            } 
            else if (selectedTool.name == "PaintBucketAndBrush_Main_ToolBox_Animation")
            {
                paintBucketAndBrushPlacedTool.SetActive(true);
                paintBucketAndBrushToolBox.SetActive(false);
            }


            submitButton.gameObject.SetActive(true);
            submitButton.gameObject.transform.DOScale(1, 0.5f).SetEase(Ease.InOutBounce);

        }


        public void resetTools()
        {
            placedToolsParent.SetActive(true);

            epoxyPlacedTool.SetActive(false);
            supergluePlacedTool.SetActive(false);
            screwdriverPlacedTool.SetActive(false);
            woodgluePlacedTool.SetActive(false);
            fevicolPlacedTool.SetActive(false);
            paintBucketAndBrushPlacedTool.SetActive(false);


            epoxyToolBox.SetActive(true);
            superglueToolBox.SetActive(true);
            screwdriverToolBox.SetActive(true);
            woodglueToolBox.SetActive(true);
            fevicolToolBox.SetActive(true);
            paintBucketAndBrushToolBox.SetActive(true);
        }

        public void resetToolBox()
        {

            epoxyToolBox.SetActive(true);
            superglueToolBox.SetActive(true);
            screwdriverToolBox.SetActive(true);
            woodglueToolBox.SetActive(true);
            fevicolToolBox.SetActive(true);
            paintBucketAndBrushToolBox.SetActive(true);
        }

        private void pressedSubmit()
        {
            submitButton.onClick.RemoveAllListeners();
            submitButton.gameObject.transform.DOScale(0f, 0.5f).SetEase(Ease.OutBounce);

            Debug.Log("Checking Answer!");
            attemptNumber++;
            //pressCountHandIcon = 0;
            //GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();
            toolDropArea.SetActive(false);
            if (isCorrectTool)///Correct
            {
                Correct();
            }
            else
            {
                if (attemptNumber == 1)///Hint
                {
                    Hint();
                }
                else///Prompt
                {
                    Prompt();
                }
            }

        }

        private void Correct()
        {
            mono.StartCoroutine(CorrectVoiceOvers());
            mono.StartCoroutine(CorrectAnimation());
        }

        IEnumerator CorrectVoiceOvers()
        {
            //Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            //AudioClip audioClip = null;
            //float waitTime = 0f;
            //foreach (AudioClip c in player.VoiceOverClips)
            //{
            //    if (c.name == "Line29_Correct_1a_Obj2_Storyboard")
            //    {
            //        audioClip = c;
            //    }
            //}
            //waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //subtitles.showSubtitle("That's correct! We will clean the fan first. Go ahead and proceed to the next step.", waitTime, true);
            //yield return new WaitForSeconds(waitTime);



            yield return null;
        }

        IEnumerator CorrectAnimation()
        {
            GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();

            yield return new WaitForSeconds(0.5f);

            //mono.StartCoroutine(cleaningAnimation());

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            float waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level1_CrackFix_ToolSelection_Question_Correct", true);
            if (selectedEpoxy)
            {
                epoxyToolBox.transform.Find("Epoxy Model").gameObject.SetActive(false);
            }
            else if (selectedSuperGlue)
            {
                superglueToolBox.transform.Find("SuperGlue").gameObject.SetActive(false);
            }
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_ToolSelection_Question_Correct")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(0.0000001f);
            if (selectedEpoxy)
            {
                epoxyToolBox.SetActive(false);
                epoxyToolBox.transform.Find("Epoxy Model").gameObject.SetActive(true);
            }
            else if (selectedSuperGlue)
            {
                superglueToolBox.SetActive(false);
                superglueToolBox.transform.Find("SuperGlue").gameObject.SetActive(true);
            }
            yield return new WaitForSeconds(waitAnimationTime - 0.0000001f);
            animator.SetBool("Obj2_Level1_CrackFix_ToolSelection_Question_Correct", false);

            yield return null;

            Exit();
        }

        private void Hint()
        {
            mono.StartCoroutine(HintVoiceOvers());
            mono.StartCoroutine(HintAnimation());
        }

        public IEnumerator ShowWrongCrossForPlacedTool()
        {
            placedToolsParent.transform.Find("Wrong Tick").gameObject.SetActive(false);
            placedToolsParent.transform.Find("Wrong Tick").gameObject.transform.localScale = Vector3.zero;
            placedToolsParent.transform.Find("Wrong Tick").gameObject.SetActive(true);
            placedToolsParent.transform.Find("Wrong Tick").gameObject.transform.DOScale(0.05f, 0.5f).SetEase(Ease.InBounce);

            yield return null;
        }

        public IEnumerator HideWrongCrossForPlacedTool()
        {
            
            placedToolsParent.transform.Find("Wrong Tick").gameObject.SetActive(true);
            placedToolsParent.transform.Find("Wrong Tick").gameObject.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.OutSine);
            placedToolsParent.transform.Find("Wrong Tick").gameObject.transform.localScale = Vector3.zero;
            yield return new WaitForSeconds(0.5f);
            //placedToolsParent.transform.Find("Wrong Tick").gameObject.SetActive(false);

        }

        IEnumerator HintVoiceOvers()
        {
            isInteractionRunning = false;

            GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();

            yield return new WaitForSeconds(0.5f);

            GameObject.FindFirstObjectByType<AnimationEvents>().WrongAnswerSound();

            mono.StartCoroutine(ShowWrongCrossForPlacedTool());

            yield return new WaitForSeconds(3f);

            mono.StartCoroutine(HideWrongCrossForPlacedTool());

            yield return new WaitForSeconds(0.5f);

            resetTools();


            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_Hint_ToolSelection_Question")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("That's not correct! Choose the right adhesive to fix the crack blade.", waitTime, true);
            yield return new WaitForSeconds(waitTime);

            toolDropArea.SetActive(true);
            isInteractionRunning = true;
            submitButton.onClick.AddListener(pressedSubmit);

            yield return null;
        }

        IEnumerator HintAnimation()
        {

            yield return new WaitForSeconds(4f);

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            float waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level1_CrackFix_ToolSelection_Question_Hint", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_ToolSelection_Question_Hint")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_ToolSelection_Question_Hint", false);



            yield return null;



        }

        

        private void Prompt()
        {
            mono.StartCoroutine(PromptVoiceOvers());
            //mono.StartCoroutine(PromptAnimation());
        }


        IEnumerator PromptVoiceOvers()
        {
            isInteractionRunning = false;

            GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();

            yield return new WaitForSeconds(0.5f);

            GameObject.FindFirstObjectByType<AnimationEvents>().WrongAnswerSound();

            mono.StartCoroutine(ShowWrongCrossForPlacedTool());

            yield return new WaitForSeconds(3f);

            mono.StartCoroutine(HideWrongCrossForPlacedTool());

            yield return new WaitForSeconds(0.5f);

            resetTools();

            mono.StartCoroutine(PromptAnimation());

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_Prompt_ToolSelection_Question")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("We need to apply epoxy or superglue for repairing cracks in materials like plastic.", waitTime, true);
            yield return new WaitForSeconds(waitTime);

            audioClip = null;


        }

        IEnumerator PromptAnimation()
        {

            

            //yield return new WaitForSeconds(4f);

            //mono.StartCoroutine(PromptHandAnimation());


            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            float waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level1_CrackFix_ToolSelection_Question_Prompt", true);
            epoxyToolBox.SetActive(false);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_ToolSelection_Question_Prompt")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            epoxyToolBox.SetActive(true);
            animator.SetBool("Obj2_Level1_CrackFix_ToolSelection_Question_Prompt", false);
            


            //waitAnimationTime = 0f;
            //animator.SetBool("Obj2_Level1_BentBladeFixingAnimation2", true);
            //foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            //{
            //    if (clip.name == "Obj2_Level1_BentBladeFixingAnimation2")
            //    {
            //        waitAnimationTime = clip.length;
            //    }
            //}
            //yield return new WaitForSeconds(waitAnimationTime);
            //animator.SetBool("Obj2_Level1_BentBladeFixingAnimation2", false);


            yield return null;


            Exit();

        }


        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_CrackFix_ToolSelection_Question");
            resetToolBox();
            resetTools();
            epoxyToolBox.transform.Find("Epoxy Model").gameObject.SetActive(false);            
            superglueToolBox.transform.Find("SuperGlue").gameObject.SetActive(false);
            
            toolDropArea.SetActive(false);
            isInteractionRunning = false;
            player.playerStateMachine.Initialize(player.playerStateMachine.crackFix_Animation2);
        }
        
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
