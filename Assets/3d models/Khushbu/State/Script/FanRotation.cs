using UnityEngine;

public class FanRotation : MonoBehaviour
{
    public float CurrentrotationSpeed = 100f; // Adjust this value to control the rotation speed
    public float rotationSpeed = 150f; // Initial rotation speed
    public float deceleration = 500f;   // How quickly the fan slows down (degrees per second squared)
    public bool isStopping = false;

    void FixedUpdate()
    {
        if (rotationSpeed > 0f)
        {
            this.transform.Rotate(Vector3.up, CurrentrotationSpeed * Time.deltaTime);
        }

        if (isStopping && CurrentrotationSpeed > 0f)
        {
            CurrentrotationSpeed -= deceleration * Time.deltaTime;
            if (CurrentrotationSpeed < 0f)
                CurrentrotationSpeed = 0f;
        }
        else
        {
           // CurrentrotationSpeed = rotationSpeed;
        }
    }


    //private void Start()
    //{

    //}
 
    //void FixedUpdate()
    //{
    //        // Rotate the fan blades around its local up axis (assuming the fan's rotation axis is aligned with the up axis)
    //        this.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    //}
}   
