using Suburb;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace DesignPatterns.State
{
    public class Obj3_Level1_FanDismantle : IState
    {
        private Obj3_Level1_PlayerController player;
        MonoBehaviour mono;
        AudioLibrary audioLibrary_S3;
        private Camera fpsCamera;
        public GameObject NextStateBtn;
        Animator animator;
        public Obj3_Level1_FanDismantle(Obj3_Level1_PlayerController player)
        {
            this.player = player;
        }
        public void Enter()
        {
            mono = UnityEngine.Object.FindFirstObjectByType<Obj3_Level1_PlayerController>(FindObjectsInactive.Include);
            Debug.Log("Entering Obj3_Level1_FanDismantle");
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            NextStateBtn = FindFirstGameObject("NextStateBtn");

            FindCustom findCustom = new FindCustom();
            findCustom.findFirstGameObjectFromActiveScene("LoadingBG").SetActive(false);
            findCustom.findFirstGameObjectFromActiveScene("MotorFixing_TechnicianNextBtn").SetActive(false);
            findCustom.findFirstGameObjectFromActiveScene("MotorFixing_TechnicianSkipBtn").SetActive(false);
            findCustom.findFirstGameObjectFromActiveScene("TechnicianIntroVideo").SetActive(false);

            animator.enabled = false;
            fpsCamera.gameObject.SetActive(false);
            animator.enabled = true;

            NextStateBtn.SetActive(false);
            mono.StartCoroutine(stateProcess());
        }     
        IEnumerator stateProcess()
        {
            mono.StartCoroutine(playAnimation());
            //mono.StartCoroutine(playVoiceOvers());
            yield return new WaitForSeconds(1f);
           
        }
        IEnumerator playAnimation()
        {
            animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            FindCustom findCustom = new FindCustom();

            GameObject dismantleFan = findCustom.findFirstGameObjectFromActiveScene("fan with internal part Dismantle");
            dismantleFan.SetActive(true);

            float waitTime = 0f;
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj3_Level1_FanDismantleSetup")
                {
                    waitTime = clip.length;
                }
            }
            animator.SetBool("Obj3_Level1_FanDismantleSetup", true);
            Debug.Log("waitTime : "+ waitTime);
            yield return new WaitForSeconds(waitTime);
            findCustom.findFirstGameObjectFromActiveScene("DismantleViewCamera").SetActive(true);
            animator.SetBool("Obj3_Level1_FanDismantleSetup", false);

            findCustom.findFirstGameObjectFromActiveScene("DismantleSystemManager").GetComponent<DismantleMechanics>().dismantleSetup(dismantleFan);

        }
        IEnumerator playVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "Line4_1_Obj3_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Firstly, let us collect all the tools and materials required for diagnosing and fixing motor winding issues. You can click on any item to learn more about it. When you're ready, click Next to continue.", waitTime);
            yield return new WaitForSeconds(waitTime);


            //foreach (AudioClip c in player.VoiceOverClips)
            //{
            //    if (c.name == "Line5_Obj3_Storyboard")
            //    {
            //        audioClip = c;
            //    }
            //}
            //waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //subtitles.showSubtitle("You can click on any item to learn more about it. When you're ready, click Next to continue.", waitTime);
            //yield return new WaitForSeconds(waitTime-2f);
            NextStateBtn.SetActive(true);
            //yield return new WaitForSeconds(0.2f);
            Exit();
        }
        public void Exit()
        {
            // code that runs when we exit the state
            Debug.LogWarning("Exiting Obj3_Level1_FanDismantle");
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