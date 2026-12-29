// Import necessary Unity and other libraries.
using Suburb;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

namespace DesignPatterns.State
{
    // A state class for handling the safety measure animation related to the circuit breaker.
    public class Obj2_Level1_safety_measure_breakerAnimation1State : IState
    {
        // Reference to the main player controller.
        private Obj2_Level1_PlayerController player;
        MonoBehaviour mono;
        AudioLibrary audioLibrary_S3;
        // A flag to check if the breaker is currently on.
        public bool isonBraker;

        // pass in any parameters you need in the constructors
        public Obj2_Level1_safety_measure_breakerAnimation1State(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        // Method called when entering this state.
        public void Enter()
        {
            isonBraker = true;
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_safety_measure_breakerAnimation1State");
            // Enable the animator on a specific game object.
            FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = true;
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            // Start the main state process coroutine.
            mono.StartCoroutine(stateProcess());
        }

        // A coroutine to handle the overall process of the state.
        IEnumerator stateProcess()
        {
            // Check the breaker state and play the corresponding animation and voiceovers.
            if (isonBraker)
            {
                mono.StartCoroutine(playAnimation("Obj2_Level1_safety_measure_breakerOffAnimation1", "Obj2_Level1_safety_measure_breakerOffanimation1"));
            }
           else
            {
                mono.StartCoroutine(playAnimation("Obj2_Level1_safety_measure_breakerOnAnimation1", "Obj2_Level1_safety_measure_breakerOnanimation1"));
                mono.StartCoroutine(playVoiceOvers());
            }
            yield return new WaitForSeconds(0f);
        }

        // A coroutine to play a specific animation.
        IEnumerator playAnimation(string ClipName, string animationname)
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            
            float waitTime = 0f;
            // Find the length of the animation clip to determine how long to wait.
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == ClipName)
                {
                    waitTime = clip.length;
                }
            }
            // Trigger the animation.
            animator.SetBool(animationname, true);
            yield return new WaitForSeconds(waitTime);
            // Disable the animation trigger.
            animator.SetBool(animationname, false);
            // Exit the state.
            Exit();
        }

        // A coroutine to play a voiceover and display a subtitle.
        IEnumerator playVoiceOvers()
        {
            yield return new WaitForSeconds(3f);
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;            
            // Find the correct voiceover clip.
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

        // Per-frame logic.
        public void Update()
        {

        }

        // Method called when exiting this state.
        public void Exit()
        {
            Debug.Log("Exiting Obj2_Level1_safety_measure_breakerAnimation1State");
        }

        // Helper method to find a GameObject by name, including inactive ones.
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