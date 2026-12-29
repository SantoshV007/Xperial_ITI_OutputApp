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
    public class Obj2_Level2_IntroductionState : IState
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
        private string originalText;
        public float delayBetweenCharacters = 0.1f;
        public Button StartAssessmentButton;
        public Button SkipBtn;

        /// <summary>
        /// Constructor: Initializes the state with the player controller reference.
        /// </summary>
        public Obj2_Level2_IntroductionState(Obj2_Level2_PlayerController player)
        {
            this.player = player;
        }
        /// <summary>
        /// Called when entering this state. Sets up UI, event listeners, and starts the introduction sequence.
        /// </summary>
        public void Enter()
        {
            if (FindFirstGameObject("House_01") != null)
                FindFirstGameObject("House_01").SetActive(false);
            //QualitySettings.SetQualityLevel(2, false);

            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("House_Assets").SetActive(false);

            IntroVideo = FindFirstGameObject("IntroVideo");



            QualitySettings.SetQualityLevel(findCustom.findFirstGameObjectFromActiveScene("GameQualitySelectionDropdown").GetComponent<TMP_Dropdown>().value, true);

            findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan").SetActive(true);

            StartAssessmentButton = findCustom.findFirstGameObjectFromActiveScene("StartAssessmentButton").GetComponent<Button>();
            StartAssessmentButton.onClick.RemoveAllListeners();
            StartAssessmentButton.onClick.AddListener(StartAssessment);
            StartAssessmentButton.gameObject.SetActive(false);

            SkipBtn = findCustom.findFirstGameObjectFromActiveScene("SkipButton").GetComponent<Button>();
            SkipBtn.onClick.RemoveAllListeners();
            SkipBtn.onClick.AddListener(StartAssessment);
            SkipBtn.gameObject.SetActive(true);

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj3_Level2_IntroductionState");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level2_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            if (Obj2_Level2_PlayerController.Traversal_step1_missed || Obj2_Level2_PlayerController.Traversal_step5_missed)
            {
                StartAssessment();
                return;
            }
            mono.StartCoroutine(IntroductionState_Start());
            //mono.StartCoroutine(GetIntroData());
        }
        /// <summary>
        /// Handler for starting the assessment. Stops coroutines, hides UI, and transitions to the next screen.
        /// </summary>
        public void StartAssessment()
        {
            if (FindFirstGameObject("House_01") != null)
                FindFirstGameObject("House_01").SetActive(false);
            //FindFirstGameObject("LoadingBG").SetActive(false);
            //IntroVideo.SetActive(false);

            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("House_Assets").SetActive(true);

            mono.StopAllCoroutines();
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            subtitles.showSubtitle("", 0.1f);
            SkipBtn.gameObject.SetActive(false);

            if (CommonScript.Languagesstr == "Hindi")
            {
                findCustom = new FindCustom();
                findCustom.findFirstGameObjectFromActiveScene("Lvl2_Intro_Start").SetActive(false);
            }

            mono.StartCoroutine(changeScreen());
        }
        /// <summary>
        /// Coroutine to handle screen change after introduction or skip.
        /// </summary>
        IEnumerator changeScreen()
        {
            //yield return new WaitForSeconds(2f);
            IntroVideo.SetActive(false);
            FindFirstGameObject("LoadingBG").SetActive(false);
            Exit();
            //Intro_BtnClick.GetComponent<Button>().interactable = false;
            //Intro_UIScreen.SetActive(true);
            //AudioClip audioClip = null;
            //float waitAnimationTime = 0f;
            //float waitTime = 0f;

            //Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            //audioClip = null;
            //waitTime = 0f;
            //foreach (AudioClip c in player.VoiceOverClips)
            //{
            //    if (c.name == "Line3_Obj2_Storyboard")
            //    {
            //        audioClip = c;
            //    }
            //}
            //waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //mono.StartCoroutine(RevealText(Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>(), waitTime, "In this module, we will understand how to fix some of those issues with the external faults."));
            //yield return new WaitForSeconds(waitTime);

            //Intro_BtnClick.GetComponent<Button>().interactable = true;
            //audioLibrary_S3.playSoundEffectAudioClip("bubblesound");
            //mono.StartCoroutine(ZoomInout());

            yield return null;
        }
        /// <summary>
        /// Coroutine to fade in characters of the introduction text one by one.
        /// </summary>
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
            Intro_BtnClick.GetComponent<Button>().interactable = true;
            audioLibrary_S3.playSoundEffectAudioClip("bubblesound");
            mono.StartCoroutine(ZoomInout());
        }
        /// <summary>
        /// Coroutine to reveal text word by word over a set duration.
        /// </summary>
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
            Intro_BtnClick.GetComponent<Button>().interactable = true;
            audioLibrary_S3.playSoundEffectAudioClip("bubblesound");
            mono.StartCoroutine(ZoomInout());

        }
        /// <summary>
        /// Coroutine to animate the zoom in and out effect for the intro button.
        /// </summary>
        IEnumerator ZoomInout()
        {
            float elapsedTime = 0f;
            Vector3 initialScale = new Vector3(1f, 1f, 1f);
            Vector3 zoomedInScale = new Vector3(1.2f, 1.2f, 1.2f);
            Vector3 zoomedOutScale = new Vector3(1f, 1f, 1f);
            float zoomDuration = 0.5f;

            while (elapsedTime < zoomDuration)
            {
                Intro_BtnClick.transform.localScale = Vector3.Lerp(initialScale, zoomedInScale, elapsedTime / zoomDuration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            Intro_BtnClick.transform.localScale = zoomedInScale; // Ensure it reaches the exact zoomed-in scale

            elapsedTime = 0f;
            initialScale = zoomedInScale;

            while (elapsedTime < zoomDuration)
            {
                Intro_BtnClick.transform.localScale = Vector3.Lerp(initialScale, zoomedOutScale, elapsedTime / zoomDuration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            Intro_BtnClick.transform.localScale = zoomedOutScale;
        }
        /// <summary>
        /// Per-frame update logic. Handles any actions or transitions required in this state.
        /// </summary>
        public void Update()
        {
            //Actions related to this state to be done here
            //RaycastHit hit;
            //if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.TransformDirection(Vector3.down), out hit, 2.3f))
            //{
            //    if (hit.collider.gameObject.name == "FootPrint1"/*GetLevelTemplateDataScript.IntroColliderName*/)
            //    {
            //        hit.collider.gameObject.SetActive(false);
            //        Exit();

            //    }
            //}
        }
        /// <summary>
        /// Called when exiting this state. Cleans up and transitions to the next state.
        /// </summary>
        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj3_Level2_IntroductionState");

            player.playerStateMachine.Initialize(player.playerStateMachine.obj2_Level2_BladeBendFormativeFanSwitchBoard_Question);

        }

        /// <summary>
        /// Coroutine to start the introduction sequence, setup video and UI, and play intro.
        /// </summary>
        IEnumerator IntroductionState_Start()
        {

            UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
            FindFirstGameObject("LoadingBG").SetActive(true);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            Intro_UIScreen = FindFirstGameObject("Intro_UIScreen");

            IntroVideo = FindFirstGameObject("IntroVideo");
            Intro_BtnClick = FindFirstGameObject("Intro_BtnClick");
            simplePlayerController.enabled = false;

            Intro_BtnClick.GetComponent<Button>().onClick.RemoveAllListeners();
            Intro_BtnClick.GetComponent<Button>().onClick.AddListener(() => { LetsStartBtn(); });
            Intro_BtnClick.GetComponent<Button>().interactable = false;

            if (CommonScript.Languagesstr == "Hindi")
            {
                IntroVideo.GetComponent<VideoPlayer>().clip = GameObject.FindFirstObjectByType(typeof(LocalVideoList)).GetComponent<LocalVideoList>().Level2IntroClipHindi;
            }
            if (CommonScript.Languagesstr == "Telugu")
            {
                IntroVideo.GetComponent<VideoPlayer>().clip = GameObject.FindFirstObjectByType(typeof(LocalVideoList)).GetComponent<LocalVideoList>().Level2IntroClipTelugu;
            }

            if (GetLevelTemplateDataScript.IntrovideoclipPath != "")
            {
                IntroVideo.SetActive(true);
                videoPlayer = IntroVideo.GetComponent<VideoPlayer>();
                videoPlayer.targetTexture.Release();
                videoPlayer.prepareCompleted += OnPrepareCompleted;
                videoPlayer.Play();
                mono.StartCoroutine(disableSkipButton());
                if (CommonScript.Languagesstr == "Hindi")
                {
                    mono.StartCoroutine(videoSubtitle());
                }
                videoPlayer.loopPointReached += OnVideoEnded;

            }
            else
            {
                //FindFirstGameObject("LoadingBG").SetActive(false);
                //IntroVideo.SetActive(false);
                mono.StartCoroutine(changeScreen());
            }
            yield return new WaitForSeconds(0);

        }
        /// <summary>
        /// Coroutine to show video subtitles in Hindi during the introduction video.
        /// </summary>
        public IEnumerator videoSubtitle()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            subtitles.showSubtitle("स्वागत है। आपने अपने पाठ और अभ्यास पूरे कर लिए हैं।", 6f);
            yield return new WaitForSeconds(6f);
            subtitles.showSubtitle("अब आप खुद ही मुड़े ब्लेड का निरीक्षण, समस्या पहचान और मरम्मत करेंगे, बिना मदद के।", 8f);
            yield return new WaitForSeconds(8f);
        }
        /// <summary>
        /// Handler for when the video preparation is completed.
        /// </summary>
        void OnPrepareCompleted(VideoPlayer vp)
        {
            Debug.Log("Preparation complete. You can now play the video.");
            videoPlayer.prepareCompleted -= OnPrepareCompleted;
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("VideoLoadingCanvas").SetActive(false);
        }

        private IEnumerator disableSkipButton()
        {
            yield return new WaitForSeconds(17.5f);
            SkipBtn.gameObject.SetActive(false);
        }
        /// <summary>
        /// Handler for when the introduction video ends. Shows assessment button and transitions UI.
        /// </summary>
        public void OnVideoEnded(VideoPlayer vPlayer)
        {
            SkipBtn.gameObject.SetActive(false);
            this.videoPlayer.loopPointReached -= OnVideoEnded;
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            StartAssessmentButton.gameObject.SetActive(true);

            if (CommonScript.Languagesstr == "Hindi")
            {
                FindCustom findCustom = new FindCustom();
                findCustom.findFirstGameObjectFromActiveScene("Lvl2_Intro_Start").SetActive(true);
            }

        }
        /// <summary>
        /// Handler for the "Let's Start" button. Plays sound, hides intro UI, and enables player controls.
        /// </summary>
        public void LetsStartBtn()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
            Intro_UIScreen.gameObject.SetActive(false);
            simplePlayerController.enabled = true;
            IntroVideo.SetActive(false);
            mono.StartCoroutine(playLetsStartVO());

            //TransitionAnimation.SetActive(false);
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(true);
           Debug.Log("Android Controls On!");
#endif
        }
        /// <summary>
        /// Coroutine to play the "Let's Start" voice-over and show subtitles.
        /// </summary>
        IEnumerator playLetsStartVO()
        {
            yield return new WaitForSeconds(0.5f);
            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                var items = (from a in player.getAudioandTextDatas
                             where a.text_key == "Line4_Obj2_Storyboard"
                             select a).ToList();
                if (items.Count > 0)
                {
                    audioClip = items[0].audiofile;
                    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
                    subtitles.showSubtitle(items[0].text_value, waitTime);


                }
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


            }


        }
        /// <summary>
        /// Coroutine to fetch introduction data from the server and update local state.
        /// </summary>
        public IEnumerator GetIntroData()
        {
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("VideoLoadingCanvas").SetActive(true);


            var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
            UnityWebRequest www = UnityWebRequest.Get("https://api.arithmate.com/xperial-level-one-template-data");
            www.SetRequestHeader("Content-Type", "application/json");

            www.certificateHandler = cert;
            yield return www.SendWebRequest();

            cert?.Dispose();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.Log(www.error);
            }
            else
            {
                Debug.Log(www.downloadHandler.text);
                Level1TemplateDataUpload userData = JsonUtility.FromJson<Level1TemplateDataUpload>(www.downloadHandler.text);
                if (userData.success)
                {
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
                                mono.StartCoroutine(DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].mp3_key));
                            }
                        }

                    }
                }
            }
        }
        /// <summary>
        /// Coroutine to download audio from a URL and assign it to the correct data object.
        /// </summary>
        IEnumerator DownloadAudio(string url, string mp3_key)
        {
            var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
            // Send a web request to get the audio file
            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.WAV)) // Choose the correct AudioType (MPEG, WAV, etc.)
            {
                www.SetRequestHeader("Content-Type", "application/json");
                www.certificateHandler = cert;
                yield return www.SendWebRequest();

                // Handle any errors
                if (www.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError("Audio download failed: " + www.error);
                }
                else
                {
                    // Retrieve the downloaded audio clip
                    AudioClip downloadedClip = DownloadHandlerAudioClip.GetContent(www);
                    if (downloadedClip != null)
                    {
                        var items = (from a in player.getAudioandTextDatas
                                     where a.mp3_key == mp3_key
                                     select a).ToList();
                        if (items.Count() > 0)
                        {
                            items[0].audiofile = downloadedClip;
                        }
                    }
                }
            }
            var items1 = (from a in player.getAudioandTextDatas
                          where a.audiofile != null
                          select a).ToList();
            if (items1.Count == player.getAudioandTextDatas.Count)
            {
                mono.StartCoroutine(IntroductionState_Start());
            }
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

