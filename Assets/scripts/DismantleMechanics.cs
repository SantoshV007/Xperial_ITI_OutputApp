using System.Linq;
using System;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class DismantleMechanics : MonoBehaviour
{
    [SerializeField]
    private bool isolateAppliance = false;

    [SerializeField]
    public bool isApplianceIsolated = false;

    [SerializeField]
    private Vector3 isolationBoxCenterPosition = new Vector3(5000f, 5000f, 5000f);
    private Vector3 isolationPositionOffset = Vector3.zero;
    private Vector3 isolationApplianceOriginPosition = Vector3.zero;
    private GameObject isolatedDuplicateAppliance = null;

    [SerializeField]
    public float GAP_BETWEEN_PARTS = 0.03f;

    [SerializeField]
    public Camera DismantleViewCamera;

    [SerializeField]
    public Button DismantleButton;

    [SerializeField]
    public Button AssembleButton;

    [SerializeField]
    public Button BackButton;

    [Header("Parents of zoom, pan and rotation UI and their activation buttons")]
    [SerializeField]
    public GameObject dismantleZoomUIParent;
    [SerializeField]
    public GameObject dismantlePanUIParent;
    [SerializeField]
    public GameObject dismantleRotationUIParent;

    [SerializeField]
    public Button dismantleZoomUIActivationButton;
    [SerializeField]
    public Button dismantlePanUIActivationButtont;
    [SerializeField]
    public Button dismantleRotationUIActivationButton;

    [Header("Part Rotation Control Slider")]
    [SerializeField]
    public Slider partHorizontalRotationSlider;
    [SerializeField]
    public Slider partVerticalRotationSlider;
    [SerializeField]
    public Button partResetRotationButton;



    [Header("Part Pan Control Buttons")]
    [SerializeField]
    public Button partPanUpButton;
    [SerializeField]
    public Button partPanDownButton;
    [SerializeField]
    public Button partPanLeftButton;
    [SerializeField]
    public Button partPanRightButton;
    [SerializeField]
    public Button partResetPositionButton;
    [SerializeField]
    public float partPanDistance = 0.1f; // Distance to move part when pan button is pressed

    [Header("Part Zoom Control Buttons")]
    [SerializeField]
    public Button partZoomInButton;
    [SerializeField]
    public Button partZoomOutButton;
    [SerializeField]
    public Button partZoomResetButton;
    [SerializeField]
    public float zoomIncrement = 2f;
    [SerializeField]
    public float zoomInLimit;
    [SerializeField]
    public float zoomOutLimit;

    [Header("Dismantled part view slider")]
    [SerializeField]
    public Slider dismantledPartViewSlider;

    [SerializeField]
    public float dismantleTime = 5f;

    [SerializeField]
    public float nonSelectionPartDisappearTime = 0.5f;

    [SerializeField]
    public float selectedPartMoveToCenterTime = 1f;

    [SerializeField]
    public bool isPartSelectionActive = false;

    [Header("Camera Positions And Rotations")]
    [SerializeField]
    public Vector3 cameraPosition_Assembled;
    [SerializeField]
    public Vector3 cameraRotation_Assembled;
    [SerializeField]
    public Vector3 cameraPosition_Dismantled;
    [SerializeField]
    public Vector3 cameraRotation_Dismantled;


    public TagSystemController tagSystemController;

    public List<AllPartsPositionData> allPartsPositionDataList;

    public PartPositionData assembledAppliancePositionData;

    // Store the current rotation angles (in degrees)
    public float selectedPartHorizontalAngle = 0f;
    public float selectedPartVerticalAngle = 0f;

    private float cameraZoomFOVcache;
    private Vector3 selectedPartOriginalRotation;

    private Vector3 scrollOriginalParentPosition;
    private Vector3 scrollOriginalObjectsCenter;
    private bool scrollInitialized = false;
    private bool scrollUsed = false;

    private Vector3 dismantleCenterPoint;

    private Vector3 dismantledPartsEndPoint1;
    private Vector3 dismantledPartsEndPoint2;
    private Vector3 moveWithOffset_InitialOffset;
    private bool moveWithOffset_Initialized = false;

    private Coroutine delayedCallCoroutine;

    private bool observationButtonsUsed = false;

    [Header("Pairs of 3D objects and their overlay labels")]
    public Dictionary<Transform, RectTransform> partAndLabelPair = new Dictionary<Transform, RectTransform>();

    [Header("Label Settings")]
    public float dismantledPartLabelVerticalOffset = 5f; // Pixels above the 3D object's bounds
    public bool displayingPartLabel = false; // Toggle label following

    [SerializeField]
    public GameObject DismantledPartLabelPrefab; // Prefab for the label UI

    private Vector2 dismantledPartViewDragStartPos;
    private Vector2 dismantledPartViewDragStartPosPrev;
    private bool dismantledPartViewisDragging;
    private string dismantledPartViewDraggingDirection;

    [SerializeField]
    public AudioClip buttonClickSoundEffect;

    [SerializeField]
    public bool isPartMarkingOn = false;
    [SerializeField]
    public Color SelectionColor;

    [SerializeField]
    public Color MarkedColor;

    private AudioSource audioSource;

    private List<Button> allButtons;

    public List<string> MarkedPartsNames = new List<string>();

    private Vector2 swipeStartPos;
    public bool isSwiping = false;
    public bool isRotating = false;
    public float panSpeed = 0.01f;      // Adjust as needed
    public float rotationSpeed = 0.2f;  // Adjust as needed

    [SerializeField]
    public GameObject HandDragGestureAnimController;
    [SerializeField]
    public float TutorialWaitTime = 10f;
    [SerializeField]
    public float TutorialTimer = 0f;
    [SerializeField]
    public bool wasTutorialShown = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        StartProcedure();



    }

    void StartProcedure()
    {
        FindCustom findCustom = new FindCustom();

        DismantleButton.onClick.RemoveAllListeners();
        DismantleButton.onClick.AddListener(() => Dismantle(findCustom.findFirstGameObjectFromActiveScene("fan with internal part")));
        DismantleButton.onClick.AddListener(() => PlayButtonClickSound());

        tagSystemController = FindFirstObjectByType<TagSystemController>();

        audioSource = EnsureAudioSource(this.gameObject);

        allButtons = GetAllButtonsInScene();

        tagSystemController.initTagSystem();
        initDismantlePositions();

        initCollidersForParts();

        initUIButtons();

        if (isolateAppliance)
        {
            StartIsolatedApplianceProcedure();
            if (BackButton.gameObject.activeSelf == false)
            {
                ObservefullyAssembledAppliance();
            }
        }




    }

    public void StartProcedure(GameObject applianceMainObject)
    {
        FindCustom findCustom = new FindCustom();

        DismantleButton.onClick.RemoveAllListeners();
        DismantleButton.onClick.AddListener(() => Dismantle(applianceMainObject));
        DismantleButton.onClick.AddListener(() => PlayButtonClickSound());

        tagSystemController = FindFirstObjectByType<TagSystemController>();

        audioSource = EnsureAudioSource(this.gameObject);

        allButtons = GetAllButtonsInScene();

        tagSystemController.initTagSystem();
        initDismantlePositions();

        initCollidersForParts();

        initUIButtons();

        if (isolateAppliance)
        {
            StartIsolatedApplianceProcedure();
            if (BackButton.gameObject.activeSelf == false)
            {
                ObservefullyAssembledAppliance();
            }
        }




    }

    public void dismantleSetup(GameObject utilityMainObject)
    {
        DismantleButton.onClick.RemoveAllListeners();
        DismantleButton.onClick.AddListener(() => Dismantle(utilityMainObject));
        DismantleButton.onClick.AddListener(() => PlayButtonClickSound());

        tagSystemController = FindFirstObjectByType<TagSystemController>();

        audioSource = EnsureAudioSource(this.gameObject);

        allButtons = GetAllButtonsInScene();

        tagSystemController.initTagSystem();
        initDismantlePositions();

        initCollidersForParts();

        initUIButtons();

        StartCoroutine(initDismantleButton());

    }

    public IEnumerator initDismantleButton()
    {
        DismantleButton.gameObject.transform.localScale = Vector3.zero;
        DismantleButton.interactable = false;
        DismantleButton.gameObject.SetActive(true);
        DismantleButton.gameObject.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack);

        yield return new WaitForSeconds(0.5f);

        DismantleButton.interactable = true;
    }

    void StartIsolatedApplianceProcedure()
    {

        FindCustom findCustom = new FindCustom();

        // isolationPositionOffset = isolationBoxCenterPosition - tagSystemController.UtilityMachineObject.transform.position;
        // isolationApplianceOriginPosition = tagSystemController.UtilityMachineObject.transform.position;

        // isolatedDuplicateAppliance = GameObject.Instantiate(tagSystemController.UtilityMachineObject);
        // isolatedDuplicateAppliance.transform.position = isolationBoxCenterPosition;



        // foreach (Renderer renderer in isolatedDuplicateAppliance.GetComponentsInChildren<Renderer>())
        // {
        //     renderer.lightmapIndex = -1; // disable baked lightmap
        // }
        UpdateMarkedParts();
        DismantleButton.onClick.RemoveAllListeners();
        DismantleButton.onClick.AddListener(() => StartCoroutine(DismantleIsolatedAppliance()));
        DismantleButton.onClick.AddListener(() => PlayButtonClickSound());

        // tagSystemController = FindFirstObjectByType<TagSystemController>();

        // audioSource = EnsureAudioSource(this.gameObject);

        // allButtons = GetAllButtonsInScene();

        // tagSystemController.initTagSystem();
        // initDismantlePositions();

        // initCollidersForParts();

        // initUIButtons();

        // if (BackButton.gameObject.activeSelf == false)
        // {
        //     ObservefullyAssembledAppliance();
        // }


    }

    private IEnumerator DismantleIsolatedAppliance()
    {

        if (isolateAppliance)
        {
            hidePartObservationButtons();
            disableOneDismantlePartUI();

            DismantleButton.gameObject.SetActive(false);
            disableInteractionOfActionButtons();

            if (tagSystemController.currentSelectedPart != null && observationButtonsUsed == true)
            {
                ResetSelectedPartPosition();
                ResetSelectedPartRotation();
                DismantleZoomReset();

                observationButtonsUsed = false;

                yield return new WaitForSeconds(selectedPartMoveToCenterTime + 0.5f);
            }
            // UpdateMarkedParts();
            // yield return new WaitForSeconds(0.5f);
            getMarkedParts();

            isolationPositionOffset = isolationBoxCenterPosition - tagSystemController.UtilityMachineObject.transform.position;
            isolationApplianceOriginPosition = tagSystemController.UtilityMachineObject.transform.position;

            isolatedDuplicateAppliance = GameObject.Instantiate(tagSystemController.UtilityMachineObject);
            isolatedDuplicateAppliance.transform.position = isolationBoxCenterPosition;

            tagSystemController.OriginalUtilityMachineObject = tagSystemController.UtilityMachineObject;
            tagSystemController.UtilityMachineObject = isolatedDuplicateAppliance;
            tagSystemController.currentMainObject = isolatedDuplicateAppliance;
            tagSystemController.currentSelectedPart = null;



            //UpdateMarkedParts();
            StartCoroutine(waitedUpdateMarkedParts());


            audioSource = EnsureAudioSource(this.gameObject);

            allButtons = GetAllButtonsInScene();

            tagSystemController.initTagSystem();
            initCollidersForParts();
            initDismantlePositions();
            initUIButtons();

            Dismantle(isolatedDuplicateAppliance);
            isolatedDuplicateAppliance.gameObject.GetComponent<TagHolder>().isDismantled = true;
            isApplianceIsolated = true;

            tagSystemController = FindFirstObjectByType<TagSystemController>();



            // if (BackButton.gameObject.activeSelf == false)
            // {
            //     ObservefullyAssembledAppliance();
            // }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isPartSelectionActive && dismantledPartViewisDragging == false)
        {
            DetectBoxColliderClick();
        }

        DetectBoxColliderClick_PartMarkSelection();

        HandleDismantledPartsViewSliderDrag();

        swipeControl();

    }

    public void removeAllPartsMarkings()
    {
        if (tagSystemController == null)
        {
            return;
        }
        if (tagSystemController.UtilityMachineObject != null)
        {
            foreach (var tag in tagSystemController.UtilityMachineObject.transform.GetComponentsInChildren<TagHolder>())
            {
                RuntimeBoundsHighlighterAllChildren highlighter = tag.gameObject.transform.GetComponent<RuntimeBoundsHighlighterAllChildren>();
                if (highlighter != null)
                {
                    highlighter.showBounds = false;
                }
            }
        }
        if (tagSystemController.OriginalUtilityMachineObject != null)
        {
            foreach (var tag in tagSystemController.OriginalUtilityMachineObject.transform.GetComponentsInChildren<TagHolder>())
            {
                RuntimeBoundsHighlighterAllChildren highlighter = tag.gameObject.transform.GetComponent<RuntimeBoundsHighlighterAllChildren>();
                if (highlighter != null)
                {
                    highlighter.showBounds = false;
                }
            }
        }
        MarkedPartsNames.Clear();
    }

    private void swipeControl()
    {
        // Only allow swipe if a part is selected
        if (tagSystemController.currentSelectedPart == null)
            return;

        // Desktop (mouse)
        if (Application.isEditor || Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.OSXPlayer)
        {
            if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
            {
                swipeStartPos = Input.mousePosition;
                //isSwiping = true;
                //isRotating = Input.GetKey(KeyCode.LeftShift); // Hold Shift to rotate, otherwise pan
            }
            else if (Input.GetMouseButton(0) && !EventSystem.current.IsPointerOverGameObject())
            {
                Vector2 swipeDelta = (Vector2)Input.mousePosition - swipeStartPos;
                swipeStartPos = Input.mousePosition;

                if (isRotating)
                {
                    // Rotate part (horizontal = Yaw, vertical = Pitch)
                    float yaw = -swipeDelta.x * rotationSpeed;
                    float pitch = -swipeDelta.y * rotationSpeed;
                    RotateSelectedPart(selectedPartHorizontalAngle + yaw, selectedPartVerticalAngle - pitch);
                    wasTutorialShown = true;
                }
                else if (isSwiping)
                {
                    // Pan part (parallel to camera)
                    Vector3 panDir = DismantleViewCamera.transform.right * swipeDelta.x * panSpeed +
                                     DismantleViewCamera.transform.up * swipeDelta.y * panSpeed;
                    MoveSelectedPartInDirection(panDir);
                    wasTutorialShown = true;
                }
            }
            else if (Input.GetMouseButtonUp(0))
            {
                //isSwiping = false;
            }
        }
        // Mobile (touch)
        else if (Input.touchCount == 1 && !EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                swipeStartPos = touch.position;
                //isSwiping = true;
                //isRotating = false; // You can use a UI toggle or two-finger gesture for rotation if needed
            }
            else if (touch.phase == TouchPhase.Moved)
            {
                Vector2 swipeDelta = touch.position - swipeStartPos;
                swipeStartPos = touch.position;

                if (isRotating)
                {
                    float yaw = -swipeDelta.x * rotationSpeed;
                    float pitch = -swipeDelta.y * rotationSpeed;
                    RotateSelectedPart(selectedPartHorizontalAngle + yaw, selectedPartVerticalAngle - pitch);
                    wasTutorialShown = true;
                }
                else if (isSwiping)
                {
                    Vector3 panDir = DismantleViewCamera.transform.right * swipeDelta.x * panSpeed +
                                     DismantleViewCamera.transform.up * swipeDelta.y * panSpeed;
                    MoveSelectedPartInDirection(panDir);
                    wasTutorialShown = true;
                }
            }
            else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
            {
                //isSwiping = false;
            }
        }

        if (wasTutorialShown == false && (isSwiping || isRotating))
        {
            TutorialTimer += Time.deltaTime;
            if (TutorialTimer >= TutorialWaitTime)
            {
                HandDragGestureAnimController.SetActive(false);
                HandDragGestureAnimController.SetActive(true);
                wasTutorialShown = true;
            }
        }

        if (isSwiping == false && isRotating == false)
        {
            TutorialTimer = 0f;
        }
    }

    void LateUpdate()
    {
        if (displayingPartLabel && DismantleViewCamera != null)
        {
            string dismantleAxis = tagSystemController.currentMainObject.GetComponent<TagHolder>().dismantleAxis.ToString();
            foreach (var pair in partAndLabelPair)
            {
                Transform target3D = pair.Key;
                RectTransform labelRect = pair.Value;

                if (target3D == null || labelRect == null)
                {
                    if (labelRect != null)
                        labelRect.gameObject.SetActive(false);
                    continue;
                }

                Renderer rend = target3D.GetComponentInChildren<Renderer>();
                if (rend == null)
                {
                    labelRect.gameObject.SetActive(false);
                    continue;
                }

                Bounds bounds = GetRenderersWorldCenter(target3D.gameObject);

                // Get all 8 corners of the bounding box
                Vector3 min = bounds.min;
                Vector3 max = bounds.max;
                Vector3[] worldCorners = new Vector3[8];
                worldCorners[0] = new Vector3(min.x, min.y, min.z);
                worldCorners[1] = new Vector3(max.x, min.y, min.z);
                worldCorners[2] = new Vector3(min.x, min.y, max.z);
                worldCorners[3] = new Vector3(max.x, min.y, max.z);
                worldCorners[4] = new Vector3(min.x, max.y, min.z);
                worldCorners[5] = new Vector3(max.x, max.y, min.z);
                worldCorners[6] = new Vector3(min.x, max.y, max.z);
                worldCorners[7] = new Vector3(max.x, max.y, max.z);

                // Project all corners to screen space and find min/max x and min y
                float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
                float minZ = float.MaxValue;
                bool anyInFront = false;
                for (int i = 0; i < worldCorners.Length; i++)
                {
                    Vector3 screenPoint = DismantleViewCamera.WorldToScreenPoint(worldCorners[i]);
                    if (screenPoint.z > 0)
                    {
                        anyInFront = true;
                        if (screenPoint.x < minX) minX = screenPoint.x;
                        if (screenPoint.x > maxX) maxX = screenPoint.x;
                        if (screenPoint.y < minY) minY = screenPoint.y;
                        if (screenPoint.y > maxY) maxY = screenPoint.y;
                        if (screenPoint.z < minZ) minZ = screenPoint.z;
                    }
                }

                // If all points are behind the camera, hide the label
                if (!anyInFront)
                {
                    labelRect.gameObject.SetActive(false);
                    continue;
                }

                // Center x, lowest y
                Vector3 labelScreenPos = new Vector3((minX + maxX) / 2f, minY - (dismantledPartLabelVerticalOffset + (labelRect.sizeDelta.y / 2)), minZ);


                if (tagSystemController.currentMainObject != null)
                {
                    if (dismantleAxis == 'x'.ToString())
                    {
                        labelScreenPos = new Vector3((minX + maxX) / 2f, minY - (dismantledPartLabelVerticalOffset + (labelRect.sizeDelta.y / 2)), minZ);
                    }
                    else if (dismantleAxis == 'y'.ToString())
                    {
                        labelScreenPos = new Vector3(minX - (dismantledPartLabelVerticalOffset + (labelRect.sizeDelta.x / 2)), (minY + maxY) / 2f, minZ);
                    }
                }

                labelRect.position = labelScreenPos;
                labelRect.gameObject.SetActive(true);

                // Optionally set label text to the target's name
                Text labelText = labelRect.GetComponentInChildren<Text>();
                if (labelText != null)
                    labelText.text = target3D.name;
            }
        }
    }

    public List<string> GetGameObjectScreenEdgeOrButtonIntersectionDirections(Camera cam, GameObject go, List<Button> uiButtons)
    {
        List<string> directions = new List<string>();
        if (cam == null || go == null)
            return directions;

        // 1. Get the 8 corners of the GameObject's world bounds
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            return directions;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        Vector3 min = bounds.min;
        Vector3 max = bounds.max;
        Vector3[] corners = new Vector3[8];
        corners[0] = new Vector3(min.x, min.y, min.z);
        corners[1] = new Vector3(max.x, min.y, min.z);
        corners[2] = new Vector3(min.x, max.y, min.z);
        corners[3] = new Vector3(max.x, max.y, min.z);
        corners[4] = new Vector3(min.x, min.y, max.z);
        corners[5] = new Vector3(max.x, min.y, max.z);
        corners[6] = new Vector3(min.x, max.y, max.z);
        corners[7] = new Vector3(max.x, max.y, max.z);

        // 2. Project all corners to screen space
        Vector2 minScreen = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 maxScreen = new Vector2(float.MinValue, float.MinValue);
        bool anyInFront = false;
        foreach (var corner in corners)
        {
            Vector3 screenPoint = cam.WorldToScreenPoint(corner);
            if (screenPoint.z > 0)
            {
                anyInFront = true;
                minScreen = Vector2.Min(minScreen, new Vector2(screenPoint.x, screenPoint.y));
                maxScreen = Vector2.Max(maxScreen, new Vector2(screenPoint.x, screenPoint.y));
            }
        }
        if (!anyInFront)
        {
            // All points are behind the camera
            directions.Add("Behind");
            return directions;
        }

        // 3. Check against screen edges
        if (minScreen.x < 0) directions.Add("Left");
        if (maxScreen.x > Screen.width) directions.Add("Right");
        if (minScreen.y < 0) directions.Add("Bottom");
        if (maxScreen.y > Screen.height) directions.Add("Top");

        // 4. Build the screen rect of the object
        Rect objectScreenRect = Rect.MinMaxRect(minScreen.x, minScreen.y, maxScreen.x, maxScreen.y);

        // 5. Check intersection with any button's screen rect
        foreach (var button in uiButtons)
        {
            if (button == null || !button.gameObject.scene.IsValid())
                continue;

            RectTransform rectTransform = button.GetComponent<RectTransform>();
            if (rectTransform == null)
                continue;

            Vector3[] btnWorldCorners = new Vector3[4];
            rectTransform.GetWorldCorners(btnWorldCorners);

            Vector2 btnMin = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 btnMax = new Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < 4; i++)
            {
                Vector2 screenPt = RectTransformUtility.WorldToScreenPoint(null, btnWorldCorners[i]);
                btnMin = Vector2.Min(btnMin, screenPt);
                btnMax = Vector2.Max(btnMax, screenPt);
            }
            Rect btnScreenRect = Rect.MinMaxRect(btnMin.x, btnMin.y, btnMax.x, btnMax.y);

            if (objectScreenRect.Overlaps(btnScreenRect, true))
            {
                // Determine which sides are intersecting
                if (objectScreenRect.xMin < btnScreenRect.xMax && objectScreenRect.xMax > btnScreenRect.xMin)
                {
                    if (objectScreenRect.xMin < btnScreenRect.xMax && objectScreenRect.xMin > btnScreenRect.xMin)
                        if (!directions.Contains("Left")) directions.Add("Left");
                    if (objectScreenRect.xMax > btnScreenRect.xMin && objectScreenRect.xMax < btnScreenRect.xMax)
                        if (!directions.Contains("Right")) directions.Add("Right");
                }
                if (objectScreenRect.yMin < btnScreenRect.yMax && objectScreenRect.yMax > btnScreenRect.yMin)
                {
                    if (objectScreenRect.yMin < btnScreenRect.yMax && objectScreenRect.yMin > btnScreenRect.yMin)
                        if (!directions.Contains("Bottom")) directions.Add("Bottom");
                    if (objectScreenRect.yMax > btnScreenRect.yMin && objectScreenRect.yMax < btnScreenRect.yMax)
                        if (!directions.Contains("Top")) directions.Add("Top");
                }
            }
        }

        return directions;
    }

    public bool IsGameObjectFullyVisibleAndNotOverlappingButtons(Camera cam, GameObject go, List<Button> uiButtons)
    {
        if (cam == null || go == null)
            return false;

        // 1. Get the 8 corners of the GameObject's world bounds
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            return false;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        Vector3 min = bounds.min;
        Vector3 max = bounds.max;
        Vector3[] corners = new Vector3[8];
        corners[0] = new Vector3(min.x, min.y, min.z);
        corners[1] = new Vector3(max.x, min.y, min.z);
        corners[2] = new Vector3(min.x, max.y, min.z);
        corners[3] = new Vector3(max.x, max.y, min.z);
        corners[4] = new Vector3(min.x, min.y, max.z);
        corners[5] = new Vector3(max.x, min.y, max.z);
        corners[6] = new Vector3(min.x, max.y, max.z);
        corners[7] = new Vector3(max.x, max.y, max.z);

        // 2. Project all corners to screen space and check if all are inside the screen
        Vector2 minScreen = new Vector2(float.MaxValue, float.MaxValue);
        Vector2 maxScreen = new Vector2(float.MinValue, float.MinValue);
        foreach (var corner in corners)
        {
            Vector3 screenPoint = cam.WorldToScreenPoint(corner);
            if (screenPoint.z < 0 ||
                screenPoint.x < 0 || screenPoint.x > Screen.width ||
                screenPoint.y < 0 || screenPoint.y > Screen.height)
            {
                return false; // Not fully visible
            }
            minScreen = Vector2.Min(minScreen, new Vector2(screenPoint.x, screenPoint.y));
            maxScreen = Vector2.Max(maxScreen, new Vector2(screenPoint.x, screenPoint.y));
        }

        // 3. Build the screen rect of the object
        Rect objectScreenRect = Rect.MinMaxRect(minScreen.x, minScreen.y, maxScreen.x, maxScreen.y);

        // 4. Check intersection with any button's screen rect
        foreach (var button in uiButtons)
        {
            if (button == null || !button.gameObject.activeInHierarchy)
                continue;

            RectTransform rectTransform = button.GetComponent<RectTransform>();
            if (rectTransform == null)
                continue;

            // Get the button's screen rect
            Vector3[] btnWorldCorners = new Vector3[4];
            rectTransform.GetWorldCorners(btnWorldCorners);

            Vector2 btnMin = new Vector2(float.MaxValue, float.MaxValue);
            Vector2 btnMax = new Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < 4; i++)
            {
                Vector2 screenPt = RectTransformUtility.WorldToScreenPoint(null, btnWorldCorners[i]);
                btnMin = Vector2.Min(btnMin, screenPt);
                btnMax = Vector2.Max(btnMax, screenPt);
            }
            Rect btnScreenRect = Rect.MinMaxRect(btnMin.x, btnMin.y, btnMax.x, btnMax.y);

            if (objectScreenRect.Overlaps(btnScreenRect, true))
            {
                return false; // Intersects a button
            }
        }

        // Fully visible and not overlapping any button
        return true;
    }

    public List<Button> GetAllButtonsInScene()
    {
        // This will find all Button components, active or inactive, in the loaded scenes and prefabs
        Button[] allButtons = Resources.FindObjectsOfTypeAll<Button>();
        List<Button> sceneButtons = new List<Button>();

        foreach (var btn in allButtons)
        {
            // Filter out buttons that are part of prefabs (not in any scene)
            if (btn.gameObject.scene.IsValid())
            {
                sceneButtons.Add(btn);
            }
        }

        return sceneButtons;
    }

    public AudioSource EnsureAudioSource(GameObject go)
    {
        if (go == null) return null;

        AudioSource audioSource = go.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = go.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;
        return audioSource;
    }

    public void PlayButtonClickSound()
    {
        if (audioSource != null && buttonClickSoundEffect != null)
        {
            audioSource.PlayOneShot(buttonClickSoundEffect);
        }
    }

    public void initProcessForLabelsOfDismantledPartsDismantledRecently()
    {
        if (tagSystemController == null || tagSystemController.currentMainObject == null)
            return;
        // Clear existing labels
        foreach (var pair in partAndLabelPair)
        {
            if (pair.Value != null)
                Destroy(pair.Value.gameObject);
        }
        partAndLabelPair = new Dictionary<Transform, RectTransform>();

        GameObject labelCanvas = EnsureDismantledPartLabelCanvas(this.gameObject);

        List<GameObject> partList = allPartsPositionDataList
            .Find(x => x.parentObject == tagSystemController.currentMainObject)
            .allPartsPositionData
            .Select(x => x.partObject)
            .ToList();

        // Create new labels for each dismantled part
        //foreach (GameObject part in tagSystemController.currentMainObject.GetComponentsInChildren<TagHolder>()
        //    .Where(th => th.isPartObject).Select(th => th.gameObject))
        foreach (GameObject part in partList)
        {
            RectTransform labelRect = GameObject.Instantiate(DismantledPartLabelPrefab, labelCanvas.transform).GetComponent<RectTransform>();//= CreateLabelForPart(part);
            labelRect.transform.localScale = Vector3.zero; // Reset scale to 0
            labelRect.gameObject.SetActive(false);
            labelRect.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = part.GetComponent<TagHolder>().partLabel;

            partAndLabelPair.Add(part.transform, labelRect);
        }
        displayingPartLabel = true;

        //remove comment from next line to enable label for parts.
        StartCoroutine(showDismantledPartsLabel());
    }

    public IEnumerator showDismantledPartsLabel()
    {
        if (tagSystemController == null || tagSystemController.currentMainObject == null)
            yield break;

        // Animate labels to appear
        foreach (var pair in partAndLabelPair)
        {
            RectTransform labelRect = pair.Value;
            if (labelRect != null)
            {
                //labelRect.localScale = Vector3.zero; // Reset scale to 0
                labelRect.gameObject.SetActive(true);
                labelRect.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutBack);
            }
        }
    }

    public IEnumerator hideDismantledPartsLabel()
    {
        displayingPartLabel = false;

        if (tagSystemController == null || tagSystemController.currentMainObject == null)
            yield break;

        // Animate labels to appear
        foreach (var pair in partAndLabelPair)
        {
            RectTransform labelRect = pair.Value;
            if (labelRect != null)
            {
                //labelRect.localScale = Vector3.zero; // Reset scale to 0
                labelRect.gameObject.SetActive(true);
                labelRect.DOScale(Vector3.zero, 0.25f).SetEase(Ease.InBack);
            }
        }

        yield return new WaitForSeconds(0.25f);

        StartCoroutine(DeleteDismantledPartsLabel());
    }

    public IEnumerator DeleteDismantledPartsLabel()
    {
        yield return new WaitForSeconds(0f);

        foreach (var pair in partAndLabelPair)
        {
            RectTransform labelRect = pair.Value;
            if (labelRect != null)
            {
                Destroy(labelRect.gameObject);
            }
        }
    }



    public GameObject EnsureDismantledPartLabelCanvas(GameObject parent)
    {
        if (parent == null)
            throw new ArgumentNullException(nameof(parent));

        // Check for existing canvas child
        Transform existingCanvas = parent.transform.Find("DismantledPartLabelCanvas");
        if (existingCanvas != null)
        {
            DestroyImmediate(existingCanvas.gameObject);
        }

        // Create new Canvas
        GameObject canvasGO = new GameObject("DismantledPartLabelCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGO.transform.SetParent(parent.transform, false);

        // Configure Canvas
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;

        // Configure CanvasScaler
        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0f; // 0 = width, 1 = height

        // Optionally, reset RectTransform
        RectTransform rect = canvasGO.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        return canvasGO;
    }

    /// <summary>
    /// Points the camera at the given GameObject so that it is centered in the camera's view.
    /// Optionally, you can specify a distance from the object (defaults to keeping current camera distance).
    /// </summary>
    public void PointCameraAtGameObject(Camera camera, GameObject target, float duration)
    {
        if (camera == null || target == null)
            return;

        Vector3 targetCenter = target.transform.position;

        // Calculate the target rotation
        Quaternion targetRotation = Quaternion.LookRotation(targetCenter - camera.transform.position, Vector3.up);

        // Smoothly rotate the camera to look at the target
        camera.transform.DORotateQuaternion(targetRotation, duration);
    }

    public Bounds GetRenderersWorldCenter(GameObject go)
    {
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            return new Bounds();

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return bounds;
    }

    private void DetectBoxColliderClick_PartMarkSelection()
    {
        // Mouse click (desktop)
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject() == false)
            {
                Ray ray = DismantleViewCamera.ScreenPointToRay(Input.mousePosition);
                ProcessColliderRaycast_PartMarkSelection(ray);
            }
        }

        // Touch tap (mobile)
        if (Input.touchCount > 0)
        {
            Debug.Log("Touch detected - count: " + Input.touchCount);
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                Debug.Log("is over gameObject:- " + EventSystem.current.IsPointerOverGameObject(touch.fingerId));
                bool overUI = EventSystem.current != null && (EventSystem.current.IsPointerOverGameObject(touch.fingerId) == false);
                if (!overUI)
                {
                    Ray ray = DismantleViewCamera.ScreenPointToRay(Input.touches[0].position);
                    ProcessColliderRaycast_PartMarkSelection(ray);
                }
            }
        }
    }

    private void ProcessColliderRaycast_PartMarkSelection(Ray ray)
    {
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            // Check if the hit object is an AutoBoxCollider child
            if (hit.collider != null && hit.collider.gameObject.name == "AutoBoxCollider")
            {
                //Debug.Log("BoxCollider clicked/tapped: " + hit.collider.gameObject.transform.parent.name);
                TagHolder partTagHolder = hit.collider.gameObject.transform.parent.gameObject.GetComponent<TagHolder>();
                if (partTagHolder != null && isPartMarkingOn == true)
                {
                    if (partTagHolder.isSelectable == true)
                    {
                        RuntimeBoundsHighlighterAllChildren highlighter = hit.collider.gameObject.transform.parent.gameObject.GetComponent<RuntimeBoundsHighlighterAllChildren>();
                        //hit.collider.gameObject.transform.parent.gameObject.GetComponent<RuntimeBoundsHighlighterAllChildren>().lineColor = SelectionColor;
                        if (highlighter.showBounds)
                        {
                            highlighter.showBounds = false;
                        }
                        else
                        {
                            highlighter.showBounds = true;
                        }

                        getMarkedParts();
                    }
                    //selectPart(tagSystemController.currentMainObject, hit.collider.gameObject.transform.parent.gameObject);
                }
            }
        }
    }

    public void markAllSelectedParts()
    {
        FindCustom findCustom = new FindCustom();
        foreach (TagHolder part in findCustom.FindChildrenWithComponent<TagHolder>(tagSystemController.UtilityMachineObject))
        {
            if (part.gameObject.GetComponent<RuntimeBoundsHighlighterAllChildren>() != null)
            {
                if (part.gameObject.GetComponent<RuntimeBoundsHighlighterAllChildren>().showBounds == true)
                {
                    //part.GetComponent<RuntimeBoundsHighlighterAllChildren>().lineColor = MarkedColor;
                }
            }
        }

    }

    private void DetectBoxColliderClick()
    {
        // Mouse click (desktop)
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject() == false)
            {
                Ray ray = DismantleViewCamera.ScreenPointToRay(Input.mousePosition);
                ProcessColliderRaycast(ray);
            }
        }

        // Touch tap (mobile)
        if (Input.touchCount > 0 && Input.touches[0].phase == TouchPhase.Began)
        {
            if (EventSystem.current.IsPointerOverGameObject() == false)
            {
                Ray ray = DismantleViewCamera.ScreenPointToRay(Input.touches[0].position);
                ProcessColliderRaycast(ray);
            }
        }
    }

    private void ProcessColliderRaycast(Ray ray)
    {
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            // Check if the hit object is an AutoBoxCollider child
            if (hit.collider != null && hit.collider.gameObject.name == "AutoBoxCollider")
            {
                //Debug.Log("BoxCollider clicked/tapped: " + hit.collider.gameObject.transform.parent.name);

                if (hit.collider.gameObject.transform.parent.gameObject.GetComponent<TagHolder>() != null)
                {
                    selectPart(tagSystemController.currentMainObject, hit.collider.gameObject.transform.parent.gameObject);
                }
            }
        }
    }

    public void selectPart(GameObject mainPart, GameObject selectedPart)
    {

        //ResetScroll();

        selectedPart = FindDismantledParentInHierarchy(selectedPart);

        Debug.Log("Selected Part: " + selectedPart.name);

        TagHolder selectedPartTagHolder = null;
        selectedPartTagHolder = selectedPart.GetComponent<TagHolder>();

        if (selectedPartTagHolder != null)
        {
            BackButton.onClick.RemoveAllListeners();
            BackButton.onClick.AddListener(() => StartCoroutine(SelectedParttoDismantledPartsPositions(mainPart)));//FindMainObjectParentInHierarchy(selectedPart)));
            BackButton.onClick.AddListener(() => PlayButtonClickSound());
            BackButton.gameObject.SetActive(true);

            if (selectedPartTagHolder.isMainObject == true && selectedPartTagHolder.isPartObject == true
                && selectedPartTagHolder.isDismantled == false)
            {
                if (DismantleButton != null)
                {
                    DismantleButton.onClick.RemoveAllListeners();
                    DismantleButton.onClick.AddListener(() => Dismantle(selectedPart));
                    DismantleButton.onClick.AddListener(() => PlayButtonClickSound());
                    DismantleButton.gameObject.SetActive(true);


                }
            }
            else
            {
                DismantleButton.gameObject.SetActive(false);
            }
        }
        else
        {
            return;
        }



        isPartSelectionActive = false;
        tagSystemController.currentSelectedPart = selectedPart;


        StartCoroutine(disbleDismantleSliderIfRequired());
        zoomCache();
        CacheSelectedPartOriginalRotation();
        initZoomButtons();
        initPanButtons();
        initPartRotationSliders();
        SetSlidersToCurrentRotation(selectedPart);
        StartCoroutine(selectPartProcess(mainPart, selectedPart));

    }

    private void ObservefullyAssembledAppliance()
    {
        //StartCoroutine(disbleDismantleSliderIfRequired());
        tagSystemController.currentSelectedPart = tagSystemController.UtilityMachineObject;
        zoomCache();
        CacheSelectedPartOriginalRotation();
        initZoomButtons();
        initPanButtons();
        initPartRotationSliders();
        SetSlidersToCurrentRotation(tagSystemController.currentSelectedPart);

        StartCoroutine(hideDismantledPartsLabel());

        //showPartObservationButtons();

        tagSystemController.initTagSystem();
        initDismantlePositions();

        initCollidersForParts();

        initUIButtons();

    }

    public void enableDisableDismantleButton()
    {
        GameObject selectedPart = tagSystemController.currentSelectedPart;

        TagHolder selectedPartTagHolder = null;
        if (selectedPart != null)
        {
            selectedPartTagHolder = selectedPart.GetComponent<TagHolder>();
            if (isolateAppliance)
            {

            }
        }
        else
        {
            if (tagSystemController.currentMainObject != null)
            {
                if (tagSystemController.currentMainObject.GetComponent<TagHolder>().isDismantled == false)
                {
                    DismantleButton.gameObject.SetActive(true);
                }
                else
                {
                    DismantleButton.gameObject.SetActive(false);
                }
            }
        }
        if (selectedPartTagHolder != null)
        {
            if (selectedPartTagHolder.isMainObject == true && selectedPartTagHolder.isPartObject == true
                && selectedPartTagHolder.isDismantled == false)
            {
                if (DismantleButton != null)
                {
                    DismantleButton.gameObject.SetActive(true);
                }
            }
            else
            {
                DismantleButton.gameObject.SetActive(false);
            }
        }


    }

    /// <summary>
    /// Finds the first parent (optionally including self) with a TagHolder compo0nent
    /// where isDismantled == true. Returns the GameObject if found, otherwise null.
    /// </summary>
    public GameObject FindDismantledParentInHierarchy(GameObject go/*, bool includeSelf = true*/)
    {
        if (go == null) return null;
        Transform current = go.transform;
        GameObject LastObject = current.gameObject;
        /*if (!includeSelf)*/
        current = current.parent;

        while (current != null)
        {
            TagHolder tagHolder = current.GetComponent<TagHolder>();
            if (tagHolder != null && tagHolder.isDismantled)
            {
                return LastObject;
            }
            if (tagHolder != null)
            {
                return LastObject = current.gameObject;
            }

            current = current.parent;
        }
        return null;
    }

    public GameObject FindMainObjectParentInHierarchy(GameObject go)
    {
        if (go == null) return null;
        Transform current = go.transform;
        /*if (!includeSelf)*/
        current = current.parent;

        while (current != null)
        {
            TagHolder tagHolder = current.GetComponent<TagHolder>();
            if (tagHolder != null && tagHolder.isMainObject)
            {
                return current.gameObject;
            }


            current = current.parent;
        }
        return null;
    }

    public IEnumerator selectPartProcess(GameObject mainPart, GameObject selectedPart)
    {
        disableInteractionOfActionButtons();

        StartCoroutine(hideDismantledPartsLabel());
        yield return new WaitForSeconds(0.25f);

        disappearParts(mainPart, selectedPart);
        yield return new WaitForSeconds(nonSelectionPartDisappearTime);
        moveSelectedPartToCenter();
        yield return new WaitForSeconds(selectedPartMoveToCenterTime);
        showPartObservationButtons();

        PointCameraAtGameObject(
            DismantleViewCamera, tagSystemController.UtilityMachineObject.transform.Find("Dismantle Center Line").gameObject,
            0.15f);
        yield return new WaitForSeconds(0.15f);

        enableInteractionOfActionButtons();
    }

    public void disappearParts(GameObject mainPart, GameObject selectedPart)
    {
        foreach (GameObject go in tagSystemController.mainObjectAndPartObjectPairings.Find(x => x.mainObject == mainPart).partObjects)
        {
            if (go != selectedPart)
            {
                go.transform.DOScale(Vector3.zero, nonSelectionPartDisappearTime).OnComplete(() => go.SetActive(false));
            }
        }
    }

    public void moveSelectedPartToCenter()
    {
        if (tagSystemController.currentSelectedPart != null)
        {
            // PartPositionData partData = allPartsPositionDataList
            // .Find(x => x.parentObject == tagSystemController.currentMainObject)
            // .allPartsPositionData
            // .Find(x => x.partObject == tagSystemController.currentSelectedPart);

            // if (BackButton.gameObject.activeSelf == false)
            // {
            //     if (assembledAppliancePositionData != null)
            //     {
            //         partData = assembledAppliancePositionData;
            //     }
            // }

            PartPositionData partData = null;

            if (BackButton.gameObject.activeSelf == false)
            {
                if (assembledAppliancePositionData != null)
                {
                    partData = assembledAppliancePositionData;
                }
            }
            else
            {
                partData = allPartsPositionDataList
                .Find(x => x.parentObject == tagSystemController.currentMainObject)
                .allPartsPositionData
                .Find(x => x.partObject == tagSystemController.currentSelectedPart);
            }

            if (partData != null)
            {
                // Target center position (X/Z from center line, Y from dismantle position)
                Vector3 centerPosition = dismantleCenterPoint;
                //centerPosition.y = partData.dismantlePosition.y; // Keep the Y position same as dismantle position

                // Get the current bounds center in world space
                Bounds bounds = partData.GetRenderersWorldCenter(tagSystemController.currentSelectedPart);
                Vector3 boundsCenter = bounds.center;

                // Calculate the offset needed to move the bounds center to the target center position
                Vector3 moveOffset = centerPosition - boundsCenter;

                // Move the object so its bounds center aligns with centerPosition
                tagSystemController.currentSelectedPart.transform.DOMove(tagSystemController.currentSelectedPart.transform.position + moveOffset, selectedPartMoveToCenterTime);

                ResetScroll();

            }
        }
    }

    public void movePartToCenter(GameObject go)
    {

        // Target center position (X/Z from center line, Y from dismantle position)
        Vector3 centerPosition = dismantleCenterPoint;

        if (BackButton.gameObject.activeSelf == false)
        {
            if (assembledAppliancePositionData != null)
            {
                centerPosition = assembledAppliancePositionData.originalPosition;
            }
        }

        //centerPosition.y = partData.dismantlePosition.y; // Keep the Y position same as dismantle position

        // Get the current bounds center in world space
        Bounds bounds = GetRenderersWorldCenter(go);
        Vector3 boundsCenter = bounds.center;

        // Calculate the offset needed to move the bounds center to the target center position
        Vector3 moveOffset = centerPosition - boundsCenter;

        // Move the object so its bounds center aligns with centerPosition
        go.transform.DOMove(go.transform.position + moveOffset, 0.25f);


    }

    public IEnumerator moveApplianceToCenter()
    {

        ResetSelectedPartRotation();
        yield return new WaitForSeconds(1f);
        // Move the object so its bounds center aligns with centerPosition
        tagSystemController.UtilityMachineObject.transform.DOMove(assembledAppliancePositionData.originalPosition, 0.25f);


    }

    public void showPartObservationButtons()
    {
        dismantlePanUIActivationButtont.gameObject.SetActive(true);
        dismantleZoomUIActivationButton.gameObject.SetActive(true);
        dismantleRotationUIActivationButton.gameObject.SetActive(true);
    }

    public void hidePartObservationButtons()
    {
        dismantlePanUIActivationButtont.gameObject.SetActive(false);
        dismantleZoomUIActivationButton.gameObject.SetActive(false);
        dismantleRotationUIActivationButton.gameObject.SetActive(false);
    }

    public void initUIButtons()
    {
        dismantleZoomUIActivationButton.onClick.RemoveAllListeners();
        dismantlePanUIActivationButtont.onClick.RemoveAllListeners();
        dismantleRotationUIActivationButton.onClick.RemoveAllListeners();
        dismantleZoomUIActivationButton.onClick.AddListener(zoomButtonsActivate);
        dismantleZoomUIActivationButton.onClick.AddListener(() => PlayButtonClickSound());
        dismantlePanUIActivationButtont.onClick.AddListener(panButtonsActivate);
        dismantlePanUIActivationButtont.onClick.AddListener(() => PlayButtonClickSound());
        dismantleRotationUIActivationButton.onClick.AddListener(rotationSlidersActivate);
        dismantleRotationUIActivationButton.onClick.AddListener(() => PlayButtonClickSound());
    }

    public void initPanButtons()
    {
        partPanUpButton.onClick.RemoveAllListeners();
        partPanDownButton.onClick.RemoveAllListeners();
        partPanLeftButton.onClick.RemoveAllListeners();
        partPanRightButton.onClick.RemoveAllListeners();
        partResetPositionButton.onClick.RemoveAllListeners();

        partPanUpButton.onClick.AddListener(MoveSelectedPartUp);
        partPanDownButton.onClick.AddListener(MoveSelectedPartDown);
        partPanLeftButton.onClick.AddListener(MoveSelectedPartLeft);
        partPanRightButton.onClick.AddListener(MoveSelectedPartRight);
        partResetPositionButton.onClick.AddListener(ResetSelectedPartPosition);
        partPanUpButton.onClick.AddListener(() => PlayButtonClickSound());
        partPanDownButton.onClick.AddListener(() => PlayButtonClickSound());
        partPanLeftButton.onClick.AddListener(() => PlayButtonClickSound());
        partPanRightButton.onClick.AddListener(() => PlayButtonClickSound());
        partResetPositionButton.onClick.AddListener(() => PlayButtonClickSound());
    }

    public void initZoomButtons()
    {
        partZoomInButton.onClick.RemoveAllListeners();
        partZoomOutButton.onClick.RemoveAllListeners();
        partZoomResetButton.onClick.RemoveAllListeners();
        partZoomInButton.onClick.AddListener(DismantleZoomIn);
        partZoomOutButton.onClick.AddListener(DismantleZoomOut);
        partZoomResetButton.onClick.AddListener(DismantleZoomReset);

        partZoomInButton.onClick.AddListener(() => PlayButtonClickSound());
        partZoomOutButton.onClick.AddListener(() => PlayButtonClickSound());
        partZoomResetButton.onClick.AddListener(() => PlayButtonClickSound());
    }

    // Move Up (parallel to camera)
    public void MoveSelectedPartUp()
    {
        partPanUpButton.interactable = true;
        partPanDownButton.interactable = true;
        partPanLeftButton.interactable = true;
        partPanRightButton.interactable = true;

        if (tagSystemController.currentSelectedPart == null || DismantleViewCamera == null)
            return;

        List<string> intersectionDirection = GetGameObjectScreenEdgeOrButtonIntersectionDirections(DismantleViewCamera, tagSystemController.currentSelectedPart, allButtons);

        if (intersectionDirection.Count > 0)
        {
            if (intersectionDirection.Contains("Top"))
            {
                partPanUpButton.interactable = false;
                return;
            }
            if (intersectionDirection.Contains("Bottom"))
            {
                partPanDownButton.interactable = false;
            }
            if (intersectionDirection.Contains("Left"))
            {
                partPanLeftButton.interactable = false;
            }
            if (intersectionDirection.Contains("Right"))
            {
                partPanRightButton.interactable = false;
            }
        }

        observationButtonsUsed = true;
        MoveSelectedPartInDirection(DismantleViewCamera.transform.up);

        //if (!IsGameObjectFullyVisibleAndNotOverlappingButtons(DismantleViewCamera, tagSystemController.currentSelectedPart, allButtons))
        //{
        //    partPanUpButton.interactable = false;
        //    return;
        //}

    }

    // Move Down (parallel to camera)
    public void MoveSelectedPartDown()
    {
        partPanUpButton.interactable = true;
        partPanDownButton.interactable = true;
        partPanLeftButton.interactable = true;
        partPanRightButton.interactable = true;

        if (tagSystemController.currentSelectedPart == null || DismantleViewCamera == null)
            return;


        List<string> intersectionDirection = GetGameObjectScreenEdgeOrButtonIntersectionDirections(DismantleViewCamera, tagSystemController.currentSelectedPart, allButtons);

        if (intersectionDirection.Count > 0)
        {
            if (intersectionDirection.Contains("Top"))
            {
                partPanUpButton.interactable = false;
            }
            if (intersectionDirection.Contains("Bottom"))
            {
                partPanDownButton.interactable = false;
                return;
            }
            if (intersectionDirection.Contains("Left"))
            {
                partPanLeftButton.interactable = false;
            }
            if (intersectionDirection.Contains("Right"))
            {
                partPanRightButton.interactable = false;
            }
        }


        observationButtonsUsed = true;
        MoveSelectedPartInDirection(-DismantleViewCamera.transform.up);

        //if (!IsGameObjectFullyVisibleAndNotOverlappingButtons(DismantleViewCamera, tagSystemController.currentSelectedPart, allButtons))
        //{
        //    partPanDownButton.interactable = false;
        //    return;
        //}

    }

    // Move Left (parallel to camera)
    public void MoveSelectedPartLeft()
    {
        partPanUpButton.interactable = true;
        partPanDownButton.interactable = true;
        partPanLeftButton.interactable = true;
        partPanRightButton.interactable = true;

        if (tagSystemController.currentSelectedPart == null || DismantleViewCamera == null)
            return;

        List<string> intersectionDirection = GetGameObjectScreenEdgeOrButtonIntersectionDirections(DismantleViewCamera, tagSystemController.currentSelectedPart, allButtons);

        if (intersectionDirection.Count > 0)
        {
            if (intersectionDirection.Contains("Top"))
            {
                partPanUpButton.interactable = false;
            }
            if (intersectionDirection.Contains("Bottom"))
            {
                partPanDownButton.interactable = false;
            }
            if (intersectionDirection.Contains("Left"))
            {
                partPanLeftButton.interactable = false;
                return;
            }
            if (intersectionDirection.Contains("Right"))
            {
                partPanRightButton.interactable = false;
            }
        }

        observationButtonsUsed = true;
        MoveSelectedPartInDirection(-DismantleViewCamera.transform.right);

        //if (!IsGameObjectFullyVisibleAndNotOverlappingButtons(DismantleViewCamera, tagSystemController.currentSelectedPart, allButtons))
        //{
        //    partPanLeftButton.interactable = false;
        //    return;
        //}

    }

    // Move Right (parallel to camera)
    public void MoveSelectedPartRight()
    {
        partPanUpButton.interactable = true;
        partPanDownButton.interactable = true;
        partPanLeftButton.interactable = true;
        partPanRightButton.interactable = true;

        if (tagSystemController.currentSelectedPart == null || DismantleViewCamera == null)
            return;

        List<string> intersectionDirection = GetGameObjectScreenEdgeOrButtonIntersectionDirections(DismantleViewCamera, tagSystemController.currentSelectedPart, allButtons);

        if (intersectionDirection.Count > 0)
        {
            if (intersectionDirection.Contains("Top"))
            {
                partPanUpButton.interactable = false;
            }
            if (intersectionDirection.Contains("Bottom"))
            {
                partPanDownButton.interactable = false;
            }
            if (intersectionDirection.Contains("Left"))
            {
                partPanLeftButton.interactable = false;
            }
            if (intersectionDirection.Contains("Right"))
            {
                partPanRightButton.interactable = false;
                return;
            }
        }

        observationButtonsUsed = true;
        MoveSelectedPartInDirection(DismantleViewCamera.transform.right);

        //if (!IsGameObjectFullyVisibleAndNotOverlappingButtons(DismantleViewCamera, tagSystemController.currentSelectedPart, allButtons))
        //{
        //    partPanRightButton.interactable = false;
        //    return;
        //}

    }

    // Reset to original position
    public void ResetSelectedPartPosition()
    {
        if (BackButton.gameObject.activeSelf == true)
        {
            moveSelectedPartToCenter();
        }
        else
        {
            StartCoroutine(moveApplianceToCenter());
        }

        partPanUpButton.interactable = true;
        partPanDownButton.interactable = true;
        partPanLeftButton.interactable = true;
        partPanRightButton.interactable = true;
    }

    public void zoomCache()
    {
        if (DismantleViewCamera != null)
        {
            // Cache the current field of view
            cameraZoomFOVcache = DismantleViewCamera.fieldOfView;
        }
    }

    public void DismantleZoomIn()
    {
        if (DismantleViewCamera != null)
        {
            if (IsGameObjectFullyVisibleAndNotOverlappingButtons(DismantleViewCamera, tagSystemController.currentSelectedPart, allButtons))
            {
                partZoomInButton.interactable = true;
            }
            else
            {
                partZoomInButton.interactable = false;
                return;
            }
            observationButtonsUsed = true;
            DismantleViewCamera.DOFieldOfView(DismantleViewCamera.fieldOfView - zoomIncrement, 0.25f);


            partZoomOutButton.interactable = true;

        }
    }

    public void DismantleZoomOut()
    {

        if (DismantleViewCamera != null)
        {
            if (DismantleViewCamera.fieldOfView < zoomOutLimit)
            {
                partZoomOutButton.interactable = true;
            }
            else
            {
                partZoomOutButton.interactable = false;
                return;
            }
            observationButtonsUsed = true;
            DismantleViewCamera.DOFieldOfView(DismantleViewCamera.fieldOfView + zoomIncrement, 0.25f);


            partZoomInButton.interactable = true;

        }
    }

    public void DismantleZoomReset()
    {
        if (DismantleViewCamera != null)
        {
            DismantleViewCamera.DOFieldOfView(cameraZoomFOVcache, 0.5f);
        }
    }

    private void MoveSelectedPartInDirection(Vector3 direction)
    {
        if (tagSystemController.currentSelectedPart == null || DismantleViewCamera == null)
            return;

        // Project direction onto camera's view plane (ignore forward/back movement)
        Vector3 moveDir = Vector3.ProjectOnPlane(direction, DismantleViewCamera.transform.forward).normalized;
        Vector3 offset = moveDir * partPanDistance;

        // Get the PartPositionData for the selected part
        PartPositionData partData = null;

        if (BackButton.gameObject.activeSelf == false)
        {
            if (assembledAppliancePositionData != null)
            {
                partData = assembledAppliancePositionData;
            }
        }
        else
        {
            partData = allPartsPositionDataList
            .Find(x => x.parentObject == tagSystemController.currentMainObject)
            .allPartsPositionData
            .Find(x => x.partObject == tagSystemController.currentSelectedPart);
        }


        if (partData == null)
            return;

        // 1. Get the current bounds center in world space
        Bounds bounds = partData.GetRenderersWorldCenter(tagSystemController.currentSelectedPart);
        Vector3 oldCenter = bounds.center;

        // 2. Calculate the new desired center
        Vector3 newCenter = oldCenter + offset;

        // 3. Move the object so its bounds center is at the new center
        Vector3 pivotToCenter = oldCenter - tagSystemController.currentSelectedPart.transform.position;
        tagSystemController.currentSelectedPart.transform.DOMove(newCenter - pivotToCenter, 0.1f);
    }

    private void SetSlidersToCurrentRotation(GameObject selectedPart)
    {
        if (selectedPart == null)
            return;

        Vector3 euler = selectedPart.transform.rotation.eulerAngles;
        selectedPartHorizontalAngle = euler.y; // Yaw (horizontal)
        selectedPartVerticalAngle = euler.x;   // Pitch (vertical)

        // Set the sliders' values to match the current rotation
        partHorizontalRotationSlider.SetValueWithoutNotify(selectedPartHorizontalAngle);
        partVerticalRotationSlider.SetValueWithoutNotify(selectedPartVerticalAngle);
    }

    public void zoomButtonsActivate()
    {
        activateOneDismantlePartUI("zoom");
    }

    public void rotationSlidersActivate()
    {
        activateOneDismantlePartUI("rotation");
    }

    public void panButtonsActivate()
    {
        activateOneDismantlePartUI("pan");
    }

    public void activateOneDismantlePartUI(string activateUIName)
    {
        dismantlePanUIParent.SetActive(false);
        dismantleZoomUIParent.SetActive(false);
        dismantleRotationUIParent.SetActive(false);

        switch (activateUIName)
        {
            case "pan":
                dismantlePanUIParent.SetActive(true);
                isSwiping = true;
                isRotating = false;
                break;
            case "zoom":
                dismantleZoomUIParent.SetActive(true);
                isSwiping = false;
                isRotating = false;
                break;
            case "rotation":
                dismantleRotationUIParent.SetActive(true);
                isSwiping = false;
                isRotating = true;
                break;
        }
    }

    public void disableOneDismantlePartUI()
    {
        dismantlePanUIParent.SetActive(false);
        dismantleZoomUIParent.SetActive(false);
        dismantleRotationUIParent.SetActive(false);

        isSwiping = false;
        isRotating = false;

    }

    public void RotateSelectedPart(float horizontalAngle, float verticalAngle)
    {
        observationButtonsUsed = true;

        if (tagSystemController.currentSelectedPart == null)
            return;

        GameObject selected = tagSystemController.currentSelectedPart;

        // Find the PartPositionData for the selected part
        PartPositionData partData = null;

        if (BackButton.gameObject.activeSelf == false)
        {
            if (assembledAppliancePositionData != null)
            {
                partData = assembledAppliancePositionData;
            }
        }
        else
        {
            partData = allPartsPositionDataList
            .Find(x => x.parentObject == tagSystemController.currentMainObject)
            .allPartsPositionData
            .Find(x => x.partObject == selected);
        }

        if (partData == null)
            return;

        // 1. Get the current bounds center in world space BEFORE rotation
        Bounds bounds = partData.GetRenderersWorldCenter(selected);
        Vector3 oldCenter = bounds.center;

        // 2. Store the angles for future reference
        selectedPartHorizontalAngle = horizontalAngle;
        selectedPartVerticalAngle = verticalAngle;

        // 3. Apply the rotation
        Quaternion rotation = Quaternion.Euler(verticalAngle, horizontalAngle, 0f);
        selected.transform.rotation = rotation;

        // 4. Get the new bounds center in world space AFTER rotation
        bounds = partData.GetRenderersWorldCenter(selected);
        Vector3 newCenter = bounds.center;

        // 5. Move the object so the bounds center is back at the original position
        Vector3 centerOffset = oldCenter - newCenter;
        selected.transform.position += centerOffset;
    }



    public GameObject CenterPivotAtBounds(GameObject meshObject)
    {
        // Get bounds center in world space
        Bounds bounds = meshObject.GetComponentInChildren<Renderer>().bounds;
        Vector3 boundsCenter = bounds.center;

        // Create a new empty GameObject at the bounds center
        GameObject pivot = new GameObject(meshObject.name + "_Pivot");
        pivot.transform.position = boundsCenter;
        pivot.transform.rotation = meshObject.transform.rotation;
        pivot.transform.localScale = meshObject.transform.localScale;

        // Parent the mesh to the pivot, preserving world position
        meshObject.transform.SetParent(pivot.transform, true);

        // Offset the mesh so its center aligns with the pivot's origin
        meshObject.transform.position = boundsCenter;

        // Now, rotate the pivot instead of the mesh
        // Store a reference to the pivot for future rotations
        tagSystemController.currentSelectedPart = pivot;
        return pivot;
    }

    public void CallAfterDelay(Action method, float waitTime)
    {
        // Stop any previous delayed call
        if (delayedCallCoroutine != null)
        {
            StopCoroutine(delayedCallCoroutine);
            delayedCallCoroutine = null;
        }
        // Start new delayed call
        delayedCallCoroutine = StartCoroutine(CallAfterDelayCoroutine(method, waitTime));
    }

    private IEnumerator CallAfterDelayCoroutine(Action method, float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        method?.Invoke();
        delayedCallCoroutine = null; // Clear reference after completion
    }

    public void initDismantlePositions()
    {
        tagSystemController = FindFirstObjectByType<TagSystemController>();
        allPartsPositionDataList = new List<AllPartsPositionData>();

        FindCustom findCustom = new FindCustom();

        Vector3 dismantleCenterLine;

        foreach (MainObjectAndPartObjectPairing pairing in tagSystemController.mainObjectAndPartObjectPairings)
        {
            AllPartsPositionData allPartsPositionData = new AllPartsPositionData();
            allPartsPositionData.parentObject = pairing.mainObject;

            TagHolder mainObjectTag = pairing.mainObject.GetComponent<TagHolder>();

            if (mainObjectTag.isMainObject == true && mainObjectTag.isPartObject == false)
            {
                tagSystemController.UtilityMachineObject = pairing.mainObject;
            }
            else
            {
                tagSystemController.UtilityMachineObject = HasMainObjectTagInHierarchy(pairing.mainObject, true);
            }

            dismantleCenterLine = tagSystemController.UtilityMachineObject.transform.Find("Dismantle Center Line").gameObject.transform.position;

            float centerLineHeight = 0f;

            foreach (GameObject part in pairing.partObjects)
            {

                PartPositionData partPositionData = new PartPositionData(part);
                partPositionData.originalPosition = part.transform.position;
                partPositionData.originalRotation = part.transform.rotation.eulerAngles;
                partPositionData.originalScale = part.transform.localScale;
                allPartsPositionData.allPartsPositionData.Add(partPositionData);
            }

            assembledAppliancePositionData = new PartPositionData(tagSystemController.UtilityMachineObject);
            assembledAppliancePositionData.originalPosition = tagSystemController.UtilityMachineObject.transform.position;
            assembledAppliancePositionData.originalRotation = tagSystemController.UtilityMachineObject.transform.rotation.eulerAngles;
            assembledAppliancePositionData.originalScale = tagSystemController.UtilityMachineObject.transform.localScale;

            //allPartsPositionData.sortedIndexOfPartsAndMainObject = SortByDistanceWithReferenceInCenter(pairing.partObjects, pairing.mainObject);
            allPartsPositionData.sortedIndexOfPartsAndMainObject = SortByPartOrderNumber(pairing.partObjects);

            int indexMidpoint = allPartsPositionData.sortedIndexOfPartsAndMainObject.Count / 2;

            float lastPartsize = 0f;

            float location;

            if (mainObjectTag.dismantleAxis.ToString().ToLower() == "x")
            {
                location = allPartsPositionData.parentObject.transform.position.x;
            }
            else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "y")
            {
                location = allPartsPositionData.parentObject.transform.position.y;
            }
            else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "z")
            {
                location = allPartsPositionData.parentObject.transform.position.z;
            }
            else
            {
                location = allPartsPositionData.parentObject.transform.position.x;
            }


            //for (int i = indexMidpoint; i < allPartsPositionData.sortedIndexOfPartsAndMainObject.Count; i++)
            for (int i = indexMidpoint; i >= 0; i--)
            {

                GameObject part = allPartsPositionData.sortedIndexOfPartsAndMainObject[i];
                PartPositionData partData = allPartsPositionData.allPartsPositionData.Find(x => x.partObject == part);

                if (partData != null)
                {
                    //if(i != indexMidpoint)
                    {
                        //location += Mathf.Abs(partData.boundsMin.x);
                        //location += Mathf.Abs(partData.boundsMax.x);
                        if (allPartsPositionData.sortedIndexOfPartsAndMainObject.Count % 2 == 0 && i == indexMidpoint)
                        {
                            location += (GAP_BETWEEN_PARTS / 2);
                        }

                        if (!(allPartsPositionData.sortedIndexOfPartsAndMainObject.Count % 2 != 0 && i == indexMidpoint))
                        {
                            //location += (partData.p2.x - partData.p3.x) / 2;
                            if (mainObjectTag.dismantleAxis.ToString().ToLower() == "x")
                            {
                                location += (partData.p2.x - partData.p3.x) / 2;
                            }
                            else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "y")
                            {
                                location += (partData.p4.y - partData.p3.y) / 2;
                            }
                            else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "z")
                            {
                                location += (partData.p6.z - partData.p5.z) / 2;
                            }
                            else
                            {
                                location += (partData.p2.x - partData.p3.x) / 2;
                            }
                        }

                    }

                    if (dismantleCenterLine != null)
                    {
                        centerLineHeight = dismantleCenterLine.y;
                    }
                    else
                    {
                        centerLineHeight = part.transform.position.y;
                    }

                    // partData.dismantlePosition = new Vector3(location, centerLineHeight, dismantleCenterLine.z);//part.transform.position.z);
                    // partData.dismantlePosition = partData.dismantlePosition - partData.pivotOffset;
                    // partData.dismantleRotation = part.transform.rotation.eulerAngles;
                    // partData.dismantleScale = part.transform.localScale;

                    // //location += partData.boundsMax.x;
                    // location += (partData.p2.x - partData.p3.x) / 2;
                    // location += GAP_BETWEEN_PARTS;

                    // if (i == indexMidpoint)
                    // {
                    //     lastPartsize = (partData.p2.x - partData.p3.x);
                    // }

                    if (mainObjectTag.dismantleAxis.ToString().ToLower() == "x")
                    {
                        partData.dismantlePosition = new Vector3(location, centerLineHeight, dismantleCenterLine.z);//part.transform.position.z);
                        partData.dismantlePosition = partData.dismantlePosition - partData.pivotOffset;
                        partData.dismantleRotation = part.transform.rotation.eulerAngles;
                        partData.dismantleScale = part.transform.localScale;

                        //location += partData.boundsMax.x;
                        location += (partData.p2.x - partData.p3.x) / 2;
                        location += GAP_BETWEEN_PARTS;

                        if (i == indexMidpoint)
                        {
                            lastPartsize = (partData.p2.x - partData.p3.x);
                        }
                    }
                    else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "y")
                    {
                        partData.dismantlePosition = new Vector3(dismantleCenterLine.x, location, dismantleCenterLine.z);//part.transform.position.z);
                        partData.dismantlePosition = partData.dismantlePosition - partData.pivotOffset;
                        partData.dismantleRotation = part.transform.rotation.eulerAngles;
                        partData.dismantleScale = part.transform.localScale;

                        //location += partData.boundsMax.x;
                        location += (partData.p4.y - partData.p3.y) / 2;
                        location += GAP_BETWEEN_PARTS;

                        if (i == indexMidpoint)
                        {
                            lastPartsize = (partData.p4.y - partData.p3.y);
                        }
                    }
                    else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "z")
                    {
                        partData.dismantlePosition = new Vector3(dismantleCenterLine.x, dismantleCenterLine.y, location);//part.transform.position.z);
                        partData.dismantlePosition = partData.dismantlePosition - partData.pivotOffset;
                        partData.dismantleRotation = part.transform.rotation.eulerAngles;
                        partData.dismantleScale = part.transform.localScale;

                        //location += partData.boundsMax.x;
                        location += (partData.p6.z - partData.p5.z) / 2;
                        location += GAP_BETWEEN_PARTS;

                        if (i == indexMidpoint)
                        {
                            lastPartsize = (partData.p6.z - partData.p5.z);
                        }
                    }
                    else
                    {
                        partData.dismantlePosition = new Vector3(location, centerLineHeight, dismantleCenterLine.z);//part.transform.position.z);
                        partData.dismantlePosition = partData.dismantlePosition - partData.pivotOffset;
                        partData.dismantleRotation = part.transform.rotation.eulerAngles;
                        partData.dismantleScale = part.transform.localScale;

                        //location += partData.boundsMax.x;
                        location += (partData.p2.x - partData.p3.x) / 2;
                        location += GAP_BETWEEN_PARTS;

                        if (i == indexMidpoint)
                        {
                            lastPartsize = (partData.p2.x - partData.p3.x);
                        }
                    }

                }

            }

            // location = allPartsPositionData.parentObject.transform.position.x;
            //location = allPartsPositionData.parentObject.transform.position.y;

            if (mainObjectTag.dismantleAxis.ToString().ToLower() == "x")
            {
                location = allPartsPositionData.parentObject.transform.position.x;
            }
            else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "y")
            {
                location = allPartsPositionData.parentObject.transform.position.y;
            }
            else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "z")
            {
                location = allPartsPositionData.parentObject.transform.position.z;
            }
            else
            {
                location = allPartsPositionData.parentObject.transform.position.x;
            }


            if (allPartsPositionData.sortedIndexOfPartsAndMainObject.Count % 2 != 0)
            {
                //location += lastPartsize / 2;
                //location += GAP_BETWEEN_PARTS;
                location -= lastPartsize / 2;
                location -= GAP_BETWEEN_PARTS;
            }



            indexMidpoint++;
            for (int i = indexMidpoint; i < allPartsPositionData.sortedIndexOfPartsAndMainObject.Count; i++)
            //for (int i = indexMidpoint; i >= 0; i--)
            {

                GameObject part = allPartsPositionData.sortedIndexOfPartsAndMainObject[i];
                PartPositionData partData = allPartsPositionData.allPartsPositionData.Find(x => x.partObject == part);

                if (partData != null)
                {
                    //if (i != indexMidpoint)
                    {
                        //location -= Mathf.Abs(partData.boundsMax.x);
                        //location -= Mathf.Abs(partData.boundsMin.x);
                        if (allPartsPositionData.sortedIndexOfPartsAndMainObject.Count % 2 == 0 && i == indexMidpoint)
                        {
                            location -= GAP_BETWEEN_PARTS / 2;
                        }

                        //if (!(allPartsPositionData.sortedIndexOfPartsAndMainObject.Count % 2 != 0 && i == indexMidpoint))
                        {
                            //location -= (partData.p2.x - partData.p3.x) / 2;
                            if (mainObjectTag.dismantleAxis.ToString().ToLower() == "x")
                            {
                                location -= (partData.p2.x - partData.p3.x) / 2;
                            }
                            else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "y")
                            {
                                location -= (partData.p4.y - partData.p3.y) / 2;
                            }
                            else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "z")
                            {
                                location -= (partData.p6.z - partData.p5.z) / 2;
                            }
                            else
                            {
                                location -= (partData.p2.x - partData.p3.x) / 2;
                            }
                        }

                    }

                    if (dismantleCenterLine != null)
                    {
                        centerLineHeight = dismantleCenterLine.y;
                    }
                    else
                    {
                        centerLineHeight = part.transform.position.y;
                    }

                    if (mainObjectTag.dismantleAxis.ToString().ToLower() == "x")
                    {
                        partData.dismantlePosition = new Vector3(location, centerLineHeight, dismantleCenterLine.z);//part.transform.position.z);
                        partData.dismantlePosition = partData.dismantlePosition - partData.pivotOffset;
                        partData.dismantleRotation = part.transform.rotation.eulerAngles;
                        partData.dismantleScale = part.transform.localScale;

                        //location -= Mathf.Abs(partData.boundsMin.x);
                        location -= (partData.p2.x - partData.p3.x) / 2;
                        location -= GAP_BETWEEN_PARTS;
                    }
                    else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "y")
                    {
                        partData.dismantlePosition = new Vector3(dismantleCenterLine.x, location, dismantleCenterLine.z);//part.transform.position.z);
                        partData.dismantlePosition = partData.dismantlePosition - partData.pivotOffset;
                        partData.dismantleRotation = part.transform.rotation.eulerAngles;
                        partData.dismantleScale = part.transform.localScale;

                        //location -= Mathf.Abs(partData.boundsMin.x);
                        location -= (partData.p4.y - partData.p3.y) / 2;
                        location -= GAP_BETWEEN_PARTS;
                    }
                    else if (mainObjectTag.dismantleAxis.ToString().ToLower() == "z")
                    {
                        partData.dismantlePosition = new Vector3(dismantleCenterLine.x, centerLineHeight, location);//part.transform.position.z);
                        partData.dismantlePosition = partData.dismantlePosition - partData.pivotOffset;
                        partData.dismantleRotation = part.transform.rotation.eulerAngles;
                        partData.dismantleScale = part.transform.localScale;

                        //location -= Mathf.Abs(partData.boundsMin.x);
                        location -= (partData.p6.z - partData.p5.z) / 2;
                        location -= GAP_BETWEEN_PARTS;
                    }
                    else
                    {
                        partData.dismantlePosition = new Vector3(location, centerLineHeight, dismantleCenterLine.z);//part.transform.position.z);
                        partData.dismantlePosition = partData.dismantlePosition - partData.pivotOffset;
                        partData.dismantleRotation = part.transform.rotation.eulerAngles;
                        partData.dismantleScale = part.transform.localScale;

                        //location -= Mathf.Abs(partData.boundsMin.x);
                        location -= (partData.p2.x - partData.p3.x) / 2;
                        location -= GAP_BETWEEN_PARTS;
                    }

                }
            }




            this.allPartsPositionDataList.Add(allPartsPositionData);

        }



    }

    public void initOriginalPositionsPreDismantle(GameObject mainObject)
    {
        AllPartsPositionData allPartsPositionData = allPartsPositionDataList.Find(x => x.parentObject == mainObject);

        if (allPartsPositionData == null)
        {
            return;
        }

        foreach (PartPositionData partData in allPartsPositionData.allPartsPositionData)
        {
            partData.originalPosition = partData.partObject.transform.position;
            partData.originalRotation = partData.partObject.transform.rotation.eulerAngles;
            partData.originalScale = partData.partObject.transform.localScale;
        }

    }

    /// <summary>
    /// Checks if any parent in the hierarchy (including the object itself if includeSelf is true)
    /// has a TagHolder with isMainObject == true and isPartObject == false.
    /// </summary>
    public GameObject HasMainObjectTagInHierarchy(GameObject go, bool includeSelf = true)
    {
        if (go == null) return null;
        Transform current = go.transform;
        if (!includeSelf) current = current.parent;

        while (current != null)
        {
            TagHolder tagHolder = current.GetComponent<TagHolder>();
            if (tagHolder != null && tagHolder.isMainObject && !tagHolder.isPartObject)
            {
                return tagHolder.gameObject;
            }
            current = current.parent;
        }
        return null;
    }

    public void initCollidersForParts()
    {
        foreach (AllPartsPositionData allPartsPositionData in allPartsPositionDataList)
        {
            foreach (PartPositionData partData in allPartsPositionData.allPartsPositionData)
            {
                if (partData.partObject != null)
                {
                    Bounds boundsForCollider = partData.GetRenderersWorldCenter(partData.partObject);
                    ApplyBoxColliderFromBounds(partData.partObject, boundsForCollider);
                }
            }
        }
    }

    public IEnumerator initCollidersPostTimer(float waitTime)
    {
        yield return new WaitForSeconds(waitTime);
        initCollidersForParts();

    }

    public void initPartRotationSliders()
    {
        partHorizontalRotationSlider.onValueChanged.RemoveAllListeners();
        partVerticalRotationSlider.onValueChanged.RemoveAllListeners();

        partHorizontalRotationSlider.onValueChanged.AddListener((value) =>
        {
            selectedPartHorizontalAngle = value;
            RotateSelectedPart(selectedPartHorizontalAngle, selectedPartVerticalAngle);
        });

        partVerticalRotationSlider.onValueChanged.AddListener((value) =>
        {
            selectedPartVerticalAngle = value;
            RotateSelectedPart(selectedPartHorizontalAngle, selectedPartVerticalAngle);
        });

        if (partResetRotationButton != null)
        {
            partResetRotationButton.onClick.RemoveAllListeners();
            partResetRotationButton.onClick.AddListener(ResetSelectedPartRotation);
            partResetRotationButton.onClick.AddListener(() => PlayButtonClickSound());
        }

    }

    private void CacheSelectedPartOriginalRotation()
    {
        if (tagSystemController.currentSelectedPart != null)
            selectedPartOriginalRotation = tagSystemController.currentSelectedPart.transform.rotation.eulerAngles;
    }

    public void ResetSelectedPartRotation()
    {
        if (tagSystemController.currentSelectedPart == null)
            return;

        PartPositionData partData = null;

        if (BackButton.gameObject.activeSelf == false)
        {
            if (assembledAppliancePositionData != null)
            {
                partData = assembledAppliancePositionData;
            }
        }
        else
        {
            partData = allPartsPositionDataList
            .Find(x => x.parentObject == tagSystemController.currentMainObject)
            .allPartsPositionData
            .Find(x => x.partObject == tagSystemController.currentSelectedPart);
        }


        if (partData == null)
            return;

        GameObject selected = tagSystemController.currentSelectedPart;

        // 1. Get the current bounds center in world space BEFORE rotation
        Bounds bounds = partData.GetRenderersWorldCenter(selected);
        Vector3 oldCenter = bounds.center;

        // 2. Target rotation (original rotation)
        Quaternion targetRotation = Quaternion.Euler(selectedPartOriginalRotation);

        // 3. Simulate the new bounds center after rotation
        // Temporarily apply the rotation to get the new bounds center
        Quaternion originalRotation = selected.transform.rotation;
        selected.transform.rotation = targetRotation;
        bounds = partData.GetRenderersWorldCenter(selected);
        Vector3 newCenter = bounds.center;
        selected.transform.rotation = originalRotation; // revert

        // 4. Calculate the offset needed to keep the bounds center fixed
        Vector3 centerOffset = oldCenter - newCenter;

        // 5. Animate both rotation and position
        selected.transform.DORotate(selectedPartOriginalRotation, 0.5f, RotateMode.Fast);
        selected.transform.DOMove(selected.transform.position + centerOffset, 0.5f);

        // Optionally, update the sliders to match the reset rotation
        //SetSlidersToCurrentRotation(selected);        
        CallAfterDelay(() => SetSlidersToCurrentRotation(selected), 0.6f);
    }


    public void Assemble(GameObject mainObject)
    {
        isPartSelectionActive = false;

        StartCoroutine(DisableAssembleButton(0f));

        hidePartObservationButtons();
        disableOneDismantlePartUI();
        StartCoroutine(disbleDismantleSliderIfRequired());

        if (tagSystemController.currentSelectedPart != null)
        {
            ResetSelectedPartPosition();
            ResetSelectedPartRotation();
            DismantleZoomReset();
        }

        StartCoroutine(AssembleProcess(mainObject));

    }

    public IEnumerator AssembleProcess(GameObject mainObject)
    {
        disableInteractionOfActionButtons();

        StartCoroutine(hideDismantledPartsLabel());
        yield return new WaitForSeconds(0.25f);

        if (scrollUsed == true)
        {
            ResetScroll();
            yield return new WaitForSeconds(selectedPartMoveToCenterTime);
        }

        AllPartsPositionData partsPositionData = allPartsPositionDataList.Find(x => x.parentObject == mainObject);

        if (tagSystemController.currentSelectedPart != null)
        {
            foreach (PartPositionData partData in partsPositionData.allPartsPositionData)
            {
                partData.partObject.transform.DOMove(partData.dismantlePosition, 1f);
                //StartCoroutine(drawBoxAfterDismantle(partData, dismantleTime));
                StartCoroutine(initCollidersPostTimer(1f));
            }

            yield return new WaitForSeconds(1f);

        }



        foreach (PartPositionData partData in partsPositionData.allPartsPositionData)
        {
            partData.partObject.SetActive(true);
            partData.partObject.transform.DOScale(partData.dismantleScale, 0.25f);
        }


        yield return new WaitForSeconds(0.25f);

        UpdateMarkedParts();

        //if (mainObject.GetComponent<TagHolder>().isPartObject == true)
        //{
        //    movePartToCenter(mainObject);
        //}

        foreach (PartPositionData partData in partsPositionData.allPartsPositionData)
        {
            partData.partObject.SetActive(true);
            partData.partObject.transform.DORotate(partData.dismantleRotation, 0.25f);
        }

        foreach (PartPositionData partData in partsPositionData.allPartsPositionData)
        {
            partData.partObject.transform.DOMove(partData.originalPosition, dismantleTime);
            //StartCoroutine(drawBoxAfterDismantle(partData, dismantleTime));
            StartCoroutine(initCollidersPostTimer(dismantleTime));
        }

        yield return new WaitForSeconds(dismantleTime);

        mainObject.GetComponent<TagHolder>().isDismantled = false;

        TagHolder parentMainObjectTag = null;

        if (FindMainObjectParentInHierarchy(mainObject) != null)
        {
            parentMainObjectTag = FindMainObjectParentInHierarchy(mainObject).GetComponent<TagHolder>();
        }

        if (parentMainObjectTag != null && parentMainObjectTag.isMainObject == true && parentMainObjectTag.isDismantled == true)
        {
            tagSystemController.currentMainObject = parentMainObjectTag.gameObject;



            AssembleButton.onClick.RemoveAllListeners();
            AssembleButton.onClick.AddListener(() => Assemble(tagSystemController.currentMainObject));
            AssembleButton.onClick.AddListener(() => PlayButtonClickSound());
            AssembleButton.gameObject.SetActive(true);

            BackButton.onClick.RemoveAllListeners();
            BackButton.onClick.AddListener(() => Assemble(tagSystemController.currentMainObject));
            BackButton.onClick.AddListener(() => PlayButtonClickSound());
            BackButton.gameObject.SetActive(true);

        }

        //if (parentMainObjectTag != null && parentMainObjectTag.isMainObject == true && parentMainObjectTag.isPartObject == true && parentMainObjectTag.isDismantled == false)
        //{
        //    BackButton.onClick.RemoveAllListeners();
        //    BackButton.onClick.AddListener(() => StartCoroutine(SelectedParttoDismantledPartsPositions(tagSystemController.currentMainObject)));//FindMainObjectParentInHierarchy(selectedPart)));
        //    BackButton.SetActive(true);

        //}



        DismantleButton.onClick.RemoveAllListeners();
        DismantleButton.onClick.AddListener(() => Dismantle(mainObject));
        DismantleButton.onClick.AddListener(() => PlayButtonClickSound());

        if (mainObject.GetComponent<TagHolder>().isPartObject == true && mainObject.GetComponent<TagHolder>().isMainObject == true)
        {
            tagSystemController.currentSelectedPart = mainObject;
            showPartObservationButtons();
        }
        else
        {
            tagSystemController.currentSelectedPart = null;
        }


        if (parentMainObjectTag == null)
        {
            tagSystemController.currentSelectedPart = null;


            Debug.Log("Utility is assembled completely.");
            AssembleButton.gameObject.SetActive(false);
            BackButton.gameObject.SetActive(false);

            StartCoroutine(moveCameraToAssembledPosition());
            yield return new WaitForSeconds(0.6f);

            if (isolateAppliance)
            {
                ResetIsolatedAppliance();
                isApplianceIsolated = false;
            }

            tagSystemController.UtilityMachineObject.gameObject.GetComponent<TagHolder>().isDismantled = false;
            tagSystemController.currentSelectedPart = null;
            isPartMarkingOn = true;


        }


        if (tagSystemController.currentSelectedPart != null)
        {
            BackButton.onClick.RemoveAllListeners();
            BackButton.onClick.AddListener(() => StartCoroutine(SelectedParttoDismantledPartsPositions(tagSystemController.currentMainObject)));//FindMainObjectParentInHierarchy(selectedPart)));
            BackButton.onClick.AddListener(() => PlayButtonClickSound());
            BackButton.gameObject.SetActive(true);
        }

        enableInteractionOfActionButtons();

        enableDisableDismantleButton();

        if (BackButton.gameObject.activeSelf == false)
        {
            ObservefullyAssembledAppliance();
            BackButton.gameObject.SetActive(false);
        }



    }

    private void ResetIsolatedAppliance()
    {
        getMarkedParts();

        Destroy(tagSystemController.UtilityMachineObject);
        scrollInitialized = false;
        //Start();
        StartProcedure(tagSystemController.OriginalUtilityMachineObject);
        tagSystemController.currentMainObject = tagSystemController.UtilityMachineObject;
    }

    public IEnumerator SelectedParttoDismantledPartsPositions(GameObject mainObject)
    {
        disableInteractionOfActionButtons();

        hidePartObservationButtons();
        disableOneDismantlePartUI();
        StartCoroutine(disbleDismantleSliderIfRequired());

        if (tagSystemController.currentSelectedPart != null)
        {
            ResetSelectedPartPosition();
            ResetSelectedPartRotation();
            DismantleZoomReset();
        }

        StartCoroutine(hideDismantledPartsLabel());

        AllPartsPositionData partsPositionData = allPartsPositionDataList.Find(x => x.parentObject == mainObject);

        if (tagSystemController.currentSelectedPart != null)
        {
            foreach (PartPositionData partData in partsPositionData.allPartsPositionData)
            {
                partData.partObject.transform.DOMove(partData.dismantlePosition, 1f);
                //StartCoroutine(drawBoxAfterDismantle(partData, dismantleTime));

            }

            yield return new WaitForSeconds(1f);

        }



        foreach (PartPositionData partData in partsPositionData.allPartsPositionData)
        {
            partData.partObject.SetActive(true);
            partData.partObject.transform.DOScale(partData.dismantleScale, 0.25f);
        }

        StartCoroutine(initCollidersPostTimer(0.25f));

        yield return new WaitForSeconds(0.25f);


        //if (mainObject.GetComponent<TagHolder>().isPartObject == true)
        //{
        //    movePartToCenter(mainObject);
        //}

        foreach (PartPositionData partData in partsPositionData.allPartsPositionData)
        {
            partData.partObject.SetActive(true);
            partData.partObject.transform.DORotate(partData.dismantleRotation, 0.25f);
        }

        //foreach (PartPositionData partData in partsPositionData.allPartsPositionData)
        //{
        //    partData.partObject.transform.DOMove(partData.originalPosition, dismantleTime);
        //    //StartCoroutine(drawBoxAfterDismantle(partData, dismantleTime));
        //    StartCoroutine(initCollidersPostTimer(dismantleTime));
        //}

        //yield return new WaitForSeconds(dismantleTime);

        mainObject.GetComponent<TagHolder>().isDismantled = true;

        TagHolder parentMainObjectTag = null;

        //if (FindMainObjectParentInHierarchy(mainObject) != null)
        //{
        parentMainObjectTag = mainObject.GetComponent<TagHolder>();
        //}

        if (parentMainObjectTag != null && parentMainObjectTag.isMainObject == true && parentMainObjectTag.isDismantled == true)
        {
            tagSystemController.currentMainObject = parentMainObjectTag.gameObject;



            //AssembleButton.onClick.RemoveAllListeners();
            //AssembleButton.onClick.AddListener(() => Assemble(tagSystemController.currentMainObject));
            AssembleButton.gameObject.SetActive(true);

            BackButton.onClick.RemoveAllListeners();
            BackButton.onClick.AddListener(() => Assemble(tagSystemController.currentMainObject));
            BackButton.onClick.AddListener(() => PlayButtonClickSound());
            BackButton.gameObject.SetActive(true);

        }

        //DismantleButton.onClick.RemoveAllListeners();
        //DismantleButton.onClick.AddListener(() => Dismantle(mainObject));

        //if (mainObject.GetComponent<TagHolder>().isPartObject == true && mainObject.GetComponent<TagHolder>().isMainObject == true)
        //{
        //    tagSystemController.currentSelectedPart = mainObject;
        //    showPartObservationButtons();
        //}
        //else
        //{
        tagSystemController.currentSelectedPart = null;
        //}


        //if (parentMainObjectTag == null)
        //{
        //    tagSystemController.currentSelectedPart = null;

        //    Debug.Log("Utility is assembled completely.");
        //    AssembleButton.gameObject.SetActive(false);
        //    BackButton.gameObject.SetActive(false);
        //}

        enableInteractionOfActionButtons();

        enableDisableDismantleButton();

        initProcessForLabelsOfDismantledPartsDismantledRecently();

        isPartSelectionActive = true;

        StartCoroutine(enableDismantleSliderIfRequired(0f));

    }


    public void Dismantle(GameObject mainObject)
    {

        StartCoroutine(DismantleProcess(mainObject));

    }

    public IEnumerator DismantleProcess(GameObject mainObject)
    {
        DismantleButton.gameObject.SetActive(false);
        isPartMarkingOn = false;
        disableInteractionOfActionButtons();

        if (BackButton.IsActive() == false)
        {
            // if (isolateAppliance)
            // {
            //     isolationPositionOffset = isolationBoxCenterPosition - tagSystemController.UtilityMachineObject.transform.position;
            //     isolationApplianceOriginPosition = tagSystemController.UtilityMachineObject.transform.position;

            //     isolatedDuplicateAppliance = GameObject.Instantiate(tagSystemController.UtilityMachineObject);
            //     isolatedDuplicateAppliance.transform.position = isolationBoxCenterPosition;
            // }
            StartCoroutine(moveCameraToDismantledPosition());
            yield return new WaitForSeconds(0.5f);
        }

        if (tagSystemController.currentSelectedPart != null && observationButtonsUsed == true)
        {
            ResetSelectedPartPosition();
            ResetSelectedPartRotation();
            DismantleZoomReset();

            observationButtonsUsed = false;

            yield return new WaitForSeconds(selectedPartMoveToCenterTime + 0.5f);
        }

        TagHolder mainObjectTagHolder = null;
        if (tagSystemController.currentSelectedPart == null)
        {
            mainObjectTagHolder = mainObject.GetComponent<TagHolder>();
        }
        else
        {
            if (tagSystemController.currentSelectedPart.GetComponent<TagHolder>().isMainObject == true)
            {
                mainObjectTagHolder = tagSystemController.currentSelectedPart.GetComponent<TagHolder>();
                tagSystemController.currentMainObject = tagSystemController.currentSelectedPart;
                tagSystemController.currentSelectedPart = null;

                hidePartObservationButtons();
                disableOneDismantlePartUI();

                //ResetSelectedPartPosition();
                //ResetSelectedPartRotation();
                //DismantleZoomReset();
            }

            if (mainObjectTagHolder == null)
            {
                Debug.LogError("Part isnt tagged as mainObject: " + mainObject.name);
                yield break;
            }

        }

        if (mainObjectTagHolder.isMainObject == true && mainObjectTagHolder.isPartObject == false)
        {
            tagSystemController.UtilityMachineObject = mainObject;
            dismantleCenterPoint = mainObject.transform.Find("Dismantle Center Line").gameObject.transform.position;
        }

        tagSystemController.currentMainObject = mainObject;

        AllPartsPositionData partsPositionData = allPartsPositionDataList.Find(x => x.parentObject == mainObject);

        if (partsPositionData == null)
        {
            Debug.LogError("No parts position data found for the main object: " + mainObject.name);
            yield break;
        }
        else
        {
            tagSystemController.currentMainObject = partsPositionData.parentObject;
        }

        initOriginalPositionsPreDismantle(mainObject);

        foreach (PartPositionData partData in partsPositionData.allPartsPositionData)
        {
            partData.partObject.transform.DOMove(partData.dismantlePosition, dismantleTime);
            //StartCoroutine(drawBoxAfterDismantle(partData, dismantleTime));
            StartCoroutine(initCollidersPostTimer(dismantleTime));
        }

        mainObjectTagHolder.isDismantled = true;



        StartCoroutine(EnableAssembleButton(mainObject));

        yield return new WaitForSeconds(dismantleTime);

        StartCoroutine(enableDismantleSliderIfRequired(0.5f));

        initProcessForLabelsOfDismantledPartsDismantledRecently();

        enableInteractionOfActionButtons();

        //StartCoroutine(waitedUpdateMarkedParts());
    }

    public IEnumerator moveCameraToDismantledPosition()
    {
        if (isolateAppliance)
        {
            DismantleViewCamera.transform.DOMove(DismantleViewCamera.transform.position + isolationPositionOffset, 0f);

            DismantleViewCamera.transform.DOMove(cameraPosition_Dismantled + isolationPositionOffset, 0.5f);
        }
        else
        {
            DismantleViewCamera.transform.DOMove(cameraPosition_Dismantled, 0.5f);
        }

        DismantleViewCamera.transform.DORotate(cameraRotation_Dismantled, 0.5f);
        yield return new WaitForSeconds(0.5f);
    }

    public IEnumerator moveCameraToAssembledPosition()
    {
        if (isolateAppliance)
        {
            DismantleViewCamera.transform.DOMove(cameraPosition_Assembled + isolationPositionOffset, 0.5f);
        }
        else
        {
            DismantleViewCamera.transform.DOMove(cameraPosition_Assembled, 0.5f);
        }

        DismantleViewCamera.transform.DORotate(cameraRotation_Assembled, 0.5f);
        yield return new WaitForSeconds(0.5f);

        DismantleViewCamera.transform.DOMove(cameraPosition_Assembled, 0f);
    }

    public IEnumerator EnableAssembleButton(GameObject mainObject)
    {

        yield return new WaitForSeconds(dismantleTime);

        if (AssembleButton != null)
        {
            AssembleButton.onClick.RemoveAllListeners();
            AssembleButton.onClick.AddListener(() => Assemble(mainObject));
            AssembleButton.onClick.AddListener(() => PlayButtonClickSound());
            AssembleButton.gameObject.SetActive(true);
        }

        if (BackButton != null)
        {
            BackButton.onClick.RemoveAllListeners();
            BackButton.onClick.AddListener(() => Assemble(mainObject));
            BackButton.onClick.AddListener(() => PlayButtonClickSound());
            BackButton.gameObject.SetActive(true);
        }
    }

    public IEnumerator DisableAssembleButton(float waitTime)
    {

        yield return new WaitForSeconds(waitTime);

        if (AssembleButton != null)
        {
            AssembleButton.gameObject.SetActive(false);
        }

        if (BackButton != null)
        {
            BackButton.gameObject.SetActive(false);
        }
    }

    public void enableInteractionOfActionButtons()
    {
        if (AssembleButton != null)
        {
            AssembleButton.interactable = true;
        }
        if (DismantleButton != null)
        {
            DismantleButton.interactable = true;
        }
        if (BackButton != null)
        {
            BackButton.interactable = true;
        }
    }

    public void disableInteractionOfActionButtons()
    {
        if (AssembleButton != null)
        {
            AssembleButton.interactable = false;
        }
        if (DismantleButton != null)
        {
            DismantleButton.interactable = false;
        }
        if (BackButton != null)
        {
            BackButton.interactable = false;
        }
    }

    public IEnumerator drawBoxAfterDismantle(PartPositionData part, float animationTime)
    {
        yield return new WaitForSeconds(animationTime);

        part.DrawBoundsBox(part.GetRenderersWorldCenter(part.partObject), Color.blue, 100000f);
    }

    public IEnumerator enableDismantleSliderIfRequired(float dismantleTime)
    {
        yield return new WaitForSeconds(dismantleTime);

        AllPartsPositionData partsPositionData = allPartsPositionDataList.Find(x => x.parentObject == tagSystemController.currentMainObject);
        if (partsPositionData != null && partsPositionData.sortedIndexOfPartsAndMainObject.Count > 0)
        {
            bool isFirstDismantledPartVisible = IsGameObjectFullyVisibleInCamera(DismantleViewCamera, partsPositionData.sortedIndexOfPartsAndMainObject[0]);
            bool isLastDismantledPartVisible = IsGameObjectFullyVisibleInCamera(DismantleViewCamera, partsPositionData.sortedIndexOfPartsAndMainObject[partsPositionData.sortedIndexOfPartsAndMainObject.Count - 1]);

            bool areAllLabelsVisible = AreAllLabelsFullyVisibleInCamera(DismantleViewCamera, partAndLabelPair.Values.ToList().Select((x) => x.gameObject).ToList());

            if (!isFirstDismantledPartVisible || !isLastDismantledPartVisible || !areAllLabelsVisible)
            {
                InitScroll(tagSystemController.UtilityMachineObject, partsPositionData.sortedIndexOfPartsAndMainObject);
                dismantledPartViewSlider.gameObject.transform.parent.gameObject.SetActive(true);
                InitMoveWithOffset(tagSystemController.UtilityMachineObject, dismantleCenterPoint);
                SetSliderToMatchGameObjectPosition(tagSystemController.UtilityMachineObject, dismantledPartViewSlider, dismantledPartsEndPoint1, dismantledPartsEndPoint2, dismantleCenterPoint);
            }
        }

        isPartSelectionActive = true;
        scrollUsed = false;
    }

    public IEnumerator disbleDismantleSliderIfRequired()
    {
        yield return new WaitForSeconds(0f);
        dismantledPartViewSlider.gameObject.transform.parent.gameObject.SetActive(false);
    }

    public bool IsGameObjectFullyVisibleInCamera(Camera cam, GameObject go)
    {
        if (cam == null || go == null)
            return false;

        // Get all renderers in the GameObject and its children
        Renderer[] renderers = go.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
            return false;

        // Calculate the world-space bounds that encapsulate all renderers
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        // Get the 8 corners of the bounds
        Vector3[] corners = new Vector3[8];
        Vector3 min = bounds.min;
        Vector3 max = bounds.max;
        corners[0] = new Vector3(min.x, min.y, min.z);
        corners[1] = new Vector3(max.x, min.y, min.z);
        corners[2] = new Vector3(min.x, max.y, min.z);
        corners[3] = new Vector3(max.x, max.y, min.z);
        corners[4] = new Vector3(min.x, min.y, max.z);
        corners[5] = new Vector3(max.x, min.y, max.z);
        corners[6] = new Vector3(min.x, max.y, max.z);
        corners[7] = new Vector3(max.x, max.y, max.z);

        // Check if all corners are within the camera's viewport and in front of the camera
        foreach (var corner in corners)
        {
            Vector3 viewportPoint = cam.WorldToViewportPoint(corner);
            // Check if the point is in front of the camera and within the viewport rectangle
            if (viewportPoint.z < 0 ||
                viewportPoint.x < 0 || viewportPoint.x > 1 ||
                viewportPoint.y < 0 || viewportPoint.y > 1)
            {
                return false;
            }
        }
        return true;
    }

    public bool AreAllLabelsFullyVisibleInCamera(Camera cam, List<GameObject> labelObjects)
    {
        if (cam == null || labelObjects == null || labelObjects.Count == 0)
            return false;

        foreach (var go in labelObjects)
        {
            if (go == null) return false;

            Image img = go.GetComponent<Image>();
            RectTransform rectTransform = go.GetComponent<RectTransform>();
            if (img == null || rectTransform == null)
                return false;

            Vector3[] worldCorners = new Vector3[4];
            rectTransform.GetWorldCorners(worldCorners);

            foreach (var corner in worldCorners)
            {
                Vector3 viewportPoint = cam.WorldToViewportPoint(corner);
                if (viewportPoint.z < 0 ||
                    viewportPoint.x < 0 || viewportPoint.x > 1 ||
                    viewportPoint.y < 0 || viewportPoint.y > 1)
                {
                    return false; // At least one corner is outside the camera view
                }
            }
        }
        return true; // All images are fully visible
    }

    public void InitScroll(GameObject parent, List<GameObject> objects)
    {
        if (parent == null || objects == null || objects.Count == 0)
            return;

        scrollOriginalParentPosition = dismantleCenterPoint;

        // Calculate the original center of the objects in world space
        Vector3 sum = Vector3.zero;
        foreach (var go in objects)
            sum += go.transform.position;
        scrollOriginalObjectsCenter = sum / objects.Count;

        scrollInitialized = true;

        if (tagSystemController.currentMainObject.GetComponent<TagHolder>().dismantleAxis.ToString().ToLower().Trim() == "x" ||
                tagSystemController.currentMainObject.GetComponent<TagHolder>().dismantleAxis.ToString().ToLower().Trim() == "z")
        {
            dismantledPartViewDraggingDirection = "Horizontal";
        }
        else if (tagSystemController.currentMainObject.GetComponent<TagHolder>().dismantleAxis.ToString().ToLower().Trim() == "y")
        {
            dismantledPartViewDraggingDirection = "Vertical";
        }


        dismantledPartViewSlider.onValueChanged.RemoveAllListeners();
        dismantledPartViewSlider.onValueChanged.AddListener((value) =>
        {
            //ScrollParentToCenterBySlider(parent, objects, scrollOriginalParentPosition, value);
            scrollUsed = true;
            MoveGameObjectWithSliderAndOffset(tagSystemController.UtilityMachineObject, dismantledPartViewSlider, dismantledPartsEndPoint1, dismantledPartsEndPoint2, dismantleCenterPoint);

        });


    }

    // Single method that handles the drag logic
    private void HandleDismantledPartsViewSliderDrag()
    {
        if (scrollInitialized)
        {
            // Threshold distance to differentiate between tap and drag (in pixels)
            float dragThreshold = 10f;

            if (Application.platform == RuntimePlatform.Android &&
            (Application.platform != RuntimePlatform.OSXEditor || Application.platform != RuntimePlatform.WindowsEditor))
            {
                if (Input.touchCount > 0)
                {
                    Touch touch = Input.GetTouch(0);
                    if (touch.phase == TouchPhase.Began && !dismantledPartViewisDragging)
                    {
                        dismantledPartViewDragStartPos = touch.position;
                        dismantledPartViewisDragging = false; // Reset dragging flag on touch start
                    }
                    else if (touch.phase == TouchPhase.Moved)
                    {
                        // Calculate the movement distance
                        float dragDistance = Vector2.Distance(dismantledPartViewDragStartPos, touch.position);
                        if (dragDistance > dragThreshold)
                        {
                            dismantledPartViewisDragging = true; // Start dragging only if threshold exceeded
                        }
                    }
                    else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                    {
                        dismantledPartViewisDragging = false; // Stop dragging when touch ends
                    }
                }
            }
            else if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.WindowsEditor ||
                     Application.platform == RuntimePlatform.WindowsPlayer ||
                     Application.platform == RuntimePlatform.WebGLPlayer)
            {
                if (Input.GetMouseButtonDown(0) && !dismantledPartViewisDragging)
                {
                    dismantledPartViewDragStartPos = (Vector2)Input.mousePosition;
                    dismantledPartViewisDragging = false; // Reset dragging flag on mouse down
                }
                else if (Input.GetMouseButton(0))
                {
                    // Check if the mouse has moved beyond the threshold distance
                    float dragDistance = Vector2.Distance(dismantledPartViewDragStartPos, (Vector2)Input.mousePosition);
                    if (dragDistance > dragThreshold)
                    {
                        dismantledPartViewisDragging = true; // Start dragging if movement exceeds threshold
                    }
                }
                else if (Input.GetMouseButtonUp(0))
                {
                    dismantledPartViewisDragging = false; // Stop dragging when mouse button is released
                }
            }



            // If dragging is active, handle the slider update
            if (dismantledPartViewisDragging)
            {
                Vector2 currentPos;// = Input.GetMouseButton(0) ? (Vector2)Input.mousePosition : (Vector2)Input.GetTouch(0).position;
                if (Application.platform == RuntimePlatform.Android &&
                (Application.platform != RuntimePlatform.OSXEditor || Application.platform != RuntimePlatform.WindowsEditor))
                {
                    currentPos = (Vector2)Input.GetTouch(0).position;
                }
                else if (Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.WindowsEditor ||
                Application.platform == RuntimePlatform.WindowsPlayer ||
                Application.platform == RuntimePlatform.WebGLPlayer)
                {
                    currentPos = (Vector2)Input.mousePosition;
                }
                else
                {
                    currentPos = (Vector2)Input.mousePosition;
                }

                Vector2 delta = currentPos - dismantledPartViewDragStartPos;
                float valueChange = 0f;


                // Adjust the value based on the direction (Horizontal or Vertical)
                if (dismantledPartViewDraggingDirection == "Horizontal")
                {
                    valueChange = delta.x / Screen.width; // Horizontal drag
                }
                else if (dismantledPartViewDraggingDirection == "Vertical")
                {
                    valueChange = delta.y / Screen.height; // Vertical drag
                }

                //Debug.Log("value Change: " + valueChange);


                // Update the slider value, clamping it between min and max values
                dismantledPartViewSlider.value = Mathf.Clamp(dismantledPartViewSlider.value - valueChange, dismantledPartViewSlider.minValue, dismantledPartViewSlider.maxValue);

                // Update the starting position for continuous dragging
                dismantledPartViewDragStartPos = currentPos;

            }



        }
        else
        {
            dismantledPartViewisDragging = false;
        }
    }


    public void ScrollParentToCenterBySlider(GameObject parent, List<GameObject> objects, Vector3 centerPoint, float sliderValue)
    {
        if (!scrollInitialized || parent == null || objects == null || objects.Count == 0)
            return;

        // Calculate the offset needed to bring the objects' center to the target centerPoint
        Vector3 offset = centerPoint - scrollOriginalObjectsCenter;

        // Interpolate the parent's position
        parent.transform.position = scrollOriginalParentPosition + offset * Mathf.Clamp01(sliderValue);
    }

    public void ResetScroll()
    {
        // Only reset if scroll was initialized
        if (!scrollInitialized)
            return;

        // Reset the parent object's position to the original scroll position
        if (tagSystemController != null && tagSystemController.UtilityMachineObject != null)
        {
            tagSystemController.UtilityMachineObject.transform.DOMove(scrollOriginalParentPosition, selectedPartMoveToCenterTime);
        }

        // Reset the slider value to match the original center
        if (dismantledPartViewSlider != null)
        {
            dismantledPartViewSlider.SetValueWithoutNotify(0.5f); // Centered (assuming 0-1 range)
        }

        // Optionally, reset the moveWithOffset state
        moveWithOffset_Initialized = false;

        // Optionally, reset the scroll state
        scrollInitialized = false;
        scrollUsed = false;
    }


    public void setdismantledPartsEndPoints()
    {
        if (tagSystemController == null || tagSystemController.currentMainObject == null)
            return;
        AllPartsPositionData partsPositionData = allPartsPositionDataList.Find(x => x.parentObject == tagSystemController.currentMainObject);
        if (partsPositionData == null)
            return;
        // Get the first and last part in the sorted list
        GameObject firstPart = partsPositionData.sortedIndexOfPartsAndMainObject[0];
        GameObject lastPart = partsPositionData.sortedIndexOfPartsAndMainObject[partsPositionData.sortedIndexOfPartsAndMainObject.Count - 1];
        if (firstPart != null && lastPart != null)
        {
            dismantledPartsEndPoint1 = allPartsPositionDataList.Find(x => x.parentObject == tagSystemController.currentMainObject)
                .allPartsPositionData.Find(x => x.partObject == partsPositionData.sortedIndexOfPartsAndMainObject[0]).GetRenderersWorldCenter(partsPositionData.sortedIndexOfPartsAndMainObject[0]).center;
            dismantledPartsEndPoint2 = allPartsPositionDataList.Find(x => x.parentObject == tagSystemController.currentMainObject)
                .allPartsPositionData.Find(x => x.partObject == partsPositionData.sortedIndexOfPartsAndMainObject[partsPositionData.sortedIndexOfPartsAndMainObject.Count - 1]).GetRenderersWorldCenter(partsPositionData.sortedIndexOfPartsAndMainObject[partsPositionData.sortedIndexOfPartsAndMainObject.Count - 1]).center;

            TagHolder tag = tagSystemController.currentMainObject.GetComponent<TagHolder>();
            float difference = 0f;
            if (tag != null)
            {
                if (tag.dismantleAxis.ToString().ToLower().Trim() == "x")
                {
                    difference = Mathf.Abs(dismantledPartsEndPoint1.x - dismantleCenterPoint.x);
                    dismantledPartsEndPoint1 = new Vector3(dismantleCenterPoint.x + difference, dismantleCenterPoint.y, dismantleCenterPoint.z);
                }
                else if (tag.dismantleAxis.ToString().ToLower().Trim() == "y")
                {
                    difference = Mathf.Abs(dismantledPartsEndPoint1.y - dismantleCenterPoint.y);
                    dismantledPartsEndPoint1 = new Vector3(dismantleCenterPoint.x, dismantleCenterPoint.y + difference, dismantleCenterPoint.z);
                }
                else if (tag.dismantleAxis.ToString().ToLower().Trim() == "z")
                {
                    difference = Mathf.Abs(dismantledPartsEndPoint1.z - dismantleCenterPoint.z);
                    dismantledPartsEndPoint1 = new Vector3(dismantleCenterPoint.x, dismantleCenterPoint.y, dismantleCenterPoint.z + difference);
                }
                else
                {
                    difference = Mathf.Abs(dismantledPartsEndPoint1.x - dismantleCenterPoint.x);
                    dismantledPartsEndPoint1 = new Vector3(dismantleCenterPoint.x + difference, dismantleCenterPoint.y, dismantleCenterPoint.z);
                }

                //difference = Mathf.Abs(dismantledPartsEndPoint1.x - dismantleCenterPoint.x);
                //dismantledPartsEndPoint1 = new Vector3(dismantleCenterPoint.x + difference, dismantleCenterPoint.y, dismantleCenterPoint.z);
            }

            if (tag != null)
            {
                if (tag.dismantleAxis.ToString().ToLower().Trim() == "x")
                {
                    difference = Mathf.Abs(dismantledPartsEndPoint2.x - dismantleCenterPoint.x);
                    dismantledPartsEndPoint2 = new Vector3(dismantleCenterPoint.x - difference, dismantleCenterPoint.y, dismantleCenterPoint.z);
                }
                else if (tag.dismantleAxis.ToString().ToLower().Trim() == "y")
                {
                    difference = Mathf.Abs(dismantledPartsEndPoint2.y - dismantleCenterPoint.y);
                    dismantledPartsEndPoint2 = new Vector3(dismantleCenterPoint.x, dismantleCenterPoint.y - difference, dismantleCenterPoint.z);
                }
                else if (tag.dismantleAxis.ToString().ToLower().Trim() == "z")
                {
                    difference = Mathf.Abs(dismantledPartsEndPoint2.z - dismantleCenterPoint.z);
                    dismantledPartsEndPoint2 = new Vector3(dismantleCenterPoint.x, dismantleCenterPoint.y, dismantleCenterPoint.z - difference);
                }
                else
                {
                    difference = Mathf.Abs(dismantledPartsEndPoint2.x - dismantleCenterPoint.x);
                    dismantledPartsEndPoint2 = new Vector3(dismantleCenterPoint.x - difference, dismantleCenterPoint.y, dismantleCenterPoint.z);
                }

                //difference = Mathf.Abs(dismantledPartsEndPoint2.x - dismantleCenterPoint.x);
                //dismantledPartsEndPoint2 = new Vector3(dismantleCenterPoint.x - difference, dismantleCenterPoint.y, dismantleCenterPoint.z);
            }

        }
    }

    /// <summary>
    /// Call this once before using the slider to cache the initial offset.
    /// </summary>
    public void InitMoveWithOffset(GameObject go, Vector3 referencePoint)
    {
        if (go == null)
            return;
        moveWithOffset_InitialOffset = go.transform.position - referencePoint;
        moveWithOffset_Initialized = true;

        setdismantledPartsEndPoints();
    }

    /// <summary>
    /// Call this in your slider's onValueChanged event.
    /// Moves 'go' between pointA and pointB, maintaining the initial offset from referencePoint.
    /// </summary>
    public void MoveGameObjectWithSliderAndOffset(GameObject go, Slider slider, Vector3 pointA, Vector3 pointB, Vector3 referencePoint)
    {
        if (!moveWithOffset_Initialized || go == null || slider == null)
            return;

        float t = Mathf.Clamp01(slider.value);
        Vector3 target = Vector3.Lerp(pointA, pointB, t);
        go.transform.position = target + moveWithOffset_InitialOffset;
    }

    /// <summary>
    /// Sets the slider value so that the GameObject's current position (relative to the two points and offset) matches the slider.
    /// Call this before enabling/interacting with the slider.
    /// </summary>
    public void SetSliderToMatchGameObjectPosition(GameObject go, Slider slider, Vector3 pointA, Vector3 pointB, Vector3 referencePoint)
    {
        if (go == null || slider == null)
            return;

        // Calculate the offset (should match the one used in InitMoveWithOffset)
        Vector3 offset = go.transform.position - referencePoint;

        // Remove offset to get the "target" position on the line
        Vector3 projected = go.transform.position - offset;

        // Calculate t (slider value) based on projection between pointA and pointB
        Vector3 ab = pointB - pointA;
        float abSqrMag = ab.sqrMagnitude;
        if (abSqrMag < 1e-6f)
        {
            slider.value = 0f;
            return;
        }
        float t = Vector3.Dot(projected - pointA, ab) / abSqrMag;
        slider.value = Mathf.Clamp01(t);
    }

    public List<GameObject> SortByPartOrderNumber(List<GameObject> objects)
    {
        List<GameObject> sorteList = objects;
        int n = sorteList.Count;

        // Bubble Sort algorithm
        for (int i = 0; i < n - 1; i++)
        {
            for (int j = 0; j < n - 1 - i; j++)
            {
                // Swap if the part number is greater than the next part number
                if (sorteList[j].GetComponent<TagHolder>().partOrderNumber > sorteList[j + 1].GetComponent<TagHolder>().partOrderNumber)
                {
                    // Swap parts
                    GameObject temp = sorteList[j];
                    sorteList[j] = sorteList[j + 1];
                    sorteList[j + 1] = temp;
                }
            }
        }

        return sorteList;

    }

    public List<GameObject> SortByDistanceWithReferenceInCenter(List<GameObject> objects, GameObject reference)
    {
        const float epsilon = 0.01f; // Tolerance for "center" on X axis

        // Remove reference if present
        List<GameObject> filtered = objects.Where(go => go != reference).ToList();

        // Partition objects into left, right, and center (by X position)
        List<GameObject> left = new List<GameObject>();
        List<GameObject> right = new List<GameObject>();
        List<GameObject> center = new List<GameObject>();

        float refX = reference.transform.position.x;

        foreach (var go in filtered)
        {
            float x = go.transform.position.x;
            if (Mathf.Abs(x - refX) < epsilon)
            {
                center.Add(go);
            }
            else if (x < refX)
            {
                left.Add(go);
            }
            else
            {
                right.Add(go);
            }
        }

        // Sort left and right by distance descending (farthest first)
        left.Sort((a, b) =>
            Vector3.Distance(b.transform.position, reference.transform.position)
            .CompareTo(Vector3.Distance(a.transform.position, reference.transform.position))
        );
        right.Sort((a, b) =>
            Vector3.Distance(b.transform.position, reference.transform.position)
            .CompareTo(Vector3.Distance(a.transform.position, reference.transform.position))
        );

        // Sort center by Y descending (topmost first)
        center.Sort((a, b) => b.transform.position.y.CompareTo(a.transform.position.y));

        // Build the result: left, center (with reference in the middle), right
        List<GameObject> result = new List<GameObject>();

        // Add left (farthest to closest)
        result.AddRange(left);

        // Insert center objects, with reference in the middle
        int centerInsertIndex = center.Count / 2;
        center.Insert(centerInsertIndex, reference);
        result.AddRange(center);

        // Add right (closest to farthest)
        result.AddRange(right);

        result.Remove(reference);

        return result;
    }

    private void ApplyBoxColliderFromBounds(GameObject go, Bounds bounds)
    {
        if (go == null) return;

        // Remove any previous collider child to avoid duplicates (optional)
        Transform oldChild = go.transform.Find("AutoBoxCollider");
        if (oldChild != null)
            GameObject.DestroyImmediate(oldChild.gameObject);

        if (tagSystemController.currentMainObject == go)
        {
            return;
        }

        // Create child GameObject
        GameObject colliderChild = new GameObject("AutoBoxCollider");
        colliderChild.transform.SetParent(go.transform);

        // Set child position and rotation so its local axes match world axes
        colliderChild.transform.position = bounds.center;
        colliderChild.transform.rotation = Quaternion.identity;
        colliderChild.transform.localScale = Vector3.one;

        // Add BoxCollider to child
        BoxCollider boxCollider = colliderChild.AddComponent<BoxCollider>();
        boxCollider.size = bounds.size * (1f / tagSystemController.UtilityMachineObject.transform.localScale.x);
        boxCollider.center = Vector3.zero; // Centered at the child

        // Optionally, set as trigger or adjust layer/tag as needed
        // boxCollider.isTrigger = true;
    }


    public string GetRelativePath(Transform parent, Transform child)
    {
        if (parent == null || child == null) return null;

        List<string> pathParts = new List<string>();
        Transform current = child;
        while (current != null && current != parent)
        {
            pathParts.Insert(0, current.name);
            current = current.parent;
        }
        if (current != parent)
            return null; // child is not a descendant of parent

        return string.Join("/", pathParts);
    }

    public void getMarkedParts()
    {
        MarkedPartsNames.Clear();
        FindCustom findCustom = new FindCustom();
        foreach (TagHolder tagHolder in findCustom.FindChildrenWithComponent<TagHolder>(tagSystemController.UtilityMachineObject))
        {
            if (tagHolder.gameObject.GetComponent<RuntimeBoundsHighlighterAllChildren>() != null)
            {
                if (tagHolder.gameObject.GetComponent<RuntimeBoundsHighlighterAllChildren>().showBounds == true)
                {
                    MarkedPartsNames.Add(GetRelativePath(tagSystemController.UtilityMachineObject.transform, tagHolder.gameObject.transform));
                }
            }
        }

        dismantleButtonInteraction();

    }

    public void UpdateMarkedParts()
    {
        FindCustom findCustom = new FindCustom();

        foreach (RuntimeBoundsHighlighterAllChildren highlighter in findCustom.FindChildrenWithComponent<RuntimeBoundsHighlighterAllChildren>(tagSystemController.UtilityMachineObject))
        {
            highlighter.showBounds = false;
        }
        foreach (string objectPath in MarkedPartsNames)
        {
            Transform partTransform = tagSystemController.UtilityMachineObject.transform.Find(objectPath);
            if (partTransform != null)
            {
                TagHolder tagHolder = partTransform.GetComponent<TagHolder>();
                RuntimeBoundsHighlighterAllChildren tagHighlighter = partTransform.GetComponent<RuntimeBoundsHighlighterAllChildren>();
                if (tagHolder != null && tagHighlighter != null)
                {
                    tagHighlighter.showBounds = true;
                    //tagHighlighter.lineColor = SelectionColor;
                    Debug.Log("Updated highlighter for part: " + partTransform.name);
                }
            }
        }
        dismantleButtonInteraction();
    }

    private void dismantleButtonInteraction()
    {
        if (MarkedPartsNames == null || MarkedPartsNames.Count == 0)
        {
            DismantleButton.interactable = true;
        }
        else
        {
            DismantleButton.interactable = false;
        }
    }

    public IEnumerator waitedUpdateMarkedParts()
    {
        yield return new WaitForSeconds(1f);
        UpdateMarkedParts();

    }


}

