using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(menuName = "Data/AddressableData")]

[System.Serializable]
public class ObjectDownloadAddressable : ScriptableObject
{
    public List<objectAddressableData> objectAddressableDatas;
}
[System.Serializable]
public class objectAddressableData
{
    public string ObjectName;
    public GameObject Obj;
}