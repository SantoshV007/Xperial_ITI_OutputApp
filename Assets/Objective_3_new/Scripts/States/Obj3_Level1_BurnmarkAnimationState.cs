using Suburb;
using System.Collections;
using System.Linq;
using UnityEngine;
namespace DesignPatterns.State
{
    public class Obj3_Level1_BurnmarkAnimationState : IState
    {
        private Obj3_Level1_PlayerController player;
        MonoBehaviour mono;
        private Camera fpsCamera;
        public GameObject AnimationCamera;
        AudioLibrary audioLibrary_S3;
        public GameObject NextStateBtn;
        public SimplePlayerController simplePlayerController;

        // pass in any parameters you need in the constructors
        public Obj3_Level1_BurnmarkAnimationState(Obj3_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            Debug.Log("Entering Obj3_Level1_BurnmarkAnimationState");
            mono = UnityEngine.Object.FindFirstObjectByType<Obj3_Level1_PlayerController>(FindObjectsInactive.Include);
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            AnimationCamera = FindFirstGameObject("AnimationCamera");
            fpsCamera.gameObject.SetActive(false);
            AnimationCamera.SetActive(true);
            FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = true;
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();           
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            simplePlayerController.enabled = false;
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
                if (clip.name == "Obj3_Level1_BurnMarkAnimation1")
                {
                    waitTime = clip.length;
                }
            }
            animator.SetBool("Obj3_Level1_BurnMarkAnimation1", true);
            Debug.Log("waitTime : " + waitTime);
            yield return new WaitForSeconds(waitTime);
            animator.SetBool("Obj3_Level1_BurnMarkAnimation1", false);

        }
        IEnumerator playVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "Line6_Obj3_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("To fix the burn marks, we first need to understand the possible reasons for these marks.", waitTime);
            yield return new WaitForSeconds(waitTime);
            Exit();
        }
        public void Update()
        {
            //Actions related to this state to be done here
           
        }
        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj3_Level1_BurnmarkAnimationState");

            //player.playerStateMachine.Initialize(player.playerStateMachine.obj3_Level1_EnterHouseState);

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