public class AllPartsPositionData
{
    public GameObject parentObject;

    public Vector3 parentObjectOriginalPosition;
    public Vector3 parentObjectDismantlePosition;

    public List<PartPositionData> allPartsPositionData;

    public List<GameObject> sortedIndexOfPartsAndMainObject;
    public AllPartsPositionData()
    {
        this.allPartsPositionData = new List<PartPositionData>();

    }
}

public class PartPositionData// : MonoBehaviour
{
    public GameObject partObject;

    public Vector3 originalPosition;
    public Vector3 originalRotation;
    public Vector3 originalScale;

    public Vector3 dismantlePosition;
    public Vector3 dismantleRotation;
    public Vector3 dismantleScale;

    public Vector3 boundsMax;
    public Vector3 boundsMin;

    public Bounds partBounds;

    public Vector3 pivotOffset;

    Vector3 min;
    Vector3 max;

    // 8 corners of the box
    public Vector3 p0;
    public Vector3 p1;
    public Vector3 p2;
    public Vector3 p3;
    public Vector3 p4;
    public Vector3 p5;
    public Vector3 p6;
    public Vector3 p7;

    List<MeshRenderer> allPartMeshRenderers = new List<MeshRenderer>();

    public PartPositionData(GameObject PartObject)
    {

        this.originalPosition = new Vector3();
        this.originalRotation = new Vector3();
        this.originalScale = new Vector3();
        this.dismantlePosition = new Vector3();
        this.dismantleRotation = new Vector3();
        this.dismantleScale = new Vector3();
        this.boundsMax = new Vector3();
        this.boundsMin = new Vector3();
        this.partBounds = new Bounds();
        this.partObject = PartObject;

        //Debug.Log(";;;;;;;" + partObject.name);


        allPartMeshRenderers = GetChildMeshRenderers(this.partObject);
        initBoundsValues();
        initPoints();


    }

