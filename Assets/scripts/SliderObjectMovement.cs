using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using DG.Tweening;
using System.Collections.Generic;

[System.Serializable]
public class TransformKey
{
    public Vector3 position;
    public Vector3 rotation;
    public bool triggerEvent;
    public UnityEvent onReached;
}

public class SliderObjectMovement : MonoBehaviour, IPointerUpHandler
{
    [Header("References")]
    [SerializeField] private GameObject targetObject;
    [SerializeField] private Slider slider;

    [Header("Transform Keys")]
    [SerializeField] private List<TransformKey> transformKeys = new List<TransformKey>();

    [Header("Settings")]
    [SerializeField] private float moveDuration = 0.3f;
    [SerializeField] private Ease moveEase = Ease.OutQuad;

    private bool isDragging;
    private int currentSnapIndex = -1;

    private void Start()
    {
        if (slider == null || targetObject == null || transformKeys.Count == 0)
            return;

        slider.minValue = 0f;
        slider.maxValue = transformKeys.Count - 1;
        slider.wholeNumbers = false;
        slider.onValueChanged.AddListener(OnSliderValueChanged);

        ApplyTransform(0f);
        currentSnapIndex = 0;
        TryInvokeEvent(0);
    }

    private void Update()
    {
        if (isDragging)
        {
            ApplyTransform(slider.value);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        int nearest = GetNearestIndex(slider.value);
        currentSnapIndex = nearest;
        SnapToNearest(nearest);
    }

    private void OnSliderValueChanged(float value)
    {
        isDragging = true;
        ApplyTransform(value);
    }

    private int GetNearestIndex(float value)
    {
        return Mathf.RoundToInt(value);
    }

    private void ApplyTransform(float sliderValue)
    {
        if (transformKeys.Count == 0) return;

        int lastIndex = transformKeys.Count - 1;
        sliderValue = Mathf.Clamp(sliderValue, 0f, lastIndex);

        int lowerIndex = Mathf.FloorToInt(sliderValue);
        int upperIndex = Mathf.CeilToInt(sliderValue);
        float t = sliderValue - lowerIndex;

        lowerIndex = Mathf.Clamp(lowerIndex, 0, lastIndex);
        upperIndex = Mathf.Clamp(upperIndex, 0, lastIndex);

        Vector3 targetPos = Vector3.Lerp(transformKeys[lowerIndex].position, transformKeys[upperIndex].position, t);
        Vector3 targetRot = Vector3.Lerp(transformKeys[lowerIndex].rotation, transformKeys[upperIndex].rotation, t);

        targetObject.transform.DOLocalMove(targetPos, moveDuration).SetEase(moveEase).SetUpdate(true);
        targetObject.transform.DOLocalRotate(targetRot, moveDuration, RotateMode.Fast).SetEase(moveEase).SetUpdate(true);
    }

    public void SnapToNearest(int index)
    {
        if (transformKeys.Count == 0) return;

        index = Mathf.Clamp(index, 0, transformKeys.Count - 1);
        currentSnapIndex = index;
        slider.DOValue(index, moveDuration).SetEase(moveEase).SetUpdate(true).OnComplete(() => TryInvokeEvent(index));
    }

    private void TryInvokeEvent(int index)
    {
        if (index < 0 || index >= transformKeys.Count) return;

        TransformKey key = transformKeys[index];
        if (key.triggerEvent && key.onReached != null)
        {
            key.onReached.Invoke();
        }
    }

    private void OnDestroy()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(OnSliderValueChanged);
    }
}
