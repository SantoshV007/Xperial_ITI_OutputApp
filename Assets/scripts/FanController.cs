using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UI;

public class FanController : MonoBehaviour
{
    public float rotationSpeed = 100f; // Adjust this value to control the rotation speed
    public bool isFanStart = true;
    public GameObject LightObj;
    public bool islightstart = true;
    public AudioSource BtnClickaudio;
    public GameObject FanObj;

    private void Start()
    {
            
    }
    // Update is called once per frame
    void Update()
    {      
        if (isFanStart)
            // Rotate the fan blades around its local up axis (assuming the fan's rotation axis is aligned with the up axis)
            FanObj.transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
  
    public void LightBtn()
    {
        BtnClickaudio.Play();
        islightstart = !islightstart;
        LightObj.SetActive(islightstart);
    }
    public void FanBtnClick()
    {      
        BtnClickaudio.Play();
        isFanStart = !isFanStart;
    }    
}
