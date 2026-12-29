using Suburb;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

namespace DesignPatterns.State
{
    public class Obj2_Level1_Dismantle_Animation1State : IState
    {
        private Obj2_Level1_PlayerController player;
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
        public Obj2_Level1_Dismantle_Animation1State(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_Dismantle_Animation1State");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            mono.StartCoroutine(stateProcess());
        }
        IEnumerator stateProcess()
        {
            //mono.StartCoroutine(playVoiceOvers());
            mono.StartCoroutine(playAnimation());
            yield return new WaitForSeconds(1);
        }

        IEnumerator playVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "Line15_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Check if the fan is working.", waitTime);
            yield return new WaitForSeconds(waitTime);


            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "Line16_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Now that the power supply is disconnected from the fan, let us fix the fan.", waitTime);
            yield return new WaitForSeconds(waitTime);


            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "Line17_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Before that we need to clean the fan blades with soft, damp cloth to remove dirt.", 6f);
            yield return new WaitForSeconds(6f);


            subtitles.showSubtitle("Dust, dirt, and debris collecting on the top of the fans can make it off balance", 6f);
            yield return new WaitForSeconds(6f);


            subtitles.showSubtitle("as well as get into the motor or grooves and cause wiggling issues.", 5.2f);
            yield return new WaitForSeconds(5.2f);



        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_Dismantle_Animation1", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_Dismantle_Animation1")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_Dismantle_Animation1", false);
            Exit();
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {


        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_Dismantle_Animation1State");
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
