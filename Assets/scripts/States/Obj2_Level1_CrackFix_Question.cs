using Newtonsoft.Json.Bson;
using Suburb;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.Playables;
using UnityEngine.UI;
using UnityEngine.Video;


namespace DesignPatterns.State
{
    public class Obj2_Level1_CrackFix_Question : IState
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

        public GameObject questionPanel;


        public GameObject BentBlade;
        public GameObject BentBladeObject;
        public GameObject FixedBlade;
        public GameObject bendArrow;
        public GameObject bendArrowDown;
        public TextMeshProUGUI blade3MeasurementText;
        public GameObject blade3MeasurementBG;
        public Button submitButton;
        public Button handIconUIButton;
        public Button handIconButton;
        public Button handDownIconButton;
        public int pressCountHandIcon;
        public int attemptNumber;

        public GameObject fanRegulator1;
        public GameObject fanRegulator2;
        public GameObject fanRegulator3;
        public GameObject fanRegulator4;
        public GameObject fanRegulator5;
        public GameObject fanRegulator6;

        public GameObject fanSwitchOff;
        public GameObject fanSwitchOn;

        public GameObject fanBlades;
        public GameObject fanBlades_Animation;

        public float bladeRotation;
        public float stopBladeRotation;

        public int fanRegulatorPosition;
        public float fanRegulatorMultiplier;

        public float stopTimer = 0;

        public Camera animationCamera;

        public Button workCompletedButton;

        // pass in any parameters you need in the constructors
        public Obj2_Level1_CrackFix_Question(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            FindCustom findCustom = new FindCustom();

            findCustom.findFirstGameObjectFromActiveScene("Arrows Entrance to Fan").SetActive(false);
            questionPanel = findCustom.findFirstGameObjectFromActiveScene("QuestionPanel");
            workCompletedButton = findCustom.findFirstGameObjectFromActiveScene("WorkCompletedButton").GetComponent<Button>();
            blade3MeasurementText = findCustom.findFirstGameObjectFromActiveScene("Blade 3 Measurement Question").GetComponent<TextMeshProUGUI>();
            blade3MeasurementBG = findCustom.findFirstGameObjectFromActiveScene("Blade 3 MeasurementBG Question");
            submitButton = findCustom.findFirstGameObjectFromActiveScene("NextButton").GetComponent<Button>();
            handIconButton = findCustom.findFirstGameObjectFromActiveScene("HandIconButton BladeBendFix").GetComponent<Button>();
            handDownIconButton = findCustom.findFirstGameObjectFromActiveScene("HandDownIconButton BladeBendFix").GetComponent<Button>();
            handIconUIButton = findCustom.findFirstGameObjectFromActiveScene("HandButton").GetComponent<Button>();
            BentBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend_Main");
            BentBladeObject = findCustom.findFirstGameObjectFromActiveScene("pakha_02_Bend");
            FixedBlade = findCustom.findFirstGameObjectFromActiveScene("pakha_02 BladeBendFixedCorrect");
            bendArrow = findCustom.findFirstGameObjectFromActiveScene("Arrow BladeBendFixed");
            bendArrowDown = findCustom.findFirstGameObjectFromActiveScene("ArrowDown BladeBendFixed");

            animationCamera = findCustom.findFirstGameObjectFromActiveScene("AnimationCamera").GetComponent<Camera>();

            fanRegulator1 = findCustom.findFirstGameObjectFromActiveScene("FanRegulator_1_Camera_UI_Question");
            fanRegulator2 = findCustom.findFirstGameObjectFromActiveScene("FanRegulator_2_Camera_UI_Question");
            fanRegulator3 = findCustom.findFirstGameObjectFromActiveScene("FanRegulator_3_Camera_UI_Question");
            fanRegulator4 = findCustom.findFirstGameObjectFromActiveScene("FanRegulator_4_Camera_UI_Question");
            fanRegulator5 = findCustom.findFirstGameObjectFromActiveScene("FanRegulator_5_Camera_UI_Question");

            fanSwitchOff = findCustom.findFirstGameObjectFromActiveScene("FanSwitchOff_3_UI");
            fanSwitchOn = findCustom.findFirstGameObjectFromActiveScene("FanSwitchOn_3_UI");

            fanBlades = findCustom.findFirstGameObjectFromActiveScene("Fan Crack Updated Animation").gameObject.transform.Find("Fan Crack New Animation").gameObject.transform.Find("polySurface74").gameObject.transform.Find("BladeFan_Interation").gameObject;
            fanBlades_Animation = findCustom.findFirstGameObjectFromActiveScene("Fan Crack Updated Animation").gameObject.transform.Find("Fan Crack New Animation").gameObject.transform.Find("polySurface74").gameObject.transform.Find("BladeFan").gameObject;


            bladeRotation = 0f;
            stopBladeRotation = 0f;
            fanRegulatorPosition = 1;
            fanRegulatorMultiplier = 0;

            handIconButton.onClick.RemoveAllListeners();

            submitButton.onClick.RemoveAllListeners();


            submitButton.interactable = false;

            attemptNumber = 0;
            pressCountHandIcon = 0;

            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            //QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_CrackFix_Question");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            mono.StartCoroutine(stateProcess());
        }
        


        

