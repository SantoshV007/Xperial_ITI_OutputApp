using UnityEngine;

public class AIChatbotManager : MonoBehaviour
{
    public GameObject aiChatContainer;
    public float timer = 0f;
    public float timeToActivate = 2f;
    public ScreenOrientation orientationHolder;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = 0f;

        DontDestroyOnLoad(this.gameObject);

    }

    // Update is called once per frame
    void Update()
    {
        if (aiChatContainer.activeSelf == false)
        {
            if (Input.touchCount == 3)
            {
                timer += Time.deltaTime;
                if (timer >= timeToActivate)
                {
                    ActivateChat();
                    timer = 0f;
                }
            }
            else
            {
                timer = 0f;

            }
        }

    }

    public void DeactivateChat()
    {
        Screen.orientation = orientationHolder;
        aiChatContainer.SetActive(false);
    }

    public void ActivateChat()
    {
        orientationHolder = Screen.orientation;
        Screen.orientation = ScreenOrientation.Portrait;
        aiChatContainer.SetActive(true);
    }
}
