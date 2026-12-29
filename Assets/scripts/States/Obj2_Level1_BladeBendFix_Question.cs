using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;


namespace DesignPatterns.State
{
    public class Obj2_Level1_BladeBendFix_Question : IState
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
        public bool isInteractionRunning = false;
        public GameObject questionPanel;


        public GameObject BentBlade;
        public GameObject BentBladeObject;
        public GameObject FixedBlade;
        public GameObject bendArrow;
        public GameObject bendArrowDown;
        public TextMeshProUGUI blade3MeasurementText;
        public GameObject blade3MeasurementBG;
        public Button submitButton;
        public Button handIconUIButton;
        public Button handIconButton;
        public Button handDownIconButton;
        public int pressCountHandIcon;
        public int attemptNumber;
        public TextMeshProUGUI blade3MeasurementRandomText;
        public Button workCompletedButton;
        public Camera animationCamera;
        public GameObject selectedTool = null;
        public GameObject selectedToolInstance = null;
        public GameObject toolDropAreaBlade3;
        TextMeshProUGUI blade3MeasurementStaticText;
        public GameObject BentBladeLable;
        // pass in any parameters you need in the constructors
        public Obj2_Level1_BladeBendFix_Question(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            FindCustom findCustom = new FindCustom();            
            BentBladeLable = findCustom.findFirstGameObjectFromActiveScene("ToolBox_Main").transform.GetChild(0).GetChild(2).GetChild(3).gameObject;
            findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan").SetActive(false);
            questionPanel = findCustom.findFirstGameObjectFromActiveScene("QuestionPanel");
            workCompletedButton = findCustom.findFirstGameObjectFromActiveScene("WorkCompletedButton").GetComponent<Button>();
            blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>();
            blade3MeasurementBG = findCustom.findFirstGameObjectFromActiveScene("Blade 3 MeasurementBG Question");
            submitButton = findCustom.findFirstGameObjectFromActiveScene("NextButton").GetComponent<Button>();
            handIconButton = findCustom.findFirstGameObjectFromActiveScene("HandIconButton BladeBendFix").GetComponent<Button>();
            handDownIconButton = findCustom.findFirstGameObjectFromActiveScene("HandDownIconButton BladeBendFix").GetComponent<Button>();
            handIconUIButton = findCustom.findFirstGameObjectFromActiveScene("HandButton").GetComponent<Button>();
            BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
            BentBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend");
            FixedBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02 BladeBendFixedCorrect");
            bendArrow = findCustom.findFirstGameObjectFromActiveScene("Arrow BladeBendFixed");
            bendArrowDown = findCustom.findFirstGameObjectFromActiveScene("ArrowDown BladeBendFixed");
            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera").GetComponent<Camera>();
            toolDropAreaBlade3 = findCustom.findFirstGameObjectFromActiveScene("BentDropAreaForBlade3");
            toolDropAreaBlade3.SetActive(false);
            handIconButton.onClick.RemoveAllListeners();
            blade3MeasurementStaticText = blade3MeasurementText.transform.parent.transform.GetChild(0).GetComponent<TextMeshProUGUI>();

            selectedTool = null;
            selectedToolInstance = null;

            submitButton.onClick.RemoveAllListeners();

            workCompletedButton.onClick.RemoveAllListeners();
            workCompletedButton.onClick.AddListener(workCompleted);

            submitButton.interactable = false;

            attemptNumber = 0;
            pressCountHandIcon = 0;

            blade3MeasurementRandomText = findCustom.findFirstGameObjectFromActiveScene("Ruler Main ToolBox").transform.GetChild(1).GetChild(1).GetComponent<TextMeshProUGUI>();

            blade3MeasurementRandomText.text = CommonScript.blade3MeasurementRandomText + " cm";

            if (FixedBlade.activeSelf)
            {
                blade3MeasurementText.color = Color.black;
            }
            else
            {
                blade3MeasurementText.color = Color.red;
            }

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_BladeBendFix_Question");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            mono.StartCoroutine(stateProcess());
        }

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

