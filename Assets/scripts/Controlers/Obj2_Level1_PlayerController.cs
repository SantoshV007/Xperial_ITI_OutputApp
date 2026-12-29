using DesignPatterns.State;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Video;
using IndianFontCorrector.ConvertLanguage;

public class Obj2_Level1_PlayerController : MonoBehaviour
{
    public List<GetAudioandTextData> getAudioandTextDatas;
    public GameObject ButtonPanel;

    public Obj2_Level1_StateMachine playerStateMachine;

    [SerializeField]
    public AudioSource voiceOverAudioSource;

    [SerializeField]
    public Animator Obj2_Level1_Animator;

    [SerializeField]
    public List<AudioClip> VoiceOverClips;

    public List<AudioClip> HindiVoiceOverClips;

    public List<AudioClip> TeluguVoiceOverClips;

    [SerializeField]
    public List<AudioClip> SoundEffectClips;

    private void Awake()
    {
        playerStateMachine = new Obj2_Level1_StateMachine(this);
    }

    // Start is called before the first frame update
    void Start()
    {
        FindCustom.SceneNameOfRegisteredGameObjects = "";

        //UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
        //CommonScript.isTraversal = true;
        //CommonScript.IssueType = issueType.CB;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        Input.multiTouchEnabled = true;

        if (CommonScript.Languagesstr != "")
        {
            SelectLanguage(CommonScript.Languagesstr);
        }

        //playerStateMachine.Initialize(playerStateMachine.Safety_Measure_BreakerAnimation1);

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

        // StartCoroutine(playAnimation());
    }

    IEnumerator playAnimation()
    {
        //Animator animator = FindFirstGameObject("Part_1").gameObject.GetComponent<Animator>();

        //float waitAnimationTime = 0f;

        //animator.SetBool("Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation6", true);

        //foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        //{
        //    if (clip.name == "Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation6")
        //    {
        //        waitAnimationTime = clip.length;
        //    }
        //}

        yield return new WaitForSeconds(1f);
        //animator.SetBool("Obj2_Level1_Fan_Repair_Switchboard_VerificationAnimation6", false);
        FindFirstGameObject("Actual-fan").GetComponent<FanRotation>().enabled = true;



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
        playerStateMachine.Initialize(playerStateMachine.animation1);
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


[System.Serializable]
public class GetAudioandTextData
{
    public AudioClip audiofile;
    public string text_key;
    public string text_value;
    public string mp3_key;
}
