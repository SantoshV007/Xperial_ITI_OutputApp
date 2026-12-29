using Suburb;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class HighlightObjectPool : MonoBehaviour
{
    [SerializeField]
    public List<SimpleOpenClose> highlightObjects = new List<SimpleOpenClose>();

    public GameObject mainCamera;

    public GameObject highlightedObject;

    private ControlsUI controlsUI;

    RaycastHit hit;
    // Start is called before the first frame update
    void Start()
    {
        controlsUI = FindFirstObjectByType<ControlsUI>();

        StartCoroutine(getHighlightObjectsAtInterval());
        
    }

    private void Update()
    {
        HighlightRaycastCheck();
    }

    IEnumerator getHighlightObjectsAtInterval()
    {
        getAllHighlightObjects();

        while (true)
        {
            yield return new WaitForSeconds(30f);

            getAllHighlightObjects();
        }
    }

    void getAllHighlightObjects()
    {
        highlightObjects = FindObjectsOfType<SimpleOpenClose>(true).ToList();
    }


    void HighlightRaycastCheck()
    {
        hit = new RaycastHit();

        if (Physics.Raycast(mainCamera.transform.position, mainCamera.transform.TransformDirection(Vector3.forward), out hit, 2.3f))
        {
            
            if (hit.collider.gameObject.GetComponent<SimpleOpenClose>())        // Highlighting interactable doors
            {
                // Debug.Log("Object with SimpleOpenClose script found");
                if (highlightedObject == null)
                {
                    if (hit.collider.gameObject.GetComponent<Outline>() == null)
                    {
                        try
                        {
                            highlightedObject = hit.collider.gameObject;                            
                            highlightedObject.AddComponent<Outline>().OutlineColor = Color.blue;// = true;
                            highlightedObject.GetComponent<Outline>().OutlineWidth = 20;
                            controlsUI.openControlUI("E", "Use Door");
                        }
                        catch { }
                    }
                    else
                    {
                        highlightedObject = hit.collider.gameObject;
                        highlightedObject.GetComponent<Outline>().OutlineColor = Color.blue;// = true;
                        highlightedObject.GetComponent<Outline>().OutlineWidth = 20;
                        highlightedObject.GetComponent<Outline>().enabled = true;

                        controlsUI.openControlUI("E", "Use Door");

                    }
                }
            }
            else
            {
                // Debug.Log("Object doesn't have script SimpleOpenClose attached");
                if (highlightedObject != null)
                {
                    if (highlightedObject.GetComponent<Outline>() != null)
                    {
                        highlightedObject.GetComponent<Outline>().enabled = false;
                        highlightedObject = null;
                        controlsUI.closeControlUI();
                    }
                }

            }



            // Debug.DrawRay(mainCamera.transform.position, mainCamera.transform.TransformDirection(Vector3.forward) * hit.distance, Color.yellow);
            // Debug.Log("Did Hit");
        }
        else
        {
            // Debug.DrawRay(mainCamera.transform.position, mainCamera.transform.TransformDirection(Vector3.forward) * 1000, Color.white);
            //   Debug.Log("Did not Hit");

            if (highlightedObject != null)
            {
                if (highlightedObject.GetComponent<Outline>() != null)
                {
                    highlightedObject.GetComponent<Outline>().enabled = false;
                    highlightedObject = null;
                    controlsUI.closeControlUI();
                }
            }
        }

    }



}
