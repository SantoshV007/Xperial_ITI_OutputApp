using System.Collections;
using UnityEngine;
using DG.Tweening;
using System;
using System.Collections.Generic;
using UnityEngine.Events;

public enum CircuitState { Off, On, Tripped }

public enum CircuitBreakerIssueType
{
    None,
    TargetTripsBack,
    PersistentTripOnReset,
    DistinctTrippedPosition,
    OverloadTrip,
    ShortCircuitTrip,
    EarthGroundFaultTrip,
    RepeatedTripping
}

public class CircuitBreaker : MonoBehaviour
{
    [SerializeField]
    private UI_Template_Manager uiTemplateManager;
    [SerializeField]
    private bool isMain = false;

    [Tooltip("For normal breakers: the main breaker this depends on")]
    [SerializeField]
    private CircuitBreaker referencedMainBreaker;

    [Tooltip("The handle or transform that will be rotated to show On/Off/Tripped")]
    [SerializeField]
    private GameObject handleObject;

    [Tooltip("Which local axis to rotate on (use one axis component non-zero)")]
    [SerializeField]
    private Vector3 rotationAxis = Vector3.right;

    [SerializeField]
    private float angleOff = -30f;
    [SerializeField]
    private float angleOn = 30f;
    [SerializeField]
    private float angleTripped = -90f;
    [SerializeField]
    private float rotationDuration = 0.5f;

    [Header("Visual issue overrides")]
    [Tooltip("Original model root for this breaker - will be disabled when an issue model is applied")]
    [SerializeField]
    private GameObject originalModel;

    [Tooltip("Alternative models to represent different issues. Index corresponds to issue index used in ApplyIssue().")]
    [SerializeField]
    private List<GameObject> issueModels = new List<GameObject>();

    [Tooltip("Optional alternate materials for the main renderer when an issue is applied")]
    [SerializeField]
    private List<Material> issueMaterials = new List<Material>();

    [Tooltip("Issue type for each model index, matching the issueModels list order")]
    [SerializeField]
    private List<CircuitBreakerIssueType> issueTypes = new List<CircuitBreakerIssueType>();

    [Tooltip("The currently selected issue index. If set, the current issue type is synchronized automatically.")]
    [SerializeField]
    private int currentIssueIndex = -1; // -1 == no issue

    [Tooltip("The currently selected issue type. If set, the current issue index is adjusted automatically.")]
    [SerializeField]
    private CircuitBreakerIssueType currentIssueType = CircuitBreakerIssueType.None;

    [Tooltip("Other breakers that trip together for earth/ground fault behavior")]
    [SerializeField]
    private List<CircuitBreaker> pairedBreakers = new List<CircuitBreaker>();

    [Tooltip("Renderer on the original model whose material may be swapped")]
    [SerializeField]
    private MeshRenderer modelRenderer;

    [SerializeField]
    private CircuitState state = CircuitState.Off;
    [SerializeField]
    private bool startOn = false;
    private Tween rotationTween;
    private Coroutine issueTripCoroutine;
    private bool isTripLocked = false;
    private bool lastPoweredState = false;

    public event Action<CircuitState> OnStateChanged;

    [Header("Events")]
    public UnityEvent OnHandleClick;

    void OnValidate()
    {
        SyncCurrentIssueSelection();
        if (Application.isPlaying)
        {
            SubscribeReferencedMainBreaker();
            if (state == CircuitState.On && currentIssueType != CircuitBreakerIssueType.None)
            {
                HandleIssueBehavior(state);
            }
            EnsurePowerStateEvent();
        }
    }

    private void SyncCurrentIssueSelection()
    {
        if (currentIssueIndex >= 0 && currentIssueIndex < issueTypes.Count)
        {
            currentIssueType = issueTypes[currentIssueIndex];
            return;
        }

        if (currentIssueType != CircuitBreakerIssueType.None)
        {
            int foundIndex = issueTypes.FindIndex(issue => issue == currentIssueType);
            if (foundIndex >= 0)
            {
                currentIssueIndex = foundIndex;
                return;
            }
        }

        currentIssueIndex = -1;
        currentIssueType = CircuitBreakerIssueType.None;
    }

    private CircuitBreaker subscribedReferencedBreaker;

    void OnEnable()
    {
        SubscribeReferencedMainBreaker();
    }