        public void pressedHandUIButton()
        {
            if (blade3MeasurementRandomText.text == "28 cm")
            {
                attemptNumber++;
                if (attemptNumber == 1)///Hint
                {
                    mono.StartCoroutine(HintVoiceOversChangeBlade());
                }
                else///Prompt
                {
                    handIconUIButton.interactable = false;
                    mono.StartCoroutine(PromptVoiceOversChangeBlade());
                    mono.StartCoroutine(PromptAnimationChangeBlade());
                }
            }
            else
            {
                mono.StartCoroutine(pressedHandUIButtonCoroutine());
            }
        }

        public IEnumerator pressedHandUIButtonCoroutine()
        {
            float startScale = handDownIconButton.transform.parent.transform.localScale.x;
            float endScale = 1.2f;
            float duration = 0.2f;
            float t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }

            startScale = handDownIconButton.transform.parent.transform.localScale.x;
            endScale = 1f;
            duration = 0.1f;
            t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }





            startScale = handIconButton.transform.parent.transform.localScale.x;
            endScale = 1.2f;
            duration = 0.2f;
            t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }

            startScale = handIconButton.transform.parent.transform.localScale.x;
            endScale = 1f;
            duration = 0.1f;
            t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }




            handDownIconButton.interactable = true;
            handIconButton.interactable = true;
            handIconUIButton.interactable = false;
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


            handIconButton.onClick.RemoveAllListeners();
            handIconButton.onClick.AddListener(pressedHandIcon);

            handDownIconButton.onClick.RemoveAllListeners();
            handDownIconButton.onClick.AddListener(pressedHandDownIcon);

            handIconUIButton.onClick.RemoveAllListeners();
            handIconUIButton.onClick.AddListener(pressedHandUIButton);

            submitButton.onClick.RemoveAllListeners();
            submitButton.onClick.AddListener(pressedSubmit);
            submitButton.interactable = false;
            handIconUIButton.interactable = true;
            //mono.StartCoroutine(showSubmitButton(true));
            toolDropAreaBlade3.SetActive(true);

        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormativeBladeFixIntro", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeBladeFixIntro")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeBladeFixIntro", false);


            isInteractionRunning = true;
            //Exit();

        }

        IEnumerator showButtons()
        {

            float startScale = submitButton.transform.parent.transform.localScale.x;
            float endScale = 1.2f;
            float duration = 0.66f;
            float t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                submitButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }

            startScale = submitButton.transform.parent.transform.localScale.x;
            endScale = 1f;
            duration = 0.33f;
            t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                submitButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }



            startScale = handIconButton.transform.parent.transform.localScale.x;
            endScale = 1.2f;
            duration = 0.66f;
            t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }

            startScale = handIconButton.transform.parent.transform.localScale.x;
            endScale = 1f;
            duration = 0.33f;
            t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }


        }

        IEnumerator showHandIconButtons(bool show)
        {

            if (show)
            {

                handIconButton.interactable = true;
                //handIconButton.GetComponent<Button>().enabled = true;
                yield return null;

                //if (handIconButton.transform.parent.transform.localScale.x != 1)
                //{
                //    float startScale = handIconButton.transform.parent.transform.localScale.x;
                //    float endScale = 1.2f;
                //    float duration = 0.2f;
                //    float t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //    startScale = handIconButton.transform.parent.transform.localScale.x;
                //    endScale = 1f;
                //    duration = 0.1f;
                //    t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //}
            }
            else
            {
                handIconButton.interactable = false;
                //handIconButton.GetComponent<Button>().enabled = false;
                yield return null;

                //if (handIconButton.transform.parent.transform.localScale.x != 0)
                //{
                //    float startScale = handIconButton.transform.parent.transform.localScale.x;
                //    float endScale = 1.2f;
                //    float duration = 0.1f;
                //    float t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //    startScale = handIconButton.transform.parent.transform.localScale.x;
                //    endScale = 0f;
                //    duration = 0.2f;
                //    t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //}
            }

        }

        IEnumerator showHandDownIconButtons(bool show)
        {

            if (show)
            {
                handDownIconButton.interactable = true;
                yield return null;

                //if (handDownIconButton.transform.parent.transform.localScale.x != 1)
                //{
                //    float startScale = handDownIconButton.transform.parent.transform.localScale.x;
                //    float endScale = 1.2f;
                //    float duration = 0.2f;
                //    float t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //    startScale = handDownIconButton.transform.parent.transform.localScale.x;
                //    endScale = 1f;
                //    duration = 0.1f;
                //    t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //}
            }
            else
            {
                handDownIconButton.interactable = false;
                yield return null;

                //if (handDownIconButton.transform.parent.transform.localScale.x != 0)
                //{
                //    float startScale = handDownIconButton.transform.parent.transform.localScale.x;
                //    float endScale = 1.2f;
                //    float duration = 0.1f;
                //    float t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //    startScale = handDownIconButton.transform.parent.transform.localScale.x;
                //    endScale = 0f;
                //    duration = 0.2f;
                //    t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //}
            }

        }

        IEnumerator showSubmitButton(bool show)
        {
            if (show)
            {
                submitButton.interactable = true;
                //submitButton.GetComponent<Button>().enabled = true;

                yield return null;

                //if (submitButton.transform.parent.transform.localScale.x != 1)
                //{
                //    float startScale = submitButton.transform.parent.transform.localScale.x;
                //    float endScale = 1.2f;
                //    float duration = 0.2f;
                //    float t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        submitButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //    startScale = submitButton.transform.parent.transform.localScale.x;
                //    endScale = 1f;
                //    duration = 0.1f;
                //    t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        submitButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //}
            }
            else
            {
                submitButton.interactable = false;
                //submitButton.GetComponent<Button>().enabled = false;

                yield return null;

                //if (submitButton.transform.parent.transform.localScale.x != 0)
                //{
                //    float startScale = submitButton.transform.parent.transform.localScale.x;
                //    float endScale = 1.2f;
                //    float duration = 0.1f;
                //    float t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        submitButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //    startScale = submitButton.transform.parent.transform.localScale.x;
                //    endScale = 0f;
                //    duration = 0.2f;
                //    t = 0.0f;
                //    while (t < duration)
                //    {
                //        t += Time.deltaTime;
                //        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                //        submitButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                //        yield return null;
                //    }
                //}
            }

        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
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
                    //isCorrectTool = false;

                    if (selectedToolInstance != null && hit3.collider.name == "BentDropAreaForBlade3" && selectedTool.name == "BladeMainToolBox" && blade3MeasurementRandomText.text == "28 cm")
                    {
                        Debug.Log("Measured Blade1!");
                        mono.StartCoroutine(BentBladeChangeCorrect());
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
        IEnumerator BentBladeChangeCorrect()
        {
            BentBladeLable.SetActive(false);
            handIconUIButton.interactable = false;
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("full_pakha4_Fixed").SetActive(true);
            findCustom.findFirstGameObjectFromActiveScene("full_pakha4_Fixed").transform.parent.GetChild(3).gameObject.SetActive(false);

            mono.StartCoroutine(BentBladeChangeCorrectVO());

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormativeBladeShine", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeBladeShine")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeBladeShine", false);
            BentBladeLable.SetActive(true);
            yield return new WaitForSeconds(1f);



            Exit();
        }
        IEnumerator BentBladeChangeCorrectVO()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;

            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Well done! Replacing this blade was the right decision.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Well done! Replacing this blade was the right decision.", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Excellent! Replacing this blade was the right decision.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("बहुत बढ़िया! इस ब्लेड को बदलना ठीक फैसला था।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
        }
        IEnumerator HintVoiceOversChangeBlade()
        {
            mono.StartCoroutine(showHandIconButtons(false));
            mono.StartCoroutine(showHandDownIconButtons(false));
            mono.StartCoroutine(showSubmitButton(false));
            yield return null;
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "This blade is bent beyond repair.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("This blade is bent beyond repair.", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "This blade is bent beyond repair.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("यह ब्लेड इतनी मुड़ गई है कि इसे सही नहीं किया जा सकता।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            //mono.StartCoroutine(showHandIconButtons(true));
            //mono.StartCoroutine(showHandDownIconButtons(true));
            yield return null;
        }
        IEnumerator PromptVoiceOversChangeBlade()
        {

            yield return null;
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;

            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "This blade must be replaced. Correction is unsafe.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("This blade must be replaced. Correction is unsafe.", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }
           else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "This blade must be replaced. Correction is unsafe.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("इस ब्लेड को हटाकर नया लगाना होगा। इसे ठीक करना जोखिम भरा है।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            //mono.StartCoroutine(showHandIconButtons(true));
            //mono.StartCoroutine(showHandDownIconButtons(true));
            yield return null;
        }
        IEnumerator PromptAnimationChangeBlade()
        {
            BentBladeLable.SetActive(false);
            mono.StartCoroutine(showHandIconButtons(false));
            mono.StartCoroutine(showHandDownIconButtons(false));
            FindCustom findCustom = new FindCustom();
            GameObject BladeMainToolBox_Animation = findCustom.findFirstGameObjectFromActiveScene("BladeMainToolBox_Animation");
            BladeMainToolBox_Animation.SetActive(true);


            Vector3 startPosition = BladeMainToolBox_Animation.transform.localPosition;
            // Get the target position (blade3's position)
            Vector3 targetPosition = new Vector3(0.001996875f, BladeMainToolBox_Animation.transform.localPosition.y, 0.04915908f);//blade3.transform.position;

            // Continue looping until the object is very close to the target
            while (Vector3.Distance(BladeMainToolBox_Animation.transform.localPosition, targetPosition) > 0.01f)
            {
                // Lerp towards the target position
                BladeMainToolBox_Animation.transform.localPosition = Vector3.Lerp(
            BladeMainToolBox_Animation.transform.localPosition,
            targetPosition,
            1.1f * Time.deltaTime
        );

                yield return null; // Wait for the next frame
            }

            // Snap to exact position at the end
            BladeMainToolBox_Animation.transform.localPosition = targetPosition;
            yield return new WaitForSeconds(1f);

            BladeMainToolBox_Animation.SetActive(false);
            BladeMainToolBox_Animation.transform.localPosition = startPosition;

            findCustom.findFirstGameObjectFromActiveScene("full_pakha4_Fixed").SetActive(true);
            findCustom.findFirstGameObjectFromActiveScene("full_pakha4_Fixed").transform.parent.GetChild(3).gameObject.SetActive(false);


            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFormativeBladeShine", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFormativeBladeShine")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFormativeBladeShine", false);
            BentBladeLable.SetActive(true);
            yield return new WaitForSeconds(1f);
            Exit();

        }

        public void Exit()
        {
            toolDropAreaBlade3.SetActive(false);
            mono.StartCoroutine(removeHandIcons());

            submitButton.GetComponent<Button>().enabled = true;
            submitButton.interactable = true;
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_BladeBendFix_Question");
            player.playerStateMachine.Initialize(player.playerStateMachine.bladeBendFixRulerFixQuestion);
        }

        IEnumerator removeHandIcons()
        {


            float startScale = handDownIconButton.transform.parent.transform.localScale.x;
            float endScale = 0f;
            float duration = 0.1f;
            float t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }


            startScale = handIconButton.transform.parent.transform.localScale.x;
            endScale = 0f;
            duration = 0.1f;
            t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }

        }

        private void pressedHandIcon()
        {
            if (blade3MeasurementRandomText.text == "28 cm")
            {
                attemptNumber++;
                if (attemptNumber == 1)///Hint
                {
                    mono.StartCoroutine(HintVoiceOversChangeBlade());
                }
                else///Prompt
                {
                    mono.StartCoroutine(PromptVoiceOversChangeBlade());
                    mono.StartCoroutine(PromptAnimationChangeBlade());
                }
            }
            else
            {
                Debug.Log("Pressed hand icon!");

                GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();

                if (pressCountHandIcon == 0 || attemptNumber > 0)
                {
                    mono.StartCoroutine(showSubmitButton(true));
                }

                mono.StartCoroutine(bladeBendingProcess());
            }
        }

        private void pressedHandDownIcon()
        {
            if (blade3MeasurementRandomText.text == "28 cm")
            {
                attemptNumber++;
                if (attemptNumber == 1)///Hint
                {
                    mono.StartCoroutine(HintVoiceOversChangeBlade());
                }
                else///Prompt
                {
                    mono.StartCoroutine(PromptVoiceOversChangeBlade());
                    mono.StartCoroutine(PromptAnimationChangeBlade());
                }
            }
            else
            {
                Debug.Log("Pressed hand icon!");

                GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();

                if (pressCountHandIcon == 8 || attemptNumber > 0)
                {
                    mono.StartCoroutine(showSubmitButton(true));
                }

                mono.StartCoroutine(bladeDownBendingProcess());
            }
        }

        IEnumerator bladeBendingProcess()
        {



            if (pressCountHandIcon == 8)
            {
                mono.StartCoroutine(ExcessBendVO());
            }

            if (pressCountHandIcon < 8)
            {
                handIconButton.interactable = false;
                handDownIconButton.interactable = false;
                submitButton.interactable = false;

                pressCountHandIcon++;

                if (pressCountHandIcon != 4)
                {
                    BentBladeObject.SetActive(true);
                    FixedBlade.SetActive(false);
                    blade3MeasurementText.color = Color.red;
                }

                float startRotation = BentBlade.transform.localEulerAngles.z;
                float endRotation = BentBlade.transform.localEulerAngles.z + 4f;
                float duration = 1f;
                float t = 0.0f;

                bendArrow.gameObject.SetActive(false);
                bendArrow.gameObject.SetActive(true);

                while (t < duration)
                {
                    t += Time.deltaTime;
                    float rotation = Mathf.Lerp(startRotation, endRotation, t / duration);
                    BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, rotation);
                    yield return null;
                }

                blade3MeasurementText.text = (Convert.ToSingle(blade3MeasurementText.text) - 0.5).ToString();


                if (IsFloatOrInt(blade3MeasurementText.text))
                {
                    blade3MeasurementStaticText.text = "Blade 3 =        cm";
                }
                else
                {
                    blade3MeasurementStaticText.text = "Blade 3 =          cm";
                }
                if (pressCountHandIcon == 4)
                {
                    FixedBlade.SetActive(true);
                    BentBladeObject.SetActive(false);
                }

                blade3MeasurementBG.SetActive(false);
                blade3MeasurementBG.SetActive(true);
                yield return new WaitForSeconds(0.2f);
                blade3MeasurementBG.SetActive(false);
                yield return new WaitForSeconds(0.1f);
                blade3MeasurementBG.SetActive(false);
                blade3MeasurementBG.SetActive(true);
                yield return new WaitForSeconds(0.2f);
                blade3MeasurementBG.SetActive(false);

                handIconButton.interactable = true;
                handDownIconButton.interactable = true;
                submitButton.interactable = true;

            }


        }

        IEnumerator bladeDownBendingProcess()
        {


            if (pressCountHandIcon == 0)
            {
                mono.StartCoroutine(ExcessBendVO());
            }

            if (pressCountHandIcon > 0)
            {
                handIconButton.interactable = false;
                handDownIconButton.interactable = false;
                submitButton.interactable = false;

                pressCountHandIcon--;

                if (pressCountHandIcon != 4)
                {
                    BentBladeObject.SetActive(true);
                    FixedBlade.SetActive(false);
                    blade3MeasurementText.color = Color.red;
                }

                float startRotation = BentBlade.transform.localEulerAngles.z;
                float endRotation = BentBlade.transform.localEulerAngles.z - 4f;
                float duration = 1f;
                float t = 0.0f;

                bendArrowDown.gameObject.SetActive(false);
                bendArrowDown.gameObject.SetActive(true);

                while (t < duration)
                {
                    t += Time.deltaTime;
                    float rotation = Mathf.Lerp(startRotation, endRotation, t / duration);
                    BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, rotation);
                    yield return null;
                }

                blade3MeasurementText.text = (Convert.ToSingle(blade3MeasurementText.text) + 0.5).ToString();


                if (IsFloatOrInt(blade3MeasurementText.text))
                {
                    blade3MeasurementStaticText.text = "Blade 3 =        cm";
                }
                else
                {
                    blade3MeasurementStaticText.text = "Blade 3 =          cm";
                }
                if (pressCountHandIcon == 4)
                {
                    FixedBlade.SetActive(true);
                    BentBladeObject.SetActive(false);
                }

                blade3MeasurementBG.SetActive(false);
                blade3MeasurementBG.SetActive(true);
                yield return new WaitForSeconds(0.2f);
                blade3MeasurementBG.SetActive(false);
                yield return new WaitForSeconds(0.1f);
                blade3MeasurementBG.SetActive(false);
                blade3MeasurementBG.SetActive(true);
                yield return new WaitForSeconds(0.2f);
                blade3MeasurementBG.SetActive(false);

                handIconButton.interactable = true;
                handDownIconButton.interactable = true;
                submitButton.interactable = true;

            }


        }

        private void pressedSubmit()
        {
            Debug.Log("Pressed Submit!");
            attemptNumber++;
            //pressCountHandIcon = 0;
            GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();
            mono.StartCoroutine(showSubmitButton(false));
            mono.StartCoroutine(showHandDownIconButtons(false));
            mono.StartCoroutine(showHandIconButtons(false));

            if (pressCountHandIcon == 4)///Correct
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
            blade3MeasurementText.color = Color.black;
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
                    if (c.name == "Line34_Correct_1a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Good Job!", waitTime, true);
                yield return new WaitForSeconds(waitTime + 2f);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Good Job!")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("शाबाश!", waitTime, true);
                yield return new WaitForSeconds(waitTime + 2f);
            }


            Exit();

            yield return null;
        }

        IEnumerator CorrectAnimation()
        {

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
            pressCountHandIcon = 0;


        }

        private void Hint()
        {
            mono.StartCoroutine(HintVoiceOvers());
            mono.StartCoroutine(HintAnimation());
        }

        IEnumerator HintVoiceOvers()
        {
            if (pressCountHandIcon < 4)
            {
                Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
                AudioClip audioClip = null;
                float waitTime = 0f;
                if (CommonScript.Languagesstr == "english")
                {
                    foreach (AudioClip c in player.VoiceOverClips)
                    {
                        if (c.name == "Line35_Hint_B_1a_Obj2_Storyboard")
                        {
                            audioClip = c;
                        }
                    }
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    subtitles.showSubtitle("You had to keep the distance of the blade from the ceiling 20 cm but you under aligned it. Try again!", waitTime, true);
                    yield return new WaitForSeconds(waitTime);
                }
                else if (CommonScript.Languagesstr == "Hindi")
                {
                    audioClip = null;
                    waitTime = 0f;
                    foreach (AudioClip c in player.HindiVoiceOverClips)
                    {
                        if (c.name == "You had to keep the distance of the blade from the ceiling 20 cm but you under aligned it. Try again!")
                        {
                            audioClip = c;
                        }
                    }
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    subtitles.showSubtitle("आपको ब्लेड और सीलिंग के बीच की दूरी 20 सेंटीमीटर रखनी थी, लेकिन आपने कम एलाइनमेंट किया है। फिर से प्रयास करें!", waitTime, true);
                    yield return new WaitForSeconds(waitTime);
                }
            }
            else
            {
                Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
                AudioClip audioClip = null;
                float waitTime = 0f;
                if (CommonScript.Languagesstr == "english")
                {
                    foreach (AudioClip c in player.VoiceOverClips)
                    {
                        if (c.name == "Line35_Hint_A_1a_Obj2_Storyboard")
                        {
                            audioClip = c;
                        }
                    }
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    subtitles.showSubtitle("You had to keep the distance of the blade from the ceiling 20 cm but you over aligned it. Try again!", waitTime, true);
                    yield return new WaitForSeconds(waitTime);
                }
                else if (CommonScript.Languagesstr == "Hindi")
                {
                    audioClip = null;
                    waitTime = 0f;
                    foreach (AudioClip c in player.HindiVoiceOverClips)
                    {
                        if (c.name == "You had to keep the distance of the blade from the ceiling 20 cm but you over aligned it. Try again!")
                        {
                            audioClip = c;
                        }
                    }
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    subtitles.showSubtitle("आपको ब्लेड और सीलिंग के बीच की दूरी 20 सेंटीमीटर रखनी थी, लेकिन आपने ज़्यादा एलाइनमेंट कर दिया है। कृपया दोबारा प्रयास करें!", waitTime, true);
                    yield return new WaitForSeconds(waitTime);
                }
            }

            //Reset();
            mono.StartCoroutine(showHandIconButtons(true));
            mono.StartCoroutine(showHandDownIconButtons(true));

            yield return null;
        }

        IEnumerator HintAnimation()
        {

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFixQuestionHintAnimation", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFixQuestionHintAnimation")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFixQuestionHintAnimation", false);


            yield return null;
            //pressCountHandIcon = 0;

            yield return null;



        }

        public void Reset()
        {
            blade3MeasurementText.color = Color.red;
            pressCountHandIcon = 0;
            BentBladeObject.SetActive(true);
            FixedBlade.SetActive(false);
            BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, -16f);
            blade3MeasurementText.text = "28";
            mono.StartCoroutine(showHandIconButtons(true));
            mono.StartCoroutine(showHandDownIconButtons(true));
        }

        IEnumerator ExcessBendVO()
        {
            handDownIconButton.interactable = false;
            handIconButton.interactable = false;
            submitButton.interactable = false;

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line40_Excess_1a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("The blade is excessively aligned, which may cause it to break. Adjust its alignment to match the distance of the other blades.", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "The blade is excessively aligned, which may cause it to break. Adjust its alignment to match the distance of the other blades.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("ब्लेड का एलाइनमेंट ज़रूरत से ज़्यादा कर दिया गया है, जिससे उसके टूटने का खतरा हो सकता है। इसका एलाइनमेंट ठीक करें और इसे बाकी ब्लेड्स की दूरी के अनुसार समायोजित करें।", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }

            handDownIconButton.interactable = true;
            handIconButton.interactable = true;
            submitButton.interactable = true;

        }

        private void Prompt()
        {
            mono.StartCoroutine(PromptVoiceOvers());
            mono.StartCoroutine(PromptAnimation());
        }


        IEnumerator PromptVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            //foreach (AudioClip c in player.VoiceOverClips)
            //{
            //    if (c.name == "Line19_Interaction_Prompt_Obj2_Storyboard")
            //    {
            //        audioClip = c;
            //    }
            //}
            //waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //subtitles.showSubtitle("That’s not correct! We will click the hand icon 4 times to make the alignment right!", waitTime);
            //yield return new WaitForSeconds(waitTime);

            audioClip = null;
            waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line19_Interaction_Prompt_new_A_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("That’s not correct! We will adjust the blade to ensure it is positioned 20 cm from the ceiling, matching the distance of the other blades.", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "That’s not correct! We will adjust the blade to ensure it is positioned 20 cm from the ceiling, matching the distance of the other blades.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("यह सही नहीं है! हम ब्लेड को समायोजित करेंगे ताकि यह सीलिंग से 20 सेंटीमीटर की दूरी पर हो, जो कि बाकी ब्लेड्स की दूरी के बराबर है।", waitTime, true);
                yield return new WaitForSeconds(waitTime);
            }


            yield return null;
        }

        IEnumerator PromptAnimation()
        {
            //Obj2_Level1_BentBladeFixingPromptAnimation
            //pressCountHandIcon = 0;

            handDownIconButton.onClick.RemoveAllListeners();
            handIconButton.onClick.RemoveAllListeners();
            submitButton.onClick.RemoveAllListeners();

            mono.StartCoroutine(showHandDownIconButtons(true));
            mono.StartCoroutine(showHandIconButtons(true));

            yield return new WaitForSeconds(0.5f);

            float promptVoiceOverTime = 9f;
            float bladeMeasurementDifference = Convert.ToSingle(blade3MeasurementText.text) - 20f;
            float numberOfClicks = Math.Abs(bladeMeasurementDifference / 0.5f);
            AnimationEvents animationEvents = GameObject.FindFirstObjectByType<AnimationEvents>();

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            //animator.SetBool("Obj2_Level1_BentBladeFixingPromptAnimation", true);
            //foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            //{
            //    if (clip.name == "Obj2_Level1_BentBladeFixingPromptAnimation")
            //    {
            //        waitAnimationTime = clip.length;
            //    }
            //}
            //yield return new WaitForSeconds(waitAnimationTime);
            //animator.SetBool("Obj2_Level1_BentBladeFixingPromptAnimation", false);

            float startScale;
            float endScale;
            float duration;
            float t;

            for (int i = 0; i < numberOfClicks; i++)
            {
                if (bladeMeasurementDifference > 0)
                {
                    startScale = handIconButton.transform.parent.transform.localScale.x;
                    endScale = 0.8f;
                    duration = 0.2f;
                    t = 0.0f;

                    while (t < duration)
                    {
                        t += Time.deltaTime;
                        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                        handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                        yield return null;
                    }

                    startScale = handIconButton.transform.parent.transform.localScale.x;
                    endScale = 1.2f;
                    duration = 0.1f;
                    t = 0.0f;

                    while (t < duration)
                    {
                        t += Time.deltaTime;
                        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                        handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                        yield return null;
                    }

                    startScale = handIconButton.transform.parent.transform.localScale.x;
                    endScale = 1f;
                    duration = 0.1f;
                    t = 0.0f;

                    while (t < duration)
                    {
                        t += Time.deltaTime;
                        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                        handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                        yield return null;
                    }

                    animationEvents.ClickSound();
                    animationEvents.moveBlade();
                    reduceMeasurement();
                }
                else
                {
                    startScale = handDownIconButton.transform.parent.transform.localScale.x;
                    endScale = 0.8f;
                    duration = 0.2f;
                    t = 0.0f;

                    while (t < duration)
                    {
                        t += Time.deltaTime;
                        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                        handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                        yield return null;
                    }

                    startScale = handDownIconButton.transform.parent.transform.localScale.x;
                    endScale = 1.2f;
                    duration = 0.1f;
                    t = 0.0f;

                    while (t < duration)
                    {
                        t += Time.deltaTime;
                        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                        handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                        yield return null;
                    }

                    startScale = handDownIconButton.transform.parent.transform.localScale.x;
                    endScale = 1f;
                    duration = 0.1f;
                    t = 0.0f;

                    while (t < duration)
                    {
                        t += Time.deltaTime;
                        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                        handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                        yield return null;
                    }

                    animationEvents.ClickSound();
                    animationEvents.moveBladeDown();
                    increaseMeasurement();
                }

                yield return new WaitForSeconds(promptVoiceOverTime / numberOfClicks);

            }

            animationEvents.enableFixedBlade();

            startScale = handDownIconButton.transform.parent.transform.localScale.x;
            endScale = 1.2f;
            duration = 0.1f;
            t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }

            startScale = handDownIconButton.transform.parent.transform.localScale.x;
            endScale = 0f;
            duration = 0.2f;
            t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handDownIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }


            startScale = handIconButton.transform.parent.transform.localScale.x;
            endScale = 1.2f;
            duration = 0.1f;
            t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }

            startScale = handIconButton.transform.parent.transform.localScale.x;
            endScale = 0f;
            duration = 0.2f;
            t = 0.0f;

            while (t < duration)
            {
                t += Time.deltaTime;
                float scale = Mathf.Lerp(startScale, endScale, t / duration);
                handIconButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                yield return null;
            }


            yield return new WaitForSeconds(0.5f);



            //Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            //float waitAnimationTime = 0f;
            //animator.SetBool("Obj2_Level1_BentBladeFixQuestionPromptAnimation", true);
            //foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            //{
            //    if (clip.name == "Obj2_Level1_BentBladeFixQuestionPromptAnimation")
            //    {
            //        waitAnimationTime = clip.length;
            //    }
            //}
            //yield return new WaitForSeconds(waitAnimationTime);
            //animator.SetBool("Obj2_Level1_BentBladeFixQuestionPromptAnimation", false);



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
            pressCountHandIcon = 0;


            Exit();

        }

        public void reduceMeasurement()
        {
            FindCustom findCustom = new FindCustom();
            blade3MeasurementText.text = (Convert.ToSingle(blade3MeasurementText.text) - 0.5).ToString();

            if (blade3MeasurementText.text == "20")
            {
                blade3MeasurementText.color = Color.black;
            }
            else
            {
                blade3MeasurementText.color = Color.red;
            }
            if (IsFloatOrInt(blade3MeasurementText.text))
            {
                blade3MeasurementStaticText.text = "Blade 3 =         cm";
            }
            else
            {
                blade3MeasurementStaticText.text = "Blade 3 =          cm";
            }
        }

        public void increaseMeasurement()
        {
            FindCustom findCustom = new FindCustom();
            blade3MeasurementText.text = (Convert.ToSingle(blade3MeasurementText.text) + 0.5).ToString();
            TextMeshProUGUI blade3MeasurementStaticText = blade3MeasurementText.transform.parent.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
            if (blade3MeasurementText.text == "20")
            {
                blade3MeasurementText.color = Color.black;
            }
            else
            {
                blade3MeasurementText.color = Color.red;
            }
            if (IsFloatOrInt(blade3MeasurementText.text))
            {
                blade3MeasurementStaticText.text = "Blade 3 =         cm";
            }
            else
            {
                blade3MeasurementStaticText.text = "Blade 3 =          cm";
            }
        }
        public bool IsFloatOrInt(string value)
        {
            int intValue;
            return Int32.TryParse(value, out intValue);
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
