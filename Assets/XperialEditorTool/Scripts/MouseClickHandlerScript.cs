using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseClickHandlerScript : MonoBehaviour
{
    void Update()
    {
        // Check for mouse button press
        if (Input.GetMouseButtonDown(0)) // 0 for left mouse button
        {
            // Raycast from the mouse position
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                // Check if the ray hit this GameObject
                if (hit.transform == transform)
                {
                    Debug.Log("Mouse click detected on 3D object! : "+ transform.gameObject.name);
                    
                }
            }
        }
    }
}
