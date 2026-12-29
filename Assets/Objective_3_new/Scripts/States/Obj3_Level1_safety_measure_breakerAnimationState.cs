using Suburb;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

namespace DesignPatterns.State
{
    public class Obj3_Level1_safety_measure_breakerAnimationState : IState
    {
        private Obj3_Level1_PlayerController player;
        MonoBehaviour mono;
        AudioLibrary audioLibrary_S3;
        

        // pass in any parameters you need in the constructors
        public Obj3_Level1_safety_measure_breakerAnimationState(Obj3_Level1_PlayerController player)
        {
            this.player = player;
        }
        public void Enter()
        {
            player.isonBraker = true;
            // code that runs when we first enter the state
            Debug.Log("Entering Obj3_Level1_safety_measure_breakerAnimation1State");
            FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = true;
            mono = UnityEngine.Object.FindFirstObjectByType<Obj3_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            mono.StartCoroutine(stateProcess());
        }
        IEnumerator stateProcess()
        {
            if (player.isonBraker)
            {
                mono.StartCoroutine(playAnimation("Obj2_Level1_safety_measure_breakerOffAnimation1", "Obj2_Level1_safety_measure_breakerOffAnimation1"));
                mono.StartCoroutine(playVoiceOvers());
            }
            else
            {
                mono.StartCoroutine(playAnimation("Obj2_Level1_safety_measure_breakerOnAnimation2", "Obj2_Level1_safety_measure_breakerOnanimation2"));
               
            }
            yield return new WaitForSeconds(0f);
        }
        IEnumerator playAnimation(string ClipName, string animationname)
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitTime = 0f;
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == ClipName)
                {
                    waitTime = clip.length;
                }
            }
            animator.SetBool(animationname, true);
            yield return new WaitForSeconds(waitTime);
            animator.SetBool(animationname, false);
            Exit();
        }
        IEnumerator playVoiceOvers()
        {
            yield return new WaitForSeconds(3f);
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "safety_measure_breaker")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Let us disconnect the power supply first.", waitTime);
            yield return new WaitForSeconds(waitTime);
        }
        public void Update()
        {

        }

        public void Exit()
        {
            Debug.LogWarning("Exiting Obj3_Level1_safety_measure_breakerAnimation1State");
            player.AnimationName = "Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation2";
            player.playerStateMachine.Initialize(player.playerStateMachine.obj3_Level1_Fan_Repair_Switchboard_VerificationAnimationState);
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