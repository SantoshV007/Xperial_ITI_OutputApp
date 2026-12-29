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
using IndianFontCorrector.ConvertLanguage;


namespace DesignPatterns.State
{
    public class Obj2_Level1_Animation4State : IState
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
        public Obj2_Level1_Animation4State(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_Animation4State");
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

            if (CommonScript.Languagesstr == "Hindi")
            {
                FindCustom findCustom = new FindCustom();
                ConvertLang.SetLanguage(Language.Hindi);
                string subtitle_Text = ConvertLang.Convert("बिजली बंद करें।");
                findCustom.findFirstGameObjectFromActiveScene("Step 1").transform.Find("DescImage").Find("Text (TMP)").gameObject.GetComponent<TextMeshProUGUI>().text = subtitle_Text;

                ConvertLang.SetLanguage(Language.Hindi);
                subtitle_Text = ConvertLang.Convert("देखो कि पंखे में बिजली आ रही है या नहीं।");
                findCustom.findFirstGameObjectFromActiveScene("Step 2").transform.Find("DescImage").Find("Text (TMP)").gameObject.GetComponent<TextMeshProUGUI>().text = subtitle_Text;

                ConvertLang.SetLanguage(Language.Hindi);
                subtitle_Text = ConvertLang.Convert("पंखा साफ करो।");
                findCustom.findFirstGameObjectFromActiveScene("Step 3").transform.Find("DescImage").Find("Text (TMP)").gameObject.GetComponent<TextMeshProUGUI>().text = subtitle_Text;

                ConvertLang.SetLanguage(Language.Hindi);
                subtitle_Text = ConvertLang.Convert("ब्लेड की सीध मापो।");
                findCustom.findFirstGameObjectFromActiveScene("Step 4").transform.Find("DescImage").Find("Text (TMP)").gameObject.GetComponent<TextMeshProUGUI>().text = subtitle_Text;

                ConvertLang.SetLanguage(Language.Hindi);
                subtitle_Text = ConvertLang.Convert("टेढ़े ब्लेड को सीधा करो।");
                findCustom.findFirstGameObjectFromActiveScene("Step 5").transform.Find("DescImage").Find("Text (TMP)").gameObject.GetComponent<TextMeshProUGUI>().text = subtitle_Text;

                ConvertLang.SetLanguage(Language.Hindi);
                subtitle_Text = ConvertLang.Convert("सीध की जांच करो।");
                findCustom.findFirstGameObjectFromActiveScene("Step 6").transform.Find("DescImage").Find("Text (TMP)").gameObject.GetComponent<TextMeshProUGUI>().text = subtitle_Text;

                ConvertLang.SetLanguage(Language.Hindi);
                subtitle_Text = ConvertLang.Convert("बिजली जोड़ो।");
                findCustom.findFirstGameObjectFromActiveScene("Step 7").transform.Find("DescImage").Find("Text (TMP)").gameObject.GetComponent<TextMeshProUGUI>().text = subtitle_Text;

                ConvertLang.SetLanguage(Language.Hindi);
                subtitle_Text = ConvertLang.Convert("देखो पंखा चल रहा है या नहीं।");
                findCustom.findFirstGameObjectFromActiveScene("Step 8").transform.Find("DescImage").Find("Text (TMP)").gameObject.GetComponent<TextMeshProUGUI>().text = subtitle_Text;

                ConvertLang.SetLanguage(Language.Hindi);
                subtitle_Text = ConvertLang.Convert("स्तर पूरा हुआ!");
                findCustom.findFirstGameObjectFromActiveScene("LevelCompleteCanvas").transform.Find("FormativeIntro_UIScreen").Find("FormativeIntroTxt").gameObject.GetComponent<TextReveal>().revealText = subtitle_Text;

            }

            float waitTime = 0f;

            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line13_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Now, we have to keep in mind that whenever we are fixing", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);
                subtitles.showSubtitle("an electrical gadget, we have to take care of the safety measures.", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);
                subtitles.showSubtitle("We need to disconnect power supply to the fan.", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "Now, we have to keep in mind that whenever we are fixing")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                waitTime = waitTime - 0.5f; // Adjusting for subtitle display time
                subtitles.showSubtitle("अब हमें यह ध्यान में रखना होगा कि जब भी हम किसी विद्युत उपकरण", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);
                subtitles.showSubtitle("की मरम्मत कर रहे हों, तो हमें सुरक्षा उपायों का विशेष ध्यान रखना चाहिए।", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);
                subtitles.showSubtitle("हमें पंखे की बिजली सप्लाई बंद करनी होगी।", waitTime / 3f);
                yield return new WaitForSeconds(waitTime / 3f);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "Keep in mind that whenever we are fixing an electrical gadget, we have to take care of the safety measures.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("Now, we have to keep in mind that whenever we are fixing", waitTime / 2f);
                yield return new WaitForSeconds(waitTime / 2f);
                subtitles.showSubtitle("an electrical gadget, we have to take care of the safety measures.", waitTime / 2f);
                yield return new WaitForSeconds(waitTime / 2f);

                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "We need to disconnect power supply to the fan.")
                    {
                        audioClip = c;
                    }
                }

                subtitles.showSubtitle("We need to disconnect power supply to the fan.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }


            if (CommonScript.Languagesstr == "english")
            {
                foreach (AudioClip c in player.VoiceOverClips)
                {
                    if (c.name == "Line14_Obj2_Storyboard")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("We will flip the breaker connecting to the room with this fan in off position.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Hindi")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.HindiVoiceOverClips)
                {
                    if (c.name == "We will flip the breaker connecting to the room with this fan in off position.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("हम उस ब्रेकर को फ्लिप करेंगे जो इस पंखे वाले कमरे से जुड़ा है, और उसे बंद स्थिति में लाएंगे।", waitTime);
                yield return new WaitForSeconds(waitTime);
            }
            else if (CommonScript.Languagesstr == "Telugu")
            {
                audioClip = null;
                waitTime = 0f;
                foreach (AudioClip c in player.TeluguVoiceOverClips)
                {
                    if (c.name == "We will flip the breaker connecting to the room with this fan in off position.")
                    {
                        audioClip = c;
                    }
                }
                waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
                subtitles.showSubtitle("We will flip the breaker connecting to the room with this fan in off position.", waitTime);
                yield return new WaitForSeconds(waitTime);
            }






        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool("Obj2_Level1_Animation4", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_Animation4")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_Animation4", false);
            Exit();
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {


        }

        public void Exit()
        {
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_Animation4State");
            player.playerStateMachine.Initialize(player.playerStateMachine.animation5);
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
