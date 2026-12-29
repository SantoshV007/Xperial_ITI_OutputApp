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
    public class Obj2_Level2_BladeBendFormativeRuler_Question : IState
    {
        private Obj2_Level2_PlayerController player;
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
        public Button HandButton;
        public Button RepairDoneButton;

        public GameObject ArrowsFanToCB;
        public GameObject ArrowsCBToFan;
        public GameObject RulerMainToolBox;
        public GameObject CleaningClothMainToolBox;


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
        public GameObject Blade3FixedRuler;

        public GameObject Blade1name;
        public GameObject Blade2name;
        public GameObject Blade3name;

        public GameObject blade1Dirt;
        public GameObject blade2Dirt;
        public GameObject blade3Dirt;

        //public GameObject ruleroutside;
        public GameObject FullDropAreaForToolBoxEnable;
        public GameObject blade1NotepadMeasurement;
        public GameObject blade2NotepadMeasurement;
        public GameObject blade3NotepadMeasurement;
        public GameObject RepairDonePopup;

        public bool Blade1Measured = false;
        public bool Blade2Measured = false;
        public bool Blade3Measured = false;
        public GameObject fanbent;
        public GameObject RulerLable;
        /// <summary>
        /// Constructor: Initializes the state with the player controller reference.
        /// </summary>
        public Obj2_Level2_BladeBendFormativeRuler_Question(Obj2_Level2_PlayerController player)
        {
            this.player = player;
        }
        /// <summary>
        /// Called when entering this state. Sets up UI, event listeners, and initializes objects for ruler measurement.
        /// </summary>
        public void Enter()
        {


            FindCustom findCustom = new FindCustom();

            navigationButton = findCustom.findFirstGameObjectFromActiveScene("NavigateButton").GetComponent<Button>();

            openButton = findCustom.findFirstGameObjectFromActiveScene("OpenButton BladeBendFix").GetComponent<Button>();
            actionButton = findCustom.findFirstGameObjectFromActiveScene("InvisibleSelection BladeBendFix").GetComponent<Button>();
            nextButton = findCustom.findFirstGameObjectFromActiveScene("NextButton").GetComponent<Button>();
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera").GetComponent<Camera>();
            RepairDonePopup = findCustom.findFirstGameObjectFromActiveScene("RepairDonePopup");
            RepairDonePopup.transform.GetChild(0).GetChild(2).GetComponent<Button>().onClick.RemoveAllListeners();
            RepairDonePopup.transform.GetChild(0).GetChild(2).GetComponent<Button>().onClick.AddListener(RepairDoneYesBtn);
            RulerLable = findCustom.findFirstGameObjectFromActiveScene("ToolBox_Main").transform.GetChild(0).GetChild(2).GetChild(2).gameObject;
            RulerLable.SetActive(true);
            toolDropArea = findCustom.findFirstGameObjectFromActiveScene("FullDropAreaForCloth");
            toolDropAreaBlade1 = findCustom.findFirstGameObjectFromActiveScene("RulerDropAreaForBlade1");
            toolDropAreaBlade2 = findCustom.findFirstGameObjectFromActiveScene("RulerDropAreaForBlade2");
            toolDropAreaBlade3 = findCustom.findFirstGameObjectFromActiveScene("RulerDropAreaForBlade3");
            //ruleroutside = findCustom.findFirstGameObjectFromActiveScene("Ruler Main ToolBox outside");
            rulerBlade1 = findCustom.findFirstGameObjectFromActiveScene("Blade1 Ruler");
            rulerBlade2 = findCustom.findFirstGameObjectFromActiveScene("Blade2 Ruler");
            rulerBlade3 = findCustom.findFirstGameObjectFromActiveScene("Blade3 Bent Ruler");
            Blade3FixedRuler = findCustom.findFirstGameObjectFromActiveScene("Blade3 Fixed Ruler");
            blade1NotepadMeasurement = findCustom.findFirstGameObjectFromActiveScene("Blade1MeasurementNotepadText");
            blade2NotepadMeasurement = findCustom.findFirstGameObjectFromActiveScene("Blade2MeasurementNotepadText");
            blade3NotepadMeasurement = findCustom.findFirstGameObjectFromActiveScene("Blade3MeasurementNotepadText");
            fanbent = findCustom.findFirstGameObjectFromActiveScene("fAN bENT");
            fanbent.gameObject.transform.eulerAngles = new Vector3(0, 180, 0);
            HandButton = findCustom.findFirstGameObjectFromActiveScene("HandButton").GetComponent<Button>();
            RepairDoneButton = findCustom.findFirstGameObjectFromActiveScene("RepairDoneButton").GetComponent<Button>();

            blade1Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent1_Interactive");
            blade2Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent2_Interactive");
            blade3Dirt = findCustom.findFirstGameObjectFromActiveScene("DirtParent3_Interactive");

            ArrowsFanToCB = findCustom.findFirstGameObjectFromActiveScene("Arrows Fan To Circuit Breaker");
            ArrowsCBToFan = findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan");

            Blade1name = findCustom.findFirstGameObjectFromActiveScene("Blade1name");
            Blade2name = findCustom.findFirstGameObjectFromActiveScene("Blade2name");
            Blade3name = findCustom.findFirstGameObjectFromActiveScene("Blade3name");

            Blade1name.SetActive(true);
            Blade2name.SetActive(true);
            Blade3name.SetActive(true);

            FullDropAreaForToolBoxEnable = findCustom.findFirstGameObjectFromActiveScene("FullDropAreaForToolBoxEnable");
            FullDropAreaForToolBoxEnable.GetComponent<BoxCollider>().enabled = false;

            ArrowsFanToCB.SetActive(false);
            ArrowsCBToFan.SetActive(true);

            //ruleroutside.SetActive(false);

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

            //blade3NotepadMeasurement.transform.Find("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>().text=

            Blade3FixedRuler.SetActive(false);
            Blade3FixedRuler.transform.Find("pCube2").gameObject.SetActive(true);

            //blade1Dirt.SetActive(false);
            //blade2Dirt.SetActive(false);
            //blade3Dirt.SetActive(false);

            blade1NotepadMeasurement.SetActive(false);
            blade2NotepadMeasurement.SetActive(false);
            blade3NotepadMeasurement.SetActive(false);

            navigationButton.onClick.RemoveAllListeners();
            nextButton.onClick.RemoveAllListeners();

            RepairDoneButton.onClick.RemoveAllListeners();
            HandButton.onClick.RemoveAllListeners();
            HandButton.interactable = false;

            RulerMainToolBox = findCustom.findFirstGameObjectFromActiveScene("Ruler Main ToolBox");
            RulerMainToolBox.SetActive(true);
            RulerMainToolBox.transform.localScale = Vector3.one * 0.6f;
            RulerMainToolBox.GetComponent<BoxCollider>().enabled = false;

            CleaningClothMainToolBox = findCustom.findFirstGameObjectFromActiveScene("Cleaning Cloth Main ToolBox");
            CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = false;

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level2_BladeBendFormativeRuler_Question");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level2_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
           Debug.Log("Android Controls Off!");
#endif

            HandButton.interactable = true;
            HandButton.onClick.AddListener(pressedSubmit);
            RepairDoneButton.onClick.AddListener(RepairDoneBtn);
            CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = true;

            mono.StartCoroutine(stateProcess());
        }
        /// <summary>
        /// Main coroutine for state entry. Starts voice-over and animation coroutines.
        /// </summary>
        IEnumerator stateProcess()
        {
            mono.StartCoroutine(playVoiceOvers());
            mono.StartCoroutine(playAnimation());
            yield return new WaitForSeconds(1);
        }
        /// <summary>
        /// Coroutine to play a reminder voice-over about fixing bent blades.
        /// </summary>
        IEnumerator remainertimeVO()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Fix the issues related to bent blades. Use the tool box to get the required tools to fix them. Use the navigation buttons to reach the circuit breaker.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Fix the issues related to bent blades. Use the tool box to get the required tools to fix them. Use the navigation buttons to reach the circuit breaker.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Fix the issues related to bent blades. Use the tool box to get the required tools to fix them. Use the navigation buttons to reach the circuit breaker.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("टेढ़े ब्लेड की समस्या ठीक करें। उन्हें ठीक करने के लिए टूल बॉक्स से आवश्यक उपकरण लें। सर्किट ब्रेकर तक पहुंचने के लिए नेविगेशन बटन का उपयोग करें।", waitTime);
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
                subtitles.showSubtitle("Fix the issues related to bent blades. Use the tool box to get the required tools to fix them. Use the navigation buttons to reach the circuit breaker.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

        }
        /// <summary>
        /// Stores the score for ruler measurement and verification steps.
        /// </summary>
        public void StoreScore()
        {
            if (player.isusebentbladeState && player.Rulermeasure)
            {
                player.Rulerverify = true;
                player.isusebentbladeState = false;
            }
            else
            {
                player.checkRulermeasure = true;
                player.Rulermeasure = true;
            }
        }
        /// <summary>
        /// Handler for the "Repair Done" button. Shows the repair done popup.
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
            RulerMainToolBox.transform.localScale = Vector3.one * 0.6f;
            RulerMainToolBox.GetComponent<BoxCollider>().enabled = false;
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
            player.isbentbladeState = false;


            player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeFanSwitchBoard_Question);
        }
        /// <summary>
        /// Coroutine to play initial voice-overs and enable ruler drop areas for interaction.
        /// </summary>
        IEnumerator playVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            yield return new WaitForSeconds(0.25f);

            nextButton.onClick.RemoveAllListeners();
            nextButton.onClick.AddListener(pressedSubmit);

            toolDropAreaBlade1.SetActive(true);
            toolDropAreaBlade2.SetActive(true);
            toolDropAreaBlade3.SetActive(true);
            toolDropArea.SetActive(false);

            isInteractionRunning = true;

        }
        /// <summary>
        /// Coroutine to play the introductory animation for ruler measurement.
        /// </summary>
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

            animator.SetBool("Obj2_Level2_BentBladeFormativeRulerIntro", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeRulerIntro")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeRulerIntro", false);

        }

        /// <summary>
        /// Per-frame update logic. Handles raycast-based user interactions and transitions for ruler and cleaning cloth.
        /// </summary>
        public void Update()
        {
            Ray ray2;
            RaycastHit hit2;
            ray2 = animationCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray2, out hit2) && Input.GetMouseButtonDown(0) && Time.timeScale == 1)
            {
                if (hit2.collider.gameObject.name == "RulerDropAreaForBlade1")
                {
                    audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                    HandButton.interactable = false;
                    HandButton.onClick.RemoveAllListeners();
                    RepairDoneButton.onClick.RemoveAllListeners();
                    CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = false;
                    Debug.Log("Measured Blade1!");
                    Blade1Measured = true;
                    mono.StartCoroutine(Blade1MeasurementAnimation());
                }
                else if (hit2.collider.gameObject.name == "RulerDropAreaForBlade2")
                {
                    audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                    HandButton.interactable = false;
                    HandButton.onClick.RemoveAllListeners();
                    RepairDoneButton.onClick.RemoveAllListeners();
                    CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = false;
                    Debug.Log("Measured Blade2!");
                    Blade2Measured = true;
                    mono.StartCoroutine(Blade2MeasurementAnimation());
                }
                else if (hit2.collider.gameObject.name == "RulerDropAreaForBlade3")
                {
                    audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                    HandButton.interactable = false;
                    HandButton.onClick.RemoveAllListeners();
                    RepairDoneButton.onClick.RemoveAllListeners();
                    CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = false;
                    Debug.Log("Measured Blade3!");
                    Blade3Measured = true;
                    mono.StartCoroutine(Blade3MeasurementAnimation());
                }
                else if (hit2.collider.name == "Ruler Main ToolBox")
                {
                    audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                    player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeRuler_Question);
                }
                else if (hit2.collider.name == "Cleaning Cloth Main ToolBox")
                {
                    FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = false;
                    FindFirstGameObject("RulerMeasurementNotePad_Ruler1_Question").SetActive(false);
                    audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
                    RulerMainToolBox.SetActive(true);
                    RulerMainToolBox.transform.localScale = Vector3.one * 0.4f;
                    RulerMainToolBox.GetComponent<BoxCollider>().enabled = true;
                    player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFormativeCleaningCloth_Question);
                }
            }
        }
        /// <summary>
        /// Coroutine to transition to the blade bend fix state after animation.
        /// </summary>
        IEnumerator Changestate()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            animator.enabled = true;
            float waitAnimationTime = 0f;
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
            player.bentBlade = false;
            nextButton.onClick.RemoveAllListeners();
            player.checkRulermeasure = false;
            player.Rulermeasure = false;
            player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFix_Question);
            yield return null;
        }
        /// <summary>
        /// Handler for the submit button. Checks if all blades are measured and transitions accordingly.
        /// </summary>
        private void pressedSubmit()
        {
            Debug.Log("Checking Answer!");
            attemptNumber++;
            //pressCountHandIcon = 0;
            GameObject.FindFirstObjectByType<Obj2_level2_AnimationEvents>().ClickSound();
            toolDropArea.SetActive(false);
            if (Blade1Measured && Blade2Measured && Blade3Measured)///Correct
            {
                Correct();
            }
            else
            {
                RulerMainToolBox.transform.localScale = Vector3.one * 0.4f;
                RulerMainToolBox.GetComponent<BoxCollider>().enabled = true;
                FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = false;
                FindFirstGameObject("RulerMeasurementNotePad_Ruler1_Question").SetActive(false);
                mono.StartCoroutine(Changestate());
            }

        }
        /// <summary>
        /// Validates blade measurements and transitions to the next state.
        /// </summary>
        private void Correct()
        {
            player.bentBlade = false;
            nextButton.onClick.RemoveAllListeners();
            StoreScore();
            player.playerStateMachine.TransitionTo(player.playerStateMachine.obj2_Level2_BladeBendFix_Question);
        }
        /// <summary>
        /// Coroutine to animate blade 1 measurement and update UI.
        /// </summary>
        IEnumerator Blade1MeasurementAnimation()
        {
            RulerLable.SetActive(false);
            RulerMainToolBox.SetActive(false);
            rulerBlade1.SetActive(true);
            rulerBlade1.transform.Find("pCube2").gameObject.SetActive(true);
            rulerBlade1.transform.Find("MeasurementTextCanvas").gameObject.transform.GetChild(0).GetComponent<TMP_Text>().text = blade1NotepadMeasurement.transform.Find("Blade 1 Measurement Question").GetComponent<TMP_Text>().text + " cm";

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level2_BentBladeFormativeBlade1Zoom", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeBlade1Zoom")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeBlade1Zoom", false);

            blade1NotepadMeasurement.SetActive(true);

            rulerBlade1.transform.Find("pCube2").gameObject.SetActive(false);


            RulerMainToolBox.SetActive(false);
            rulerBlade1.SetActive(false);
            if (Blade1Measured && Blade2Measured && Blade3Measured)
            {
                HandButton.interactable = true;
                StoreScore();
                HandButton.onClick.RemoveAllListeners();
                HandButton.onClick.AddListener(pressedSubmit);
                RepairDoneButton.onClick.RemoveAllListeners();
                RepairDoneButton.onClick.AddListener(RepairDoneBtn);
                RulerMainToolBox.SetActive(true);
                RulerMainToolBox.transform.localScale = Vector3.one * 0.4f;
                RulerMainToolBox.GetComponent<BoxCollider>().enabled = true;
                CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = true;
                RulerLable.SetActive(true);
            }

            yield return null;
        }
        /// <summary>
        /// Coroutine to animate blade 2 measurement and update UI.
        /// </summary>
        IEnumerator Blade2MeasurementAnimation()
        {
            RulerLable.SetActive(false);
            rulerBlade2.SetActive(true);
            rulerBlade2.transform.Find("pCube2").gameObject.SetActive(true);
            rulerBlade2.transform.Find("MeasurementTextCanvas").gameObject.transform.GetChild(0).GetComponent<TMP_Text>().text = blade2NotepadMeasurement.transform.Find("Blade 2 Measurement Question").GetComponent<TMP_Text>().text + " cm";

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level2_BentBladeFormativeBlade2Zoom", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeBlade2Zoom")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeBlade2Zoom", false);

            blade2NotepadMeasurement.SetActive(true);
            rulerBlade2.transform.Find("pCube2").gameObject.SetActive(false);


            RulerMainToolBox.SetActive(false);
            rulerBlade2.SetActive(false);
            if (Blade1Measured && Blade2Measured && Blade3Measured)
            {
                HandButton.interactable = true;
                StoreScore();
                HandButton.onClick.RemoveAllListeners();
                HandButton.onClick.AddListener(pressedSubmit);
                RepairDoneButton.onClick.RemoveAllListeners();
                RepairDoneButton.onClick.AddListener(RepairDoneBtn);
                RulerMainToolBox.SetActive(true);
                RulerMainToolBox.transform.localScale = Vector3.one * 0.4f;
                RulerMainToolBox.GetComponent<BoxCollider>().enabled = true;
                CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = true;
                RulerLable.SetActive(true);
            }

            yield return null;
        }

        /// <summary>
        /// Coroutine to animate blade 3 measurement and update UI.
        /// </summary>
        IEnumerator Blade3MeasurementAnimation()
        {
            RulerLable.SetActive(false);
            if (player.bentBlade)
            {
                rulerBlade3.SetActive(true);
                rulerBlade3.transform.Find("pCube2").gameObject.SetActive(true);
                rulerBlade3.transform.Find("MeasurementTextCanvas").gameObject.transform.GetChild(0).GetComponent<TMP_Text>().text = blade3NotepadMeasurement.transform.Find("Blade 3 Measurement Question").GetComponent<TMP_Text>().text + " cm";
                rulerBlade3.transform.Find("MeasurementTextCanvas").gameObject.transform.GetChild(1).GetComponent<TMP_Text>().text = blade3NotepadMeasurement.transform.Find("Blade 3 Measurement Question").GetComponent<TMP_Text>().text + " cm";
            }
            else
            {
                Blade3FixedRuler.SetActive(true);
                Blade3FixedRuler.transform.Find("pCube2").gameObject.SetActive(true);
                Blade3FixedRuler.transform.Find("MeasurementTextCanvas").gameObject.transform.GetChild(0).GetComponent<TMP_Text>().text = blade3NotepadMeasurement.transform.Find("Blade 3 Measurement Question").GetComponent<TMP_Text>().text + " cm";
                Blade3FixedRuler.transform.Find("MeasurementTextCanvas").gameObject.transform.GetChild(1).GetComponent<TMP_Text>().text = blade3NotepadMeasurement.transform.Find("Blade 3 Measurement Question").GetComponent<TMP_Text>().text + " cm";
            }

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level2_BentBladeFormativeBlade3Zoom", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level2_BentBladeFormativeBlade3Zoom")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level2_BentBladeFormativeBlade3Zoom", false);


            blade3NotepadMeasurement.SetActive(true);
            rulerBlade3.transform.Find("pCube2").gameObject.SetActive(false);
            Blade3FixedRuler.transform.Find("pCube2").gameObject.SetActive(false);


            RulerMainToolBox.SetActive(false);
            rulerBlade3.SetActive(false);

            if (Blade1Measured && Blade2Measured && Blade3Measured)
            {
                HandButton.interactable = true;
                StoreScore();
                HandButton.onClick.RemoveAllListeners();
                HandButton.onClick.AddListener(pressedSubmit);
                RepairDoneButton.onClick.RemoveAllListeners();
                RepairDoneButton.onClick.AddListener(RepairDoneBtn);
                RulerMainToolBox.SetActive(true);
                RulerMainToolBox.transform.localScale = Vector3.one * 0.4f;
                RulerMainToolBox.GetComponent<BoxCollider>().enabled = true;
                CleaningClothMainToolBox.GetComponent<BoxCollider>().enabled = true;
                RulerLable.SetActive(true);
            }

            yield return null;

        }
        /// <summary>
        /// Called when exiting this state. Cleans up UI and disables objects.
        /// </summary>
        public void Exit()
        {
            toolDropArea.SetActive(false);
            toolDropAreaBlade1.SetActive(false);
            toolDropAreaBlade2.SetActive(false);
            toolDropAreaBlade3.SetActive(false);

            rulerBlade1.SetActive(false);
            rulerBlade2.SetActive(false);
            rulerBlade3.SetActive(false);
            Blade3FixedRuler.SetActive(false);

            Blade1name.SetActive(false);
            Blade2name.SetActive(false);
            Blade3name.SetActive(false);

            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level2_BladeBendFormativeRuler_Question");

            //
            //
        }
        /// <summary>
        /// Handler for hand button click. Initializes the blade bend fix state.
        /// </summary>
        public void HandBtnClick()
        {
            player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level2_BladeBendFix_Question);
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
