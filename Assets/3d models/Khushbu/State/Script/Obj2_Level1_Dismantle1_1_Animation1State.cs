// Import necessary Unity and other libraries.
using Suburb;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

namespace DesignPatterns.State
{
    // A state class for handling the dismantling animation and user interaction in Level 1.
    public class Obj2_Level1_Dismantle1_1_Animation1State : IState
    {
        // Reference to the main player controller.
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
        public GameObject AnimationCamera;
        public GameObject FanObj;
        public GameObject ZoomIn;
        public GameObject Zoomout;
        public GameObject pancamera;

        // pass in any parameters you need in the constructors
        public Obj2_Level1_Dismantle1_1_Animation1State(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        // The method called when entering this state.
        public void Enter()
        {
            // Find and assign references to various game objects.
            FanObj = FindFirstGameObject("fan Dismantle");
            AnimationCamera = FindFirstGameObject("AnimationCamera");
            ZoomIn = FindFirstGameObject("ZoomInBtn");
            ZoomIn.GetComponent<Button>().onClick.RemoveAllListeners();
            ZoomIn.GetComponent<Button>().onClick.AddListener(() => { ZoominBtn(); });
            Zoomout = FindFirstGameObject("ZoomOutBtn");
            Zoomout.GetComponent<Button>().onClick.RemoveAllListeners();
            Zoomout.GetComponent<Button>().onClick.AddListener(() => { ZoomoutBtn(); });
            pancamera = FindFirstGameObject("PanCameraBtn");
            pancamera.GetComponent<Button>().onClick.RemoveAllListeners();
            pancamera.GetComponent<Button>().onClick.AddListener(() => { pancameraBtn(); });
            pancamera.SetActive(false);
            ZoomIn.SetActive(false);
            Zoomout.SetActive(false);
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            //TemplateData = Resources.Load<Leve1TemplateData>("Data/Levl1TemplateData");
            QualitySettings.SetQualityLevel(2, false);
            // code that runs when we first enter the state
            Debug.Log("Entering Obj2_Level1_Dismantle1_1_Animation1State");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            // Start the main state process coroutine.
            mono.StartCoroutine(stateProcess());
        }
        IEnumerator stateProcess()
        {
            // Check for a specific animation state and play the corresponding animation.
            if (CommonScript.DismantleFanCurrentAnimation == "Dismantle1_1_StaticAnimation")
            {
                mono.StartCoroutine(playAnimation("Obj2_Level1_Dismantle1_1_StaticAnimation"));
                yield return new WaitForSeconds(1.5f);
                FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = false;
            }
            else
            {
                // Play the standard animation.
                //mono.StartCoroutine(playVoiceOvers());
                mono.StartCoroutine(playAnimation("Obj2_Level1_Dismantle1_1_Animation1State"));
                yield return new WaitForSeconds(10f);
                FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = false;
            }
         
        }

        // Coroutine to play voice-overs with subtitles.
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

        // Coroutine to play an animation.
        IEnumerator playAnimation(string AnimationName)
        {
            Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

            float waitAnimationTime = 0f;

            animator.SetBool(AnimationName, true);

            //foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
            //{
            //    if (clip.name == "Obj2_Level1_Dismantle1_1_Animation1")
            //    {
            //        waitAnimationTime = clip.length;
            //    }
            //}

            yield return new WaitForSeconds(waitAnimationTime);
            animator.SetBool(AnimationName, false);
            //Exit();
        }

        // per-frame logic, include condition to transition to a new state
        public void Update()
        {
            // Check if the left mouse button is clicked.
            if (Input.GetMouseButtonDown(0))
            {
                // Create a ray from the camera to the mouse position.
                Ray ray = AnimationCamera.GetComponent<Camera>().ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                // Perform the raycast to detect object clicks.
                if (Physics.Raycast(ray, out hit))
                {
                    // Check if the raycast hit a specific collider and transition to a new state.
                    if (hit.collider != null && hit.collider.gameObject.tag == "MotorStator")
                    {
                        CommonScript.DismantleSelectPart = hit.collider.gameObject.tag;
                        player.playerStateMachine.TransitionTo(player.playerStateMachine.Fanpart_Dismantle1_1);

                    }
                    else if (hit.collider != null && hit.collider.gameObject.tag == "CrackBlade")
                    {
                        CommonScript.DismantleSelectPart = hit.collider.gameObject.tag;
                        player.playerStateMachine.TransitionTo(player.playerStateMachine.Fanpart_Dismantle1_1);

                    }
                }
            }


        }

        // Method called when exiting this state.
        public void Exit()
        {
            //ZoomIn.SetActive(true);
            //Zoomout.SetActive(true);
            // code that runs when we exit the state
            Debug.LogWarning("Exiting Obj2_Level1_Dismantle1_1_Animation1State");
        }

        // Coroutine for rotating the camera around a pivot point.
        IEnumerator RotateFunction(Vector3 pivotPos, float degree)
        {
            float timeSinceStarted = 0f;
            while (true)
            {
                timeSinceStarted += Time.deltaTime * 1f;
                AnimationCamera.transform.RotateAround(pivotPos, Vector3.up, degree * Time.deltaTime);
                // If the object has arrived, stop the coroutine
                if (timeSinceStarted >= 0.45f)
                {
                    yield break;
                }

                // Otherwise, continue next frame
                yield return null;
            }
        }
        
        // Method to zoom in the camera's field of view.
        public void ZoominBtn()
        {
            if (AnimationCamera.GetComponent<Camera>().fieldOfView > 35 && AnimationCamera.GetComponent<Camera>().fieldOfView <= 54)
            {
                AnimationCamera.GetComponent<Camera>().fieldOfView = AnimationCamera.GetComponent<Camera>().fieldOfView - 1;
            }
        }

        // Method to zoom out the camera's field of view.
        public void ZoomoutBtn()
        {
            if (AnimationCamera.GetComponent<Camera>().fieldOfView >= 35 && AnimationCamera.GetComponent<Camera>().fieldOfView < 54)
            {
                AnimationCamera.GetComponent<Camera>().fieldOfView = AnimationCamera.GetComponent<Camera>().fieldOfView + 1;
            }
        }

        // Method to start a camera panning coroutine.
        public void pancameraBtn()
        {
            FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = false;
            mono.StopAllCoroutines();
            mono.StartCoroutine(RotateFunction(FanObj.transform.position, 45f));
        }

        // Helper method to find a GameObject by name, including inactive ones.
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