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
    public class Obj2_Level1_CrackFix_Animation2 : IState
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
        public Obj2_Level1_CrackFix_Animation2(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_CrackFix_Animation2");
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
                if (c.name == "CrackFix_VO_10_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Gently press the two sides together and hold for a few seconds.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_11_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Allow the adhesive to cure for the recommended time (typically 24 hours for epoxy).", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_12_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Let us say the crack is fixed. In this case, once the adhesive is cured, sand the repaired area to ensure it is smooth.", waitTime, false);
            yield return new WaitForSeconds(waitTime - 7.711f);

            subtitles.showSubtitle("Apply matching paint to restore the blade’s appearance and protect the repair. The fan blade is fixed.", waitTime, false);
            yield return new WaitForSeconds(7.711f);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_13_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Now what would you do if you observe that the crack in a fan blade has worsened after initial repair?", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_14_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Obviously, replace the blade with the new blade of the same brand.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_15_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Reattach the blade repaired or new securely to the fan hub.", 5f, false);
            yield return new WaitForSeconds(5f);
            subtitles.showSubtitle(" ", waitTime - 5f, false);
            yield return new WaitForSeconds(waitTime - 5f);


        }

        public IEnumerator PlayAnimations()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_CrackFix_Animation10", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation10")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation10", false);



            animator.SetBool("Obj2_Level1_CrackFix_Animation11", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation11")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation11", false);


            animator.SetBool("Obj2_Level1_CrackFix_Animation12", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation12")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation12", false);


            animator.SetBool("Obj2_Level1_CrackFix_Animation13", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation13")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation13", false);


            animator.SetBool("Obj2_Level1_CrackFix_Animation14", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation14")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation14", false);


            animator.SetBool("Obj2_Level1_CrackFix_Animation15", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation15")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation15", false);



            Exit();
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_CrackFix_Animation2");

            player.playerStateMachine.Initialize(player.playerStateMachine.crackFix_Animation3);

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
