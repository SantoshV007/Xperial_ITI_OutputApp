using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;


namespace DesignPatterns.State
{
    public class Obj2_Level1_BladeBendFix_Animation1State : IState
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
        public Obj2_Level1_BladeBendFix_Animation1State(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_BladeBendFix_Animation1State");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            mono.StartCoroutine(stateProcess());
        }



        IEnumerator stateProcess()
        {
            mono.StartCoroutine(playVoiceOvers());
            mono.StartCoroutine(playAnimation());
            yield return new WaitForSeconds(1);
        }

        IEnumerator playVoiceOvers()
        {
            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line21_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("To test if the fan is working fine, we will connect the power supply to the fan again.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "To test if the fan is working fine, we will connect the power supply to the fan again.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("पंखा सही काम कर रहा है या नहीं, यह जांचने के लिए हम उसे फिर से बिजली से जोड़ेंगे।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "To test if the fan is working fine, we will connect the power supply to the fan again.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("To test if the fan is working fine, we will connect the power supply to the fan again.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }



            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line22a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Turn on the fan and observe its operation.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Turn on the fan and observe its operation.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("पंखा चालू कर उसके संचालन को देखें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Turn on the fan and observe its operation")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Turn on the fan and observe its operation.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }


            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line22b_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Listen for unusual noise or vibration.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Listen for unusual noise or vibration. Check if the fan wobbles excessively.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("असामान्य आवाज़ या कंपन पर ध्यान दें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Listen for unusual noise or vibration.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Listen for unusual noise or vibration.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }



            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line22c_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Check if the fan wobbles excessively.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Check if the fan wobbles excessively.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("देखें कि पंखा अधिक तो नहीं हिल रहा।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Check if the fan wobbles excessively.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Check if the fan wobbles excessively.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }



            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line22d_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("There is no such issue right now. But If wobbling persists", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "There is no such issue right now. But If wobbling persists")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("अभी कोई समस्या नहीं, पर अगर पंखा हिलता रहे", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "There is no such issue right now. But If wobbling persists")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("There is no such issue right now. But If wobbling persists", waitTime);
                yield return new WaitForSeconds(waitTime);
            }



            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line22e_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Disconnect the power supply, adjust the blades and test again.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Disconnect the power supply, adjust the blades and test again.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("बिजली बंद करें, ब्लेड समायोजित करें और दोबारा जांचें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Disconnect the power supply, adjust the blades and test again.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Disconnect the power supply, adjust the blades and test again.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }


            //waitTime = 0f;
            //foreach (AudioClip c in player.VoiceOverClips)
            //{
            //    if (c.name == "Line23_Obj2_Storyboard")
            //    {
            //        audioClip = c;
            //    }
            //}
            //waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //subtitles.showSubtitle("If blades are already adjusted and the fan is still wobbling, it shows that it has weight balance issue. Use blade balance kit to fix this issue.", waitTime);
            //yield return new WaitForSeconds(waitTime);


            if (CommonScript.Languagesstr == "english")
            {
                waitTime = 0f;
                // foreach (AudioClip c in player.VoiceOverClips)
                // {
                //     if (c.name == "Line24_Obj2_Storyboard")
                //     {
                //         audioClip = c;
                //     }
                // }
                // waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                // //subtitles.showSubtitle("Note that we should regularly clean blades to prevent uneven weight distribution due to dust build up.", waitTime);
                // yield return new WaitForSeconds(waitTime);
                // audioClip = null;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Some technicians prefer to remove the blade first.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Some technicians prefer to remove the blade first.", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);
                subtitles.showSubtitle("If so, loosen the screws with a screwdriver, detach the blades,", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);
                subtitles.showSubtitle("and place it on a flat, stable surface for repair.", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);



                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Gently realign the bent blade and ensure it is straight and level.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Gently realign the bent blade and ensure it is straight and level.", waitTime);
                yield return new WaitForSeconds(waitTime);

                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Avoid excessive force to prevent further damage.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Avoid excessive force to prevent further damage.", waitTime);
                yield return new WaitForSeconds(waitTime);

                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Recheck alignment. Once aligned, reattach the blades with a screwdriver. Tighten the screws securely—without over-tightening.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Recheck alignment. Once aligned, reattach the blades with a screwdriver.", waitTime / 2f);
                yield return new WaitForSeconds(waitTime / 2f);
                subtitles.showSubtitle("Tighten the screws securely—without over-tightening.", waitTime / 2f);
                yield return new WaitForSeconds(waitTime / 2f);

                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "If bend is more than 2 cm, the blade must be replaced. Correction is unsafe.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("If bend is more than 2 cm, the blade must be replaced. Correction is unsafe.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Note that regularly clean blades to prevent uneven weight distribution due to the dust buildup.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("धूल से वजन असंतुलित न हो, इसलिए ब्लेड नियमित रूप से साफ करें।", waitTime);
                yield return new WaitForSeconds(waitTime);

                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "If bend is more than 2 cm, the blade must be replaced. Correction is unsafe.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("ध्यान दें: अगर ब्लेड 2 सेमी से अधिक टेढ़ा है, तो उसे बदलें। सीधा करना सुरक्षित नहीं है ।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Note that regularly clean blades to prevent uneven weight distribution due to the dust buildup.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("धूल से वजन असंतुलित न हो, इसलिए ब्लेड नियमित रूप से साफ करें।", waitTime);
                yield return new WaitForSeconds(waitTime);

                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Note that if the bend is more than 2 cm, the blade must be replaced. Correction is unsafe.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("If bend is more than 2 cm, the blade must be replaced. Correction is unsafe.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "This gives us our smart 3 check rule.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("    ", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "First, the 2 cm Check. If the bend is more than 2 cm, replace it. If 2 cm or less, Spaced out")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("    ", waitTime);
                yield return new WaitForSeconds(waitTime + 2f);
            }
            yield return new WaitForSeconds(0.5f);
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Remember — fail one check, replace. Pass all three, repair.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                //subtitles.showSubtitle("    ", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

            //Exit();
        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            FindFirstGameObject("FanFocusBlur").gameObject.SetActive(false);

            animator.SetBool("Obj2_Level1_BentBladeFixingAnimation3", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFixingAnimation3")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFixingAnimation3", false);


            waitAnimationTime = 0f;
            animator.SetBool("Obj2_Level1_BentBladeFixingAnimation4", true);
            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_BentBladeFixingAnimation4")
                {
                    waitAnimationTime = clip.length;
                }
            }
            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_BentBladeFixingAnimation4", false);

            if (CommonScript.Languagesstr == "english")
            {
                waitAnimationTime = 0f;
                animator.SetBool("Obj2_Level1_BentBladeFixingAnimation6", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_BentBladeFixingAnimation6")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_BentBladeFixingAnimation6", false);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {

                waitAnimationTime = 0f;
                animator.SetBool("Obj2_Level1_BentBladeFixingAnimation6_Hindi", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_BentBladeFixingAnimation6_Hindi")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_BentBladeFixingAnimation6_Hindi", false);

            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                waitAnimationTime = 0f;
                animator.SetBool("Obj2_Level1_BentBladeFixingAnimation6", true);
                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_BentBladeFixingAnimation6")
                    {
                        waitAnimationTime = clip.length;
                    }
                }
                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_BentBladeFixingAnimation6", false);
            }

            Exit();
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {


        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_BladeBendFix_Animation1State");
            player.playerStateMachine.Initialize(player.playerStateMachine.bladeBendFixFormativeIntroAnimation);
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
