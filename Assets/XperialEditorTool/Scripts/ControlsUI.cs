using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ControlsUI : MonoBehaviour
{
    [SerializeField]
    public GameObject MainUI;

    [SerializeField]
    public Button Use_E_Button;

    [SerializeField]
    private TextMeshProUGUI KeyInfo;

    [SerializeField]
    private TextMeshProUGUI Key;

    public bool ismap = false;

    public void openControlUI(string key, string keyInfo)
    {
        if (Key != null)
        {
            Key.text = key;
        }
        if (KeyInfo != null)
        {
            KeyInfo.text = keyInfo;
        }

        MainUI.SetActive(true);
        if (keyInfo == "")
        {
            Use_E_Button.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = "Open";
        }

    }

    public void closeControlUI()
    {
        if (MainUI != null)
        {
            MainUI.SetActive(false);
        }
    }

}