    public void initBoundsValues()
    {
        float maxX = 0f;
        float maxY = 0f;
        float maxZ = 0f;
        float minX = 0f;
        float minY = 0f;
        float minZ = 0f;

        //if (allPartMeshRenderers.Count == 1)
        //{
        //    Bounds bounds = allPartMeshRenderers[0].bounds;
        //    maxX = bounds.max.x;
        //    maxY = bounds.max.y;
        //    maxZ = bounds.max.z;
        //    minX = bounds.min.x;
        //    minY = bounds.min.y;
        //    minZ = bounds.min.z;
        //}
        //else
        {

            foreach (MeshRenderer meshRenderer in allPartMeshRenderers)
            {
                Bounds bounds = meshRenderer.bounds;

                if (Mathf.Abs(maxX) < Mathf.Abs(bounds.max.x))
                {
                    maxX = bounds.max.x;
                }
                if (Mathf.Abs(maxY) < Mathf.Abs(bounds.max.y))
                {
                    maxY = bounds.max.y;
                }
                if (Mathf.Abs(maxZ) < Mathf.Abs(bounds.max.z))
                {
                    maxZ = bounds.max.z;
                }
                if (Mathf.Abs(minX) < Mathf.Abs(bounds.min.x))
                {
                    minX = bounds.min.x;
                }
                if (Mathf.Abs(minY) < Mathf.Abs(bounds.min.y))
                {
                    minY = bounds.min.y;
                }
                if (Mathf.Abs(minZ) < Mathf.Abs(bounds.min.z))
                {
                    minZ = bounds.min.z;
                }

                this.partBounds = GrowBounds(this.partBounds, bounds);

                //maxX = Mathf.Max(maxX, meshRenderer.gameObject.transform.position.x - this.partObject.transform.position.x + bounds.max.x);
                //maxY = Mathf.Max(maxY, meshRenderer.gameObject.transform.position.y - this.partObject.transform.position.y + bounds.max.y);
                //maxZ = Mathf.Max(maxZ, meshRenderer.gameObject.transform.position.z - this.partObject.transform.position.z + bounds.max.z);
                //minX = Mathf.Min(minX, meshRenderer.gameObject.transform.position.x - this.partObject.transform.position.x - bounds.min.x);
                //minY = Mathf.Min(minY, meshRenderer.gameObject.transform.position.y - this.partObject.transform.position.y - bounds.min.y);
                //minZ = Mathf.Min(minZ, meshRenderer.gameObject.transform.position.z - this.partObject.transform.position.z - bounds.min.z);



            }
        }

        this.boundsMax = new Vector3(maxX, maxY, maxZ);
        this.boundsMin = new Vector3(minX, minY, minZ);

        this.partBounds = GetRenderersWorldCenter(partObject);

        pivotOffset = this.partBounds.center - partObject.transform.position;

        if (partObject.name == "full_pakha1")
        {

            //Vector3 center = GetRenderersWorldCenter(partObject);

            //Debug.Log(partObject.GetComponent<Renderer>().bounds.center + "---------------");
            //Debug.DrawLine(this.partBounds.center, new Vector3(this.partBounds.center.x + this.partBounds.max.x, this.partBounds.center.y, this.partBounds.center.z), Color.blue, 10000);
            //Debug.DrawLine(this.partBounds.center, new Vector3(this.partBounds.center.x, this.partBounds.center.y + this.partBounds.max.y, this.partBounds.center.z), Color.blue, 10000);
            //Debug.DrawLine(this.partBounds.center, new Vector3(this.partBounds.center.x, this.partBounds.center.y, this.partBounds.center.z + this.partBounds.max.z), Color.blue, 10000);

            //Debug.DrawLine(this.partBounds.center, new Vector3(this.partBounds.center.x + this.partBounds.min.x, this.partBounds.center.y, this.partBounds.center.z), Color.blue, 10000);
            //Debug.DrawLine(this.partBounds.center, new Vector3(this.partBounds.center.x, this.partBounds.center.y + this.partBounds.min.y, this.partBounds.center.z), Color.blue, 10000);
            //Debug.DrawLine(this.partBounds.center, new Vector3(this.partBounds.center.x, this.partBounds.center.y, this.partBounds.center.z + this.partBounds.min.z), Color.blue, 10000);


            //DrawBoundsBox(this.partBounds, Color.red, 10000);

            //OnDrawGizmos();

        }

        //Debug.DrawLine(partObject.transform.position, new Vector3(partObject.transform.position.x + this.boundsMax.x, partObject.transform.position.y, partObject.transform.position.z), Color.red, 10000);
        //Debug.DrawLine(partObject.transform.position, new Vector3(partObject.transform.position.x, partObject.transform.position.y + this.boundsMax.y, partObject.transform.position.z), Color.red, 10000);
        //Debug.DrawLine(partObject.transform.position, new Vector3(partObject.transform.position.x, partObject.transform.position.y, partObject.transform.position.z + this.boundsMax.z), Color.red, 10000);

        //Debug.DrawLine(partObject.transform.position, new Vector3(partObject.transform.position.x + this.boundsMin.x, partObject.transform.position.y, partObject.transform.position.z), Color.red, 10000);
        //Debug.DrawLine(partObject.transform.position, new Vector3(partObject.transform.position.x, partObject.transform.position.y + this.boundsMin.y, partObject.transform.position.z), Color.red, 10000);
        //Debug.DrawLine(partObject.transform.position, new Vector3(partObject.transform.position.x, partObject.transform.position.y, partObject.transform.position.z + this.boundsMin.z), Color.red, 10000);

        //Debug.Log(partObject.transform.position + " " + new Vector3(partObject.transform.position.x + this.boundsMax.x, partObject.transform.position.y, partObject.transform.position.z) + " Max x: " + this.boundsMax.x);
        //Debug.Log(partObject.transform.position + " " + new Vector3(partObject.transform.position.x, partObject.transform.position.y + this.boundsMax.y, partObject.transform.position.z) + " Max y: " + this.boundsMax.y);
        //Debug.Log(partObject.transform.position + " " + new Vector3(partObject.transform.position.x, partObject.transform.position.y, partObject.transform.position.z + this.boundsMax.z) + " Max z: " + this.boundsMax.z);

        //Debug.Log(partObject.transform.position + " " + new Vector3(partObject.transform.position.x + this.boundsMin.x, partObject.transform.position.y, partObject.transform.position.z) + " Min x: " + this.boundsMin.x);
        //Debug.Log(partObject.transform.position + " " + new Vector3(partObject.transform.position.x, partObject.transform.position.y + this.boundsMin.y, partObject.transform.position.z) + " Min y: " + this.boundsMin.y);
        //Debug.Log(partObject.transform.position + " " + new Vector3(partObject.transform.position.x, partObject.transform.position.y, partObject.transform.position.z + this.boundsMin.z) + " Min z: " + this.boundsMin.z);

    }

