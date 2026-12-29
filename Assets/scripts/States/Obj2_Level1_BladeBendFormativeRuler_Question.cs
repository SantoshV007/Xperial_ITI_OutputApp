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
    public class Obj2_Level1_BladeBendFormativeRuler_Question : IState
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
        public GameObject RulerLable;

        public Button submitButton;
        public int attemptNumber;

        public GameObject selectedTool = null;
        public GameObject selectedToolInstance = null;
        public bool isCorrectTool;
        public bool isInteractionRunning = false;

        public Camera animationCamera;

        public GameObject toolDropArea;
        public GameObject toolDropAreaBlade1;
        public GameObject toolDropAreaBlade2;
        public GameObject toolDropAreaBlade3;

        public GameObject rulerBlade1;
        public GameObject rulerBlade2;
        public GameObject rulerBlade3;

        public GameObject blade1Dirt;
        public GameObject blade2Dirt;
        public GameObject blade3Dirt;

        public GameObject blade1NotepadMeasurement;
        public GameObject blade2NotepadMeasurement;
        public GameObject blade3NotepadMeasurement;

        public bool Blade1Measured = false;
        public bool Blade2Measured = false;
        public bool Blade3Measured = false;

        // pass in any parameters you need in the constructors
        public Obj2_Level1_BladeBendFormativeRuler_Question(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            FindCustom findCustom = new FindCustom();

            findCustom.findFirstGameObjectFromActiveScene("BladeMainToolBox").SetActive(true);
            findCustom.findFirstGameObjectFromActiveScene("Blade3 Bent Ruler").transform.GetChild(1).GetChild(1).GetComponent<TextMeshProUGUI>().text = CommonScript.blade3MeasurementRandomText + " cm";
            findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>().text = CommonScript.blade3MeasurementRandomText;
            findCustom.findFirstGameObjectFromActiveScene("Ruler Main ToolBox").transform.GetChild(1).GetChild(1).GetComponent<TextMeshProUGUI>().text = CommonScript.blade3MeasurementRandomText + " cm";

            RulerLable = findCustom.findFirstGameObjectFromActiveScene("ToolBox_Main").transform.GetChild(0).GetChild(2).GetChild(2).gameObject;

            navigationButton = findCustom.findFirstGameObjectFromActiveScene("NavigateButton").GetComponent<Button>();
            workCompletedButton = findCustom.findFirstGameObjectFromActiveScene("WorkCompletedButton").GetComponent<Button>();
            openButton = findCustom.findFirstGameObjectFromActiveScene("OpenButton BladeBendFix").GetComponent<Button>();
            actionButton = findCustom.findFirstGameObjectFromActiveScene("InvisibleSelection BladeBendFix").GetComponent<Button>();
            nextButton = findCustom.findFirstGameObjectFromActiveScene("NextButton").GetComponent<Button>();
            questionPanel = findCustom.findFirstGameObjectFromActiveScene("QuestionPanel");
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera").GetComponent<Camera>();
            toolDropArea = findCustom.findFirstGameObjectFromActiveScene("FullDropAreaForCloth");
            toolDropAreaBlade1 = findCustom.findFirstGameObjectFromActiveScene("RulerDropAreaForBlade1");
            toolDropAreaBlade2 = findCustom.findFirstGameObjectFromActiveScene("RulerDropAreaForBlade2");
            toolDropAreaBlade3 = findCustom.findFirstGameObjectFromActiveScene("RulerDropAreaForBlade3");
            rulerBlade1 = findCustom.findFirstGameObjectFromActiveScene("Blade1 Ruler");
            rulerBlade2 = findCustom.findFirstGameObjectFromActiveScene("Blade2 Ruler");
            rulerBlade3 = findCustom.findFirstGameObjectFromActiveScene("Blade3 Bent Ruler");
            blade1NotepadMeasurement = findCustom.findFirstGameObjectFromActiveScene("Blade1MeasurementNotepadText");
            blade2NotepadMeasurement = findCustom.findFirstGameObjectFromActiveScene("Blade2MeasurementNotepadText");
            blade3NotepadMeasurement = findCustom.findFirstGameObjectFromActiveScene("Blade3MeasurementNotepadText");


            blade1Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent1_Interactive");
            blade2Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent2_Interactive");
            blade3Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent3_Interactive");

            ArrowsFanToCB = findCustom.findFirstGameObjectFromActiveScene("Arrows Fan To Circuit Breaker");
            ArrowsCBToFan = findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan");
            ArrowsFanToCB.SetActive(false);
            ArrowsCBToFan.SetActive(true);

            selectedTool = null;
            selectedToolInstance = null;

            attemptNumber = 0;
            Blade1Measured = false;
            Blade2Measured = false;
            Blade3Measured = false;

            toolDropArea.SetActive(false);
            toolDropAreaBlade1.SetActive(false);
            toolDropAreaBlade2.SetActive(false);
            toolDropAreaBlade3.SetActive(false);

            rulerBlade1.SetActive(false);
            rulerBlade1.transform.Find("pCube2").gameObject.SetActive(true);
            rulerBlade2.SetActive(false);
            rulerBlade2.transform.Find("pCube2").gameObject.SetActive(true);
            rulerBlade3.SetActive(false);
            rulerBlade3.transform.Find("pCube2").gameObject.SetActive(true);

            blade1Dirt.SetActive(false);
            blade2Dirt.SetActive(false);
            blade3Dirt.SetActive(false);

            blade1NotepadMeasurement.SetActive(false);
            blade2NotepadMeasurement.SetActive(false);
            blade3NotepadMeasurement.SetActive(false);

            navigationButton.onClick.RemoveAllListeners();
            nextButton.onClick.RemoveAllListeners();
            workCompletedButton.onClick.RemoveAllListeners();
            workCompletedButton.onClick.AddListener(workCompleted);

            disableQuestionPanel();

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_BladeBendFormativeRuler_Question");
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
            mono.StartCoroutine(playVoiceOvers());
            mono.StartCoroutine(playAnimation());
            yield return new WaitForSeconds(1);
        }


        IEnumerator playVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            //foreach (AudioClip c in player.VoiceOverClips)
            //{
            //    if (c.name == "Line30_1a_Obj2_Storyboard")
            //    {
            //        audioClip = c;
            //    }
            //}
            //waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            ////subtitles.showSubtitle("To test if the fan is working fine, we will connect the power supply to the fan again.", waitTime);
            //yield return new WaitForSeconds(0.25f);
            //questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "Choose the right material and proceed to fix the bent blade.";
            //yield return new WaitForSeconds(waitTime - 0.25f);
            yield return new WaitForSeconds(0.25f);

            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(pressedSubmit);

            toolDropAreaBlade1.SetActive(true);
            toolDropAreaBlade2.SetActive(true);
            toolDropAreaBlade3.SetActive(true);
            toolDropArea.SetActive(false);

            isInteractionRunning = true;

        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            if (GlobalVariables.Xperial_Obj1_Lvl1_FA1_Ruler == true)
            {
                GlobalVariables.Xperial_Obj1_Lvl1_FA1_Ruler = false;
                attemptNumber = 2;
                animator.speed = 1;

                FindCustom findCustom = new FindCustom();
                findCustom.findFirstGameObjectFromActiveScene("PostTraversalcreen").SetActive(false);

            }
                                                
            float waitAnimationTime = 0f;
            
            animator.SetBool("Obj2_Level1_BentBladeFormativeRulerIntro", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeRulerIntro")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeRulerIntro", false);

            //toolDropArea.SetActive(true);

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
            if (CommonScript.Languagesstr == "english")
            {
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
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "You need to click this button only when you have fixed the bent blade.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("इस बटन को तभी क्लिक करें जब आपने मुड़ी हुई ब्लेड को ठीक कर लिया हो।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

            workCompletedButton.onClick.AddListener(workCompleted);


        }


        // per-frame logic, include condition to transition to a new state
        public void Update()
        {

            //RaycastHit hit;
            //if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.TransformDirection(Vector3.down), out hit, 2.3f))
            //{
            //    if (hit.collider.gameObject.name == "FootPrint1")
            //    {
            //        hit.collider.gameObject.SetActive(false);
            //        mono.StartCoroutine(stateProcess());
            //        GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
            //    }
            //}

            if (isInteractionRunning)
            {

                Ray ray2;
                RaycastHit hit2;
                ray2 = animationCamera.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray2, out hit2) && Input.GetMouseButtonDown(0))
                {
                    Debug.Log(hit2.collider.name);

                    if (hit2.collider.name == "Ruler Main ToolBox" || hit2.collider.name == "Cleaning Cloth Main ToolBox" || hit2.collider.name == "BladeMainToolBox")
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

                    if (selectedToolInstance != null && hit3.collider.name == "RulerDropAreaForBlade1" && selectedTool.name == "Ruler Main ToolBox")
                    {
                        Debug.Log("Measured Blade1!");
                        Blade1Measured = true;
                        mono.StartCoroutine(Blade1MeasurementAnimation());
                    }
                    else if (selectedToolInstance != null && hit3.collider.name == "RulerDropAreaForBlade2" && selectedTool.name == "Ruler Main ToolBox")
                    {
                        Debug.Log("Measured Blade2!");
                        Blade2Measured = true;
                        mono.StartCoroutine(Blade2MeasurementAnimation());
                    }
                    else if (selectedToolInstance != null && hit3.collider.name == "RulerDropAreaForBlade3" && selectedTool.name == "Ruler Main ToolBox")
                    {
                        Debug.Log("Measured Blade3!");
                        Blade3Measured = true;
                        mono.StartCoroutine(Blade3MeasurementAnimation());
                    }

                    GameObject.Destroy(selectedToolInstance);
                    if (selectedTool != null)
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

        private void pressedSubmit()
        {
            Debug.Log("Checking Answer!");
            attemptNumber++;
            //pressCountHandIcon = 0;
            GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();
            toolDropArea.SetActive(false);
            if (Blade1Measured && Blade2Measured && Blade3Measured)///Correct
            {
                Correct();
            }
            else
            {
                if (attemptNumber == 1)///Hint
                {
                    Hint();
                }
                else if (attemptNumber == 2)
                {
                    Traversal();
                }
                else///Prompt
                {
                    Prompt();
                }
            }

        }

        private void Correct()
        {
            nextButton.onClick.RemoveAllListeners();

            mono.StartCoroutine(CorrectVoiceOvers());
            mono.StartCoroutine(CorrectAnimation());
        }

        IEnumerator CorrectVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line31_Correct_1a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("That's correct! We will use ruler to measure the distance of the blades from the ceiling.", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "That's correct! We will use ruler to measure the distance of the baldes from the ceiling.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("यह सही है! हम ब्लेड्स और सीलिंग के बीच की दूरी मापने के लिए रूलर का उपयोग करेंगे।", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }


            Exit();

            yield return null;
        }

        IEnumerator CorrectAnimation()
        {

            //mono.StartCoroutine(cleaningAnimation());
            //Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            //float waitAnimationTime = 0f;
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

            //Exit();
        }

        private void Hint()
        {
            mono.StartCoroutine(HintVoiceOvers());
            mono.StartCoroutine(HintAnimation());
        }

        IEnumerator HintVoiceOvers()
        {
            
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line32_Hint_1a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("That's not right. Do you know the distance of each blade from the ceiling? Try again!", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "That's not right. Do you know the distance of each blade from the ceiling Try again!")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("यह सही नहीं है। क्या आपको प्रत्येक ब्लेड की सीलिंग से दूरी पता है? एक बार फिर से कोशिश करें!", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }

            toolDropArea.SetActive(true);

            yield return null;
        }

        IEnumerator HintAnimation()
        {

            //Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            //float waitAnimationTime = 0f;
            //animator.SetBool("Obj2_Level1_BentBladeFixingHintAnimation", true);
            //foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            //{
            //    if (clip.name == "Obj2_Level1_BentBladeFixingHintAnimation")
            //    {
            //        waitAnimationTime = clip.length;
            //    }
            //}
            //yield return new WaitForSeconds(waitAnimationTime);
            //animator.SetBool("Obj2_Level1_BentBladeFixingHintAnimation", false);



            yield return null;



        }

        private void Traversal()
        {
            GlobalVariables.Xperial_Obj1_Lvl1_FA1_Ruler = true;

            mono.StartCoroutine(TraversalVoiceOvers());
            mono.StartCoroutine(TraversalAnimation());
        }

        IEnumerator TraversalVoiceOvers()
        {

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line32_Traversal_1a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("That's not correct. Let's review this section again.", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "That's not correct. Let's review this section again.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("यह सही नहीं है। आइए इस हिस्से की दोबारा समीक्षा करते हैं।", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }


            toolDropAreaBlade1.SetActive(false);
            toolDropAreaBlade2.SetActive(false);
            toolDropAreaBlade3.SetActive(false);

            blade1NotepadMeasurement.SetActive(false);
            blade2NotepadMeasurement.SetActive(false);
            blade3NotepadMeasurement.SetActive(false);

            rulerBlade1.SetActive(false);
            rulerBlade1.transform.Find("pCube2").gameObject.SetActive(true);
            rulerBlade2.SetActive(false);
            rulerBlade2.transform.Find("pCube2").gameObject.SetActive(true);
            rulerBlade3.SetActive(false);
            rulerBlade3.transform.Find("pCube2").gameObject.SetActive(true);


            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("PreTraversalcreen").SetActive(true);
            yield return new WaitForSeconds(5f);
            
            player.playerStateMachine.Initialize(player.playerStateMachine.bladeBendFix);

            //toolDropArea.SetActive(true);

            yield return null;
        }

        IEnumerator TraversalAnimation()
        {

            //Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            //float waitAnimationTime = 0f;
            //animator.SetBool("Obj2_Level1_BentBladeFixingHintAnimation", true);
            //foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            //{
            //    if (clip.name == "Obj2_Level1_BentBladeFixingHintAnimation")
            //    {
            //        waitAnimationTime = clip.length;
            //    }
            //}
            //yield return new WaitForSeconds(waitAnimationTime);
            //animator.SetBool("Obj2_Level1_BentBladeFixingHintAnimation", false);



            yield return null;



        }

        private void Prompt()
        {
            nextButton.onClick.RemoveAllListeners();

            mono.StartCoroutine(PromptVoiceOvers());
            mono.StartCoroutine(PromptAnimation());
        }


        IEnumerator PromptVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line32_Prompt_1a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("We will measure the distance of each fan blade from the ceiling using ruler.", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "We will measure the distance of each fan blade from the ceiling using ruler.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("हम रूलर की मदद से प्रत्येक पंखे की ब्लेड और सीलिंग के बीच की दूरी मापेंगे।", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }

            audioClip = null;
        }

        IEnumerator PromptAnimation()
        {
            //mono.StartCoroutine(PromptHandAnimation());
            //Obj2_Level1_BentBladeFixingPromptAnimation

            //RulerLable.GetComponent<TextMeshProUGUI>().enabled = false;
            toolDropAreaBlade1.SetActive(false);
            toolDropAreaBlade2.SetActive(false);
            toolDropAreaBlade3.SetActive(false);

            blade1NotepadMeasurement.SetActive(false);
            blade2NotepadMeasurement.SetActive(false);
            blade3NotepadMeasurement.SetActive(false);

            rulerBlade1.SetActive(false);
            rulerBlade1.transform.Find("pCube2").gameObject.SetActive(true);
            rulerBlade2.SetActive(false);
            rulerBlade2.transform.Find("pCube2").gameObject.SetActive(true);
            rulerBlade3.SetActive(false);
            rulerBlade3.transform.Find("pCube2").gameObject.SetActive(true);

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level1_BentBladeFormative_Blade1RulerDrag_Prompt", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormative_Blade1RulerDrag_Prompt")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormative_Blade1RulerDrag_Prompt", false);
            rulerBlade1.SetActive(true);
            waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade1Zoom", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeBlade1Zoom")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade1Zoom", false);
            blade1NotepadMeasurement.SetActive(true);
            rulerBlade1.transform.Find("pCube2").gameObject.SetActive(false);


            waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level1_BentBladeFormative_Blade2RulerDrag_Prompt", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormative_Blade2RulerDrag_Prompt")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormative_Blade2RulerDrag_Prompt", false);
            rulerBlade2.SetActive(true);

            waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade2Zoom", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeBlade2Zoom")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade2Zoom", false);
            blade2NotepadMeasurement.SetActive(true);
            rulerBlade2.transform.Find("pCube2").gameObject.SetActive(false);


            waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level1_BentBladeFormative_Blade3RulerDrag_Prompt", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormative_Blade3RulerDrag_Prompt")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormative_Blade3RulerDrag_Prompt", false);
            rulerBlade3.SetActive(true);

            waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade3Zoom", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeBlade3Zoom")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade3Zoom", false);
            blade3NotepadMeasurement.SetActive(true);
            rulerBlade3.transform.Find("pCube2").gameObject.SetActive(false);
            //RulerLable.GetComponent<TextMeshProUGUI>().enabled = true;

            Exit();

        }

        IEnumerator Blade1MeasurementAnimation()
        {
            //RulerLable.GetComponent<TextMeshProUGUI>().enabled = false;
            rulerBlade1.SetActive(true);
            rulerBlade1.transform.Find("pCube2").gameObject.SetActive(true);

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade1Zoom", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeBlade1Zoom")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade1Zoom", false);

            blade1NotepadMeasurement.SetActive(true);

            rulerBlade1.transform.Find("pCube2").gameObject.SetActive(false);
            rulerBlade1.SetActive(false);
            //RulerLable.GetComponent<TextMeshProUGUI>().enabled = true;
            yield return null;
        }

        IEnumerator Blade2MeasurementAnimation()
        {
           // RulerLable.GetComponent<TextMeshProUGUI>().enabled = false;
            rulerBlade2.SetActive(true);
            rulerBlade2.transform.Find("pCube2").gameObject.SetActive(true);

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade2Zoom", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeBlade2Zoom")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade2Zoom", false);

            blade2NotepadMeasurement.SetActive(true);
            rulerBlade2.transform.Find("pCube2").gameObject.SetActive(false);
            rulerBlade2.SetActive(false);
            //RulerLable.GetComponent<TextMeshProUGUI>().enabled = true;
            yield return null;
        }

        IEnumerator Blade3MeasurementAnimation()
        {
            //RulerLable.GetComponent<TextMeshProUGUI>().enabled = false;
            rulerBlade3.SetActive(true);
            rulerBlade3.transform.Find("pCube2").gameObject.SetActive(true);

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade3Zoom", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeBlade3Zoom")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeBlade3Zoom", false);

            blade3NotepadMeasurement.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>().text = CommonScript.blade3MeasurementRandomText;
            blade3NotepadMeasurement.SetActive(true);
            rulerBlade3.transform.Find("pCube2").gameObject.SetActive(false);
            rulerBlade3.SetActive(false);
            //RulerLable.GetComponent<TextMeshProUGUI>().enabled=true;
            yield return null;
        }

        public void disableQuestionPanel()
        {
            questionPanel.transform.localScale = Vector3.zero;
        }

        public void enableQuestionPanel()
        {
            questionPanel.transform.localScale = Vector3.one;
        }

        public void Exit()
        {
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("Ruler Main ToolBox").SetActive(true);

            toolDropArea.SetActive(false);
            toolDropAreaBlade1.SetActive(false);
            toolDropAreaBlade2.SetActive(false);
            toolDropAreaBlade3.SetActive(false);

            rulerBlade1.SetActive(false);
            rulerBlade2.SetActive(false);
            rulerBlade3.SetActive(false);

            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_BladeBendFormativeRuler_Question");
            player.playerStateMachine.Initialize(player.playerStateMachine.bladeBendFixQuestion);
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
