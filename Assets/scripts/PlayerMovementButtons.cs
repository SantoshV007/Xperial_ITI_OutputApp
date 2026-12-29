using Suburb;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlayerMovementButtons : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public SimplePlayerController simplePlayerController;


    private void Start()
    {
        simplePlayerController = GameObject.FindFirstObjectByType<SimplePlayerController>();
    }

    private void Update()
    {
        // This is to ensure that the button's parent is active in the hierarchy
        if (this.gameObject.transform.parent.gameObject.activeInHierarchy == false)
        {
            simplePlayerController.MoveBtnClickUp();
            simplePlayerController.RotateBtnClickUp();
        }
    }

    private void OnDisable()
    {
        // Simulate pointer up to reset state
        if (simplePlayerController != null)
        {
            simplePlayerController.MoveBtnClickUp();
            simplePlayerController.RotateBtnClickUp();
        }
    }

    private void OnEnable()
    {
        if (simplePlayerController != null)
        {
            simplePlayerController.MoveBtnClickUp();
            simplePlayerController.RotateBtnClickUp();
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (this.gameObject.transform.parent.name == "Move" && this.gameObject.transform.parent.gameObject.activeInHierarchy == true)
        {
            switch (this.gameObject.name)
            {
                case "Up":
                    simplePlayerController.MoveBtn("Up");
                    simplePlayerController.VerticalInput = 1f;
                    //Debug.Log("Move Up");
                    break;
                case "Down":
                    simplePlayerController.MoveBtn("Down");
                    simplePlayerController.VerticalInput = -1f;
                    //Debug.Log("Move down");
                    break;
                case "Left":
                    simplePlayerController.MoveBtn("Left");
                    simplePlayerController.HorizontalInput = -1f;
                    //Debug.Log("Move left");
                    break;
                case "Right":
                    simplePlayerController.MoveBtn("Right");
                    simplePlayerController.HorizontalInput = 1f;
                    //Debug.Log("Move right");
                    break;
            }

        }
        else if (this.gameObject.transform.parent.name == "Rotation" && this.gameObject.transform.parent.gameObject.activeInHierarchy == true)
        {
            switch (this.gameObject.name)
            {
                case "Up":
                    simplePlayerController.RotateBtn("Up");
                    //Debug.Log("Rotation Up");
                    break;
                case "Down":
                    simplePlayerController.RotateBtn("Down");
                    //Debug.Log("Rotation down");
                    break;
                case "Left":
                    simplePlayerController.RotateBtn("Left");
                    //Debug.Log("Rotation left");
                    break;
                case "Right":
                    simplePlayerController.RotateBtn("Right");
                    //Debug.Log("Rotation right");
                    break;
            }
        }

        if(this.gameObject.transform.parent.gameObject.activeInHierarchy == false)
        {
            simplePlayerController.MoveBtnClickUp();
            simplePlayerController.RotateBtnClickUp();
        }

    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (this.gameObject.transform.parent.name == "Move")
        {
            switch (this.gameObject.name)
            {
                case "Up":
                    simplePlayerController.MoveBtnClickUp();
                    //Debug.Log("Move Up off");
                    break;
                case "Down":
                    simplePlayerController.MoveBtnClickUp();
                    //Debug.Log("Move down off");
                    break;
                case "Left":
                    simplePlayerController.MoveBtnClickUp();
                    //Debug.Log("Move left off");
                    break;
                case "Right":
                    simplePlayerController.MoveBtnClickUp();
                    //Debug.Log("Move right off");
                    break;
            }

        }
        else if (this.gameObject.transform.parent.name == "Rotation")
        {
            switch (this.gameObject.name)
            {
                case "Up":
                    simplePlayerController.RotateBtnClickUp();
                    //Debug.Log("Rotation Up off");
                    break;
                case "Down":
                    simplePlayerController.RotateBtnClickUp();
                    //Debug.Log("Rotation down off");
                    break;
                case "Left":
                    simplePlayerController.RotateBtnClickUp();
                    //Debug.Log("Rotation left off");
                    break;
                case "Right":
                    simplePlayerController.RotateBtnClickUp();
                    //Debug.Log("Rotation right off");
                    break;
            }
        }

    }


}
