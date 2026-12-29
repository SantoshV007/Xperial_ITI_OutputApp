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
    public class Obj2_Level1_Animation2State : IState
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
        public Obj2_Level1_Animation2State(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_Animation2State");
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
            // if (CommonScript.Languagesstr == "english")
            // {
            //     foreach (AudioClip c in player.VoiceOverClips)
            //     {
            //         if (c.name == "Line6_Obj2_Storyboard")
            //         {
            //             audioClip = c;
            //         }
            //     }
            //     waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //     subtitles.showSubtitle("Now let us see how to fix a fan that has a bent blade.", waitTime);
            //     yield return new WaitForSeconds(waitTime);
            // }
            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "We can observe that this fan has a bent blade.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("We can observe that this fan has a bent blade.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Now let us see how to fix a fan that has a bend or a crack blade.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("अब देखते हैं कि टेढ़ी ब्लेड वाले पंखे को कैसे ठीक करें।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Now let us see how to fix a fan that has a bend blade.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Now let us see how to fix a fan that has a bend blade.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }

            //foreach (AudioClip c in player.VoiceOverClips)
            //{
            //    if (c.name == "Line7_Obj2_Storyboard")
            //    {
            //        audioClip = c;
            //    }
            //}
            //waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            //subtitles.showSubtitle("Lets have a closer look. We are using tools like flashlight or magnifier here.", waitTime);
            //yield return new WaitForSeconds(waitTime);


            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line8_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Here we can observe the misalignment in the blades or in other words, one of the blades is bending.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Here we can observe the misalignment in the blades or in other words, one of the blades is bending.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("यहाँ हम देख सकते हैं कि ब्लेड सही लाइन में नहीं हैं, यानी एक ब्लेड टेढ़ी हो गई है।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Here we can observe the misalignment in the blades or in other words, one of the blades is bending.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Here we can observe the misalignment in the blades or in other words, one of the blades is bending.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }


            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line9_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle(" ", 1f);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Generally, this is because of the following reasons. Either the fan is mishandled while getting installed or the fan in itself is of poor material quality.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("आमतौर पर इसके ये कारण हो सकते हैं, पंखा लगाते समय गलत तरीके से संभाला गया हो या फिर पंखे की क्वालिटी खराब हो।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Generally, this is because of the following reasons. Either the fan is mishandled while getting installed or the fan in itself is of poor material quality.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle(" ", 1f);
                yield return new WaitForSeconds(waitTime);
            }


            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line10a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("As a result of this misalignment, the fan produces unusual noises during operation. ", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "As a result of this misalignment, the fan produces unusual noises during operation.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("इस गड़बड़ी की वजह से पंखा चलते समय अजीब आवाज करता है।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "As a result of this misalignment, the fan produces unusual noises during operation.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("As a result of this misalignment, the fan produces unusual noises during operation. ", waitTime);
                yield return new WaitForSeconds(waitTime);
            }


            yield return new WaitForSeconds(1f);

            foreach (AudioClip c in player.SoundEffectClips)
            {
                if (c.name == "old-fan-sound")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip); /// Added time for showing fan moving with noise.
            yield return new WaitForSeconds(waitTime);



            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line10b_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Or there is a possibility that the airflow is reduced.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "As a result of this misalignment, the fan produces unusual noises during operation.b")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("या फिर हवा कम हो सकती है।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Or there is a possibility that the airflow is reduced.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Or there is a possibility that the airflow is reduced.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }


            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Have you heard of the Smart 3-Check Rule Let us use it to fix the slightly bent blade.”")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Have you heard of the Smart 3-Check Rule? Let us use it to fix the slightly bent blade.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Now, let us observe how to realign the slightly bend blades.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("अब देखते हैं कि हल्की टेढ़ी ब्लेड को कैसे सीधा किया जाए।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Now, let us observe how to realign the slightly bend blades.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Let us observe how to realign the slightly bent blades.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }



        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            if (CommonScript.Languagesstr == "english")
            {

                animator.SetBool("Obj2_Level1_Animation2", true);

                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_Animation2")
                    {
                        waitAnimationTime = clip.length;
                    }
                }

                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_Animation2", false);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {

                animator.SetBool("Obj2_Level1_Animation2_Hindi", true);

                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_Animation2_Hindi")
                    {
                        waitAnimationTime = clip.length;
                    }
                }

                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_Animation2_Hindi", false);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {

                animator.SetBool("Obj2_Level1_Animation2_Telugu", true);

                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_Animation2_Telugu")
                    {
                        waitAnimationTime = clip.length;
                    }
                }

                yield return new WaitForSeconds(waitAnimationTime + 2f);
                animator.SetBool("Obj2_Level1_Animation2_Telugu", false);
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
            Debug.Log("Exiting Obj2_Level1_Animation2State");
            player.playerStateMachine.Initialize(player.playerStateMachine.animation4);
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
