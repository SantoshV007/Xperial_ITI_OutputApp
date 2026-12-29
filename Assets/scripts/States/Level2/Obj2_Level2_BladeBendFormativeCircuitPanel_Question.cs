using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;


namespace DesignPatterns.State
{
    public class Obj2_Level2_BladeBendFormativeCircuitPanel_Question : IState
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
        public Button workCompletedButton;
        public Button closeCBButton;
        public Button openButton;
        public Button actionButton;

        public GameObject questionPanel;
        public GameObject ArrowsFanToCB;
        public GameObject ArrowsCBToFan;
        public GameObject SwitchOn_CameraUI_Question;
        public GameObject SwitchOff_CameraUI_Question;

        public float waitVOtimer = 0f;
        public float waitVOtimerTarget = 30f;
        public bool waitVObool = false;
        public int waitVONumber = 1;
        public Camera animationCamera;

        // pass in any parameters you need in the constructors
        public Obj2_Level2_BladeBendFormativeCircuitPanel_Question(Obj2_Level2_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            FindCustom findCustom = new FindCustom();
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera").GetComponent<Camera>();

            navigationButton = findCustom.findFirstGameObjectFromActiveScene("NavigateButton").GetComponent<Button>();
            workCompletedButton = findCustom.findFirstGameObjectFromActiveScene("WorkCompletedButton").GetComponent<Button>();
            closeCBButton = findCustom.findFirstGameObjectFromActiveScene("CloseCBButton").GetComponent<Button>();
            openButton = findCustom.findFirstGameObjectFromActiveScene("OpenButton BladeBendFix").GetComponent<Button>();
            actionButton = findCustom.findFirstGameObjectFromActiveScene("InvisibleSelection BladeBendFix").GetComponent<Button>();
            questionPanel = findCustom.findFirstGameObjectFromActiveScene("QuestionPanel");

            ArrowsFanToCB = findCustom.findFirstGameObjectFromActiveScene("Arrows Fan To Circuit Breaker");
            ArrowsCBToFan = findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan");
            ArrowsFanToCB.SetActive(true);
            ArrowsCBToFan.SetActive(false);

            workCompletedButton.onClick.RemoveAllListeners();
            workCompletedButton.onClick.AddListener(workCompleted);

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level2_BladeBendFormativeCircuitPanel_Question");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level2_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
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
            if (CommonScript.Languagesstr == "english")
            {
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
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Choose the right material and proceed to fix the bent blade.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("सही सामग्री चुनें और टेढ़ा ब्लेड ठीक करने आगे बढ़ें। पहले सर्किट ब्रेकर से पावर सप्लाई काटना सुनिश्चित करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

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

            navigationButton.onClick.RemoveAllListeners();
            navigationButton.onClick.AddListener(navigate);

            waitVOStart();
            waitVONumber = 6;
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
                subtitles.showSubtitle("टेढ़ा ब्लेड ठीक करने के बाद ही आपको यह बटन क्लिक करना है।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            workCompletedButton.onClick.AddListener(workCompleted);


        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {

            RaycastHit hit;

            if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.TransformDirection(Vector3.down), out hit, 2.3f))
            {

                if (hit.collider.gameObject.name == "FootPrint1 Circuit Breaker Location")
                {

                    hit.collider.gameObject.SetActive(false);
                    ShowCircuitBreaker();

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
                            FindFirstGameObject("SwitchOff_CameraUI_Question").SetActive(true);
                            FindFirstGameObject("SwitchOn_CameraUI_Question").SetActive(false);
                        }
                        else if (FindFirstGameObject("SwitchOff_CameraUI_Question").activeSelf)
                        {
                            FindFirstGameObject("SwitchOff_CameraUI_Question").SetActive(false);
                            FindFirstGameObject("SwitchOn_CameraUI_Question").SetActive(true);
                        }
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

        public void playWaitVO()
        {
            switch (waitVONumber)
            {
                case 1:
                    playNavigateWaitVO();
                    break;
                case 2:
                    mono.StartCoroutine(playOpenCBVO());
                    break;
                case 3:
                    mono.StartCoroutine(playFlipCBVO());
                    break;
                case 4:
                    mono.StartCoroutine(playNavigateButtonCBVO());
                    break;
                case 5:
                    mono.StartCoroutine(playCloseCBVO());
                    break;
                case 6:
                    mono.StartCoroutine(remainertimeVO());
                    break;
            }
        }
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
                    if (c.name == "Line26_OpenCBWait_1a_Obj2_Storyboard")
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
                subtitles.showSubtitle("टेढ़े ब्लेड की समस्या ठीक करें। जरूरी टूल्स लेने के लिए टूल बॉक्स का उपयोग करें। सर्किट ब्रेकर तक पहुंचने के लिए नेविगेशन बटन का इस्तेमाल करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            waitVOStart();

        }
        IEnumerator playOpenCBVO()
        {
            waitVOStop();

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line26_OpenCBWait_1a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Click open to open the panel.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Click open to open the panel.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("पैनल खोलने के लिए \"ओपन\" पर क्लिक करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

            waitVOStart();

        }

        IEnumerator playFlipCBVO()
        {
            waitVOStop();

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line26_FlipOffCBWait_1a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Flip this breaker to disconnect the power supply.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Flip this breaker to disconnect the power supply.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("पावर सप्लाई काटने के लिए इस ब्रेकर को फ्लिप करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

            waitVOStart();

        }

        IEnumerator playCloseCBVO()
        {
            waitVOStop();

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line26_CloseCBWait_1a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Click close to close the panel.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Click close to close the panel.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("पैनल बंद करने के लिए \"क्लोज़\" पर क्लिक करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            waitVOStart();

        }

        IEnumerator playNavigateButtonCBVO()
        {
            waitVOStop();

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line26_CBToFanWait_1a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Use the navigation buttons to reach the living room to fix the bend blade.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Use the navigation buttons to reach the living room to fix the bend blade.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("टेढ़ा ब्लेड ठीक करने के लिए नेविगेशन बटन से लिविंग रूम पहुंचें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

            waitVOStart();

        }

        public void waitVOStart()
        {
            waitVObool = true;
            waitVOtimer = 0f;
        }

        public void waitVOStop()
        {
            waitVObool = false;
            waitVOtimer = 0f;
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

            simplePlayerController.rotationY = 0;
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = true;
            simplePlayerController.gameObject.GetComponent<CharacterController>().enabled = true;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(true);
           Debug.Log("Android Controls On!");
#endif
            // simplePlayerController.playerCamera.transform.position = new Vector3(36.56202f, 0.6799998f, 8.36125f);//simplePlayerController.FanInHousePos;

            disableQuestionPanel();

        }

        public void disableQuestionPanel()
        {
            questionPanel.transform.localScale = Vector3.zero;
        }

        public void enableQuestionPanel()
        {
            questionPanel.transform.localScale = Vector3.one;
        }

        public void closeCBPanel()
        {
            closeCBButton.onClick.RemoveAllListeners();
            mono.StartCoroutine(closeCBPanelOnClick());
        }

        public IEnumerator closeCBPanelOnClick()
        {
            waitVOStop();

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormativeCloseCB", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeCloseCB")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeCloseCB", false);

            waitVONumber = 4;
            waitVOStart();
            //GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = true;

        }

        public void ShowCircuitBreaker()
        {
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
           Debug.Log("Android Controls Off!");
#endif

            mono.StartCoroutine(ShowCircuitBreakerAnimation());
        }

        IEnumerator ShowCircuitBreakerAnimation()
        {
            waitVOStop();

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

            waitVONumber = 2;
            waitVOStart();

        }

        public void OpenCircuitBreaker()
        {
            mono.StartCoroutine(OpenCircuitBreakerAnimation());
        }

        IEnumerator OpenCircuitBreakerAnimation()
        {
            waitVOStop();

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

            waitVONumber = 3;
            waitVOStart();

        }

        public void FlipCircuitBreaker()
        {
            mono.StartCoroutine(FlipCircuitBreakerAnimation());
        }

        IEnumerator FlipCircuitBreakerAnimation()
        {
            waitVOStop();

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

            closeCBButton.onClick.RemoveAllListeners();
            closeCBButton.onClick.AddListener(closeCBPanel);

            navigationButton.onClick.RemoveAllListeners();
            navigationButton.onClick.AddListener(navigateCBExit);

            waitVONumber = 5;
            waitVOStart();

        }


        public void navigateCBExit()
        {
            navigationButton.onClick.RemoveAllListeners();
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

            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = true;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(true);
           Debug.Log("Android Controls On!");
#endif

            Exit();

        }


        public void playNavigateWaitVO()
        {
            mono.StartCoroutine(navigateWaitVO());
        }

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
            waitVObool = true;

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level2_BladeBendFormativeCircuitPanel_Question");
            //player.playerStateMachine.Initialize(player.playerStateMachine.bladeBendFixCleaningClothQuestion);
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