    public void initPoints()
    {
        min = this.partBounds.min;
        max = this.partBounds.max;

        // 8 corners of the box
        p0 = new Vector3(min.x, min.y, min.z);
        p1 = new Vector3(max.x, min.y, min.z);
        p2 = new Vector3(max.x, min.y, max.z);
        p3 = new Vector3(min.x, min.y, max.z);

        p4 = new Vector3(min.x, max.y, min.z);
        p5 = new Vector3(max.x, max.y, min.z);
        p6 = new Vector3(max.x, max.y, max.z);
        p7 = new Vector3(min.x, max.y, max.z);
    }
    public void DrawBoundsBox(Bounds bounds, Color color, float duration = 0f)
    {
        Vector3 min = bounds.min;
        Vector3 max = bounds.max;

        // 8 corners of the box
        Vector3 p0 = new Vector3(min.x, min.y, min.z);
        Vector3 p1 = new Vector3(max.x, min.y, min.z);
        Vector3 p2 = new Vector3(max.x, min.y, max.z);
        Vector3 p3 = new Vector3(min.x, min.y, max.z);

        Vector3 p4 = new Vector3(min.x, max.y, min.z);
        Vector3 p5 = new Vector3(max.x, max.y, min.z);
        Vector3 p6 = new Vector3(max.x, max.y, max.z);
        Vector3 p7 = new Vector3(min.x, max.y, max.z);

        // Bottom
        Debug.DrawLine(p0, p1, color, duration);
        Debug.DrawLine(p1, p2, color, duration);
        Debug.DrawLine(p2, p3, color, duration);
        Debug.DrawLine(p3, p0, color, duration);

        // Top
        Debug.DrawLine(p4, p5, color, duration);
        Debug.DrawLine(p5, p6, color, duration);
        Debug.DrawLine(p6, p7, color, duration);
        Debug.DrawLine(p7, p4, color, duration);

        // Sides
        Debug.DrawLine(p0, p4, color, duration);
        Debug.DrawLine(p1, p5, color, duration);
        Debug.DrawLine(p2, p6, color, duration);
        Debug.DrawLine(p3, p7, color, duration);
    }
    public Bounds GetRenderersWorldCenter(GameObject go)
    {
        Renderer[] renderers = go.GetComponentsInChildren<MeshRenderer>();
        if (renderers.Length == 0)
            return new Bounds();

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i].gameObject.activeInHierarchy == false)
            {
                renderers.ToList().RemoveAt(i);
            }
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        return bounds;
    }
    public Bounds GrowBounds(Bounds a, Bounds b)
    {

        a.Encapsulate(b);

        //Vector3 max = Vector3.Max(a.max, b.max);
        //Vector3 min = Vector3.Min(a.min, b.min);

        //a = new Bounds((max + min) * 0.5f, max - min);
        return a;
    }

    public List<MeshRenderer> GetChildMeshRenderers(GameObject parent)
    {
        // Get all MeshRenderers in the hierarchy, including inactive ones
        MeshRenderer[] allMeshRenderers = parent.GetComponentsInChildren<MeshRenderer>(true);

        // Exclude the parent's own MeshRenderer (if it has one)
        List<MeshRenderer> childMeshRenderers = allMeshRenderers
            //.Where(mr => mr.gameObject != parent)
            .ToList();

        return childMeshRenderers;
    }

    public void OnDrawGizmos()
    {
        Vector3 center = this.partBounds.center;

        Gizmos.DrawCube(this.partBounds.center, this.partBounds.size);

        Gizmos.DrawSphere(center, 1f);

        //Debug.DrawLine();

    }

}
