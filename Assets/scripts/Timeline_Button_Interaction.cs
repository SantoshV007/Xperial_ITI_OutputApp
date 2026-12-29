using UnityEngine;
using UnityEngine.UI;

public class Timeline_Button_Interaction : MonoBehaviour
{
    public void enableButton(Button button)
    {
        button.interactable = true;
    }

    public void disableButton(Button button)
    {
        button.interactable = false;
    }

}
