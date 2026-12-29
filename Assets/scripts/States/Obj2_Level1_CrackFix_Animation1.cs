using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;


namespace DesignPatterns.State
{
    public class Obj2_Level1_CrackFix_Animation1 : IState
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
        public Obj2_Level1_CrackFix_Animation1(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_CrackFix_Animation1");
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

        IEnumerator RevealText(TextMeshProUGUI text, float totalRevealDuration, string originalText)
        {
            text.text = "";

            String[] originalString = originalText.Split(" ");
            float revealTimerPerCharacter = totalRevealDuration / originalString.Length;
            var numCharsRevealed = 0;
            while (numCharsRevealed < originalString.Length)
            {
                text.text += " " + originalString[numCharsRevealed]/*originalString.Substring(0, numCharsRevealed)*/;
                ++numCharsRevealed;
                yield return new WaitForSeconds(revealTimerPerCharacter);
            }
            
        }

        IEnumerator stateProcess()
        {

            mono.StartCoroutine(playVOinSeries());
            mono.StartCoroutine(PlayAnimations());

            yield return null;

        }

        private IEnumerator playVOinSeries()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_2_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Again ensure that the power supply is disconnected from the fan.", waitTime, false);
            yield return new WaitForSeconds(waitTime + 3f);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_3_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Now that the power supply is disconnected from the fan, let us fix it.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_4a_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Dismantle the fan and carefully detach the cracked blade from the fan hub.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_4b_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Ensure all parts are handled safely during removal.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_5_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Place the blade on a flat, stable surface for inspection.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_6_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("While inspecting a fan, ask yourself: Is it a tiny crack or a serious one? Even if it is tiny,", waitTime, false);
            yield return new WaitForSeconds(waitTime - 7.673f);
            subtitles.showSubtitle("we cannot leave them without fixing. Remember, even small issues can have big consequences!", waitTime, false);
            yield return new WaitForSeconds(7.673f);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_7_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("If the blade has small cracks: Prefer applying Epoxy or superglue as they are strong and durable,", waitTime, false);
            yield return new WaitForSeconds(waitTime - 5.196f);
            subtitles.showSubtitle("making it ideal for repairing cracks in materials like plastic.", waitTime, false);
            yield return new WaitForSeconds(5.196f);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_8_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Do not use adhesives like wood glue or fevicol as metal blades experience a lot of stress", waitTime, false);
            yield return new WaitForSeconds(waitTime - 6.009f);
            subtitles.showSubtitle("and require high strength bonding, which wood glue or fevicol cannot provide.", waitTime, false);
            yield return new WaitForSeconds(6.009f);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_9_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Now its your turn!", waitTime);
            yield return new WaitForSeconds(waitTime);



        }

        public IEnumerator PlayAnimations()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_CrackFix_Animation2", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation2")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation2", false);



            animator.SetBool("Obj2_Level1_CrackFix_Animation3", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation3")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation3", false);


            animator.SetBool("Obj2_Level1_CrackFix_Animation4", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation4")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation4", false);


            animator.SetBool("Obj2_Level1_CrackFix_Animation5", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation5")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation5", false);


            animator.SetBool("Obj2_Level1_CrackFix_Animation6", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation6")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation6", false);


            animator.SetBool("Obj2_Level1_CrackFix_Animation7", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation7")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation7", false);


            animator.SetBool("Obj2_Level1_CrackFix_Animation8", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation8")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation8", false);


            animator.SetBool("Obj2_Level1_CrackFix_Animation9", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation9")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation9", false);


            Exit();
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_CrackFix_Animation1");

            player.playerStateMachine.Initialize(player.playerStateMachine.crackFix_ToolSelection_Question);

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
