using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using DG.Tweening;
using System;

public class Fan_Appliance : MonoBehaviour
{
    [SerializeField]
    private GameObject fanObject;

    [SerializeField]
    private CircuitBreaker circuitBreaker;

    [SerializeField]
    private int totalFanSpeed = 3;

    [SerializeField]
    private int currentFanSpeed = 1;

    [Tooltip("Rotations per second at speed 1")]
    [SerializeField]
    private float rotationsPerSecondAtSpeed1 = 1f;

    [Tooltip("How long it takes to ramp speed up or down")]
    [SerializeField]
    private float speedTransitionDuration = 2f;

    [SerializeField]
    private bool isfanOn = false;

    [Header("Regulator Speed Circles")]
    [Tooltip("One circle per fan speed. Index 0 is speed 0, index 1 is speed 1, and so on. Only the circle for the current speed is active. If the current speed has no circle, all circles are hidden.")]
    [SerializeField]
    private List<GameObject> regulatorSpeedCircles = new List<GameObject>();

    private float currentRotationSpeed;
    private Tween speedTween;

    // Speeds at which the fan has actually rotated. A speed is only added while
    // the fan is turning, so merely changing the speed setting does not count.
    private readonly HashSet<int> rotatedSpeeds = new HashSet<int>();

    /// <summary>Currently selected speed (0 means off).</summary>
    public int CurrentFanSpeed => currentFanSpeed;

    /// <summary>Number of speeds the fan supports.</summary>
    public int TotalFanSpeed => totalFanSpeed;

    /// <summary>True while the fan is switched on.</summary>
    public bool IsFanOn => isfanOn;

    /// <summary>True when the fan object is actually turning right now.</summary>
    public bool IsRotating => fanObject != null && Mathf.Abs(currentRotationSpeed) > 0.001f;

    /// <summary>True when the fan has actually rotated at every supported speed.</summary>
    public bool HasRotatedAtAllSpeeds
    {
        get
        {
            if (totalFanSpeed <= 0)
            {
                return false;
            }

            for (int speed = 1; speed <= totalFanSpeed; speed++)
            {
                if (!rotatedSpeeds.Contains(speed))
                {
                    return false;
                }
            }

            return true;
        }
    }

    /// <summary>True when the fan has actually rotated at the given speed.</summary>
    public bool HasRotatedAtSpeed(int speed)
    {
        return rotatedSpeeds.Contains(speed);
    }

    void OnEnable()
    {
        if (circuitBreaker != null)
            circuitBreaker.OnStateChanged += OnCircuitBreakerStateChanged;
    }

    void OnDisable()
    {
        if (circuitBreaker != null)
            circuitBreaker.OnStateChanged -= OnCircuitBreakerStateChanged;

        speedTween?.Kill();
    }

    void Start()
    {
        currentRotationSpeed = GetTargetRotationSpeed();
        RefreshRegulatorSpeedCircles();
    }

    private void OnValidate()
    {
        totalFanSpeed = Mathf.Max(1, totalFanSpeed);
        currentFanSpeed = Mathf.Clamp(currentFanSpeed, 0, totalFanSpeed);
        RefreshRegulatorSpeedCircles();
    }

    void Update()
    {
        if (fanObject != null && Mathf.Abs(currentRotationSpeed) > 0.001f)
        {
            fanObject.transform.Rotate(Vector3.up, currentRotationSpeed * Time.deltaTime, Space.Self);

            // Record that this speed was really used. The speed only counts
            // once the fan is actually turning, not just when it is selected.
            if (currentFanSpeed > 0 && currentFanSpeed <= totalFanSpeed)
            {
                rotatedSpeeds.Add(currentFanSpeed);
            }
        }
    }

    public void ToggleFan()
    {
        isfanOn = !isfanOn;
        UpdateRotationSpeedTarget();
    }

    public void IncreaseFanSpeed()
    {
        if (currentFanSpeed < totalFanSpeed)
        {
            currentFanSpeed++;
        }
        else
        {
            currentFanSpeed = 0;
        }

        RefreshRegulatorSpeedCircles();
        UpdateRotationSpeedTarget();
    }

    /// <summary>
    /// Shows only the circle that represents the current fan speed. If the
    /// current speed has no circle (missing entry, null reference, or a list
    /// that is too short), every circle is hidden.
    /// </summary>
    private void RefreshRegulatorSpeedCircles()
    {
        if (regulatorSpeedCircles == null)
        {
            return;
        }

        // The list is indexed by the speed value itself: index 0 is speed 0.
        int activeIndex = currentFanSpeed;
        bool hasActiveCircle = activeIndex >= 0 &&
                               activeIndex < regulatorSpeedCircles.Count &&
                               regulatorSpeedCircles[activeIndex] != null;

        for (int i = 0; i < regulatorSpeedCircles.Count; i++)
        {
            GameObject circle = regulatorSpeedCircles[i];
            if (circle == null)
            {
                continue;
            }

            bool shouldBeActive = hasActiveCircle && i == activeIndex;
            if (circle.activeSelf != shouldBeActive)
            {
                circle.SetActive(shouldBeActive);
            }
        }
    }

    private float GetTargetRotationSpeed()
    {
        if (!isfanOn || currentFanSpeed <= 0)
            return 0f;

        // If a circuit breaker is assigned and it's not passing power, fan should not spin
        if (circuitBreaker != null && !circuitBreaker.IsPowered())
            return 0f;

        return currentFanSpeed * rotationsPerSecondAtSpeed1 * 360f;
    }

    private void UpdateRotationSpeedTarget()
    {
        float target = GetTargetRotationSpeed();

        speedTween?.Kill();
        speedTween = DOTween.To(() => currentRotationSpeed, x => currentRotationSpeed = x, target, speedTransitionDuration)
            .SetEase(Ease.InOutSine)
            .SetLink(gameObject);
    }

    private void OnCircuitBreakerStateChanged(CircuitState state)
    {
        // Keep the manual on/off selection, but update running state if power is lost or restored
        UpdateRotationSpeedTarget();
    }
}
