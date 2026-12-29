using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
//using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;


namespace DesignPatterns.State
{
    public class Obj2_Level1_Animation1State : IState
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
        public Obj2_Level1_Animation1State(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_Animation1State");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            mono.StartCoroutine(stateProcess());
            GameObject.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include).enabled = false;
#if PLATFORM_ANDROID && !UNITY_EDITOR
            simplePlayerController.AndroidArrowObj.SetActive(false);
           Debug.Log("Android Controls Off!");
#endif

        }

        IEnumerator stateProcess()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            // AnimatorController animatorController = animator.runtimeAnimatorController as AnimatorController;
            // FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().runtimeAnimatorController = null;
            // FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().runtimeAnimatorController= animatorController;
            AudioClip audioClip = null;
            float waitAnimationTime = 0f;
            float waitTime = 0f;
            //foreach (AudioClip c in player.VoiceOverClips)
            //{
            //    if(c.name == "Line5_Obj2_Storyboard")
            //    {
            //        audioClip = c;
            //    }
            //}
            //waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            mono.StartCoroutine(playVOinSeries());
            if (CommonScript.Languagesstr == "english")
            {
                animator.SetBool("Obj2_Level1_Animation1", true);

                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_Animation1")
                    {
                        waitAnimationTime = clip.length;
                    }
                }

                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_Animation1", false);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {

                animator.SetBool("Obj2_Level1_Animation1_Hindi", true);

                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_Animation1_Hindi")
                    {
                        waitAnimationTime = clip.length;
                    }
                }

                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_Animation1_Hindi", false);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                animator.SetBool("Obj2_Level1_Animation1_Telugu", true);

                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_Animation1_Telugu")
                    {
                        waitAnimationTime = clip.length;
                    }
                }

                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_Animation1_Telugu", false);
            }


            Exit();
        }

        private IEnumerator playVOinSeries()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("In the last module, we observed the following issues while doing visual inspection.", waitTime);
                yield return new WaitForSeconds(waitTime);


                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5b_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Burn - This could be seen as discoloration, melted component or scorch marks.", waitTime);
                yield return new WaitForSeconds(waitTime);

                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5c_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Crack - This is identified by visible fractures or splits on the fan blades or housing.", waitTime);
                yield return new WaitForSeconds(waitTime);

                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line5d_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Bend - Visibly deformation of the fan blade or structure.", waitTime);
                yield return new WaitForSeconds(waitTime);

            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "In the last module, we observed the following issues while doing visual inspection")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("पिछले मॉड्यूल में, जब हमने पंखे को देखकर जाँच की, तो हमें ये समस्याएँ दिखीं।", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);

                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Burn - This could be seen as discoloration, melted component or scorch marks.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("जलना - यह रंग बदलने, हिस्सों के पिघलने या जलने के निशान से समझा जा सकता है।", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);

                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Crack - This is identified by visible fractures or splits on the fan blades or housing.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("दरार - यह पंखे की ब्लेड या बॉडी पर साफ दिखाई देने वाली टूट-फूट या दरार से पहचानी जाती है। ", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);

                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Bend - Visibly deformation of the fan blade or structure.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("टेढ़ापन - जब ब्लेड या पंखे का ढाँचा मुड़ा या टेढ़ा दिखे।", waitTime - 0.25f);
                yield return new WaitForSeconds(waitTime - 0.25f);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "In the last module, we observed the following issues while doing visual inspection.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("In the last module, we observed the following issues while doing visual inspection.", waitTime);
                yield return new WaitForSeconds(waitTime);

                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "A. Burn - This could be seen as discoloration, melted component or scorch marks")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Burn - This could be seen as discoloration, melted component or scorch marks.", waitTime);
                yield return new WaitForSeconds(waitTime);

                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Crack - This is identified by visible fractures or splits on the fan blades or housing")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Crack - This is identified by visible fractures or splits on the fan blades or housing.", waitTime);
                yield return new WaitForSeconds(waitTime);

                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Bend - Visibly deformation of the fan blade or structure")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Bend - Visibly deformation of the fan blade or structure.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }




        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {


        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_Animation1State");

            player.playerStateMachine.Initialize(player.playerStateMachine.animation2);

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
