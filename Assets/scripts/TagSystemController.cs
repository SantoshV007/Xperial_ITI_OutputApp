using System;
using System.Collections.Generic;
using UnityEngine;

// This class is responsible for managing a tagging system for GameObjects.
public class TagSystemController : MonoBehaviour
{
    [SerializeField]
    public GameObject OriginalUtilityMachineObject;

    // Public reference to the Utility Machine GameObject.
    [SerializeField]
    public GameObject UtilityMachineObject;

    // Public reference to the current main object.
    [SerializeField]
    public GameObject currentMainObject;

    // Public reference to the currently selected part object.
    [SerializeField]
    public GameObject currentSelectedPart;

    // A list to store pairings of main objects and their part objects.
    public List<MainObjectAndPartObjectPairing> mainObjectAndPartObjectPairings;


    // Start is called once before the first execution of Update after the MonoBehaviour is created.
    void Start()
    {
        
    }

    // Update is called once per frame.
    void Update()
    {
        
    }

    // Initializes the tag system by finding and pairing objects.
    public void initTagSystem()
    {
        // Gets all objects with the TagHolder component in the scene.
        TagHolder[] tagHolders = FindObjectsOfType<TagHolder>();
        // Creates a list to hold the main object and part objects.
        mainObjectAndPartObjectPairings = new List<MainObjectAndPartObjectPairing>();
        // Iterates through each TagHolder object.
        foreach (TagHolder singleTagHolder in tagHolders)
        {
            // Checks if the object is a main object.
            if (singleTagHolder.isMainObject)
            {
                // Creates a new MainObjectAndPartObjectPairing for the main object.
                MainObjectAndPartObjectPairing pairing = new MainObjectAndPartObjectPairing();
                // Assigns the main object to the pairing.
                pairing.mainObject = singleTagHolder.gameObject;
                // Adds the pairing to the list.
                mainObjectAndPartObjectPairings.Add(pairing);

                // Initializes the list of part objects for the current pairing.
                pairing.partObjects = new List<GameObject>();

                // Iterates through all TagHolder objects again to find part objects.
                foreach (TagHolder possiblePartTagHolder in tagHolders)
                {
                    // Checks if the possible part object has a parent.
                    if (possiblePartTagHolder.gameObject.transform.parent != null)
                    {

                        // Variable to hold the parent with a TagHolder component.
                        GameObject parentWithTagHolder = null;
                        // Temporary variable for traversing up the hierarchy.
                        GameObject temp = possiblePartTagHolder.gameObject;

                        // Traverses up the hierarchy until a top-level parent is found.
                        while (temp.transform.parent != null/* && temp.transform.parent.gameObject.GetComponent<TagHolder>() == null*/)
                        {
                            // Moves to the parent GameObject.
                            temp = temp.transform.parent.gameObject;
                            // Checks if the parent has a TagHolder component.
                            if (temp./*transform.parent.gameObject.*/GetComponent<TagHolder>() != null)
                            {
                                // Checks if the parent's TagHolder is a main object.
                                if (temp./*transform.parent.gameObject.*/GetComponent<TagHolder>().isMainObject)
                                {
                                    // Assigns the parent to parentWithTagHolder.
                                    parentWithTagHolder = temp/*.transform.parent.gameObjec*/;
                                    // Breaks the loop once a main object is found.
                                    break;
                                }
                            }
                            //temp = temp.transform.parent.gameObject;
                        }

                        // Checks if the main object found matches the current main object.
                        if (parentWithTagHolder == pairing.mainObject)
                        {
                            // Ensures the part object is not the main object itself.
                            if (possiblePartTagHolder.gameObject != pairing.mainObject)
                            {
                                // Adds the part object to the pairing's list.
                                pairing.partObjects.Add(possiblePartTagHolder.gameObject);
                            }
                        }
                    }
                }


            }
        }
    }


}

// A simple class to pair a main object with its part objects.
public class MainObjectAndPartObjectPairing
{
    // A public reference to the main GameObject.
    public GameObject mainObject;
    // A list to hold the part GameObjects.
    public List<GameObject> partObjects = new List<GameObject>();
}