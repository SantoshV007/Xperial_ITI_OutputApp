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
    public class IntroductionState : IState
    {
        private PlayerController player;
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

        // pass in any parameters you need in the constructors
        public IntroductionState(PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering IntroductionState");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = simplePlayerController;
            mono.StartCoroutine(GetIntroData());
        }
        IEnumerator changeScreen()
        {
            //Intro_Transations.GetComponent<PlayableDirector>();
            //float waitTime = Convert.ToSingle(Intro_Transations.GetComponent<PlayableDirector>().duration);
            //Intro_Transations.GetComponent<PlayableDirector>().Play();
            //yield return new WaitForSeconds(waitTime);
            //Intro_Transations.SetActive(false);
            Intro_BtnClick.GetComponent<Button>().interactable = false;
            //VideoDummyImg.SetActive(false);
            Intro_UIScreen.SetActive(true);
            float waitTime = audioLibrary_S3.playS3AudioClips(GetLevelTemplateDataScript.IntroproblemstatementVO);
            mono.StartCoroutine(RevealText(Intro_UIScreen.transform.GetChild(0).GetComponent<TextMeshProUGUI>(), GetLevelTemplateDataScript.IntroproblemstatementVO.length, GetLevelTemplateDataScript.IntroproblemstatementTxt/*"In this module, we will understand how a fan technician will diagnose and identify why the fan is not working."*/));
            yield return null;

            //Intro_UIScreen.transform.GetChild(0).GetComponent<TMP_Text>().text = TemplateData.IntroproblemstatementTxt;

            //yield return new WaitForSeconds(waitTime);
            //Intro_BtnClick.GetComponent<Button>().interactable = true;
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
                    float waitTime = audioLibrary_S3.playS3AudioClips(GetLevelTemplateDataScript.EnterHouseVO);
                    hit.collider.gameObject.SetActive(false);
                    Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
                    subtitles.showSubtitle(GetLevelTemplateDataScript.EnterHouseTxt, waitTime);
                }
            }
            //}

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting IntroductionState");
        }
        IEnumerator IntroductionState_Start()
        {

            UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
            FindFirstGameObject("LoadingBG").SetActive(true);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();


            //TransitionAnimation = FindFirstGameObject("TransitionAnimation");
            Intro_UIScreen = FindFirstGameObject("Intro_UIScreen");
            //Intro_Transations = FindFirstGameObject("Intro_Transations");
            IntroVideo = FindFirstGameObject("IntroVideo");
            Intro_BtnClick = FindFirstGameObject("Intro_BtnClick");
            //audioSource = FindFirstGameObject("Intro_AudioPlayer").GetComponent<AudioSource>();
            simplePlayerController.enabled = false;

            Intro_BtnClick.GetComponent<Button>().onClick.RemoveAllListeners();
            Intro_BtnClick.GetComponent<Button>().onClick.AddListener(() => { LetsStartBtn(); });
            if (GetLevelTemplateDataScript.IntrovideoclipPath != "")
            {
                IntroVideo.SetActive(true);
                videoPlayer = IntroVideo.GetComponent<VideoPlayer>();
                videoPlayer.url = GetLevelTemplateDataScript.IntrovideoclipPath;
               
                //videoPlayer.Prepare();
                //videoPlayer.prepareCompleted += OnPrepareCompleted;
                videoPlayer.Play();
                videoPlayer.loopPointReached += OnVideoEnded;

            }
            else
            {
                FindFirstGameObject("LoadingBG").SetActive(false);
                IntroVideo.SetActive(false);
                mono.StartCoroutine(changeScreen());
            }
            //mono.StartCoroutine(changeScreen());
            yield return new WaitForSeconds(0);
        }
        void OnPrepareCompleted(VideoPlayer vp)
        {
            Debug.Log("Preparation complete. You can now play the video.");

            // Preparation is complete so allow interactions with the play button. 
            videoPlayer.Play();
            videoPlayer.loopPointReached += OnVideoEnded;
        }
        public void OnVideoEnded(VideoPlayer videoPlayer)
        {
            FindFirstGameObject("House_01").SetActive(true);
            FindFirstGameObject("LoadingBG").SetActive(false);
            IntroVideo.SetActive(false);
            mono.StartCoroutine(changeScreen());
        }

        public void LetsStartBtn()
        {
            audioLibrary_S3.playSoundEffectAudioClip("Buttonclick");
            UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
            Intro_UIScreen.gameObject.SetActive(false);
            simplePlayerController.enabled = true;
            //TransitionAnimation.SetActive(false);
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(true);
           Debug.Log("Android Controls On!");
#endif
        }
        public IEnumerator GetIntroData()
        {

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
                            if (userData.data[i].objective_id == "objsantosh222")
                            {
                                GetLevelTemplateDataScript.IntrovideoclipPath = userData.data[i].video[0].link;
                                GetLevelTemplateDataScript.IntroColliderName = userData.data[i].colider;
                                GetLevelTemplateDataScript.StateName = userData.data[i].state;
                                for (int j = 0; j < userData.data[i].data.Count; j++)
                                {
                                    if (userData.data[i].data[j].text_key == "introproblemtxt")
                                    {
                                        GetLevelTemplateDataScript.IntroproblemstatementTxt = userData.data[i].data[j].text_value;


                                        //AudioClip receipt = task.Result;

                                        mono.StartCoroutine(DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key));
                                        //var task = DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key);
                                        //yield return new WaitUntil(() => !task.MoveNext());
                                    }
                                    else if (userData.data[i].data[j].text_key == "enterhousetxt")
                                    {
                                        GetLevelTemplateDataScript.EnterHouseTxt = userData.data[i].data[j].text_value;

                                        mono.StartCoroutine(DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key));
                                        //var task = DownloadAudio(userData.data[i].data[j].mp3_value, userData.data[i].data[j].text_key);
                                        //yield return new WaitUntil(() => !task.MoveNext());
                                    }
                                }
                            }

                        }
                    }
                }
            }
            yield return new WaitForSeconds(2f);
            mono.StartCoroutine(IntroductionState_Start());
        }
      
        IEnumerator DownloadAudio(string url, string text_key)
        {
            var cert = new AcceptAllCertificatesSignedWithASpecificKeyPublicKey();
            // Send a web request to get the audio file
            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(url, AudioType.MPEG)) // Choose the correct AudioType (MPEG, WAV, etc.)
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
                        if (text_key == "introproblemtxt")
                        {
                            GetLevelTemplateDataScript.IntroproblemstatementVO = downloadedClip;
                        }
                        else if (text_key == "enterhousetxt")
                        {
                            GetLevelTemplateDataScript.EnterHouseVO = downloadedClip;
                        }
                    }
                }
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
