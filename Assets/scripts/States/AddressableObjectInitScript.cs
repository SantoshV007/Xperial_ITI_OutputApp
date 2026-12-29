using System.Linq;
using System.Transactions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
/// <summary>
/// Initializes and instantiates addressable objects in the scene based on provided configuration data.
/// </summary>
public class AddressableObjectInitScript : MonoBehaviour
{
    /// <summary>
    /// Reference to the addressable object data source.
    /// </summary>
    public ObjectDownloadAddressable objectDownloadAddressable;

    /// <summary>
    /// Array of level object data specifying which objects to instantiate and their transforms.
    /// </summary>
    public levelobjectData[] LevelObjectName;
    /// <summary>
    /// Unity Start method. Instantiates and configures addressable objects at scene start.
    /// </summary>
    void Start()
    {
        //var items = (from a in objectDownloadAddressable.objectAddressableDatas
        //             where a.ObjectName == "House_Assets"
        //             select a).ToList();

        //if (items.Count() > 0)
        //{
        //    GameObject gm = Instantiate(items.ToList().First().Obj);
        //    gm.name = items.ToList().First().ObjectName;
        //    gm.SetActive(true);
        //}

        for (int i = 0; i < LevelObjectName.Length; i++)
        {
            var item = (from a in objectDownloadAddressable.objectAddressableDatas
                        where a.ObjectName == LevelObjectName[i].ObjectName
                        select a).ToList();

            if (item.Count() > 0)
            {
                GameObject gm = Instantiate(item.ToList().First().Obj);
                gm.name = LevelObjectName[i].ObjectName;
                if (LevelObjectName[i].Parent != null)
                {
                    gm.transform.SetParent(LevelObjectName[i].Parent.transform);
                }
                gm.SetActive(true);
                gm.transform.localPosition = LevelObjectName[i].Position;
                gm.transform.localEulerAngles = LevelObjectName[i].Rotation;
                gm.transform.localScale = LevelObjectName[i].Scale;

                if (gm.name == "Ruler Main ToolBox"&&SceneManager.GetActiveScene().name == "Obj2_Level_1")
                {
                    gm.transform.GetChild(1).transform.GetChild(1).GetComponent<TMP_Text>().text = "22 cm";
                }
                else if (item.ToList().First().ObjectName == "BentFanLvl2")
                {
                    gm.name = "fAN bENT";
                }
                else if (item.ToList().First().ObjectName == "BentFanLvl1")
                {
                    gm.SetActive(false);
                    gm.name = "fAN bENT";
                }
                else if (item.ToList().First().ObjectName == "FanBurnLvl1")
                {
                    gm.name = "fan-Burn-prefab";
                }
                else if (item.ToList().First().ObjectName == "fancrackLvl1")
                {
                    gm.SetActive(false);
                    gm.name = "fan crack";
                }


            }
        }
       // FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>().enabled = true;

    }
    //private GameObject FindFirstGameObject(string name)
    //{
    //    Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

    //    foreach (Transform t in transforms)
    //    {
    //        if (t.name == name)
    //        {
    //            return t.gameObject;
    //        }
    //    }

    //    return null;
    //}
}
/// <summary>
/// Serializable data class for configuring addressable object instantiation.
/// </summary>
[System.Serializable]
public class levelobjectData
{
    /// <summary>
    /// Name of the object to instantiate.
    /// </summary>
    public string ObjectName;
    /// <summary>
    /// Parent GameObject to attach the instantiated object to (optional).
    /// </summary>
    public GameObject Parent;
    /// <summary>
    /// Local position for the instantiated object.
    /// </summary>
    public Vector3 Position;

    /// <summary>
    /// Local rotation for the instantiated object.
    /// </summary>
    public Vector3 Rotation;
    /// <summary>
    /// Local scale for the instantiated object.
    /// </summary>
    public Vector3 Scale;
}