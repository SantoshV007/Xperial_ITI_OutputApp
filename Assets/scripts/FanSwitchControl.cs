using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FanSwitchControl : MonoBehaviour
{

    [SerializeField]
    private GameObject fan;

    [SerializeField]
    private List<GameObject> regulatorPositions = new List<GameObject>();

    [SerializeField]
    private GameObject switchOn;

    [SerializeField]
    private GameObject switchOff;

    [SerializeField]
    public GameObject switchCamera;

    [SerializeField]
    private int regulatorPosition = 1;

    [SerializeField]
    public AudioClip switchAudio;

    [SerializeField]
    public AudioClip regulatorAudio;

    // Start is called before the first frame update
    void Start()
    {
        Initialize();
    }

    void Initialize()
    {
        regulatorPosition = 1;
    }

    

    public IEnumerator TurnOnFanAndRotateRegulator(Camera playerCamera, int regulatorPosition, float waitTimeBetweenFanAndRegulator)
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
        yield return new WaitForSeconds(2);
        //audioSource.Play();
        TurnOn();
        yield return new WaitForSeconds(1f);
        playerCamera.gameObject.SetActive(true);
        //switchCamera.SetActive(false);

        yield return new WaitForSeconds(waitTimeBetweenFanAndRegulator);
        switchCamera.SetActive(true);
        playerCamera.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(RotateRegulator(regulatorPosition));
        yield return new WaitForSeconds(6);
        playerCamera.gameObject.SetActive(true);
        //switchCamera.SetActive(false);     
    }

    public IEnumerator RotateRegulator(Camera playerCamera, int regulatorPosition)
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
        yield return new WaitForSeconds(1);
        //audioSource.Play();
        TurnOn();
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(RotateRegulator(regulatorPosition));
        yield return new WaitForSeconds(6);
        playerCamera.gameObject.SetActive(true);
        switchCamera.SetActive(false);
    }

    
    public IEnumerator TurnOffFanAndRotateRegulator(Camera playerCamera)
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
        yield return new WaitForSeconds(1);
        //audioSource.Play();
        TurnOff();
        StartCoroutine(RotateRegulator(1));
        yield return new WaitForSeconds(6);
        playerCamera.gameObject.SetActive(true);
        switchCamera.SetActive(false);
    }
      

    public void TurnOn()
    {
        SwitchSoundPlay();
        switchOn.SetActive(true);
        switchOff.SetActive(false);
    }

    public void TurnOff()
    {
        SwitchSoundPlay();
        switchOff.SetActive(true);
        switchOn.SetActive(false);
    }

    public void SwitchSoundPlay()
    {
        AudioSource audioSource = this.gameObject.GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = this.gameObject.AddComponent<AudioSource>();
        }
        audioSource.loop = false;
        audioSource.clip = switchAudio;
        audioSource.Play();
    }

    public IEnumerator RotateRegulator(int position)
    {
        GameObject Blades = FindFirstGameObject("FanBlades_1");

        if (position != regulatorPosition) {

            AudioSource audioSource = this.gameObject.GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = this.gameObject.AddComponent<AudioSource>();
            }
            audioSource.loop = false;
            audioSource.clip = regulatorAudio; ;

            int value;
            if (position < regulatorPosition)
            {
                value = -1;

                regulatorPosition--;
                yield return new WaitForSeconds(0.9f);
                for (int i = regulatorPosition + 1; i > position - 1; i = i + value)
                {
                    audioSource.Play();
                    regulatorPositions[i].SetActive(false);
                    regulatorPositions[i + value].SetActive(true);
                    regulatorPosition = i + 1;
                    Blades.GetComponent<FanController>().rotationSpeed -= 200;
                    yield return new WaitForSeconds(0.9f);

                }


            }
            else
            {
                value = 1;
                
                yield return new WaitForSeconds(0.9f);
                for (int i = regulatorPosition - 1; i < position - 1; i = i + value)
                {
                    audioSource.Play();
                    regulatorPositions[i].SetActive(false);
                    regulatorPositions[i + value].SetActive(true);
                    regulatorPosition = i + 1;
                    Blades.GetComponent<FanController>().rotationSpeed += 200;
                    yield return new WaitForSeconds(0.9f);

                }
                Blades.GetComponent<FanController>().rotationSpeed += 200;
                
            }

            regulatorPosition = position;

            Destroy(audioSource);
        }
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
