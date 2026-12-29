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
    public class Obj3_Level1_MotorFixing_TechniciantraversalState : IState
    {
        private Obj3_Level1_PlayerController player;
        public GameObject Intro_UIScreen;
        public GameObject IntroVideo;
        public SimplePlayerController simplePlayerController;
        //public AudioSource audioSource;
        public GameObject Skip_BtnClick;
        public GameObject Next_BtnClick;
        MonoBehaviour mono;
        private VideoPlayer videoPlayer;
        public GameObject TransitionAnimation;
        public GameObject Intro_Transations;


        // pass in any parameters you need in the constructors
        public Obj3_Level1_MotorFixing_TechniciantraversalState(Obj3_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            Debug.Log("Entering Obj3_Level1_MotorFixing_TechniciantraversalState");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj3_Level1_PlayerController>(FindObjectsInactive.Include);
            mono.StartCoroutine(IntroductionState_Start());
        }
        IEnumerator changeScreen()
        {
            yield return new WaitForSeconds(2f);
            FindFirstGameObject("LoadingBG").SetActive(false);
            IntroVideo.SetActive(false);
            Exit();
        }
        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            //Actions related to this state to be done here       
        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj3_Level1_MotorFixing_TechniciantraversalState");
            player.playerStateMachine.Initialize(player.playerStateMachine.obj3_Level1_FanDismantle);

        }
        IEnumerator IntroductionState_Start()
        {
            UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
            FindFirstGameObject("LoadingBG").SetActive(true);
            IntroVideo = FindFirstGameObject("TechnicianIntroVideo");

            simplePlayerController.enabled = false;
            IntroVideo.GetComponent<VideoPlayer>().clip = player.MotorFixing_Traversal_TechnicianClip;

            Skip_BtnClick = FindFirstGameObject("MotorFixing_TechnicianSkipBtn");
            Skip_BtnClick.SetActive(false);

            Next_BtnClick = FindFirstGameObject("MotorFixing_TechnicianNextBtn");
            Next_BtnClick.SetActive(false);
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
            mono.StartCoroutine(changeScreen());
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
