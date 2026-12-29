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
using IndianFontCorrector.ConvertLanguage;


namespace DesignPatterns.State
{
    public class Obj2_Level1_BladeBendFix : IState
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

        public GameObject BentBlade;
        public GameObject BentBladeObject;
        public GameObject FixedBlade;
        public GameObject bendArrow;
        public GameObject bendArrowDown;
        public TextMeshProUGUI blade3MeasurementText;
        public GameObject blade3MeasurementBG;
        public Button submitButton;
        public Button handIconButton;
        public Button handDownIconButton;
        public TextMeshProUGUI blade3MeasurementStaticText;
        public GameObject questionPanel;

        public int pressCountHandIcon;
        public int attemptNumber;

        // pass in any parameters you need in the constructors
        public Obj2_Level1_BladeBendFix(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("BladeMainToolBox").SetActive(false);
            findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan").SetActive(false);
            questionPanel = findCustom.findFirstGameObjectFromActiveScene("QuestionPanel");
            blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement").GetComponent<TextMeshProUGUI>();
            blade3MeasurementBG = findCustom.findFirstGameObjectFromActiveScene("Blade 3 MeasurementBG");
            submitButton = findCustom.findFirstGameObjectFromActiveScene("SubmitButton BladeBendFix").GetComponent<Button>();
            handIconButton = findCustom.findFirstGameObjectFromActiveScene("HandIconButton BladeBendFix").GetComponent<Button>();
            handDownIconButton = findCustom.findFirstGameObjectFromActiveScene("HandDownIconButton BladeBendFix").GetComponent<Button>();
            BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
            BentBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend");
            FixedBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02 BladeBendFixedCorrect");
            bendArrow = findCustom.findFirstGameObjectFromActiveScene("Arrow BladeBendFixed");
            bendArrowDown = findCustom.findFirstGameObjectFromActiveScene("ArrowDown BladeBendFixed");
            blade3MeasurementStaticText = findCustom.findFirstGameObjectFromActiveScene("blade3MeasurementStaticText").GetComponent<TextMeshProUGUI>();

            handIconButton.onClick.RemoveAllListeners();
            handDownIconButton.onClick.RemoveAllListeners();
            submitButton.onClick.RemoveAllListeners();

            attemptNumber = 0;
            pressCountHandIcon = 0;

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            if (FixedBlade.activeSelf)
            {
                blade3MeasurementText.color = Color.black;
            }
            else
            {
                blade3MeasurementText.color = Color.red;
            }
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_BladeBendFix");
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

        IEnumerator stateProcess()
        {
            mono.StartCoroutine(playVoiceOvers());
            mono.StartCoroutine(playAnimation());
            yield return new WaitForSeconds(1);
        }

        IEnumerator playVoiceOvers()
        {

            if (GlobalVariables.Xperial_Obj1_Lvl1_FA1_Ruler == true)
            {

                FindCustom findCustom = new FindCustom();
                findCustom.findFirstGameObjectFromActiveScene("PreTraversalcreen").SetActive(false);

            }


            if (CommonScript.Languagesstr == "english")
            {
                questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "Click the hand button to adjust it — each click moves it 0.5 cm. Stop when it's 20 cm from the ceiling. Avoid overcorrecting to prevent damage."/*Click the appropriate hand button multiple times to adjust the bent blade until it is properly realigned and positioned 20 cm from the ceiling."*/;
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                ConvertLang.SetLanguage(Language.Hindi);
                questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().font = CommonScript.currentFont;
                string text = ConvertLang.Convert("अब टेढ़ी ब्लेड को ठीक करने की कोशिश करें। सही हाथ वाले बटन को कुछ बार दबाएँ — हर क्लिक से ब्लेड आधा सेमी ऊपर जाएगा, तो जब यह छत से 20 सेमी दूर रह जाए तब रुक जाएँ और ज्यादा दबाव न डालें ताकि नुकसान न हो।");
                questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "Click the hand button to adjust it — each click moves it 0.5 cm. Stop when it's 20 cm from the ceiling. Avoid overcorrecting to prevent damage."/*Click the appropriate hand button multiple times to adjust the bent blade until it is properly realigned and positioned 20 cm from the ceiling."*/;
            }

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line18_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Now let us measure the blade alignment using ruler or measuring tape.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Now let us measure the blade alignment using ruler or measuring tape.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("अब चलिए ब्लेड की सीध को स्केल या नापने की फीता से मापते हैं।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Now let us measure the blade alignment using ruler or measuring tape.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Now let us measure the blade alignment using ruler or measuring tape.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            yield return new WaitForSeconds(3f);


            if (GlobalVariables.Xperial_Obj1_Lvl1_FA1_Ruler == true)
            {
                Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
                animator.speed = 0;
                animator.SetBool("Obj2_Level1_BentBladeFixingAnimation1", false);
                yield return new WaitForSeconds(2f);

                FindCustom findCustom = new FindCustom();
                findCustom.findFirstGameObjectFromActiveScene("PostTraversalcreen").SetActive(true);

                yield return new WaitForSeconds(5f);

                player.playerStateMachine.Initialize(player.playerStateMachine.bladeBendFixRulerQuestion);

                yield break;

            }


            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line19_new_a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("Use gentle hand pressure to bend the blade back into alignment. Avoid overcorrecting, as repeated adjustments may weaken the material.", waitTime);

            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Now, give it a try and fix the bent blade.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("अब टेढ़ी ब्लेड को ठीक करने की कोशिश करें। सही हाथ वाले बटन को कुछ बार दबाएँ — हर क्लिक से ब्लेड आधा सेमी ऊपर जाएगा, तो जब यह छत से 20 सेमी दूर रह जाए तब रुक जाएँ और ज्यादा दबाव न डालें ताकि नुकसान न हो।", waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Click the hand button to adjust it — each click moves it by 12 cm. Stop when it's 20 cm from the ceiling. Avoid overcorrecting to prevent damage.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            }
            yield return new WaitForSeconds(1f);


            yield return new WaitForSeconds(waitTime);

            mono.StartCoroutine(showHandIconButtons(true));
            mono.StartCoroutine(showHandDownIconButtons(true));


            handIconButton.onClick.RemoveAllListeners();
            handIconButton.onClick.AddListener(pressedHandIcon);

            handDownIconButton.onClick.RemoveAllListeners();
            handDownIconButton.onClick.AddListener(pressedHandDownIcon);

            submitButton.onClick.RemoveAllListeners();
            submitButton.onClick.AddListener(pressedSubmit);
            mono.StartCoroutine(showSubmitButton(true));
            submitButton.interactable = false;
            //mono.StartCoroutine(showSubmitButton(true));

        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFixingAnimation1", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFixingAnimation1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            if (CommonScript.Languagesstr == "Hindi")
            {
                waitAnimationTime = waitAnimationTime - 16f;
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFixingAnimation1", false);

            //mono.StartCoroutine(showHandIconButtons(true));
            //mono.StartCoroutine(showHandDownIconButtons(true));

            //handIconButton.onClick.RemoveAllListeners();
            //handIconButton.onClick.AddListener(pressedHandIcon);

            //handDownIconButton.onClick.RemoveAllListeners();
            //handDownIconButton.onClick.AddListener(pressedHandDownIcon);

            //submitButton.onClick.RemoveAllListeners();
            //submitButton.onClick.AddListener(pressedSubmit);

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
                if (handIconButton.transform.parent.transform.localScale.x != 1)
                {
                    float startScale = handIconButton.transform.parent.transform.localScale.x;
                    float endScale = 1.2f;
                    float duration = 0.2f;
                    float t = 0.0f;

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
                }
            }
            else
            {
                if (handIconButton.transform.parent.transform.localScale.x != 0)
                {
                    float startScale = handIconButton.transform.parent.transform.localScale.x;
                    float endScale = 1.2f;
                    float duration = 0.1f;
                    float t = 0.0f;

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
                }
            }

        }

        IEnumerator showHandDownIconButtons(bool show)
        {

            if (show)
            {
                if (handDownIconButton.transform.parent.transform.localScale.x != 1)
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
                }
            }
            else
            {
                if (handDownIconButton.transform.parent.transform.localScale.x != 0)
                {
                    float startScale = handDownIconButton.transform.parent.transform.localScale.x;
                    float endScale = 1.2f;
                    float duration = 0.1f;
                    float t = 0.0f;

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
                }
            }

        }

        IEnumerator showSubmitButton(bool show)
        {
            if (show)
            {
                submitButton.interactable = true;
                if (submitButton.transform.parent.transform.localScale.x != 1)
                {
                    float startScale = submitButton.transform.parent.transform.localScale.x;
                    float endScale = 1.2f;
                    float duration = 0.2f;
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
                    duration = 0.1f;
                    t = 0.0f;

                    while (t < duration)
                    {
                        t += Time.deltaTime;
                        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                        submitButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                        yield return null;
                    }
                }
            }
            else
            {
                if (submitButton.transform.parent.transform.localScale.x != 0)
                {
                    float startScale = submitButton.transform.parent.transform.localScale.x;
                    float endScale = 1.2f;
                    float duration = 0.1f;
                    float t = 0.0f;

                    while (t < duration)
                    {
                        t += Time.deltaTime;
                        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                        submitButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                        yield return null;
                    }

                    startScale = submitButton.transform.parent.transform.localScale.x;
                    endScale = 0f;
                    duration = 0.2f;
                    t = 0.0f;

                    while (t < duration)
                    {
                        t += Time.deltaTime;
                        float scale = Mathf.Lerp(startScale, endScale, t / duration);
                        submitButton.transform.parent.transform.localScale = new Vector3(scale, scale, scale);
                        yield return null;
                    }
                }
            }

        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {


        }

        public void Exit()
        {
            mono.StartCoroutine(removeHandIcons());

            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_BladeBendFix");
            player.playerStateMachine.Initialize(player.playerStateMachine.bladeBendFixAnimation1);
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

            Debug.Log("Pressed hand icon!");

            GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();

            if (pressCountHandIcon == 0 || attemptNumber > 0)
            {
                mono.StartCoroutine(showSubmitButton(true));
            }

            mono.StartCoroutine(bladeBendingProcess());



        }

        private void pressedHandDownIcon()
        {

            Debug.Log("Pressed hand icon!");

            GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();

            if (pressCountHandIcon == 8 || attemptNumber > 0)
            {
                mono.StartCoroutine(showSubmitButton(true));
            }

            mono.StartCoroutine(bladeDownBendingProcess());

        }

        IEnumerator bladeBendingProcess()
        {
            handIconButton.interactable = false;
            handDownIconButton.interactable = false;
            submitButton.interactable = false;

            if (pressCountHandIcon == 8)
            {
                mono.StartCoroutine(ExcessBendVO());
            }

            if (pressCountHandIcon < 8)
            {
                GameObject.FindFirstObjectByType<AnimationEvents>().FanBladeCreakSound();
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
                    blade3MeasurementStaticText.text = "Blade 3 =      cm";
                }
                else
                {
                    blade3MeasurementStaticText.text = "Blade 3 =          cm";
                }
                if (pressCountHandIcon == 4)
                {
                    //blade3MeasurementText.color = Color.black;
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

            }

            handIconButton.interactable = true;
            handDownIconButton.interactable = true;
            submitButton.interactable = true;



        }

        IEnumerator bladeDownBendingProcess()
        {
            handIconButton.interactable = false;
            handDownIconButton.interactable = false;
            submitButton.interactable = false;

            if (pressCountHandIcon == 0)
            {
                mono.StartCoroutine(ExcessBendVO());
            }

            if (pressCountHandIcon > 0)
            {
                GameObject.FindFirstObjectByType<AnimationEvents>().FanBladeCreakSound();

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
                    blade3MeasurementStaticText.text = "Blade 3 =      cm";
                }
                else
                {
                    blade3MeasurementStaticText.text = "Blade 3 =          cm";
                }
                if (pressCountHandIcon == 4)
                {
                    //blade3MeasurementText.color = Color.black;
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

            }

            handIconButton.interactable = true;
            handDownIconButton.interactable = true;
            submitButton.interactable = true;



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
                    if (c.name == "Line20_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Once this is done, we will verify the alignment by measuring the distance of this blade from the ceiling.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Once this is done, we will verify the alignment by measuring the distance of this blade from the ceiling.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("एक बार यह हो जाने के बाद, हम इस ब्लेड की सीलिंग से दूरी मापकर एलाइनमेंट की पुष्टि करेंगे।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Once this is done, we will verify the alignment by measuring the distance of this blade from the ceiling.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Once this is done, we will verify the alignment by measuring the distance of this blade from the ceiling.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            yield return new WaitForSeconds(3f);

            yield return null;
        }

        IEnumerator CorrectAnimation()
        {

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFixingAnimation2", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFixingAnimation2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFixingAnimation2", false);

            yield return null;
            pressCountHandIcon = 0;

            Exit();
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
                        if (c.name == "Line19_Interaction_Hint_b_Obj2_Storyboard")
                        {
                            audioClip = c;
                        }
                    }
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    subtitles.showSubtitle("You had to keep the distance of the blade from the ceiling 20 cm but you under aligned it. Try again!", waitTime);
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
                    subtitles.showSubtitle("आपको ब्लेड और सीलिंग के बीच की दूरी 20 सेंटीमीटर रखनी थी, लेकिन आपने कम एलाइनमेंट किया है। फिर से प्रयास करें!", waitTime);
                    yield return new WaitForSeconds(waitTime);
                }
                else if (CommonScript.Languagesstr == "Telugu")
                {
                    audioClip = null;
                    waitTime = 0f;
                    foreach (AudioClip c in player.TeluguVoiceOverClips)
                    {
                        if (c.name == "You had to keep the distance of the blade from the ceiling 20 cm but you over alignedunder aligned it. Try again!")
                        {
                            audioClip = c;
                        }
                    }
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    subtitles.showSubtitle("You had to keep the distance of the blade from the ceiling 20 cm but you under aligned it. Try again!", waitTime);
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
                        if (c.name == "Line19_Interaction_Hint_a_Obj2_Storyboard")
                        {
                            audioClip = c;
                        }
                    }
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    subtitles.showSubtitle("You had to keep the distance of the blade from the ceiling 20 cm but you over aligned it. Try again!", waitTime);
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
                    subtitles.showSubtitle("आपको ब्लेड और सीलिंग के बीच की दूरी 20 सेंटीमीटर रखनी थी, लेकिन आपने ज़्यादा एलाइनमेंट कर दिया है। कृपया दोबारा प्रयास करें!", waitTime);
                    yield return new WaitForSeconds(waitTime);
                }
                else if (CommonScript.Languagesstr == "Telugu")
                {
                    audioClip = null;
                    waitTime = 0f;
                    foreach (AudioClip c in player.TeluguVoiceOverClips)
                    {
                        if (c.name == "You had to keep the distance of the blade from the ceiling 20 cm but you over aligned or under aligned it. Try again!")
                        {
                            audioClip = c;
                        }
                    }
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    subtitles.showSubtitle("You had to keep the distance of the blade from the ceiling 20 cm but you over aligned or under aligned it. Try again!", waitTime);
                    yield return new WaitForSeconds(waitTime);
                }
            }

