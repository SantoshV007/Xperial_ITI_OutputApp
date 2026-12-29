using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InternetConnectionScript : MonoBehaviour
{
    public GameObject internetpopup;

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            if (!internetpopup.activeSelf)
            {
                internetpopup.SetActive(true);
            }
            
        }
        else
        {
            if (internetpopup.activeSelf)
            {
                internetpopup.SetActive(false);
            }           
        }
    }
}
