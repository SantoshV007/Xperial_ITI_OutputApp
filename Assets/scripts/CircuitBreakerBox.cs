using System;
using DG.Tweening;
using UnityEngine;

public class CircuitBreakerBox : MonoBehaviour
{
    [SerializeField]
    private GameObject panelCover;
    [SerializeField]
    private float openPanelDuration = 1f;
    [SerializeField]
    private Vector3 rotationAxis = Vector3.right;
    [SerializeField]
    private float panelOpenAngle = 90f;
    [SerializeField]
    private float panelClosedAngle = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OpenPanel()
    {
        if (panelCover != null)
        {
            Vector3 targetEuler = panelCover.transform.localEulerAngles;
            if (Mathf.Abs(rotationAxis.x) > 0.5f) targetEuler.x = panelOpenAngle;
            if (Mathf.Abs(rotationAxis.y) > 0.5f) targetEuler.y = panelOpenAngle;
            if (Mathf.Abs(rotationAxis.z) > 0.5f) targetEuler.z = panelOpenAngle;

            panelCover.transform.DOLocalRotate(targetEuler, openPanelDuration);
        }
    }

    public void ClosePanel()
    {
        if (panelCover != null)
        {
            Vector3 targetEuler = panelCover.transform.localEulerAngles;
            if (Mathf.Abs(rotationAxis.x) > 0.5f) targetEuler.x = panelClosedAngle;
            if (Mathf.Abs(rotationAxis.y) > 0.5f) targetEuler.y = panelClosedAngle;
            if (Mathf.Abs(rotationAxis.z) > 0.5f) targetEuler.z = panelClosedAngle;

            panelCover.transform.DOLocalRotate(targetEuler, openPanelDuration);
        }
    }
}
