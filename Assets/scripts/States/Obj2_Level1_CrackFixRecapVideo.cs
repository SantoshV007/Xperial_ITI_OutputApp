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
    public class Obj2_Level1_CrackFixRecapVideo : IState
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
        private string originalText;
        public float delayBetweenCharacters = 0.1f;


        // pass in any parameters you need in the constructors
        public Obj2_Level1_CrackFixRecapVideo(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            

            FindCustom findCustom = new FindCustom();

            QualitySettings.SetQualityLevel(findCustom.findFirstGameObjectFromActiveScene("GameQualitySelectionDropdown").GetComponent<TMP_Dropdown>().value, true);

            findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan").SetActive(true);

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_CrackFixRecapVideo");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            //mono.StartCoroutine(GetIntroData());
            mono.StartCoroutine(IntroductionState_Start());
        }
        //IEnumerator changeScreen()
        //{
        //    //Intro_Transations.GetComponent<PlayableDirector>();
        //    //float waitTime = Convert.ToSingle(Intro_Transations.GetComponent<PlayableDirector>().duration);
        //    //Intro_Transations.GetComponent<PlayableDirector>().Play();
        //    //yield return new WaitForSeconds(waitTime);
        //    //Intro_Transations.SetActive(false);
        //    Intro_BtnClick.GetComponent<Button>().interactable = false;
        //    //VideoDummyImg.SetActive(false);
        //    Intro_UIScreen.SetActive(true);
        //    AudioClip audioClip = null;
        //    float waitAnimationTime = 0f;
        //    float waitTime = 0f;
        //    foreach (AudioClip c in player.VoiceOverClips)
        //    {
        //        if (c.name == "Line3_Obj2_Storyboard")
        //        {
        //            audioClip = c;
        //        }
        //    }
        //    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
        //    mono.StartCoroutine(RevealText(Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>(), waitTime, "In this module, we will understand how to fix those issues with the external faults."));
        //    yield return null;
        //    //Intro_UIScreen.transform.GetChild(0).GetComponent<TMP_Text>().text = TemplateData.IntroproblemstatementTxt;
        //    //yield return new WaitForSeconds(waitTime);
        //    //Intro_BtnClick.GetComponent<Button>().interactable = true;
        //}


        //IEnumerator changeScreen()
        //{
        //    //Intro_Transations.GetComponent<PlayableDirector>();
        //    //float waitTime = Convert.ToSingle(Intro_Transations.GetComponent<PlayableDirector>().duration);
        //    //Intro_Transations.GetComponent<PlayableDirector>().Play();
        //    //yield return new WaitForSeconds(waitTime);
        //    //Intro_Transations.SetActive(false);
        //    Intro_BtnClick.GetComponent<Button>().interactable = false;
        //    //VideoDummyImg.SetActive(false);
        //    //Intro_UIScreen.SetActive(true);
        //    AudioClip audioClip = null;
        //    float waitAnimationTime = 0f;
        //    float waitTime = 0f;

        //    //var items = (from a in player.getAudioandTextDatas
        //    //             where a.text_key == "Line3_Obj2_Storyboard"
        //    //             select a).ToList();
        //    //if (items.Count > 0)
        //    //{
        //    //    audioClip = items[0].audiofile;
        //    //    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
        //    //    originalText = items[0].text_value;
        //    //    delayBetweenCharacters = waitTime / originalText.Length;
        //    //    Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().font = CommonScript.currentFont;
        //    //    Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "";
        //    //    //mono.StartCoroutine(RevealText(Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>(), waitTime, items[0].text_value));
        //    //    mono.StartCoroutine(FadeCharacters(0f, 1f));
        //    //}

        //    Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
        //    audioClip = null;
        //    waitTime = 0f;
        //    foreach (AudioClip c in player.VoiceOverClips)
        //    {
        //        if (c.name == "Line3_Obj2_Storyboard")
        //        {
        //            audioClip = c;
        //        }
        //    }
        //    waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
        //    //subtitles.showSubtitle("In this module, we will understand how to fix some of those issues with the external faults.", waitTime);
        //    mono.StartCoroutine(RevealText(Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>(), waitTime, "In this module, we will understand how to fix some of those issues with the external faults."));
        //    yield return new WaitForSeconds(waitTime);

        //    yield return null;

        //    //Intro_UIScreen.transform.GetChild(0).GetComponent<TMP_Text>().text = TemplateData.IntroproblemstatementTxt;
        //    //yield return new WaitForSeconds(waitTime);
        //    //Intro_BtnClick.GetComponent<Button>().interactable = true;
        //}
        IEnumerator FadeCharacters(float startAlpha, float endAlpha)
        {
            for (int i = 0; i < originalText.Length; i++)
            {
                string visibleText = originalText.Substring(0, i + 1);
                string invisibleText = "<color=#00000000>" + originalText.Substring(i + 1) + "</color>"; // Make remaining characters transparent
                //Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = visibleText + invisibleText;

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

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            //Actions related to this state to be done here
            RaycastHit hit;
            //if (fpsCamera!=null)
            //{
            if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.TransformDirection(Vector3.down), out hit, 2.3f))
            {
                //Debug.Log(hit.collider.gameObject.name);
                if (hit.collider.gameObject.name == "Intro2_collision"/*GetLevelTemplateDataScript.IntroColliderName*/)
                {
                    //AudioClip audioClip = null;
                    //float waitAnimationTime = 0f;
                    //float waitTime = 0f;
                    //foreach (AudioClip c in player.VoiceOverClips)
                    //{
                    //    if (c.name == "Line4_Obj2_Storyboard")
                    //    {
                    //        audioClip = c;
                    //    }
                    //}
                    //waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                    //hit.collider.gameObject.SetActive(false);
                    //Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
                    //subtitles.showSubtitle("Follow the directions to locate the fan.", waitTime);
                }

                if (hit.collider.gameObject.name == "FootPrint1"/*GetLevelTemplateDataScript.IntroColliderName*/)
                {

                    hit.collider.gameObject.SetActive(false);
                    //Exit();

                }

            }


            //}

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_CrackFixRecapVideo");

            //player.playerStateMachine.Initialize(player.playerStateMachine.crackFix_Question_Banner);

            player.playerStateMachine.Initialize(player.playerStateMachine.level1_transitionTo_Level2);

        }
        IEnumerator IntroductionState_Start()
        {

            UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
            FindFirstGameObject("LoadingCanvas").SetActive(true);
            FindFirstGameObject("LoadingBG").SetActive(true);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();


            //TransitionAnimation = FindFirstGameObject("TransitionAnimation");
            Intro_UIScreen = FindFirstGameObject("Intro_UIScreen");
            //Intro_Transations = FindFirstGameObject("Intro_Transations");
            IntroVideo = FindFirstGameObject("IntroVideo");
            Intro_BtnClick = FindFirstGameObject("Intro_BtnClick");
            //audioSource = FindFirstGameObject("Intro_AudioPlayer").GetComponent<AudioSource>();
            simplePlayerController.enabled = false;

            //Intro_BtnClick.GetComponent<Button>().onClick.RemoveAllListeners();
            //Intro_BtnClick.GetComponent<Button>().onClick.AddListener(() => { LetsStartBtn(); });
            IntroVideo.GetComponent<VideoPlayer>().clip = GameObject.FindFirstObjectByType(typeof(LocalVideoList)).GetComponent<LocalVideoList>().CrackRecapClip;
            if (IntroVideo.GetComponent<VideoPlayer>().clip != null)//if (GetLevelTemplateDataScript.IntrovideoclipPath != "")
            {
                if (FindFirstGameObject("House_01") != null)
                {
                    FindFirstGameObject("House_01").SetActive(true);
                }

                if (FindFirstGameObject("Fan Crack New Animation") != null)//Fan Crack New Animation
                {
                    FindFirstGameObject("Fan Crack New Animation").SetActive(false);
                }

                IntroVideo.SetActive(true);
                videoPlayer = IntroVideo.GetComponent<VideoPlayer>();
                videoPlayer.url = GetLevelTemplateDataScript.IntrovideoclipPath;
                videoPlayer.Prepare();
                videoPlayer.prepareCompleted += OnPrepareCompleted;
                videoPlayer.Play();
                //FindCustom findCustom = new FindCustom();
                //findCustom.findFirstGameObjectFromActiveScene("VideoLoadingCanvas").SetActive(false);
                videoPlayer.loopPointReached += OnVideoEnded;

            }
            else
            {
                FindFirstGameObject("LoadingBG").SetActive(false);
                IntroVideo.SetActive(false);
                //mono.StartCoroutine(changeScreen());
            }
            //mono.StartCoroutine(changeScreen());
            yield return new WaitForSeconds(0);
        }
        void OnPrepareCompleted(VideoPlayer vp)
        {
            Debug.Log("Preparation complete. You can now play the video.");
            videoPlayer.prepareCompleted -= OnPrepareCompleted;

            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("VideoLoadingCanvas").SetActive(false);

            // Preparation is complete so allow interactions with the play button. 
            //videoPlayer.Play();
            //videoPlayer.loopPointReached += OnVideoEnded;
        }
        public void OnVideoEnded(VideoPlayer vPlayer)
        {
            this.videoPlayer.loopPointReached -= OnVideoEnded;

            FindFirstGameObject("House_01").SetActive(true);
            FindFirstGameObject("LoadingBG").SetActive(false);
            IntroVideo.SetActive(false);
            //mono.StartCoroutine(changeScreen());

            Exit();

        }

        public void LetsStartBtn()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
            Intro_UIScreen.gameObject.SetActive(false);
            simplePlayerController.enabled = true;

            //mono.StartCoroutine(playLetsStartVO());

            //TransitionAnimation.SetActive(false);
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(true);
           Debug.Log("Android Controls On!");
