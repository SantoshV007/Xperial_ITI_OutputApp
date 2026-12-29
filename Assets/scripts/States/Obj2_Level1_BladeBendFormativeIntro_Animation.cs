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
using IndianFontCorrector.ConvertLanguage;
using DG.Tweening;
using UnityEngine.SceneManagement;


namespace DesignPatterns.State
{
    public class Obj2_Level1_BladeBendFormativeIntro_Animation : IState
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

        public Button formativeIntroOkButton;
        public Button formativeIntroRetryButton;
        public GameObject questionPanel;

        // pass in any parameters you need in the constructors
        public Obj2_Level1_BladeBendFormativeIntro_Animation(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            FindCustom findCustom = new FindCustom();

            formativeIntroOkButton = findCustom.findFirstGameObjectFromActiveScene("FormativeIntro_BtnClick").GetComponent<Button>();
            formativeIntroRetryButton = findCustom.findFirstGameObjectFromActiveScene("FormativeIntro_RevisitBtnClick").GetComponent<Button>();
            questionPanel = findCustom.findFirstGameObjectFromActiveScene("QuestionPanel");

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_BladeBendFormativeIntro_Animation");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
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
            if (CommonScript.Languagesstr == "english")
            {
                questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "Choose the right material and proceed to fix the bent blade. Make sure to disconnect the power supply first from the circuit breaker.";
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                ConvertLang.SetLanguage(Language.Hindi);
                string text = ConvertLang.Convert("सही सामग्री चुनें और मुड़ी हुई ब्लेड को ठीक करने के लिए आगे बढ़ें। सबसे पहले सुनिश्चित करें कि बिजली की आपूर्ति सर्किट ब्रेकर से बंद कर दी गई हो।");
                questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = text;
            }

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {

                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Level1_LS_ExitVO")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("To test if the fan is working fine, we will connect the power supply to the fan again.", waitTime);
                yield return new WaitForSeconds(waitTime - 0.5f);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                //questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "सही सामग्री चुनें और मुड़ी हुई ब्लेड को ठीक करने के लिए आगे बढ़ें। सबसे पहले सुनिश्चित करें कि बिजली की आपूर्ति सर्किट ब्रेकर से डिस्कनेक्ट हो गई हो।";

                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Now that you have learnt how to fix bent blades let us try fixing the blade on our own.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = 14.6f;
                audioLibrary_S3.playS3AudioClips(audioClip);
                yield return new WaitForSeconds(waitTime - 0.5f);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                //questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "सही सामग्री चुनें और मुड़ी हुई ब्लेड को ठीक करने के लिए आगे बढ़ें। सबसे पहले सुनिश्चित करें कि बिजली की आपूर्ति सर्किट ब्रेकर से डिस्कनेक्ट हो गई हो।";

                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Now that you have gone through the learning module")
                    {
                        audioClip = c;
                    }
                }
                audioLibrary_S3.playS3AudioClips(audioClip);
                yield return new WaitForSeconds(waitTime);


                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Bent Blade Repair")
                    {
                        audioClip = c;
                    }
                }
                audioLibrary_S3.playS3AudioClips(audioClip);
                yield return new WaitForSeconds(waitTime);


                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Lets apply it in real-life scenarios. You can revisit the learning session or proceed to the next level.")
                    {
                        audioClip = c;
                    }
                }
                audioLibrary_S3.playS3AudioClips(audioClip);
                yield return new WaitForSeconds(waitTime);
            }

            formativeIntroRetryButton.gameObject.SetActive(false);
            formativeIntroRetryButton.transform.DOScale(Vector3.zero, 0.0005f);
            yield return new WaitForSeconds(0.001f);
            formativeIntroRetryButton.gameObject.SetActive(true);
            formativeIntroRetryButton.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.InOutBounce);


        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            if (CommonScript.Languagesstr == "english")
            {
                animator.SetBool("Obj2_Level1_BladeBendFormativeIntro_Animation", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_BladeBendFormativeIntro_Animation")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_BladeBendFormativeIntro_Animation", false);

            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                animator.SetBool("Obj2_Level1_BentBladeFormativeIntro_Hindi", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_BentBladeFormativeIntro_Hindi")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_BentBladeFormativeIntro_Hindi", false);


            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                animator.SetBool("Obj2_Level1_BladeBendFormativeIntro_Animation", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_BladeBendFormativeIntro_Animation")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_BladeBendFormativeIntro_Animation", false);

            }

            formativeIntroOkButton.onClick.RemoveAllListeners();
            formativeIntroOkButton.onClick.AddListener(Exit);

            formativeIntroRetryButton.onClick.RemoveAllListeners();
            formativeIntroRetryButton.onClick.AddListener(retryLevel);



            enableQuestionPanel();

        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {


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
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_BladeBendFormativeIntro_Animation");
            //player.playerStateMachine.Initialize(player.playerStateMachine.bladeBendFixFormativeBreakerOff);
            loadNextLevel();
        }

        private void loadNextLevel()
        {
            formativeIntroOkButton.onClick.RemoveAllListeners();
            formativeIntroRetryButton.onClick.RemoveAllListeners();
            formativeIntroOkButton.transform.DOScale(Vector3.zero, 0.25f);
            formativeIntroRetryButton.transform.DOScale(Vector3.zero, 0.25f);
            FindFirstGameObject("Login_Canvas")?.SetActive(true);
            Debug.Log("Loading Scenario Level...");
            SceneManager.LoadSceneAsync("Obj2_Level_3", LoadSceneMode.Single);
        }

        private void retryLevel()
        {
            Debug.Log("Exiting Obj2_Level1_BladeBendFormativeIntro_Animation");

            formativeIntroOkButton.onClick.RemoveAllListeners();
            formativeIntroRetryButton.onClick.RemoveAllListeners();
            formativeIntroOkButton.transform.DOScale(Vector3.zero, 0.25f);
            formativeIntroRetryButton.transform.DOScale(Vector3.zero, 0.25f);
            FindFirstGameObject("Login_Canvas")?.SetActive(true);
            Debug.Log("Loading LS Level...");
            SceneManager.LoadSceneAsync("Obj2_Level_1", LoadSceneMode.Single);
        }

        private GameObject FindFirstGameObject(string name)
        {
            // FindCustom findCustom = new FindCustom();
            // return findCustom.findFirstGameObjectFromActiveScene(name);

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
