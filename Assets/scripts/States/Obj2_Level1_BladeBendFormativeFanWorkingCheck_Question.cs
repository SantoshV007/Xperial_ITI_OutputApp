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
    public class Obj2_Level1_BladeBendFormativeFanWorkingCheck_Question : IState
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
        public Button workCompletedOKButton;

        public GameObject ArrowsFanToCB;
        public GameObject ArrowsCBToFan;

        public GameObject questionPanel;


        public Button submitButton;
        public int attemptNumber;

        public GameObject selectedTool = null;
        public GameObject selectedToolInstance = null;
        public bool isCorrectTool;
        public bool isInteractionRunning = false;

        public Camera animationCamera;

        public GameObject toolDropArea;

        // pass in any parameters you need in the constructors
        public Obj2_Level1_BladeBendFormativeFanWorkingCheck_Question(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            FindCustom findCustom = new FindCustom();

            navigationButton = findCustom.findFirstGameObjectFromActiveScene("NavigateButton").GetComponent<Button>();
            workCompletedButton = findCustom.findFirstGameObjectFromActiveScene("WorkCompletedButton").GetComponent<Button>();
            workCompletedOKButton = findCustom.findFirstGameObjectFromActiveScene("Formative1Outro_BtnClick").GetComponent<Button>();
            openButton = findCustom.findFirstGameObjectFromActiveScene("OpenButton BladeBendFix").GetComponent<Button>();
            actionButton = findCustom.findFirstGameObjectFromActiveScene("InvisibleSelection BladeBendFix").GetComponent<Button>();
            nextButton = findCustom.findFirstGameObjectFromActiveScene("NextButton").GetComponent<Button>();
            questionPanel = findCustom.findFirstGameObjectFromActiveScene("QuestionPanel");
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera").GetComponent<Camera>();
            toolDropArea = findCustom.findFirstGameObjectFromActiveScene("FullDropAreaForCloth");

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


            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_BladeBendFormativeFanWorkingCheck_Question");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = true;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(true);
           Debug.Log("Android Controls On!");
#endif

            //mono.StartCoroutine(stateProcess());
        }



        IEnumerator stateProcess()
        {
            questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "Choose the right material and proceed to fix the bent blade. Make sure to disconnect the power supply first. Use the arrows to reach the main panel.";

            //mono.StartCoroutine(playVoiceOvers());
            mono.StartCoroutine(playAnimation());
            yield return new WaitForSeconds(1);
        }


        IEnumerator PromptHandAnimation()
        {


            yield return null;

        }


        IEnumerator playVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "Line25_1a_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //subtitles.showSubtitle("To test if the fan is working fine, we will connect the power supply to the fan again.", waitTime);
            yield return new WaitForSeconds(waitTime);





        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
                        
            float waitAnimationTime = 0f;
            
            animator.SetBool("Obj2_Level1_BentBladeFormativeFanWorkingCheckQuestion", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeFanWorkingCheckQuestion")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeFanWorkingCheckQuestion", false);

            workCompletedButton.onClick.RemoveAllListeners();
            workCompletedButton.onClick.AddListener(workCompleted);

            //toolDropArea.SetActive(true);
            //isInteractionRunning = true;
        }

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

                    PlayerTransport.enableFanTransportButton(false);
                }
            }

            

        }


        public void workCompleted()
        {
            Debug.Log("Pressed Work Completed!");


            //mono.StartCoroutine(workCompletedAnimationCoroutine());
            //mono.StartCoroutine(workCompletedCoroutine());

            player.playerStateMachine.Initialize(player.playerStateMachine.level1_transitionTo_Level2);

        }

        IEnumerator workCompletedAnimationCoroutine()
        {
            navigationButton.onClick.RemoveAllListeners();
            nextButton.onClick.RemoveAllListeners();
            workCompletedButton.onClick.RemoveAllListeners();

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.enabled = false;
            yield return new WaitForSeconds(0.1f); // Wait for a frame to ensure animator is disabled before proceeding
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("Formative1OutroCanvas").SetActive(true);

            animator.enabled = true;

            animator.SetBool("Obj2_Level1_BentBladeFormativeFA1_WorkCompleted", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeFA1_WorkCompleted")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeFA1_WorkCompleted", false);



        }

        IEnumerator workCompletedCoroutine()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "Line41_1a_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //subtitles.showSubtitle("To test if the fan is working fine, we will connect the power supply to the fan again.", waitTime);
            yield return new WaitForSeconds(waitTime);

            workCompletedOKButton.onClick.RemoveAllListeners();
            workCompletedOKButton.onClick.AddListener(workCompletedOKFinishButton);

        }

        public void workCompletedOKFinishButton()
        {
            workCompletedOKButton.onClick.RemoveAllListeners();
            Exit();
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

            animator.SetBool("Obj2_Level1_BentBladeFormative_CBExit_CB_ON", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormative_CBExit_CB_ON")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormative_CBExit_CB_ON", false);
        }

        

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_BladeBendFormativeFanWorkingCheck_Question");
            
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("Formative1OutroCanvas").SetActive(false);

            toolDropArea.SetActive(false);
            isInteractionRunning = false;
            player.playerStateMachine.Initialize(player.playerStateMachine.crackFix_Introduction);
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
