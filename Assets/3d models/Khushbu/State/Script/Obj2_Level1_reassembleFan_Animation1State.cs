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
    // A state class for handling the reassembly animation in Level 1.
    public class Obj2_Level1_reassembleFan_Animation1State : IState
    {
        // Reference to the main player controller.
        private Obj2_Level1_PlayerController player;
        MonoBehaviour mono;


        // pass in any parameters you need in the constructors
        public Obj2_Level1_reassembleFan_Animation1State(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        // The method called when entering this state.
        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_reassembleFan_Animation1State");
            // Enable the animator on a specific game object.
            FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = true;
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            // Start the state process coroutine.
            mono.StartCoroutine(stateProcess());
        }

        // A coroutine to handle the main process of the state.
        IEnumerator stateProcess()
        {
            // Start the animation coroutine.
            mono.StartCoroutine(playAnimation());
            yield return new WaitForSeconds(1.5f);
        }

        // A coroutine to play the reassembly animation.
        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            // Set the boolean parameter to trigger the animation.
            animator.SetBool("Obj2_Level1_ReassembleFanAnimation1", true);

            yield return new WaitForSeconds(waitAnimationTime);
            // Set the boolean parameter back to false to stop the animation.
            animator.SetBool("Obj2_Level1_ReassembleFanAnimation1", false);
            //Exit();
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {

        }

        // Method called when exiting this state.
        public void Exit()
        {
            Debug.LogWarning("Exiting Obj2_Level1_reassembleFan_Animation1State");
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