#endif
        }

        IEnumerator playLetsStartVO()
        {

            yield return new WaitForSeconds(0.5f);

            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;

            var items = (from a in player.getAudioandTextDatas
                         where a.text_key == "Line4_Obj2_Storyboard"
                         select a).ToList();
            if (items.Count > 0)
            {
                audioClip = items[0].audiofile;
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //originalText = items[0].text_value;
                //delayBetweenCharacters = waitTime / originalText.Length;
                //Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().font = CommonScript.currentFont;
                //Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "";
                ////mono.StartCoroutine(RevealText(Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>(), waitTime, items[0].text_value));
                //mono.StartCoroutine(FadeCharacters(0f, 1f));


                Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
                subtitles.showSubtitle(items[0].text_value, waitTime);


            }

            //foreach (AudioClip c in player.VoiceOverClips)
            //{
            //    if (c.name == "Line4_Obj2_Storyboard")
            //    {
            //        audioClip = c;
            //    }
            //}
            //waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            //subtitles.showSubtitle("Follow the directions to locate the fan.", waitTime);
            

        }

        //public IEnumerator GetIntroData()
        //{
        //    var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
        //    UnityWebRequest www = UnityWebRequest.Get("https://api.arithmate.com/xperial-level-one-template-data");
        //    www.SetRequestHeader("Content-Type", "application/json");
        //    www.certificateHandler = cert;
        //    yield return www.SendWebRequest();
        //    cert?.Dispose();
        //    if (www.result != UnityWebRequest.Result.Success)
        //    {
        //        Debug.Log(www.error);
        //    }
        //    else
        //    {
        //        Debug.Log(www.downloadHandler.text);
        //        Level1TemplateDataUpload userData = JsonUtility.FromJson<Level1TemplateDataUpload>(www.downloadHandler.text);
        //        if (userData.success)
        //        {
        //            if (userData.success)
        //            {
        //                for (int i = 0; i < userData.data.Count; i++)
        //                {
        //                    if (userData.data[i].objective_id == "objsantosh222")
        //                    {
        //                        GetLevelTemplateDataScript.IntrovideoclipPath = userData.data[i].video[0].link;
        //                        GetLevelTemplateDataScript.IntroColliderName = userData.data[i].colider;
        //                        GetLevelTemplateDataScript.StateName = userData.data[i].state;
        //                        for (int j = 0; j < userData.data[i].data.Count; j++)
        //                        {
        //                            if (userData.data[i].data[j].text_key == "introproblemtxt")
        //                            {
        //                                GetLevelTemplateDataScript.IntroproblemstatementTxt = userData.data[i].data[j].text_value;
        //                                //AudioClip receipt = task.Result;
        //                                mono.StartCoroutine(DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key));
        //                                //var task = DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key);
        //                                //yield return new WaitUntil(() => !task.MoveNext());
        //                            }
        //                            else if (userData.data[i].data[j].text_key == "enterhousetxt")
        //                            {
        //                                GetLevelTemplateDataScript.EnterHouseTxt = userData.data[i].data[j].text_value;
        //                                mono.StartCoroutine(DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key));
        //                                //var task = DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key);
        //                                //yield return new WaitUntil(() => !task.MoveNext());
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //    }
        //    yield return new WaitForSeconds(2f);
        //    mono.StartCoroutine(IntroductionState_Start());
        //}


        public IEnumerator GetIntroData()
        {
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("VideoLoadingCanvas").SetActive(true);

            FindFirstGameObject("House_01").SetActive(false);
            GetLevelTemplateDataScript.IntrovideoclipPath = "";

            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            animator.enabled = false;
            animator.enabled = true;

            //float waitAnimationTime = 0f;
            //animator.SetBool("Obj2_Level1_CrackFix_Animation1", true);
            //foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            //{
            //    if (clip.name == "Obj2_Level1_CrackFix_Animation1")
            //    {
            //        waitAnimationTime = clip.length;
            //    }
            //}
            //yield return new WaitForSeconds(0.01f);
            //animator.SetBool("Obj2_Level1_CrackFix_Animation1", false);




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
                    if (userData.success)
                    {
                        for (int i = 0; i < userData.data.Count; i++)
                        {
                            if (userData.data[i].objective_id == "CrackBladeRecapVideo5")//&& userData.data[i].language == CommonScript.Languagesstr)
                            {
                                if (userData.data[i].video.Count > 0)
                                {
                                    GetLevelTemplateDataScript.IntrovideoclipPath = userData.data[i].video[0].link;
                                }

                                GetLevelTemplateDataScript.IntroColliderName = userData.data[i].colider;
                                GetLevelTemplateDataScript.StateName = userData.data[i].state;

                                mono.StartCoroutine(IntroductionState_Start());

                                //for (int j = 0; j < userData.data[i].data.Count; j++)
                                //{
                                //    player.getAudioandTextDatas.Add(new GetAudioandTextData { text_key = userData.data[i].data[j].text_key, text_value = userData.data[i].data[j].text_value, mp3_key = userData.data[i].data[j].mp3_key });
                                //    mono.StartCoroutine(DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].mp3_key));


                                //    //if (userData.data[i].data[j].text_key == "introproblemtxt")
                                //    //{
                                //    //    GetLevelTemplateDataScript.IntroproblemstatementTxt = userData.data[i].data[j].text_value;
                                //    //    //AudioClip receipt = task.Result;
                                //    //    mono.StartCoroutine(DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key));
                                //    //    //var task = DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key);
                                //    //    //yield return new WaitUntil(() => !task.MoveNext());
                                //    //}
                                //    //else if (userData.data[i].data[j].text_key == "enterhousetxt")
                                //    //{
                                //    //    GetLevelTemplateDataScript.EnterHouseTxt = userData.data[i].data[j].text_value;
                                //    //    mono.StartCoroutine(DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key));
                                //    //    //var task = DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key);
                                //    //    //yield return new WaitUntil(() => !task.MoveNext());
                                //    //}
                                //}
                            }

                        }
                    }
                }
            }
        }

        //IEnumerator DownloadAudio(string url, string text_key)
        //{
        //    var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
        //    // Send a web request to get the audio file
        //    using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.MPEG)) // Choose the correct AudioType (MPEG, WAV, etc.)
        //    {
        //        www.SetRequestHeader("Content-Type", "application/json");
        //        www.certificateHandler = cert;
        //        yield return www.SendWebRequest();
        //        // Handle any errors
        //        if (www.result != UnityWebRequest.Result.Success)
        //        {
        //            Debug.LogError("Audio download failed: " + www.error);
        //        }
        //        else
        //        {
        //            // Retrieve the downloaded audio clip
        //            AudioClip downloadedClip = DownloadHandlerAudioClip.GetContent(www);
        //            if (downloadedClip != null)
        //            {
        //                if (text_key == "introproblemtxt")
        //                {
        //                    GetLevelTemplateDataScript.IntroproblemstatementVO = downloadedClip;
        //                }
        //                else if (text_key == "enterhousetxt")
        //                {
        //                    GetLevelTemplateDataScript.EnterHouseVO = downloadedClip;
        //                }
        //            }
        //        }
        //    }
        //}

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
            var items1 = (from a in player.getAudioandTextDatas
                          where a.audiofile != null
                          select a).ToList();
            if (items1.Count == player.getAudioandTextDatas.Count)
            {
                mono.StartCoroutine(IntroductionState_Start());
            }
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