            //Reset();
            mono.StartCoroutine(showHandIconButtons(true));
            mono.StartCoroutine(showHandDownIconButtons(true));
            mono.StartCoroutine(showSubmitButton(true));
            yield return null;
        }

        IEnumerator HintAnimation()
        {

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFixingHintAnimation", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFixingHintAnimation")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFixingHintAnimation", false);


            yield return null;
            //pressCountHandIcon = 0;

            yield return null;



        }

        public void Reset()
        {
            pressCountHandIcon = 0;
            BentBladeObject.SetActive(true);
            blade3MeasurementText.color = Color.red;
            FixedBlade.SetActive(false);
            BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, -16f);
            blade3MeasurementText.text = "22";
            mono.StartCoroutine(showHandIconButtons(true));
            mono.StartCoroutine(showHandDownIconButtons(true));
        }

        IEnumerator ExcessBendVO()
        {
            mono.StartCoroutine(showHandDownIconButtons(false));
            mono.StartCoroutine(showHandIconButtons(false));
            mono.StartCoroutine(showSubmitButton(false));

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
                subtitles.showSubtitle("The blade is excessively aligned, which may cause it to break. Adjust its alignment to match the distance of the other blades.", waitTime);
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
                subtitles.showSubtitle("ब्लेड का एलाइनमेंट ज़रूरत से ज़्यादा कर दिया गया है, जिससे उसके टूटने का खतरा हो सकता है। इसका एलाइनमेंट ठीक करें और इसे बाकी ब्लेड्स की दूरी के अनुसार समायोजित करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "The blade is excessively aligned, which may cause it to break. Adjust its alignment to match the distance of the other blades.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("The blade is excessively aligned, which may cause it to break. Adjust its alignment to match the distance of the other blades.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            mono.StartCoroutine(showHandDownIconButtons(true));
            mono.StartCoroutine(showHandIconButtons(true));
            mono.StartCoroutine(showSubmitButton(true));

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
            //subtitles.showSubtitle("That�s not correct! We will click the hand icon 4 times to make the alignment right!", waitTime);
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
                subtitles.showSubtitle("That's not correct! We will adjust the blade to ensure it is positioned 20 cm from the ceiling, matching the distance of the other blades.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "That's not correct! We will adjust the blade to ensure it is positioned 20 cm from the ceiling, matching the distance of the other blades.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("यह सही नहीं है! हम ब्लेड को समायोजित करेंगे ताकि यह सीलिंग से 20 सेंटीमीटर की दूरी पर हो, जो कि बाकी ब्लेड्स की दूरी के बराबर है।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "That’s not correct! We will adjust the blade to ensure it is positioned 20 cm from the ceiling, matching the distance of the other blades.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("That's not correct! We will adjust the blade to ensure it is positioned 20 cm from the ceiling, matching the distance of the other blades.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }


            audioClip = null;
            waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line20_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Once this is done, we will verify the alignment by measuring the distance of this blade from the ceiling.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Once this is done, we will verify the alignment by measuring the distance of this blade from the ceiling.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("एक बार यह हो जाने के बाद, हम इस ब्लेड की सीलिंग से दूरी मापकर एलाइनमेंट की पुष्टि करेंगे।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Once this is done, we will verify the alignment by measuring the distance of this blade from the ceiling.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Once this is done, we will verify the alignment by measuring the distance of this blade from the ceiling.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            yield return new WaitForSeconds(3f);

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
            float numberOfClicks = MathF.Abs(bladeMeasurementDifference / 0.5f);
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

            for (int i = 0; i < numberOfClicks; i++)
            {
                if (bladeMeasurementDifference > 0)
                {
                    float startScale = handIconButton.transform.parent.transform.localScale.x;
                    float endScale = 0.8f;
                    float duration = 0.2f;
                    float t = 0.0f;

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
                    animationEvents.reduceMeasurement();
                }
                else
                {
                    float startScale = handDownIconButton.transform.parent.transform.localScale.x;
                    float endScale = 0.8f;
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
                    animationEvents.increaseMeasurement();
                }

                yield return new WaitForSeconds(promptVoiceOverTime / numberOfClicks);

            }

            animationEvents.enableFixedBlade();
            mono.StartCoroutine(showHandDownIconButtons(false));
            mono.StartCoroutine(showHandIconButtons(false));
            yield return new WaitForSeconds(0.5f);

            waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFixingAnimation2", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFixingAnimation2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFixingAnimation2", false);


            yield return null;
            pressCountHandIcon = 0;


            Exit();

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
