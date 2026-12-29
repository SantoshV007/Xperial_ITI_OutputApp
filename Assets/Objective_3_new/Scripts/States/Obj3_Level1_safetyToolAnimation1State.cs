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
    public class Obj3_Level1_safetyToolAnimation1State : IState
    {
        private Obj3_Level1_PlayerController player;
        MonoBehaviour mono;
        AudioLibrary audioLibrary_S3;
        private Camera fpsCamera;
        public GameObject NextStateBtn;
        public Obj3_Level1_safetyToolAnimation1State(Obj3_Level1_PlayerController player)
        {
            this.player = player;
        }
        public void Enter()
        {
            mono = UnityEngine.Object.FindFirstObjectByType<Obj3_Level1_PlayerController>(FindObjectsInactive.Include);
            Debug.Log("Entering Obj3_Level1_safetyToolAnimation1State");
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            NextStateBtn = FindFirstGameObject("NextStateBtn");
            fpsCamera.gameObject.SetActive(false);
            NextStateBtn.SetActive(false);
            mono.StartCoroutine(stateProcess());
        }
        IEnumerator stateProcess()
        {
            mono.StartCoroutine(playAnimation());
            mono.StartCoroutine(playVoiceOvers());
            yield return new WaitForSeconds(1f);

        }
        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitTime = 0f;
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj3_Level1_safetyToolsAnimation")
                {
                    waitTime = clip.length;
                }
            }
            animator.SetBool("Obj3_Level1_safetyToolsAnimation", true);
            Debug.Log("waitTime : " + waitTime);
            yield return new WaitForSeconds(waitTime);
            animator.SetBool("Obj3_Level1_safetyToolsAnimation", false);

        }
        IEnumerator playVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "Line7_Obj3_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Before touching any ceiling fan part like motor or capacitor, protect yourself. Wear rubber gloves, safety goggles, helmet, and insulated shoes before starting. Stand on the rubber mat.PPE saves lives!", waitTime);
            yield return new WaitForSeconds(waitTime);
            Exit();
        }
        public void Exit()
        {
            // code that runs when we exit the state
            Debug.LogWarning("Exiting Obj3_Level1_safetyToolAnimation1State");
            player.playerStateMachine.Initialize(player.playerStateMachine.obj3_Level1_MotorFixing_TechnicianState);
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