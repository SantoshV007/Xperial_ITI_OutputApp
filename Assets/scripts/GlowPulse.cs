using System.Collections;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class GlowPulse : MonoBehaviour
{
    public GameObject glowObject;
    public Toggle radioButton;
    public bool isPulsing = false;
    public bool lastInteractableState = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        glowObject = this.gameObject.transform.Find("Glow").gameObject;

        radioButton = this.gameObject.GetComponent<Toggle>();

        StartCoroutine(pulse());
    }

    void OnEnable()
    {
        glowObject = this.gameObject.transform.Find("Glow").gameObject;

        radioButton = this.gameObject.GetComponent<Toggle>();

        StartCoroutine(pulse());
    }

    void OnDisable()
    {
        StopAllCoroutines();
        if (glowObject != null)
        {
            glowObject.transform.localScale = new Vector3(0.9f, 0.9f, 0.9f); // Reset scale when disabled
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isPulsing == false && radioButton.interactable == true)
        {
            StartCoroutine(pulse());
        }

        if (radioButton.interactable != lastInteractableState)
        {
            lastInteractableState = radioButton.interactable;
            if (radioButton.interactable == false)
            {
                glowObject.SetActive(false);
                StopAllCoroutines();
            }
            else
            {
                glowObject.SetActive(true);
            }

            isPulsing = false;
        }        

        
    }

    IEnumerator pulse()
    {
        if (radioButton == null)
        {
            yield break;
        }

        if (radioButton.interactable == false)
        {
            glowObject.SetActive(false);
            if (glowObject.activeInHierarchy)
            {
                //StartCoroutine(pulse());
            }

            yield break;
        } 

        isPulsing = true;

        glowObject.SetActive(true);

        float pulseDuration = 1.0f;
        glowObject.transform.DOScale(0.9f, 0f);
        yield return new WaitForSeconds(0.01f); // Small delay to ensure initial scale is set
        glowObject.transform.DOScale(1.1f, pulseDuration).SetEase(Ease.InOutSine);
        yield return new WaitForSeconds(pulseDuration);
        glowObject.transform.DOScale(0.9f, pulseDuration).SetEase(Ease.InOutSine);
        yield return new WaitForSeconds(pulseDuration);
        
        isPulsing = false;
        
    }
}
