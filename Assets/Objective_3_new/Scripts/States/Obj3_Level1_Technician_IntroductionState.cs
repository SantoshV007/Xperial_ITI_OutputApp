using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;


namespace DesignPatterns.State
{
    public class Obj3_Level1_Technician_IntroductionState : IState
    {
        private Obj3_Level1_PlayerController player;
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
        public Obj3_Level1_Technician_IntroductionState(Obj3_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            //QualitySettings.SetQualityLevel(2, false);

            FindCustom findCustom = new FindCustom();

            QualitySettings.SetQualityLevel(findCustom.findFirstGameObjectFromActiveScene("GameQualitySelectionDropdown").GetComponent<TMP_Dropdown>().value, true);

            findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan").SetActive(true);

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj3_Level1_Technician_IntroductionState");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj3_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            mono.StartCoroutine(IntroductionState_Start());
            //mono.StartCoroutine(GetIntroData());
        }

        IEnumerator changeScreen()
        {
            yield return new WaitForSeconds(2f);
            IntroVideo.SetActive(false);
            FindFirstGameObject("LoadingBG").SetActive(false);
            Exit();
            yield return null;
        }
        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            //Actions related to this state to be done here
            RaycastHit hit;
            if (Physics.Raycast(fpsCamera.transform.position, fpsCamera.transform.TransformDirection(Vector3.down), out hit, 2.3f))
            {
                if (hit.collider.gameObject.name == "FootPrint1"/*GetLevelTemplateDataScript.IntroColliderName*/)
                {
                    hit.collider.gameObject.SetActive(false);
                    Exit();
                }
            }
        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj3_Level1_IntroductionState");

            player.playerStateMachine.Initialize(player.playerStateMachine.obj3_Level1_EnterHouseState);

        }
        IEnumerator IntroductionState_Start()
        {

            UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
            FindFirstGameObject("LoadingBG").SetActive(true);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            Intro_UIScreen = FindFirstGameObject("Intro_UIScreen");

            IntroVideo = FindFirstGameObject("TechnicianIntroVideo");
            Intro_BtnClick = FindFirstGameObject("Intro_BtnClick");
            simplePlayerController.enabled = false;

            Intro_BtnClick.GetComponent<Button>().onClick.RemoveAllListeners();
            Intro_BtnClick.GetComponent<Button>().onClick.AddListener(() => { LetsStartBtn(); });
            Intro_BtnClick.GetComponent<Button>().interactable = false;
            if (GetLevelTemplateDataScript.IntrovideoclipPath != "")
            {
                IntroVideo.SetActive(true);
                videoPlayer = IntroVideo.GetComponent<VideoPlayer>();
                videoPlayer.prepareCompleted += OnPrepareCompleted;
                videoPlayer.Play();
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
        void OnPrepareCompleted(VideoPlayer vp)
        {
            Debug.Log("Preparation complete. You can now play the video.");
            videoPlayer.prepareCompleted -= OnPrepareCompleted;
            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("VideoLoadingCanvas").SetActive(false);
        }
        public void OnVideoEnded(VideoPlayer vPlayer)
        {
            this.videoPlayer.loopPointReached -= OnVideoEnded;

            FindFirstGameObject("House_01").SetActive(true);
            //FindFirstGameObject("LoadingBG").SetActive(false);
            //IntroVideo.SetActive(false);
            mono.StartCoroutine(changeScreen());
        }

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
                Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
                subtitles.showSubtitle(items[0].text_value, waitTime);


            }
        }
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
