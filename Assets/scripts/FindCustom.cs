using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// A custom utility class for finding GameObjects in the scene.
public class FindCustom
{
    static Dictionary<string, GameObject> AllGameObjectsFromActiveScene = new Dictionary<string, GameObject>();
    public static string SceneNameOfRegisteredGameObjects = "";

    // Constructor for the FindCustom class.
    public FindCustom()
    {
        if (AllGameObjectsFromActiveScene.Count == 0 || SceneNameOfRegisteredGameObjects != SceneManager.GetActiveScene().name)
        {
            registerAllGameObjectFromActiveScene(SceneManager.GetActiveScene());
        }
    }

    private void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Scene loaded: " + scene.name);
        registerAllGameObjectFromActiveScene(scene);
    }

    public static void Register(GameObject go)
    {
        AllGameObjectsFromActiveScene[go.name] = go;
    }

    public static void Unregister(GameObject go)
    {
        if (AllGameObjectsFromActiveScene.TryGetValue(go.name, out var existing) && existing == go)
            AllGameObjectsFromActiveScene.Remove(go.name);
    }

    public static GameObject Get(string name)
    {
        if (AllGameObjectsFromActiveScene.ContainsKey(name) == false)
        {
            registerAllGameObjectFromActiveScene(SceneManager.GetActiveScene());
        }
        
        AllGameObjectsFromActiveScene.TryGetValue(name, out var go);
        if (go != null)
        {
            return go;
        }
        else
        {
            AllGameObjectsFromActiveScene.Remove(name);
            return null;
        }
        
    }

    public static void registerAllGameObjectFromActiveScene(Scene scene)
    {   
        AllGameObjectsFromActiveScene.Clear();
        SceneNameOfRegisteredGameObjects = scene.name;
        // Iterates through all Transform objects in the project, including inactive ones.
        foreach (Transform t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID))
        {
            // Returns the GameObject if a match is found.
            FindCustom.Register(t.gameObject);
        }
    }

    

    // Public method to get all GameObjects from a specific scene.
    public List<GameObject> getAllGameObjectsFromScene(Scene scene)
    {


        // Declares an array to hold the root GameObjects.
        GameObject[] allRootGameObjectsInScene;
        // Declares a list to hold all GameObjects found.
        List<GameObject> allGameObjectsInScene = new List<GameObject>();
        // Gets all root GameObjects from the specified scene.
        allRootGameObjectsInScene = scene.GetRootGameObjects();

        // Iterates through each root GameObject.
        foreach (GameObject rootG in allRootGameObjectsInScene)
        {

            //allGameObjectsInScene.Add(rootG);

            // Iterates through all children and the parent itself using GetComponentsInChildren.
            foreach (Transform child in rootG.GetComponentsInChildren<Transform>())
            {
                // Adds the child's GameObject to the list.
                allGameObjectsInScene.Add(child.gameObject);                
            }
        }


        // Returns the list of all GameObjects.
        return allGameObjectsInScene;

    }

    // Public method to find the first GameObject with a specific name in the entire project.
    public GameObject findFirstGameObject(string name)
    {

        // Iterates through all Transform objects in the project, including inactive ones.
        foreach (Transform t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID))
        {
            // Checks if the Transform's name matches the given name.
            if (t.name == name)
            {
                // Returns the GameObject if a match is found.
                return t.gameObject;
            }
        }

        // Returns null if no GameObject is found with the specified name.
        return null;
    }

    // Public method to find the first GameObject with a specific name in the active scene.
    public GameObject findFirstGameObjectFromActiveScene(string name)
    {

        //         // Iterates through all Transform objects in the project, including inactive ones.
        //         foreach (Transform t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID))
        //         {
        //             // Checks if the Transform's name and its scene name match the active scene's name.
        //             if (t.name == name && SceneManager.GetActiveScene().name == t.gameObject.scene.name)
        //             {
        //                 // Returns the GameObject if a match is found.
        //                 return t.gameObject;
        //             }
        //         }

        
        // Returns null if no GameObject is found in the active scene with the specified name.
        return FindCustom.Get(name);
    }

    // Public method to find all GameObjects with a specific name in the entire project.
    public List<GameObject> findAllGameObjects(string name)
    {

        // Declares a list to store the found GameObjects.
        List<GameObject> foundGameObjects = new List<GameObject>();

        // Iterates through all Transform objects in the project.
        foreach (Transform t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID))
        {
            // Checks if the Transform's name matches the given name.
            if (t.name == name)
            {
                // Adds the GameObject to the list.
                foundGameObjects.Add(t.gameObject);
            }
        }

        // Returns the list of found GameObjects.
        return foundGameObjects;
    }

    // Public method to find all GameObjects with a specific name in the active scene.
    public List<GameObject> findAllGameObjectsFromActiveScene(string name)
    {

        // Declares a list to store the found GameObjects.
        List<GameObject> foundGameObjects = new List<GameObject>();

        // Iterates through all Transform objects in the project.
        foreach (Transform t in UnityEngine.Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.InstanceID))
        {
            // Checks if the Transform's name and its scene name match the active scene's name.
            if (t.name == name && SceneManager.GetActiveScene().name == t.gameObject.scene.name)
            {
                // Adds the GameObject to the list.
                foundGameObjects.Add(t.gameObject);
            }
        }

        // Returns the list of found GameObjects.
        return foundGameObjects;
    }

    // Public method to find the first GameObject by name using the Resources method.
    public GameObject FindFirstGameObjectResourceMethod(string gameObjectName)
    {
        // Finds all objects of type Transform in the project, including those in assets.
        Transform[] transforms = Resources.FindObjectsOfTypeAll<Transform>();

        // Iterates through all found transforms.
        foreach (Transform t in transforms)
        {
            // Checks if the GameObject's name matches the given name.
            if (t.gameObject.name == gameObjectName)
            {
                // Returns the GameObject if a match is found.
                return t.gameObject;
            }
        }

        // Returns null if no GameObject is found.
        return null;

    }

    // Finds all children of 'parent' with component T and returns them as a list.
    // filepath: e:\Santosh\Office_Projects\Xperial_Obj2_OutputApp\Assets\scripts\DismantleMechanics.cs
    public List<T> FindChildrenWithComponent<T>(GameObject parent) where T : Component
    {
        List<T> result = new List<T>();
        if (parent == null) return result;

        // Get all components of type T in children (including inactive)
        T[] components = parent.GetComponentsInChildren<T>(true);

        // Optionally exclude the parent itself if needed
        foreach (T comp in components)
        {
            if (comp.gameObject != parent)
                result.Add(comp);
        }
        return result;
    }


}