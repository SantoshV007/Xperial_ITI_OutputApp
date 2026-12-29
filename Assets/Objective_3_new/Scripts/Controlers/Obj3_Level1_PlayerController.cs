using DesignPatterns.State;
using IndianFontCorrector.ConvertLanguage;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class Obj3_Level1_PlayerController : MonoBehaviour
{
    public List<GetAudioandTextData> getAudioandTextDatas;
    public GameObject ButtonPanel;

    public Obj3_Level1_StateMachine playerStateMachine;

    [SerializeField]
    public AudioSource voiceOverAudioSource;

    [SerializeField]
    public Animator Obj2_Level1_Animator;

    [SerializeField]
    public List<AudioClip> VoiceOverClips;

    [SerializeField]
    public List<AudioClip> SoundEffectClips;
    public string AnimationName;
    public bool isonBraker;
    public VideoClip MotorFixing_TechnicianClip;
    public VideoClip MotorFixing_Traversal_TechnicianClip;

    private void Awake()
    {
        playerStateMachine = new Obj3_Level1_StateMachine(this);
    }

    // Start is called before the first frame update
    void Start()
    {
        //UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
        //CommonScript.isTraversal = true;
        //CommonScript.IssueType = issueType.CB;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        Input.multiTouchEnabled = true;
        //playerStateMachine.Initialize(playerStateMachine.obj3_Level1_SelectObjectState);

    }
    public void SelectLanguage(string Languages)
    {
        if (Languages == "Hindi")
        {
            CommonScript.currentFont = (TMP_FontAsset)Resources.Load("HindiFonts/NotoSansDevanagari-Regular SDF");
            ConvertLang.SetLanguage(Language.Hindi);
        }
        else if (Languages == "Telugu")
        {
            CommonScript.currentFont = (TMP_FontAsset)Resources.Load("TeluguFonts/NotoSansTelugu-Regular SDF");
            ConvertLang.SetLanguage(Language.Telugu);
        }
        CommonScript.Languagesstr = Languages;
        ButtonPanel.SetActive(false);
        playerStateMachine.Initialize(playerStateMachine.introductionState);
    }


    // Update is called once per frame
    private void Update()
    {
        playerStateMachine.Update();
    }


    public void inspectionState_1Completed()
    {
        Debug.Log("Change State");
    }


    public void startAnimation1()
    {
        playerStateMachine.Initialize(playerStateMachine.introductionState);
    }

    private GameObject FindFirstGameObject(string name)
    {
        Transform[] transforms = GameObject.FindObjectsOfType<Transform>(true);

        foreach (Transform t in transforms)
        {
            if (t.name == name)
            {
                return t.gameObject;
            }
        }

        return null;
    }
}
