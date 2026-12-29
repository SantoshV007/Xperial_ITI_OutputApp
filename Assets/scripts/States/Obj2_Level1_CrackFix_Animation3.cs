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
    public class Obj2_Level1_CrackFix_Animation3 : IState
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
        public Obj2_Level1_CrackFix_Animation3(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_CrackFix_Animation3");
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
                if (c.name == "CrackFix_VO_16_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("To test if the fan is working fine, we will connect the power supply to the fan again.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_17a_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Turn on the fan at a low speed by keeping regulator at 1.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_17b_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Testing at low speed ensures the repair maintains the fan's balance and safety.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_17c_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Now observe its operation.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_17d_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Listen for unusual noise or vibration. Check if the fan wobbles excessively.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_17e_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("There is no such issue right now. But If wobbling persists", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_17f_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Disconnect the power supply, adjust the blades and test again.", waitTime, false);
            yield return new WaitForSeconds(waitTime);

            waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFix_VO_18_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            subtitles.showSubtitle("Since no issue is observed at this speed,", 3.5f, false);
            yield return new WaitForSeconds(3.5f);
            subtitles.showSubtitle("turn the regulator and check if the fan operates smoothly at different speeds.", waitTime - 3.5f, false);
            yield return new WaitForSeconds(waitTime - 3.5f);




        }

        public IEnumerator PlayAnimations()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_CrackFix_Animation16", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation16")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation16", false);



            animator.SetBool("Obj2_Level1_CrackFix_Animation17", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation17")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation17", false);


            animator.SetBool("Obj2_Level1_CrackFix_Animation18", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackFix_Animation18")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackFix_Animation18", false);


            


            Exit();
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            

        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_CrackFix_Animation3");

            player.playerStateMachine.Initialize(player.playerStateMachine.crackFix_RecapVideo);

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
