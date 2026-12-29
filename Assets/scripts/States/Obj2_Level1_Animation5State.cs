using IndianFontCorrector.ConvertLanguage;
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
    public class Obj2_Level1_Animation5State : IState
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
        public Obj2_Level1_Animation5State(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_Animation5State");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            mono.StartCoroutine(stateProcess());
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
                    if (c.name == "Line15_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Check if the fan is working.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Check if the fan is working.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("जांचें कि पंखा चल रहा है या नहीं।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Check if the fan is working.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Check if the fan is working.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }



            if (CommonScript.Languagesstr == "english")
            {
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
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Now that the power supply is disconnected from the fan, let us fix it.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("अब जब पंखे की बिजली सप्लाई बंद कर दी गई है, तो चलिए इसे ठीक करते हैं।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Now that the power supply is disconnected from the fan, let us fix the fan.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Now that the power supply is disconnected from the fan, let us fix the fan.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }


            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line17a_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Before that we need to clean the fan blades with soft, damp cloth to remove dirt.", waitTime);
                yield return new WaitForSeconds(waitTime);

                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line17b_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Dust, dirt, and debris collecting on the top of the fans can make it off balance", waitTime);
                yield return new WaitForSeconds(waitTime);

                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line17c_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("as well as get into the motor or grooves and cause wiggling issues.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Before that we need to clean the fan blades with soft, damp cloth to remove dirt.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("उससे पहले हमें पंखे की ब्लेड को मुलायम, गीले कपड़े से साफ करना होगा।", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);
                subtitles.showSubtitle("पंखे पर जमी धूल और गंदगी से पंखा असंतुलित हो सकता है,", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);
                subtitles.showSubtitle("और यह मोटर या खाँचों में जाकर हिलने-डुलने की समस्या पैदा कर सकती है।", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Before that we need to clean the fan blades with soft, damp cloth to remove dirt.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Before that we need to clean the fan blades with soft, damp cloth to remove dirt.", waitTime);
                yield return new WaitForSeconds(waitTime);

                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Dust, dirt, and debris collecting on the top of the fans can make it off balance, as well as get into the motor or grooves and cause wiggling issues.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Dust, dirt, and debris collecting on the top of the fans can make it off balance", waitTime / 2f);
                yield return new WaitForSeconds(waitTime / 2f);
                subtitles.showSubtitle("as well as get into the motor or grooves and cause wiggling issues.", waitTime / 2f);
                yield return new WaitForSeconds(waitTime / 2f);
            }


        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
            FindFirstGameObject("FanFocusBlur").gameObject.SetActive(true);

            float waitAnimationTime = 0f;

            if (CommonScript.Languagesstr == "english")
            {
                animator.SetBool("Obj2_Level1_Animation5", true);

                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_Animation5")
                    {
                        waitAnimationTime = clip.length;
                    }
                }

                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_Animation5", false);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                animator.SetBool("Obj2_Level1_Animation5", true);

                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_Animation5")
                    {
                        waitAnimationTime = clip.length;
                    }
                }

                yield return new WaitForSeconds(waitAnimationTime);
                animator.SetBool("Obj2_Level1_Animation5", false);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                animator.SetBool("Obj2_Level1_Animation5", true);

                foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
                {
                    if (clip.name == "Obj2_Level1_Animation5")
                    {
                        waitAnimationTime = clip.length;
                    }
                }

                yield return new WaitForSeconds(waitAnimationTime + 2f);
                animator.SetBool("Obj2_Level1_Animation5", false);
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
            Debug.Log("Exiting Obj2_Level1_Animation5State");
            player.playerStateMachine.Initialize(player.playerStateMachine.bladeBendFix);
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
