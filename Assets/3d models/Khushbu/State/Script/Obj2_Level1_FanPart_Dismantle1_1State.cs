// Import necessary Unity and other libraries.
using Suburb;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace DesignPatterns.State
{
    // A state class for handling the dismantling animation and user interaction for specific fan parts.
    public class Obj2_Level1_FanPart_Dismantle1_1State : IState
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
        public GameObject BackDismantleBtn;
        public GameObject SelectObj;
        public Slider horizontalrotationSlider;
        public Slider VerticalrotationSlider;
        float rotationX;
        float rotationY;

        // pass in any parameters you need in the constructors
        public Obj2_Level1_FanPart_Dismantle1_1State(Obj2_Level1_PlayerController player)
        {
            this.player = player;
        }

        public void Enter()
        {
            // Find and assign references to various UI elements and game objects.
            BackDismantleBtn = FindFirstGameObject("BackDismantleButton");
            FanObj = FindFirstGameObject("fan Dismantle");
            AnimationCamera = FindFirstGameObject("AnimationCamera");
            ZoomIn = FindFirstGameObject("ZoomInBtn");
            ZoomIn.GetComponent<Button>().onClick.RemoveAllListeners();
            ZoomIn.GetComponent<Button>().onClick.AddListener(() => { ZoominBtn(); });
            Zoomout = FindFirstGameObject("ZoomOutBtn");
            Zoomout.GetComponent<Button>().onClick.RemoveAllListeners();
            Zoomout.GetComponent<Button>().onClick.AddListener(() => { ZoomoutBtn(); });
            BackDismantleBtn.GetComponent<Button>().onClick.RemoveAllListeners();
            BackDismantleBtn.GetComponent<Button>().onClick.AddListener(() => { backdismantle(); });
            FindFirstGameObject("PanCameraBtn").SetActive(false);
            BackDismantleBtn.SetActive(true);
            ZoomIn.SetActive(true);
            Zoomout.SetActive(true);
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            QualitySettings.SetQualityLevel(2, false);
            // Log a message upon entering the state.
            Debug.Log("Entering Obj2_Level1_MotorStator_Dismantle1_1State");
            simplePlayerController = UnityEngine.Object.FindFirstObjectByType<SimplePlayerController>(FindObjectsInactive.Include);
            mono = UnityEngine.Object.FindFirstObjectByType<Obj2_Level1_PlayerController>(FindObjectsInactive.Include);
            audioLibrary_S3 = UnityEngine.Object.FindFirstObjectByType<AudioLibrary>();
            FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = false;

            // Set up sliders for rotation control.
            horizontalrotationSlider = FindFirstGameObject("HorizontalSlider").GetComponent<Slider>();
            VerticalrotationSlider = FindFirstGameObject("VerticalSlider").GetComponent<Slider>();
            horizontalrotationSlider.gameObject.SetActive(true);
            VerticalrotationSlider.gameObject.SetActive(true);
            horizontalrotationSlider.onValueChanged.RemoveAllListeners();
            horizontalrotationSlider.onValueChanged.AddListener(delegate { HorizontalValueChange(); });
            VerticalrotationSlider.onValueChanged.RemoveAllListeners();
            VerticalrotationSlider.onValueChanged.AddListener(delegate { VerticalValueChange(); });

            // Deactivate various fan parts to focus on the selected one.
            FindFirstGameObject("BladeFan").gameObject.SetActive(false);
            FindFirstGameObject("1").gameObject.SetActive(false);
            FindFirstGameObject("2").gameObject.SetActive(false);
            FindFirstGameObject("5").gameObject.SetActive(false);
            FindFirstGameObject("6").gameObject.SetActive(false);
            FindFirstGameObject("7").gameObject.SetActive(false);
            FindFirstGameObject("9").gameObject.SetActive(false);
            FindFirstGameObject("10").gameObject.SetActive(false);
            FindFirstGameObject("11").gameObject.SetActive(false);
            FindFirstGameObject("8").gameObject.SetActive(false);

            // Activate and position the selected fan part based on the common script.
            if (CommonScript.DismantleSelectPart == "MotorStator")
            {
                SelectObj = FindFirstGameObject("8");
                SelectObj.SetActive(true);
                horizontalrotationSlider.value = -180f;
                VerticalrotationSlider.value = 90f;
            }
            else if (CommonScript.DismantleSelectPart == "CrackBlade")
            {
                FindFirstGameObject("BladeFan").gameObject.SetActive(true);
                FindFirstGameObject("Dismantlefanblade2").gameObject.SetActive(false);
                FindFirstGameObject("Dismantlefanblade3").gameObject.SetActive(false);
                SelectObj = FindFirstGameObject("CrackBladeforDismantle");
                SelectObj.transform.localPosition = new Vector3(-0.12f, 1f, 0.28f);
                horizontalrotationSlider.value = -180f;
                VerticalrotationSlider.value = -74f;
            }
            // Set initial camera position and field of view.
            AnimationCamera.transform.eulerAngles = new Vector3(-4f, 11.3f, 0f);
            AnimationCamera.transform.position = new Vector3(36.36f, 2.8f, 8.6f);
            AnimationCamera.GetComponent<Camera>().fieldOfView = 20f;
        }

        // Update method is called once per frame.
        public void Update()
        {
            // Rotate the selected object based on slider values.
            if (SelectObj != null)
            {
                if (CommonScript.DismantleSelectPart == "MotorStator")
                {
                    SelectObj.transform.rotation = Quaternion.Euler(rotationX, rotationY, SelectObj.transform.localRotation.z);
                }
                else if (CommonScript.DismantleSelectPart == "CrackBlade")
                {
                    SelectObj.transform.rotation = Quaternion.Euler(rotationX, rotationY, -106.376f);
                }
            }
        }
        
        // Handle changes in the horizontal rotation slider.
        public void HorizontalValueChange()
        {
            if (SelectObj == null)
            {
                return;
            }
            Debug.Log(horizontalrotationSlider.value);
            rotationY = horizontalrotationSlider.value;
            //m.StopAllCoroutines();
            //m.StartCoroutine(HorizontalRotateFunction(horizontalrotationSlider.value));
        }

        // Handle changes in the vertical rotation slider.
        public void VerticalValueChange()
        {
            if (SelectObj == null)
            {
                return;
            }
            Debug.Log(VerticalrotationSlider.value);
            rotationX = VerticalrotationSlider.value;
            //m.StopAllCoroutines();
            //m.StartCoroutine(VerticalRotateFunction(VerticalrotationSlider.value));
        }

        // Method called when exiting this state.
        public void Exit()
        {
            // code that runs when we exit the state
            Debug.LogWarning("Exiting Obj2_Level1_MotorStator_Dismantle1_1State");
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

        // Method to handle the "back" button functionality.
        public void backdismantle()
        {
            CommonScript.DismantleFanCurrentAnimation = "Dismantle1_1_StaticAnimation";
            //CrackBladeObj = null;
            rotationX = 0;
            rotationY = 0;
            //FindFirstGameObject("CrackBladeforDismantle").transform.rotation = Quaternion.Euler(rotationX, rotationY, CrackBladeObj.transform.localRotation.z);
            FindFirstGameObject("CrackBladeforDismantle").transform.localEulerAngles = Vector3.zero;
            horizontalrotationSlider.gameObject.SetActive(false);
            VerticalrotationSlider.gameObject.SetActive(false);
            BackDismantleBtn.SetActive(false);
            FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = true;
            player.playerStateMachine.TransitionTo(player.playerStateMachine.Dismantle1_1Animation1);
        }
        
        // Method to zoom in the camera's field of view.
        public void ZoominBtn()
        {
            if (AnimationCamera.GetComponent<Camera>().fieldOfView > 15 && AnimationCamera.GetComponent<Camera>().fieldOfView <= 25)
            {
                AnimationCamera.GetComponent<Camera>().fieldOfView = AnimationCamera.GetComponent<Camera>().fieldOfView - 1;
            }
        }
        
        // Method to zoom out the camera's field of view.
        public void ZoomoutBtn()
        {
            if (AnimationCamera.GetComponent<Camera>().fieldOfView >= 15 && AnimationCamera.GetComponent<Camera>().fieldOfView < 25)
            {
                AnimationCamera.GetComponent<Camera>().fieldOfView = AnimationCamera.GetComponent<Camera>().fieldOfView + 1;
            }
        }

        // Method to start a camera panning coroutine.
        public void pancameraBtn()
        {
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