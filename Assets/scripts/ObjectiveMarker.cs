using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using static UnityEngine.GraphicsBuffer;

public class ObjectiveMarker : MonoBehaviour
{
    [SerializeField] private Camera DisplayCamera;
    [SerializeField] private Sprite arrowSprite;
    [SerializeField] private Sprite crossSprite;
    [SerializeField] private List<GameObject> ObjectiveMarkersPostions = new List<GameObject>();
    [SerializeField] public List<GameObject> ObjectiveMarkers = new List<GameObject>();

    public int activeMarker = 1;

    [SerializeField]  private Transform targetTransform;
    [SerializeField]  private RectTransform pointerRectTransform;
    [SerializeField]  private Image pointerImage;

    float borderSize = 100f;

    private void Awake()
    {
        pointerRectTransform = ObjectiveMarkers[activeMarker - 1].GetComponent<RectTransform>();
        pointerImage = ObjectiveMarkers[activeMarker - 1].GetComponent<Image>();
        targetTransform = ObjectiveMarkersPostions[activeMarker - 1].transform;
    }


    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    private void Update()
    {

        Vector3 targetPositionScreenPoint = DisplayCamera.WorldToScreenPoint(targetTransform.position);
        bool isoffScreen = checkIfTargetOffScreen(targetTransform.position);

        if (isoffScreen)
        {

            

            pointerImage.sprite = arrowSprite;

            Vector3 cappedTargetScreenPosition = targetPositionScreenPoint;

            if (cappedTargetScreenPosition.x <= borderSize)
            {
                cappedTargetScreenPosition.x = borderSize;
            }

            if (cappedTargetScreenPosition.x >= Screen.width - borderSize)
            {
                cappedTargetScreenPosition.x = Screen.width - borderSize;
            }

            if (cappedTargetScreenPosition.y <= borderSize)
            {
                cappedTargetScreenPosition.y = borderSize;
            }

            if (cappedTargetScreenPosition.y >= Screen.height - borderSize)
            {
                cappedTargetScreenPosition.y = Screen.height - borderSize;
            }

            if (Vector3.Dot((targetTransform.position - DisplayCamera.gameObject.transform.position), DisplayCamera.gameObject.transform.forward) < 0)
            {

                if (targetPositionScreenPoint.x < Screen.width / 2)
                {
                    cappedTargetScreenPosition.x = Screen.width - borderSize;
                }
                else
                {
                    cappedTargetScreenPosition.x = borderSize;
                }

                if (targetPositionScreenPoint.y < Screen.height / 2)
                {
                    cappedTargetScreenPosition.y = Screen.height - borderSize;
                }
                else
                {
                    cappedTargetScreenPosition.y = borderSize;
                }




            }

            RotatePointerTowardsTargetPosition(cappedTargetScreenPosition);

            Vector3 pointerWorldPosition = cappedTargetScreenPosition;//DisplayCamera.ScreenToWorldPoint(cappedTargetScreenPosition);
            pointerRectTransform.position = pointerWorldPosition;
            pointerRectTransform.localPosition = new Vector3(pointerRectTransform.localPosition.x, pointerRectTransform.localPosition.y, 0f);

        } 
        else 
        {
            if (pointerImage.gameObject.name == "DisplayMarker_1")
            {
                pointerImage.sprite = null;
            }
            else
            { 

                pointerImage.sprite = crossSprite;
                Vector3 pointerWorldPosition = targetPositionScreenPoint;// DisplayCamera.ScreenToWorldPoint(targetPositionScreenPoint);
                pointerRectTransform.position = pointerWorldPosition;
                pointerRectTransform.localPosition = new Vector3(pointerRectTransform.localPosition.x, pointerRectTransform.localPosition.y, 0f);

                pointerRectTransform.localEulerAngles = Vector3.zero;
            }
        }
    }


    private bool checkIfTargetOffScreen(Vector3 targetPosition)
    {
        Vector3 targetPositionScreenPoint = DisplayCamera.WorldToScreenPoint(targetPosition);        
        bool isoffScreen = Vector3.Dot((targetPosition - DisplayCamera.gameObject.transform.position), DisplayCamera.gameObject.transform.forward) < 0 || targetPositionScreenPoint.x <= borderSize || targetPositionScreenPoint.x >= Screen.width - borderSize || targetPositionScreenPoint.y <= borderSize || targetPositionScreenPoint.y >= Screen.height - borderSize;

        return isoffScreen;
    }

    private void RotatePointerTowardsTargetPosition(Vector3 markerPosition)
    {

        float angle;      


        if(markerPosition.x < Screen.width / 2)
        {
            if(markerPosition.y < Screen.height / 3)
            {
                angle = 180 + 40;
            }
            else if(markerPosition.y > (Screen.height / 3) * 2)
            {
                angle = 180 - 40;
            }
            else
            {
                angle = 180;
            }


        }
        else
        {
            if (markerPosition.y < Screen.height / 3)
            {
                angle = -40;
            }
            else if (markerPosition.y > (Screen.height / 3) * 2)
            {
                angle = 40;
            }
            else
            {
                angle = 0;
            }

        }


        pointerRectTransform.localEulerAngles = new Vector3(0, 0, angle);

    }

    public void setActiveMarkerNumber(int orderNumber)
    {
        this.activeMarker = orderNumber;

        pointerRectTransform = ObjectiveMarkers[activeMarker - 1].GetComponent<RectTransform>();
        pointerImage = ObjectiveMarkers[activeMarker - 1].GetComponent<Image>();
        targetTransform = ObjectiveMarkersPostions[activeMarker - 1].transform;

    }

    public void Hide()
    {
        gameObject.SetActive(false);
    }

    public void Show(Vector3 targetPosition)
    {
        gameObject.SetActive(true);
        this.targetTransform.position = targetPosition;
    }


}
