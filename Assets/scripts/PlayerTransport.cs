using Unity.VisualScripting;
using UnityEngine;

public class PlayerTransport : MonoBehaviour
{
    public GameObject player;
    public GameObject fanTransportButton;
    public GameObject circuitBreakerTransportButton;

    public static PlayerTransport instance;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
        {
            instance = this;
        }

        FindCustom findCustom = new FindCustom();

        // Ensure the player GameObject is assigned
        if (player == null)
        {
            player = findCustom.findFirstGameObjectFromActiveScene("FPS Controller");
        }

        // Ensure the transport buttons are assigned
        if (fanTransportButton == null)
        {
            fanTransportButton = findCustom.findFirstGameObjectFromActiveScene("JumpToFanButton");
        }

        if (circuitBreakerTransportButton == null)
        {
            circuitBreakerTransportButton = findCustom.findFirstGameObjectFromActiveScene("JumpToCircuitBreakerButton");
        }

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void goToCircuitBreaker()
    {
        if (player != null)
        {
            enableCircuitBreakerTransportButton(false);
            player.transform.position = new Vector3(29.99596f, 0.6499999f, -5.988067f); 
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else
        {
            Debug.LogWarning("Player GameObject is not assigned or found.");
        }
    }
    public void goToFan()
    {
        if (player != null)
        {
            enableFanTransportButton(false);
            player.transform.position = new Vector3(36.68433f, 0.6799998f, 9.179951f); 
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
        }
        else
        {
            Debug.LogWarning("Player GameObject is not assigned or found.");
        }
    }

    public static void enableFanTransportButton(bool enable)
    {
        if (enable)
        {
            instance.fanTransportButton.SetActive(true);
        }
        else
        {
            instance.fanTransportButton.SetActive(false);
        }
    }
    
    public static void enableCircuitBreakerTransportButton(bool enable)
    {
        if (enable)
        {
            instance.circuitBreakerTransportButton.SetActive(true);
        }
        else
        {
            instance.circuitBreakerTransportButton.SetActive(false);
        }
    }

}