    void OnDisable()
    {
        UnsubscribeReferencedMainBreaker();
    }

    private void SubscribeReferencedMainBreaker()
    {
        if (subscribedReferencedBreaker == referencedMainBreaker)
            return;

        UnsubscribeReferencedMainBreaker();

        if (referencedMainBreaker != null)
        {
            subscribedReferencedBreaker = referencedMainBreaker;
            subscribedReferencedBreaker.OnStateChanged += OnReferencedMainBreakerStateChanged;
        }
    }

    private void UnsubscribeReferencedMainBreaker()
    {
        if (subscribedReferencedBreaker != null)
        {
            subscribedReferencedBreaker.OnStateChanged -= OnReferencedMainBreakerStateChanged;
            subscribedReferencedBreaker = null;
        }
    }

    private void OnReferencedMainBreakerStateChanged(CircuitState state)
    {
        EnsurePowerStateEvent();
    }

    void Start()
    {
        UpdateVisuals(false);
        lastPoweredState = IsPowered();

        if (startOn)
        {
            SetState(CircuitState.On, false);
        }
    }

    void Update()
    {
        if (handleObject == null)
            return;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                TryHandleClick(touch.position);
            }
        }
        else if (Input.GetMouseButtonDown(0))
        {
            TryHandleClick(Input.mousePosition);
        }
    }

    private void TryHandleClick(Vector2 screenPosition)
    {
        Camera cam = uiTemplateManager.template_Camera;
        if (cam == null)
            return;

        Ray ray = cam.ScreenPointToRay(screenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            if (IsHandleHit(hit.collider.gameObject))
            {
                OnHandleTapped();
            }
        }
    }

    private bool IsHandleHit(GameObject hitObject)
    {
        if (hitObject == handleObject)
            return true;
        return hitObject.transform.IsChildOf(handleObject.transform);
    }

    public void OnHandleTapped()
    {
        OnHandleClick?.Invoke();
        if (state == CircuitState.Tripped)
        {
            SetState(CircuitState.On, true);
            return;
        }

        if (state == CircuitState.On)
        {
            SetState(CircuitState.Off, true);
            return;
        }

        SetState(CircuitState.On, true);
    }

    public CircuitState State => state;

    // Returns true only when this breaker is On and (for normal breakers) its main is powered
    public bool IsPowered()
    {
        if (state != CircuitState.On) return false;
        //if (currentIssueIndex != -1) return false;
        if (currentIssueType != CircuitBreakerIssueType.None) return false;
        if (!isMain && referencedMainBreaker != null)
            return referencedMainBreaker.IsPowered();
        return true;
    }

    public void Toggle()
    {
        if (state == CircuitState.Tripped) return;
        SetState(state == CircuitState.On ? CircuitState.Off : CircuitState.On, true);
    }

    public void TurnOff()
    {
        //if (state == CircuitState.Tripped) return;
        if (state == CircuitState.Off) return;
        SetState(CircuitState.Off, true);
    }

    public void Trip()
    {
        if (state == CircuitState.Tripped || isTripLocked) return;
        isTripLocked = true;
        CancelIssueTripCoroutine();
        SetState(CircuitState.Tripped, true);

        if (currentIssueType == CircuitBreakerIssueType.EarthGroundFaultTrip)
        {
            foreach (CircuitBreaker paired in pairedBreakers)
            {
                if (paired != null)
                    paired.Trip();
            }
        }

        isTripLocked = false;
    }

    public void ResetBreaker()
    {
        CancelIssueTripCoroutine();
        SetState(CircuitState.Off, true);
    }

    public void ClearIssue()
    {
        currentIssueIndex = -1;
        currentIssueType = CircuitBreakerIssueType.None;
        RestoreModel();
        UpdateVisuals(false);
        EnsurePowerStateEvent();
    }

    public void SetState(CircuitState newState, bool animate = true)
    {
        CancelIssueTripCoroutine();
        state = newState;
        UpdateVisuals(animate);
        OnStateChanged?.Invoke(state);
        lastPoweredState = IsPowered();
        HandleIssueBehavior(newState);
    }

    private void HandleIssueBehavior(CircuitState newState)
    {
        if (currentIssueType == CircuitBreakerIssueType.None) return;
        if (newState != CircuitState.On) return;

        switch (currentIssueType)
        {
            case CircuitBreakerIssueType.TargetTripsBack:
                StartIssueTripSequence(0.4f);
                break;
            case CircuitBreakerIssueType.PersistentTripOnReset:
                Trip();
                break;
            case CircuitBreakerIssueType.OverloadTrip:
                StartIssueTripSequence(0.7f);
                break;
            case CircuitBreakerIssueType.ShortCircuitTrip:
                StartIssueTripSequence(0.05f);
                break;
            case CircuitBreakerIssueType.EarthGroundFaultTrip:
                StartIssueTripSequence(0.2f);
                break;
            case CircuitBreakerIssueType.RepeatedTripping:
                StartIssueTripSequence(0.3f);
                break;
        }
    }

    private void StartIssueTripSequence(float delay)
    {
        CancelIssueTripCoroutine();
        issueTripCoroutine = StartCoroutine(IssueTripRoutine(delay));
    }

    private IEnumerator IssueTripRoutine(float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        issueTripCoroutine = null;

        if (state != CircuitState.On)
            yield break;

        Trip();
    }

    private void CancelIssueTripCoroutine()
    {
        if (issueTripCoroutine != null)
        {
            StopCoroutine(issueTripCoroutine);
            issueTripCoroutine = null;
        }
    }

    private void EnsurePowerStateEvent()
    {
        if (!Application.isPlaying)
            return;

        bool currentPowered = IsPowered();
        if (currentPowered != lastPoweredState)
        {
            lastPoweredState = currentPowered;
            OnStateChanged?.Invoke(state);
        }
    }

    private Ease GetRotationEase()
    {
        if (currentIssueType == CircuitBreakerIssueType.ShortCircuitTrip && state == CircuitState.Tripped)
            return Ease.Flash;
        return Ease.InOutSine;
    }

    private void UpdateVisuals(bool animate)
    {
        float targetAngle = angleOff;
        if (state == CircuitState.On) targetAngle = angleOn;
        else if (state == CircuitState.Tripped) targetAngle = angleTripped;

        if (handleObject != null)
        {
            Vector3 targetEuler = handleObject.transform.localEulerAngles;
            if (Mathf.Abs(rotationAxis.x) > 0.5f) targetEuler.x = targetAngle;
            if (Mathf.Abs(rotationAxis.y) > 0.5f) targetEuler.y = targetAngle;
            if (Mathf.Abs(rotationAxis.z) > 0.5f) targetEuler.z = targetAngle;

            rotationTween?.Kill();
            if (animate)
                rotationTween = handleObject.transform.DOLocalRotate(targetEuler, rotationDuration).SetEase(GetRotationEase()).SetLink(gameObject);
            else
                handleObject.transform.localEulerAngles = targetEuler;
        }

        if (currentIssueIndex != -1)
        {
            ApplyIssueVisual(currentIssueIndex);
        }
        else
        {
            RestoreModel();
        }
    }

    // Apply an issue by index. This will change visuals and cause the breaker to use the configured fault behavior.
    public void ApplyIssue(int issueIndex)
    {
        if (issueIndex < 0 || issueIndex >= issueModels.Count) return;
        currentIssueIndex = issueIndex;
        currentIssueType = issueTypes.Count > issueIndex ? issueTypes[issueIndex] : CircuitBreakerIssueType.None;
        ApplyIssueVisual(issueIndex);
        if (state == CircuitState.On)
        {
            HandleIssueBehavior(state);
        }
        EnsurePowerStateEvent();
    }

    private void ApplyIssueVisual(int issueIndex)
    {
        // if (originalModel != null)
        //     originalModel.SetActive(false);

        for (int i = 0; i < issueModels.Count; i++)
        {
            if (issueModels[i] != null)
                issueModels[i].SetActive(i == issueIndex);
        }

        if (modelRenderer != null && issueIndex < issueMaterials.Count && issueMaterials[issueIndex] != null)
        {
            modelRenderer.material = issueMaterials[issueIndex];
        }
    }

    private void RestoreModel()
    {
        if (originalModel != null)
            originalModel.SetActive(true);

        for (int i = 0; i < issueModels.Count; i++)
            if (issueModels[i] != null) issueModels[i].SetActive(false);
    }
}
