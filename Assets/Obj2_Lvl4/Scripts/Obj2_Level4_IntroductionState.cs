using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;


namespace DesignPatterns.State
{
    // IState is an interface from the State Design Pattern. This class defines the state for the introduction of Level 3.
    public class Obj2_Level4_IntroductionState : IState
    {
        private Obj2_Level4_PlayerController player;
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
        private string originalText;
        public float delayBetweenCharacters = 0.1f;

        public Button skipButton;


        // pass in any parameters you need in the constructors
        public Obj2_Level4_IntroductionState(Obj2_Level4_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {


            FindCustom findCustom = new FindCustom();

            // Sets the quality level of the game. The value is taken from a dropdown UI element.
            //QualitySettings.SetQualityLevel(findCustom.findFirstGameObjectFromActiveScene("GameQualitySelectionDropdown").GetComponent<TMP_Dropdown>().value, true);

            //findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan").SetActive(true);

            // Finds and assigns the main camera.
            fpsCamera = findCustom.findFirstGameObjectFromActiveScene("FPS Camera").gameObject.GetComponent<Camera>();
            skipButton = findCustom.findFirstGameObjectFromActiveScene("SkipButton").GetComponent<Button>();
            skipButton.gameObject.SetActive(false);
            skipButton.onClick.RemoveAllListeners();
            skipButton.onClick.AddListener(() => { OnVideoEnded(videoPlayer); });
            FindCustom.Get("LoadingBG").SetActive(true);
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level4_IntroductionState");
            // Finds various objects in the scene.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level4_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            //mono.StartCoroutine(GetIntroData());

            // Starts the coroutine to begin the introduction sequence.
            mono.StartCoroutine(IntroductionState_Start());

        }
        //IEnumerator changeScreen()
        //{
        //    //Intro_Transations.GetComponent<PlayableDirector>();
        //    //float waitTime = Convert.ToSingle(Intro_Transations.GetComponent<PlayableDirector>().duration);
        //    //Intro_Transations.GetComponent<PlayableDirector>().Play();
        //    //yield return new WaitForSeconds(waitTime);
        //    //Intro_Transations.SetActive(false);
        //    Intro_BtnClick.GetComponent<Button>().interactable = false;
        //    //VideoDummyImg.SetActive(false);
        //    Intro_UIScreen.SetActive(true);
        //    AudioClip audioClip = null;
        //    float waitAnimationTime = 0f;
        //    float waitTime = 0f;
        //    foreach (AudioClip c in player.VoiceOverClips)
        //    {
        //        if (c.name == "Line3_Obj2_Storyboard")
        //        {
        //            audioClip = c;
        //        }
        //    }
        //    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
        //    mono.StartCoroutine(RevealText(Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>(), waitTime, "In this module, we will understand how to fix those issues with the external faults."));
        //    yield return null;
        //    //Intro_UIScreen.transform.GetChild(0).GetComponent<TMP_Text>().text = TemplateData.IntroproblemstatementTxt;
        //    //yield return new WaitForSeconds(waitTime);
        //    //Intro_BtnClick.GetComponent<Button>().interactable = true;
        //}




        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            //Actions related to this state to be done here
            RaycastHit hit;
            //if (fpsCamera!=null)
            //{
            // Casts a ray downwards from the camera to detect collisions.
            if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.TransformDirection(Vector3.down), out hit, 2.3f))
            {
                //Debug.Log(hit.collider.gameObject.name);
                // Checks if the collided object is named "Intro2_collision".
                if (hit.collider.gameObject.name == "Intro2_collision"/*GetLevelTemplateDataScript.IntroColliderName*/)
                {
                    //AudioClip audioClip = null;
                    //float waitAnimationTime = 0f;
                    //float waitTime = 0f;
                    //foreach (AudioClip c in player.VoiceOverClips)
                    //{
                    //    if (c.name == "Line4_Obj2_Storyboard")
                    //    {
                    //        audioClip = c;
                    //    }
                    //}
                    //waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    //hit.collider.gameObject.SetActive(false);
                    //Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
                    //subtitles.showSubtitle("Follow the directions to locate the fan.", waitTime);
                }

                // Checks if the collided object is named "FootPrint1".
                if (hit.collider.gameObject.name == "FootPrint1"/*GetLevelTemplateDataScript.IntroColliderName*/)
                {

                    // Deactivates the collider object.
                    hit.collider.gameObject.SetActive(false);
                    // Exits the current state.
                    Exit();

                }

            }


