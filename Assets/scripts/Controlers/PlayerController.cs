using DesignPatterns.State;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Video;

public class PlayerController : MonoBehaviour
{
    public StateMachine playerStateMachine;
    private void Awake()
    {
        playerStateMachine = new StateMachine(this);
    }

    // Start is called before the first frame update
    void Start()
    {
        //UnityEngine.Object.FindAnyObjectByType<PauseScript>().StopPlayBtn(false);
        //CommonScript.isTraversal = true;
        //CommonScript.IssueType = issueType.CB;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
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
