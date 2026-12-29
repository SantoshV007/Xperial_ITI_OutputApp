using DG.Tweening;
using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;


namespace DesignPatterns.State
{
    public class Obj2_Level3_TraversalReturn : IState
    {
        private Obj2_Level3_PlayerController player;
        public SimplePlayerController simplePlayerController;
        MonoBehaviour mono;
        private Camera fpsCamera;
        AudioLibrary audioLibrary_S3;
        public AudioClip QuestionVO;

        public Button NoMistake_Btn;
        public Button Submit_Btn;
        public Button Next_Btn;
        public Button Retry_Btn;

        private GameObject MCQsParent;

        private GameObject MCQ_Result;

        private TextMeshProUGUI resultText;

        private GameObject resultCorrectHeader;
        private GameObject resultWrongHeader;

        public GameObject mcqOptionsParent;
        public Toggle mcqOptionA_Btn;
        public Toggle mcqOptionB_Btn;
        public Toggle mcqOptionC_Btn;
        public Toggle mcqOptionD_Btn;

        public GameObject QuestionPanel;
        public GameObject QuestionText;

        public GameObject traversalReturnPage;

        // pass in any parameters you need in the constructors
        public Obj2_Level3_TraversalReturn(Obj2_Level3_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            // Logs that the state is being entered.
            Debug.Log("Entering Obj2_Level3_TraversalReturn");
            // Finds the SimplePlayerController object in the scene.
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            // Finds the Obj2_Level3_PlayerController object in the scene.
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level3_PlayerController>(FindObjectsInactive.Include);
            // Finds the AudioLibrary object in the scene.
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();

            FindCustom findCustom = new FindCustom();
            traversalReturnPage = findCustom.findFirstGameObjectFromActiveScene("TraversalScreen");

            // Starts the coroutine for the state process.
            mono.StartCoroutine(stateProcess());


            // Disables the player controller.
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            // Deactivates Android controls for non-editor builds.
            simplePlayerController.AndroidArrowObj.SetActive(false);
            // Logs that Android controls are off.
           Debug.Log("Android Controls Off!");
#endif

        }


        IEnumerator stateProcess()
        {
            traversalReturnPage.SetActive(true);
            yield return new WaitForSeconds(1f);
            Exit();
        }

        private void traversalReturn()
        {
            SceneManager.LoadSceneAsync("Obj2_Level_2", LoadSceneMode.Single);
        }


        public void Exit()
        {
            traversalReturn();
            // code that runs when we exit the state
            // Logs that the state is being exited.
            Debug.Log("Exiting Obj2_Level3_TraversalReturn");

            //player.playerStateMachine.Initialize(player.playerStateMachine.scenario2Phase2State);

        }

        public void playButtonClickSound()
        {
            // Starts the coroutine to play the button click sound.
            mono.StartCoroutine(playButtonClickSoundAsync());
        }

        IEnumerator playButtonClickSoundAsync()
        {
            // Checks if the button click sound is assigned.
            if (player.ButtonClickSound != null)
            {
                // Plays the button click sound effect.
                player.soundEffectAudioSource.PlayOneShot(player.ButtonClickSound);
                // Waits for the duration of the sound.
                yield return new WaitForSeconds(player.ButtonClickSound.length);
            }
            else
            {
                // Logs a warning if the sound is not assigned.
                Debug.LogWarning("Button Click Sound is not assigned in the player controller.");
            }
        }

        private GameObject FindFirstGameObject(string name)
        {
            // Finds all Transform components in the scene, including inactive ones.
            Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

            // Iterates through all transforms to find a GameObject by name.
            foreach (Transform t in transforms)
            {
                // Checks if the current transform's name matches the target name.
                if (t.name == name)
                {
                    // Returns the GameObject of the found transform.
                    return t.gameObject;
                }
            }

            // Returns null if no GameObject with the specified name is found.
            return null;
        }
    }
}