            //}

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level4_IntroductionState");

            FindCustom findCustom = new FindCustom();

            findCustom.findFirstGameObjectFromActiveScene("LoadingExitPanel").SetActive(true);

            SceneManager.LoadSceneAsync("Level_Selector");

            // Initializes the next state in the state machine (MCQ_1).
            //player.playerStateMachine.Initialize(player.playerStateMachine.MCQ_1);
            //player.playerStateMachine.Initialize(player.SetupNextQuestionState());
            //player.playerStateMachine.Initialize(player.playerStateMachine.introPreviewAnimation_V2);
            //player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level3_Scenario4_Phase1_V2);
            //player.playerStateMachine.Initialize(player.playerStateMachine.ScenarioDesign3_Phase1);

        }
        // Coroutine to set up and start the introduction sequence.
        IEnumerator IntroductionState_Start()
        {

            // Disables the play button on the pause screen.
            UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
            FindCustom.Get("LoadingBG").SetActive(true);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();


            //TransitionAnimation = FindFirstGameObject("TransitionAnimation");
            // Finds the necessary game objects for the introduction.
            Intro_UIScreen = FindCustom.Get("Intro_UIScreen");
            //Intro_Transations = FindFirstGameObject("Intro_Transations");
            IntroVideo = FindCustom.Get("IntroVideo");
            Intro_BtnClick = FindCustom.Get("Intro_BtnClick");
            //audioSource = FindFirstGameObject("Intro_AudioPlayer").GetComponent<AudioSource>();
            // Disables the player controller to prevent movement.
            simplePlayerController.enabled = false;

            // Sets up the "LetsStartBtn" method to be called when the intro button is clicked.
            Intro_BtnClick.GetComponent<Button>().onClick.RemoveAllListeners();
            Intro_BtnClick.GetComponent<Button>().onClick.AddListener(() => { LetsStartBtn(); });
            // Sets the video clip based on the selected language.

            IntroVideo.GetComponent<VideoPlayer>().clip = GameObject.FindFirstObjectByType(typeof(LocalVideoList)).GetComponent<LocalVideoList>().moduleIntroClip;



            // If a video clip is available, activate and prepare the video player.
            if (IntroVideo.GetComponent<VideoPlayer>().clip != null)//if (GetLevelTemplateDataScript.IntrovideoclipPath != "")
            {
                IntroVideo.SetActive(true);
                videoPlayer = IntroVideo.GetComponent<VideoPlayer>();
                //videoPlayer.url = GetLevelTemplateDataScript.IntrovideoclipPath;
                //videoPlayer.Prepare();
                videoPlayer.prepareCompleted += OnPrepareCompleted;
                videoPlayer.Play();
                // Starts the subtitle coroutine if the language is Hindi.
                if (CommonScript.Languagesstr == "Hindi")
                {
                    mono.StartCoroutine(videoSubtitle());
                }
                //skipButton.gameObject.SetActive(true);

                //FindCustom findCustom = new FindCustom();
                //findCustom.findFirstGameObjectFromActiveScene("VideoLoadingCanvas").SetActive(false);
                // Subscribes to the video's end event.
                videoPlayer.loopPointReached += OnVideoEnded;

            }
            else
            {
                // If no video clip, deactivates loading screen and video, and starts the screen change.
                FindCustom.Get("LoadingBG").SetActive(false);
                IntroVideo.SetActive(false);
                //mono.StartCoroutine(changeScreen());
            }
            //mono.StartCoroutine(changeScreen());
            yield return new WaitForSeconds(0);
        }

        // Coroutine for showing Hindi subtitles during the video.
        public IEnumerator videoSubtitle()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            subtitles.showSubtitle("स्वागत है। आपने पाठ और अभ्यास पूरे कर लिए हैं।", 6f);
            yield return new WaitForSeconds(6f);
            subtitles.showSubtitle("अब सीखी बातें असली जिंदगी में आजमाएं और सवालों के जवाब दें।", 6f);
            yield return new WaitForSeconds(6f);
        }

        // Callback for when the video is prepared.
        void OnPrepareCompleted(VideoPlayer vp)
        {
            Debug.Log("Preparation complete. You can now play the video.");
            videoPlayer.prepareCompleted -= OnPrepareCompleted;
            FindCustom findCustom = new FindCustom();
            // Deactivates the video loading canvas.
            findCustom.findFirstGameObjectFromActiveScene("VideoLoadingCanvas").SetActive(false);
            // Preparation is complete so allow interactions with the play button. 
            //videoPlayer.Play();
            //videoPlayer.loopPointReached += OnVideoEnded;
        }
        // Callback for when the video playback ends.
        public void OnVideoEnded(VideoPlayer vPlayer)
        {

            this.videoPlayer.loopPointReached -= OnVideoEnded;
            mono.StopAllCoroutines();
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            subtitles.showSubtitle("", 0.1f);
            skipButton.gameObject.SetActive(false);

            // Starts a coroutine to handle the end of the video sequence.
            mono.StartCoroutine(OnVideoEndedCoroutine(vPlayer));


            //mono.StartCoroutine(changeScreen());
        }

        // Coroutine for handling the transition after the video ends.
        public IEnumerator OnVideoEndedCoroutine(VideoPlayer vPlayer)
        {
            Animator animator = FindCustom.Get("Part_1").gameObject.GetComponent<Animator>();

            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            // Trigger the camera animation
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition_V2", true);

            // Find the length of the animation clip
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Lvl3_FanPreviewCameraPosition_V2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            // Wait for the animation to finish
            yield return new WaitForSeconds(waitAnimationTime);
            // Reset the animation boolean
            animator.SetBool("Obj2_Lvl3_FanPreviewCameraPosition_V2", false);


            this.videoPlayer.loopPointReached -= OnVideoEnded;

            FindCustom findCustom = new FindCustom();
            // Activates the transition image.
            findCustom.findFirstGameObjectFromActiveScene("TransitionImage").SetActive(true);


            yield return new WaitForSeconds(0.6f);

            // Activates the main house and deactivates loading elements.
            //FindCustom.Get("House_01").SetActive(true);
            FindCustom.Get("LoadingBG").SetActive(false);
            IntroVideo.SetActive(false);
            // Exits the current state and transitions to the next.
            Exit();

            yield return new WaitForSeconds(0.5f);

            // Deactivates the transition image.




            yield return new WaitForSeconds(0.5f);
            findCustom.findFirstGameObjectFromActiveScene("TransitionImage").SetActive(false);
            //mono.StartCoroutine(changeScreen());
        }

        // Handles the logic for when the "Lets Start" button is clicked.
        public void LetsStartBtn()
        {
            // Plays a button click sound effect.
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
            // Deactivates the intro UI screen and enables the player controller.
            Intro_UIScreen.gameObject.SetActive(false);
            simplePlayerController.enabled = true;

            // Starts the coroutine to play the "Lets Start" voice over.
            mono.StartCoroutine(playLetsStartVO());

            //TransitionAnimation.SetActive(false);
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Activates Android specific controls if on an Android platform.
            simplePlayerController.AndroidArrowObj.SetActive(true);
           Debug.Log("Android Controls On!");
#endif
        }

        // Coroutine to play the "Lets Start" voice over and show subtitles.
        IEnumerator playLetsStartVO()
        {

            yield return new WaitForSeconds(0.5f);

            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            //var items = (from a in player.getAudioandTextDatas
            //             where a.text_key == "Line4_Obj2_Storyboard"
            //             select a).ToList();
            //if (items.Count > 0)
            //{
            //    audioClip = items[0].audiofile;
            //    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //    //originalText = items[0].text_value;
            //    //delayBetweenCharacters = waitTime / originalText.Length;
            //    //Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().font = CommonScript.currentFont;
            //    //Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "";
            //    ////mono.StartCoroutine(RevealText(Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>(), waitTime, items[0].text_value));
            //    //mono.StartCoroutine(FadeCharacters(0f, 1f));


            //    Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            //    subtitles.showSubtitle(items[0].text_value, waitTime);


            //}
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();

            // Checks language and plays the corresponding audio and subtitles.
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line4_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Follow the directions to locate the fan.", waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {

                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Follow the directions to locate the fan.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("दिए गए निर्देशों का पालन करके पंखा ढूँढें।", waitTime);
                //yield return new WaitForSeconds(waitTime);
            }


        }






    }
}