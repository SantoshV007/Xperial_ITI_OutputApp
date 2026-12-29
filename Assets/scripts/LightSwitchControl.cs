using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightSwitchControl : MonoBehaviour
{
    [SerializeField]
    private GameObject lampOn;

    [SerializeField]
    private GameObject lampOff;

    [SerializeField]
    private GameObject switchOn;

    [SerializeField]
    private GameObject switchOff;

    [SerializeField]
    public GameObject switchCamera;

    [SerializeField]
    private AudioClip switchAudio;

    // Start is called before the first frame update
    void Start()
    {

    }

    public IEnumerator TurnOnLamp(Camera playerCamera)
    {
        AudioSource audioSource = this.gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = this.gameObject.AddComponent<AudioSource>();
        }
        audioSource.loop = false;
        audioSource.clip = switchAudio;

        switchCamera.SetActive(true);
        playerCamera.gameObject.SetActive(false);
        yield return new WaitForSeconds(2f);
        audioSource.Play();
        TurnOn();
        yield return new WaitForSeconds(2f);
        playerCamera.gameObject.SetActive(true);
        switchCamera.SetActive(false);
    }
       
    public void TurnOn()
    {
        TurnSwitchOn();
        lampOn.SetActive(true);
        lampOff.SetActive(false);

    }

    
    public void TurnOff()
    {

        TurnSwitchOff();
        lampOn.SetActive(false);
        lampOff.SetActive(true);
    }

    public void TurnSwitchOn()
    {
        AudioSource audioSource = this.gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = this.gameObject.AddComponent<AudioSource>();
        }
        audioSource.loop = false;
        audioSource.clip = switchAudio;
        audioSource.Play();

        switchOn.SetActive(true);
        switchOff.SetActive(false);

    }

    public void TurnSwitchOff()
    {
        AudioSource audioSource = this.gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = this.gameObject.AddComponent<AudioSource>();
        }
        audioSource.loop = false;
        audioSource.clip = switchAudio;
        audioSource.Play();

        switchOff.SetActive(true);
        switchOn.SetActive(false);
        
    }

}
