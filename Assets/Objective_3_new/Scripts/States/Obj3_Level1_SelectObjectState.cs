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
    public class Obj3_Level1_SelectObjectState : IState
    {
        private Obj3_Level1_PlayerController player;
        private Camera fpsCamera;
        public GameObject AnimationCamera;
        public GameObject ZoomIn;
        public GameObject Zoomout;
        public GameObject BackBtn;
        public GameObject SelectObj;
        public GameObject FocusScreen;
        public GameObject InfoToolsLabel;
        Vector3 initPosition;
        public Slider horizontalrotationSlider;
        public Slider VerticalrotationSlider;
        float rotationX;
        float rotationY;
        MonoBehaviour mono;
        public GameObject NextStateBtn;

        // pass in any parameters you need in the constructors
        public Obj3_Level1_SelectObjectState(Obj3_Level1_PlayerController player)
        {
            this.player = player;
        }
        public void Enter()
        {
            mono = UnityEngine.Object.FindFirstObjectByType<Obj3_Level1_PlayerController>(FindObjectsInactive.Include);
            fpsCamera = FindFirstGameObject("FPS Camera").gameObject.GetComponent<Camera>();
            NextStateBtn = FindFirstGameObject("NextStateBtn");
            InfoToolsLabel = FindFirstGameObject("InfoToolsLabel");
            FocusScreen = FindFirstGameObject("FocusScreenfortools");
            BackBtn = FindFirstGameObject("BackFocusScreenButton");
            AnimationCamera = FindFirstGameObject("AnimationCamera");
            ZoomIn = FindFirstGameObject("ZoomInBtn");
            NextStateBtn.GetComponent<Button>().onClick.RemoveAllListeners();
            NextStateBtn.GetComponent<Button>().onClick.AddListener(() => { NextState(); });
            ZoomIn.GetComponent<Button>().onClick.RemoveAllListeners();
            ZoomIn.GetComponent<Button>().onClick.AddListener(() => { ZoominBtn(); });
            Zoomout = FindFirstGameObject("ZoomOutBtn");
            Zoomout.GetComponent<Button>().onClick.RemoveAllListeners();
            Zoomout.GetComponent<Button>().onClick.AddListener(() => { ZoomoutBtn(); });
            BackBtn.GetComponent<Button>().onClick.RemoveAllListeners();
            BackBtn.GetComponent<Button>().onClick.AddListener(() => { backdismantle(); });
            FindFirstGameObject("PanCameraBtn").SetActive(false);
            BackBtn.SetActive(false);
            ZoomIn.SetActive(false);
            Zoomout.SetActive(false);
            FocusScreen.SetActive(false);
            InfoToolsLabel.SetActive(false);
           
            // code that runs when we first enter the state
            Debug.Log("Entering Obj3_Level1_SelectObjectState");
            FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = false;
            fpsCamera.gameObject.SetActive(false);
            AnimationCamera.SetActive(true);
            horizontalrotationSlider = FindFirstGameObject("HorizontalSlider").GetComponent<Slider>();
            VerticalrotationSlider = FindFirstGameObject("VerticalSlider").GetComponent<Slider>();
            horizontalrotationSlider.gameObject.SetActive(false);
            VerticalrotationSlider.gameObject.SetActive(false);
            horizontalrotationSlider.onValueChanged.RemoveAllListeners();
            horizontalrotationSlider.onValueChanged.AddListener(delegate { HorizontalValueChange(); });
            VerticalrotationSlider.onValueChanged.RemoveAllListeners();
            VerticalrotationSlider.onValueChanged.AddListener(delegate { VerticalValueChange(); });

            AnimationCamera.transform.eulerAngles = new Vector3(51.35f, -91.03f, 0f);
            AnimationCamera.transform.position = new Vector3(33.57704f, 1.95704f, 10.58f);
            AnimationCamera.GetComponent<Camera>().fieldOfView = 60f;
            
        }
      
        public void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                // Create a ray from the camera to the mouse position
                Ray ray = AnimationCamera.GetComponent<Camera>().ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;

                // Perform the raycast
                if (Physics.Raycast(ray, out hit))
                {
                    // Check if the raycast hit a collider
                    if (hit.collider != null && hit.collider.gameObject.transform.parent.name == "tools1V1")
                    {
                        FocusScreen.SetActive(true);
                        SelectObj = hit.collider.gameObject.transform.parent.gameObject;
                        initPosition = SelectObj.transform.localPosition;                        
                        SelectObj.transform.localPosition = new Vector3(0.7f, 0.29f, 0.13f);
                        SelectObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                        SelectObj.name = hit.collider.gameObject.transform.parent.name;

                    }
                    else if (hit.collider != null && hit.collider.gameObject.transform.parent.name == "tools2V1")
                    {
                        FocusScreen.SetActive(true);
                        SelectObj = hit.collider.gameObject.transform.parent.gameObject;
                        initPosition = SelectObj.transform.localPosition;
                        SelectObj.transform.localPosition = new Vector3(0.67f, 0.31f, 0.12f);
                        SelectObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                        SelectObj.name = hit.collider.gameObject.transform.parent.name;
                    }
                    else if (hit.collider != null && hit.collider.gameObject.transform.parent.name == "tools3V1")
                    {
                        FocusScreen.SetActive(true);
                        SelectObj = hit.collider.gameObject.transform.parent.gameObject;
                        initPosition = SelectObj.transform.localPosition;
                        SelectObj.transform.localPosition = new Vector3(0.67f, 0.25f, 0.15f);
                        SelectObj.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
                        SelectObj.name = hit.collider.gameObject.transform.parent.name;
                    }
                    else if (hit.collider != null && hit.collider.gameObject.transform.parent.name == "tools4V1")
                    {
                        FocusScreen.SetActive(true);
                        SelectObj = hit.collider.gameObject.transform.parent.gameObject;
                        initPosition = SelectObj.transform.localPosition;
                        SelectObj.transform.localPosition = new Vector3(0.71f, 0.23f, 0.17f);
                        SelectObj.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
                        SelectObj.name = hit.collider.gameObject.transform.parent.name;
                    }
                    else if (hit.collider != null && hit.collider.gameObject.transform.parent.name == "tools5V1")
                    {
                        FocusScreen.SetActive(true);
                        SelectObj = hit.collider.gameObject.transform.parent.gameObject;
                        initPosition = SelectObj.transform.localPosition;
                        SelectObj.transform.localPosition = new Vector3(0.69f, 0.25f, 0.16f);
                        SelectObj.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
                        SelectObj.name = hit.collider.gameObject.transform.parent.name;
                    }
                    else if (hit.collider != null && hit.collider.gameObject.transform.parent.name == "tools6V1")
                    {
                        FocusScreen.SetActive(true);
                        SelectObj = hit.collider.gameObject.transform.parent.gameObject;
                        initPosition = SelectObj.transform.localPosition;
                        SelectObj.transform.localPosition = new Vector3(0.64f, 0.26f, 0.1f);
                        SelectObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                        SelectObj.name = hit.collider.gameObject.transform.parent.name;
                    }
                    else if (hit.collider != null && hit.collider.gameObject.transform.parent.name == "tools7V1")
                    {
                        FocusScreen.SetActive(true);
                        SelectObj = hit.collider.gameObject.transform.parent.gameObject;
                        initPosition = SelectObj.transform.localPosition;
                        SelectObj.transform.localPosition = new Vector3(0.63f, 0.22f, 0.14f);
                        SelectObj.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
                        SelectObj.name = hit.collider.gameObject.transform.parent.name;
                    }
                    else if (hit.collider != null && hit.collider.gameObject.transform.parent.name == "tools8V1")
                    {
                        FocusScreen.SetActive(true);
                        SelectObj = hit.collider.gameObject.transform.parent.gameObject;
                        initPosition = SelectObj.transform.localPosition;
                        SelectObj.transform.localPosition = new Vector3(0.72f, 0.32f, 0.15f);
                        SelectObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                        SelectObj.name = hit.collider.gameObject.transform.parent.name;
                    }
                    else if (hit.collider != null && hit.collider.gameObject.transform.parent.name == "tools9V1")
                    {
                        FocusScreen.SetActive(true);
                        SelectObj = hit.collider.gameObject.transform.parent.gameObject;
                        initPosition = SelectObj.transform.localPosition;
                        SelectObj.transform.localPosition = new Vector3(0.78f, 0.38f, 0.16f);
                        SelectObj.transform.localScale = new Vector3(0.5f, 0.5f, 0.5f);
                        SelectObj.name = hit.collider.gameObject.transform.parent.name;
                    }
                }
            }
            if (SelectObj != null)
            {
                NextStateBtn.SetActive(false);
                InfoToolsLabel.SetActive(true);
                ZoomIn.SetActive(true);
                Zoomout.SetActive(true);
                FocusScreen.SetActive(true);
                horizontalrotationSlider.gameObject.SetActive(true);
                VerticalrotationSlider.gameObject.SetActive(true);
                BackBtn.SetActive(true);
                SelectObj.transform.rotation = Quaternion.Euler(rotationX, rotationY, SelectObj.transform.localRotation.z);

            }
        }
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
        public void Exit()
        {
            // code that runs when we exit the state
            Debug.LogWarning("Exiting Obj3_Level1_SelectObjectState");
        }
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

        public void backdismantle()
        {
            NextStateBtn.SetActive(true);
            SelectObj.transform.localPosition = initPosition;
            SelectObj.transform.localScale = Vector3.one;
            SelectObj.transform.eulerAngles = Vector3.zero;
            SelectObj = null;
            //CrackBladeObj = null;
            rotationX = 0;
            rotationY = 0;
            InfoToolsLabel.SetActive(false);
            ZoomIn.SetActive(false);
            Zoomout.SetActive(false);
            horizontalrotationSlider.gameObject.SetActive(false);
            VerticalrotationSlider.gameObject.SetActive(false);
            BackBtn.SetActive(false);
            FocusScreen.SetActive(false);
            //FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = true;
            //player.playerStateMachine.TransitionTo(player.playerStateMachine.Dismantle1_1Animation1);
        }
        public void NextState()
        {
            player.isonBraker = true;
            NextStateBtn.SetActive(false);
            player.playerStateMachine.Initialize(player.playerStateMachine.obj3_Level1_Safety_Measure_BreakerAnimationState);
        }
        public void ZoominBtn()
        {
            if (AnimationCamera.GetComponent<Camera>().fieldOfView > 55 && AnimationCamera.GetComponent<Camera>().fieldOfView <= 60)
            {
                AnimationCamera.GetComponent<Camera>().fieldOfView = AnimationCamera.GetComponent<Camera>().fieldOfView - 1;
            }
        }
        public void ZoomoutBtn()
        {
            if (AnimationCamera.GetComponent<Camera>().fieldOfView >= 55 && AnimationCamera.GetComponent<Camera>().fieldOfView < 60)
            {
                AnimationCamera.GetComponent<Camera>().fieldOfView = AnimationCamera.GetComponent<Camera>().fieldOfView + 1;
            }
        }
        public void pancameraBtn()
        {
            //mono.StopAllCoroutines();
            //mono.StartCoroutine(RotateFunction(FanObj.transform.position, 45f));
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