        public void pressedFanSwitch_UI()
        {
            GameObject.FindFirstObjectByType<AnimationEvents>().SwitchSound();

            if(fanSwitchOn.activeSelf == true)
            {
                fanSwitchOff.SetActive(true);
                fanSwitchOn.SetActive(false);
            }
            else
            {
                fanSwitchOn.SetActive(true);
                fanSwitchOff.SetActive(false);
            }
        }

        public void pressedFanRegulator_UI()
        {
            GameObject.FindFirstObjectByType<AnimationEvents>().SwitchSound();

            if (fanRegulator1.activeSelf == true)
            {
                fanRegulator2.SetActive(true);
                fanRegulator1.SetActive(false);
                fanRegulatorPosition = 2;
            }
            else if(fanRegulator2.activeSelf == true)
            {
                fanRegulator3.SetActive(true);
                fanRegulator2.SetActive(false);
                fanRegulatorPosition = 3;
            }
            else if (fanRegulator3.activeSelf == true)
            {
                fanRegulator4.SetActive(true);
                fanRegulator3.SetActive(false);
                fanRegulatorPosition = 4;
            }
            else if (fanRegulator4.activeSelf == true)
            {
                fanRegulator5.SetActive(true);
                fanRegulator4.SetActive(false);
                fanRegulatorPosition = 5;
            }
            else if (fanRegulator5.activeSelf == true)
            {
                fanRegulator1.SetActive(true);
                fanRegulator5.SetActive(false);
                fanRegulatorPosition = 1;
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
            questionPanel.transform.GetChild(0).gameObject.GetComponent<TextMeshProUGUI>().text = "Choose the right material and proceed to fix the crack blade. Make sure to disconnect the power supply from the circuit breaker first.";

            Subtitles subtitles = UnityEngine.Object.FindFirstObjectByType<Subtitles>();
            AudioClip audioClip = null;
            float waitTime = 0f;
            foreach (AudioClip c in player.VoiceOverClips)
            {
                if (c.name == "CrackFixFormative_VO_1_Obj2_Storyboard")
                {
                    audioClip = c;
                }
            }
            waitTime = audioLibrary_S3.playS3AudioClips(audioClip);
            
            yield return new WaitForSeconds(waitTime);

            //yield return new WaitForSeconds(0.25f);


            //handIconButton.onClick.RemoveAllListeners();
            //handIconButton.onClick.AddListener(pressedHandIcon);

            //handDownIconButton.onClick.RemoveAllListeners();
            //handDownIconButton.onClick.AddListener(pressedHandDownIcon);

            //handIconUIButton.onClick.RemoveAllListeners();
            //handIconUIButton.onClick.AddListener(pressedHandUIButton);

            //submitButton.onClick.RemoveAllListeners();
            //submitButton.onClick.AddListener(pressedSubmit);
            //submitButton.interactable = false;
            //handIconUIButton.interactable = true;
            //mono.StartCoroutine(showSubmitButton(true));

        }

        IEnumerator playAnimation()
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();
                        
            float waitAnimationTime = 0f;
            
            animator.SetBool("Obj2_Level1_CrackBladeFormativeBladeFixQuestion", true);

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            {
                if (clip.name == "Obj2_Level1_CrackBladeFormativeBladeFixQuestion")
                {
                    waitAnimationTime = clip.length;
                }
            }

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool("Obj2_Level1_CrackBladeFormativeBladeFixQuestion", false);

           
            
            //Exit();
        }

        

        

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {

            Ray ray2;
            RaycastHit hit2;
            ray2 = animationCamera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray2, out hit2) && Input.GetMouseButtonDown(0))
            {
                Debug.Log(hit2.collider.name);

                if (hit2.collider.name == "FanSwitch_3_UI_ClickArea")
                {
                    pressedFanSwitch_UI();
                }
                if (hit2.collider.name == "FanRegulator_3_UI_ClickArea")
                {
                    pressedFanRegulator_UI();
                }

            }


            if(fanSwitchOn.activeSelf == true)
            {
                fanBlades.SetActive(true);
                fanBlades_Animation.SetActive(false);

                if(fanRegulatorMultiplier != fanRegulatorPosition)
                {
                    fanRegulatorMultiplier = Mathf.SmoothStep(fanRegulatorMultiplier, fanRegulatorPosition, 0.00001f * Time.deltaTime);

                    if(fanRegulatorMultiplier > fanRegulatorPosition)
                    {
                        fanRegulatorMultiplier -= fanRegulatorPosition * Time.deltaTime;
                    }
                    else
                    {
                        fanRegulatorMultiplier += fanRegulatorPosition * Time.deltaTime;
                    }
                }

                bladeRotation += (270f * fanRegulatorMultiplier) * Time.deltaTime;
                fanBlades.gameObject.transform.localEulerAngles = new Vector3(fanBlades.gameObject.transform.localEulerAngles.x, bladeRotation, fanBlades.gameObject.transform.localEulerAngles.z);

                stopBladeRotation = (Mathf.Floor(bladeRotation / 360f) + (1f * fanRegulatorPosition)) * 360f;
                stopTimer = 0;

            }
            else
            {
                if (stopTimer <= ((stopBladeRotation - bladeRotation) / 360f))
                {
                    stopTimer += (Time.deltaTime / 3) * (fanRegulatorPosition);
                    float bladeRotationV = Mathf.Lerp(bladeRotation, stopBladeRotation, stopTimer / ((stopBladeRotation - bladeRotation) / 360f));

                    fanBlades.gameObject.transform.localEulerAngles = new Vector3(fanBlades.gameObject.transform.localEulerAngles.x, bladeRotationV, fanBlades.gameObject.transform.localEulerAngles.z);
                }
                else
                {
                    fanBlades.SetActive(false);
                    fanBlades_Animation.SetActive(true);

                    fanRegulatorMultiplier = 0f;
                    bladeRotation = 0f;

                    fanBlades.gameObject.transform.localEulerAngles = new Vector3(fanBlades.gameObject.transform.localEulerAngles.x, 0f, fanBlades.gameObject.transform.localEulerAngles.z);
                }
            }


        }

        public void Exit()
        {

            submitButton.GetComponent<Button>().enabled = true;
            submitButton.interactable = true;
            // code that runs when we exit the state
            Debug.Log("Exiting Obj2_Level1_CrackFix_Question");
            player.playerStateMachine.Initialize(player.playerStateMachine.bladeBendFixRulerFixQuestion);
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
