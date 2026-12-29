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
    public class Obj2_Level1_TransitionTo_Level2 : IState
    {
        public static bool isLevel1TransitionToLevel2 = false;

        private Obj2_Level1_PlayerController player;
        public GameObject Intro_UIScreen;
        public GameObject NextLvlScreen;
        public GameObject NextLvlButton_UI;
        public GameObject pleaseWaitPanel;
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

        // pass in any parameters you need in the constructors
        public Obj2_Level1_TransitionTo_Level2(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_TransitionTo_Level2");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            FindCustom findCustom = new FindCustom();
            //Intro_UIScreen = findCustom.findFirstGameObjectFromActiveScene("");
            NextLvlScreen = findCustom.findFirstGameObjectFromActiveScene("LevelCompleteCanvas");
            NextLvlButton_UI = findCustom.findFirstGameObjectFromActiveScene("NextLevel_BtnClick");
            pleaseWaitPanel = findCustom.findFirstGameObjectFromActiveScene("PleaseWait_BtnClick");

            NextLvlButton_UI.GetComponent<Button>().onClick.RemoveAllListeners();

            mono.StartCoroutine(stateProcess());
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
           Debug.Log("Android Controls Off!");
#endif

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

            //mono.StartCoroutine(playVOinSeries());
            //mono.StartCoroutine(PlayAnimations());

            NextLvlButton_UI.GetComponent<Button>().onClick.RemoveAllListeners();
            NextLvlButton_UI.GetComponent<Button>().onClick.AddListener(pressedOKButton);

            NextLvlScreen.SetActive(true);

            yield return null;

        }

        private IEnumerator playVOinSeries()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFixFormative_VO_Intro_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //subtitles.showSubtitle("Again ensure that the power supply is disconnected from the fan.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            

        }

        public IEnumerator PlayAnimations()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_CrackBladeFormativeBladeFixIntro", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackBladeFormativeBladeFixIntro")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackBladeFormativeBladeFixIntro", false);


            NextLvlButton_UI.GetComponent<Button>().onClick.RemoveAllListeners();
            NextLvlButton_UI.GetComponent<Button>().onClick.AddListener(pressedOKButton);

        }

        public void pressedOKButton()
        {
            NextLvlButton_UI.GetComponent<Button>().onClick.RemoveAllListeners();
            Exit();
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_TransitionTo_Level2");

            isLevel1TransitionToLevel2 = true;
            LoadLevel2();
            //player.playerStateMachine.Initialize(player.playerStateMachine.crackFix_Question);

        }
        
        public void LoadLevel2()
        {
            NextLvlButton_UI.SetActive(false);
            pleaseWaitPanel.SetActive(true);

            // Load Level 2 logic here
            Debug.Log("Loading Level 2...");
            UnityEngine.SceneManagement.SceneManager.LoadScene("Obj2_Level_2");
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
