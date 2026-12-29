using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(menuName = "Data/TemplateData")]

[System.Serializable]
public class Leve1TemplateData : ScriptableObject
{
    public string StateName;
    public string IntrovideoclipPath;
    public string IntroproblemstatementTxt;
    public AudioClip IntroproblemstatementVO;
    public string EnterHouseTxt;
    public AudioClip EnterHouseVO;
    public string IntroColliderName;

}

