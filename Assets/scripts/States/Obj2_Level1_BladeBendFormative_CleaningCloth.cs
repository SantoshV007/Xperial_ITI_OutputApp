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
    public class Obj2_Level1_BladeBendFormative_CleaningCloth : IState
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
        public TextMeshProUGUI blade3MeasurementText;
        public GameObject blade3MeasurementBG;
        public Button submitButton;
        public Button handIconButton;
        public int pressCountHandIcon;
        public int attemptNumber;

        // pass in any parameters you need in the constructors
        public Obj2_Level1_BladeBendFormative_CleaningCloth(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            FindCustom findCustom = new FindCustom();

            blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement").GetComponent<TextMeshProUGUI>();
            blade3MeasurementBG = findCustom.findFirstGameObjectFromActiveScene("Blade 3 MeasurementBG");
            submitButton = findCustom.findFirstGameObjectFromActiveScene("SubmitButton BladeBendFix").GetComponent<Button>();
            handIconButton = findCustom.findFirstGameObjectFromActiveScene("HandIconButton BladeBendFix").GetComponent<Button>();
            BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
            BentBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend");
            FixedBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02 BladeBendFixedCorrect");
            bendArrow = findCustom.findFirstGameObjectFromActiveScene("Arrow BladeBendFixed");

            handIconButton.onClick.RemoveAllListeners();

            submitButton.onClick.RemoveAllListeners();

            attemptNumber = 0;
            pressCountHandIcon = 0;

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_BladeBendFormative_CleaningCloth");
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
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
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


            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "Line19_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Use gentle hand pressure to bend the blade back into alignment. Avoid overcorrecting, as repeated adjustments may weaken the material.", waitTime);
            yield return new WaitForSeconds(2f);
            mono.StartCoroutine(showHandIconButtons(true));
            yield return new WaitForSeconds(waitTime - 2f);


            handIconButton.onClick.RemoveAllListeners();
            handIconButton.onClick.AddListener(pressedHandIcon);

            submitButton.onClick.RemoveAllListeners();
            submitButton.onClick.AddListener(pressedSubmit);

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

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFixingAnimation1", false);

           
            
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

        IEnumerator showSubmitButton(bool show)
        {
            if (show)
            {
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
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_BladeBendFormative_CleaningCloth");
            player.playerStateMachine.Initialize(player.playerStateMachine.bladeBendFixAnimation1);
        }
        

        private void pressedHandIcon()
        {
            Debug.Log("Pressed hand icon!");

            GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();

            if (pressCountHandIcon == 0)
            {
                mono.StartCoroutine(showSubmitButton(true));
            }

            mono.StartCoroutine(bladeBendingProcess());

        }

        IEnumerator bladeBendingProcess()
        {
            handIconButton.interactable = false;
            submitButton.interactable = false;

            if (pressCountHandIcon < 6)
            {
                pressCountHandIcon++;

                if (pressCountHandIcon != 4)
                {
                    BentBladeObject.SetActive(true);
                    FixedBlade.SetActive(false);                    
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

                blade3MeasurementText.text = (Convert.ToInt32(blade3MeasurementText.text) - 2).ToString();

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

            }

            handIconButton.interactable = true;
            submitButton.interactable = true;
        }

        private void pressedSubmit()
        {
            Debug.Log("Pressed Submit!");
            attemptNumber++;
            //pressCountHandIcon = 0;
            GameObject.FindFirstObjectByType<AnimationEvents>().ClickSound();
            mono.StartCoroutine(showSubmitButton(false));
            mono.StartCoroutine(showHandIconButtons(false));

            if(pressCountHandIcon == 4)///Correct
            {
                Correct();
            }
            else 
            {
                if(attemptNumber == 1)///Hint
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
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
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
            if(pressCountHandIcon < 4)
            {
                Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
                AudioClip audioClip = null;
                float waitTime = 0f;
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
            else
            {
                Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
                AudioClip audioClip = null;
                float waitTime = 0f;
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

            Reset();
            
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
            pressCountHandIcon = 0;

            yield return null;

            
            
        }

        public void Reset()
        {
            pressCountHandIcon = 0;
            BentBladeObject.SetActive(true);
            FixedBlade.SetActive(false);
            BentBlade.transform.localEulerAngles = new Vector3(BentBlade.transform.localEulerAngles.x, BentBlade.transform.localEulerAngles.y, -16f);
            blade3MeasurementText.text = "28";
            mono.StartCoroutine(showHandIconButtons(true));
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
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "Line19_Interaction_Prompt_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("That�s not correct! We will click the hand icon 4 times to make the alignment right!", waitTime);
            yield return new WaitForSeconds(waitTime);

            audioClip = null;
            waitTime = 0f;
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

            yield return null;
        }

        IEnumerator PromptAnimation()
        {
            //Obj2_Level1_BentBladeFixingPromptAnimation

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_BentBladeFixingPromptAnimation", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFixingPromptAnimation")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFixingPromptAnimation", false);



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
