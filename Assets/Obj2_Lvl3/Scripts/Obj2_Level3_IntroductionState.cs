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


namespace DesignPatterns.State
{
    // IState is an interface from the State Design Pattern. This class defines the state for the introduction of Level 3.
    public class Obj2_Level3_IntroductionState : IState
    {
        private Obj2_Level3_PlayerController player;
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
        public Obj2_Level3_IntroductionState(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {


            FindCustom findCustom = new FindCustom();

            // Sets the quality level of the game. The value is taken from a dropdown UI element.
            QualitySettings.SetQualityLevel(findCustom.findFirstGameObjectFromActiveScene("GameQualitySelectionDropdown").GetComponent<TMP_Dropdown>().value, true);

            //findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan").SetActive(true);

            // Finds and assigns the main camera.
            fpsCamera = findCustom.findFirstGameObjectFromActiveScene("FPS Camera").gameObject.GetComponent<Camera>();
            skipButton = findCustom.findFirstGameObjectFromActiveScene("SkipButton").GetComponent<Button>();
            skipButton.gameObject.SetActive(false);
            skipButton.onClick.RemoveAllListeners();
            skipButton.onClick.AddListener(() => { OnVideoEnded(videoPlayer); });
            FindCustom.Get("LoadingBG").SetActive(true);
            IntroVideo = FindCustom.Get("IntroVideo");
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level3_IntroductionState");
            // Finds various objects in the scene.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            //mono.StartCoroutine(GetIntroData());

            if (Obj2_Level2_PlayerController.Traversal_step1_missed || Obj2_Level2_PlayerController.Traversal_step5_missed)
            {
                //player.playerStateMachine.Initialize(player.playerStateMachine.introPreviewAnimation_V2);
                UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include).StartCoroutine(traversalSetup());
                return;
            }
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


        // Coroutine to handle the screen change after the intro video.
        IEnumerator changeScreen()
        {

            yield return new WaitForSeconds(1f);

            // Activates the main house and deactivates the loading background and video.
            //FindCustom.Get("House_01").SetActive(true);
            FindCustom.Get("LoadingBG").SetActive(false);
            IntroVideo.SetActive(false);

            //Intro_Transations.GetComponent<PlayableDirector>();
            //float waitTime = Convert.ToSingle(Intro_Transations.GetComponent<PlayableDirector>().duration);
            //Intro_Transations.GetComponent<PlayableDirector>().Play();
            //yield return new WaitForSeconds(waitTime);
            //Intro_Transations.SetActive(false);
            // Disables the intro button and activates the UI screen.
            Intro_BtnClick.GetComponent<Button>().interactable = false;
            //VideoDummyImg.SetActive(false);
            Intro_UIScreen.SetActive(true);
            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            //var items = (from a in player.getAudioandTextDatas
            //             where a.text_key == "Line3_Obj2_Storyboard"
            //             select a).ToList();
            //if (items.Count > 0)
            //{
            //    audioClip = items[0].audiofile;
            //    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //    originalText = items[0].text_value;
            //    delayBetweenCharacters = waitTime / originalText.Length;
            //    Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().font = CommonScript.currentFont;
            //    Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "";
            //    //mono.StartCoroutine(RevealText(Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>(), waitTime, items[0].text_value));
            //    mono.StartCoroutine(FadeCharacters(0f, 1f));
            //}

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            audioClip = null;
            waitTime = 0f;
            // Checks the language and plays the corresponding audio clip and text.
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line3_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("In this module, we will understand how to fix some of those issues with the external faults.", waitTime);
                mono.StartCoroutine(RevealText(Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>(), waitTime, "In this module, we will understand how to fix some of those issues with the external faults."));
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "In this module, we will understand how to fix some of those issues with the external faults.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

            yield return null;

            //Intro_UIScreen.transform.GetChild(0).GetComponent<TMP_Text>().text = TemplateData.IntroproblemstatementTxt;
            //yield return new WaitForSeconds(waitTime);
            //Intro_BtnClick.GetComponent<Button>().interactable = true;
        }
        // Coroutine to fade in characters one by one.
        IEnumerator FadeCharacters(float startAlpha, float endAlpha)
        {
            for (int i = 0; i < originalText.Length; i++)
            {
                string visibleText = originalText.Substring(0, i + 1);
                string invisibleText = "<color=#00000000>" + originalText.Substring(i + 1) + "</color>"; // Make remaining characters transparent
                Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = visibleText + invisibleText;

                // Gradually change the alpha of the current character
                Color color = Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color;
                color.a = Mathf.Lerp(startAlpha, endAlpha, (float)i / originalText.Length);
                Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().color = color;

                yield return new WaitForSecondsRealtime(delayBetweenCharacters);
            }
            // Enables the button and plays a sound effect.
            Intro_BtnClick.GetComponent<Button>().interactable = true;
            audioLibrary_S3.playSoundEffectAudioClip("bubblesound");
            // Starts the button zoom animation.
            mono.StartCoroutine(ZoomInout());
        }

        // Coroutine to reveal text word by word.
        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            text.text = "";

            // Splits the text into words and calculates the time to reveal each word.
            String[] originalString = originalText.Split(" ");
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            var numCharsRevealed = 0;
            while (numCharsRevealed < originalString.Length)
            {
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                ++numCharsRevealed;
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }
            // After revealing all text, enables the button and plays a sound effect.
            Intro_BtnClick.GetComponent<Button>().interactable = true;
            audioLibrary_S3.playSoundEffectAudioClip("bubblesound");
            // Starts the button zoom animation.
            mono.StartCoroutine(ZoomInout());

        }
        // Coroutine to zoom in and out the "Lets Start" button.
        IEnumerator ZoomInout()
        {
            float elapsedTime = 0f;
            Vector3 initialScale = new Vector3(1f, 1f, 1f);
            Vector3 zoomedInScale = new Vector3(1.2f, 1.2f, 1.2f);
            Vector3 zoomedOutScale = new Vector3(1f, 1f, 1f);
            float zoomDuration = 0.5f;

            // Zooms in the button.
            while (elapsedTime < zoomDuration)
            {
                Intro_BtnClick.transform.localScale = Vector3.Lerp(initialScale, zoomedInScale, elapsedTime / zoomDuration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            Intro_BtnClick.transform.localScale = zoomedInScale; // Ensure it reaches the exact zoomed-in scale

            elapsedTime = 0f;
            initialScale = zoomedInScale;

            // Zooms out the button.
            while (elapsedTime < zoomDuration)
            {
                Intro_BtnClick.transform.localScale = Vector3.Lerp(initialScale, zoomedOutScale, elapsedTime / zoomDuration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            Intro_BtnClick.transform.localScale = zoomedOutScale;
        }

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
            Debug.Log("Exiting Obj2_Level3_IntroductionState");

            // Initializes the next state in the state machine (MCQ_1).
            //player.playerStateMachine.Initialize(player.playerStateMachine.MCQ_1);
            player.playerStateMachine.Initialize(player.SetupNextQuestionState());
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
            if (CommonScript.Languagesstr == "english")
            {
                IntroVideo.GetComponent<VideoPlayer>().clip = GameObject.FindFirstObjectByType(typeof(LocalVideoList)).GetComponent<LocalVideoList>().moduleIntroClip;
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                IntroVideo.GetComponent<VideoPlayer>().clip = GameObject.FindFirstObjectByType(typeof(LocalVideoList)).GetComponent<LocalVideoList>().ScenarioIntroClipHindi;
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                IntroVideo.GetComponent<VideoPlayer>().clip = GameObject.FindFirstObjectByType(typeof(LocalVideoList)).GetComponent<LocalVideoList>().ScenarioIntroClipTelugu;
            }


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
                skipButton.gameObject.SetActive(true);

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

        IEnumerator traversalSetup()
        {
            //this.videoPlayer.loopPointReached -= OnVideoEnded;
            mono.StopAllCoroutines();

            FindCustom.Get("LoadingBG").SetActive(false);
            IntroVideo.SetActive(false);

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            subtitles.showSubtitle("", 0.1f);
            skipButton.gameObject.SetActive(false);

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



            FindCustom findCustom = new FindCustom();
            // Activates the transition image.
            //findCustom.findFirstGameObjectFromActiveScene("TransitionImage").SetActive(true);


            //yield return new WaitForSeconds(0.6f);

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

        // Coroutine to download introduction data from a web API.
        public IEnumerator GetIntroData()
        {
            FindCustom findCustom = new FindCustom();
            // Activates the video loading canvas.
            findCustom.findFirstGameObjectFromActiveScene("VideoLoadingCanvas").SetActive(true);


            var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
            // Creates a web request to get data from the specified URL.
            UnityWebRequest www = UnityWebRequest.Get("https://api.arithmate.com/xperial-level-one-template-data");
            www.SetRequestHeader("Content-Type", "application/json");

            www.certificateHandler = cert;
            yield return www.SendWebRequest();

            cert?.Dispose();

            // Checks for request errors.
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.Log(www.error);
            }
            else
            {
                Debug.Log(www.downloadHandler.text);
                // Parses the JSON data.
                Level1TemplateDataUpload userData = JsonUtility.FromJson<Level1TemplateDataUpload>(www.downloadHandler.text);
                if (userData.success)
                {
                    if (userData.success)
                    {
                        // Iterates through the data to find the relevant information.
                        for (int i = 0; i < userData.data.Count; i++)
                        {
                            if (userData.data[i].objective_id == "check" && userData.data[i].language == CommonScript.Languagesstr)
                            {
                                if (userData.data[i].video.Count > 0)
                                {
                                    GetLevelTemplateDataScript.IntrovideoclipPath = userData.data[i].video[0].link;
                                }

                                GetLevelTemplateDataScript.IntroColliderName = userData.data[i].colider;
                                GetLevelTemplateDataScript.StateName = userData.data[i].state;
                                for (int j = 0; j < userData.data[i].data.Count; j++)
                                {
                                    player.getAudioandTextDatas.Add(new GetAudioandTextData { text_key = userData.data[i].data[j].text_key, text_value = userData.data[i].data[j].text_value, mp3_key = userData.data[i].data[j].mp3_key });
                                    // Starts coroutine to download audio files.
                                    mono.StartCoroutine(DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].mp3_key));


                                    //if (userData.data[i].data[j].text_key == "introproblemtxt")
                                    //{
                                    //    GetLevelTemplateDataScript.IntroproblemstatementTxt = userData.data[i].data[j].text_value;
                                    //    //AudioClip receipt = task.Result;
                                    //    mono.StartCoroutine(DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key));
                                    //    //var task = DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key);
                                    //    //yield return new WaitUntil(() => !task.MoveNext());
                                    //}
                                    //else if (userData.data[i].data[j].text_key == "enterhousetxt")
                                    //{
                                    //    GetLevelTemplateDataScript.EnterHouseTxt = userData.data[i].data[j].text_value;
                                    //    mono.StartCoroutine(DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key));
                                    //    //var task = DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key);
                                    //    //yield return new WaitUntil(() => !task.MoveNext());
                                    //}
                                }
                            }

                        }
                    }
                }
            }
        }

        //IEnumerator DownloadAudio(string url, string text_key)
        //{
        //    var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
        //    // Send a web request to get the audio file
        //    using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.MPEG)) // Choose the correct AudioType (MPEG, WAV, etc.)
        //    {
        //        www.SetRequestHeader("Content-Type", "application/json");
        //        www.certificateHandler = cert;
        //        yield return www.SendWebRequest();
        //        // Handle any errors
        //        if (www.result != UnityWebRequest.Result.Success)
        //        {
        //            Debug.LogError("Audio download failed: " + www.error);
        //        }
        //        else
        //        {
        //            // Retrieve the downloaded audio clip
        //            AudioClip downloadedClip = DownloadHandlerAudioClip.GetContent(www);
        //            if (downloadedClip != null)
        //            {
        //                if (text_key == "introproblemtxt")
        //                {
        //                    GetLevelTemplateDataScript.IntroproblemstatementVO = downloadedClip;
        //                }
        //                else if (text_key == "enterhousetxt")
        //                {
        //                    GetLevelTemplateDataScript.EnterHouseVO = downloadedClip;
        //                }
        //            }
        //        }
        //    }
        //}

        IEnumerator DownloadAudio(string url, string mp3_key)
        {

            // This is a custom certificate handler that accepts all certificates.
            var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
            // Send a web request to get the audio file
            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.WAV)) // Choose the correct AudioType (MPEG, WAV, etc.)
            {
                // Set the request header for content type.
                www.SetRequestHeader("Content-Type", "application/json");
                // Assign the custom certificate handler to the web request.
                www.certificateHandler = cert;
                // Send the web request and wait for it to complete.
                yield return www.SendWebRequest();

                // Handle any errors
                if (www.result != UnityWebRequest.Result.Success)
                {
                    // Log an error if the audio download fails.
                    Debug.LogError("Audio download failed: " + www.error);
                }
                else
                {
                    // Retrieve the downloaded audio clip
                    AudioClip downloadedClip = DownloadHandlerAudioClip.GetContent(www);
                    if (downloadedClip != null)
                    {
                        // Find the corresponding item in the list of audio and text data based on mp3_key.
                        var items = (from a in player.getAudioandTextDatas
                                     where a.mp3_key == mp3_key
                                     select a).ToList();
                        if (items.Count() > 0)
                        {
                            // Assign the downloaded audio clip to the found item's audiofile property.
                            items[0].audiofile = downloadedClip;
                        }
                        // The following commented code seems to be an old way of assigning audio clips.
                        //if (text_key == "introproblemtxt")
                        //{
                        //    GetLevelTemplateDataScript.IntroproblemstatementVO = downloadedClip;
                        //}
                        //else if (text_key == "enterhousetxt")
                        //{
                        //    GetLevelTemplateDataScript.EnterHouseVO = downloadedClip;
                        //}
                    }
                }
            }
            // Check if all audio files have been downloaded.
            var items1 = (from a in player.getAudioandTextDatas
                          where a.audiofile != null
                          select a).ToList();
            if (items1.Count == player.getAudioandTextDatas.Count)
            {
                // If all files are downloaded, start the IntroductionState_Start coroutine.
                mono.StartCoroutine(IntroductionState_Start());
            }
        }





    }
}