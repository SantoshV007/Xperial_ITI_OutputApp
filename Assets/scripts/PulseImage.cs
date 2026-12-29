using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PulseImage : MonoBehaviour
{
    Image image;
     

    // Start is called before the first frame update
    void Start()
    {
        image = this.gameObject.GetComponent<Image>();
        StartCoroutine(pulse());
    }

    private void OnEnable()
    {
        StopCoroutine(pulse());
        StartCoroutine(pulse());
    }

    private void OnDisable()
    {
        StopCoroutine(pulse());
    }


    IEnumerator pulse()
    {
        bool decrement = true;
        double max = 1;
        double min = 0.05;
        double unit = (max - min) / 60;
        float waitTime = 1 / 60;
        while (true)
        {
            yield return new WaitForSeconds(waitTime);

            if (decrement)
            {
                var color = image.color;
                color.a -= Convert.ToSingle(unit);

                if (image.sprite == null)
                {
                    color.a = 0f;
                    image.color = color;
                }
                else
                {
                    image.color = color;
                }
                
            }
            else
            {
                var color = image.color;
                color.a += Convert.ToSingle(unit);

                if (image.sprite == null)
                {
                    color.a = 0f;
                    image.color = color;
                }
                else
                {
                    image.color = color;
                }

            }

            if (image.color.a <= 0.05)
            {
                decrement = false;
            }
            else if(image.color.a >= 1)
            {
                decrement = true;
            }
        }
    }

}
