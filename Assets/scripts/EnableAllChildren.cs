using UnityEngine;

public class EnableAllChildren : MonoBehaviour
{
    private void OnEnable()
    {
        for(int i=0; i < this.gameObject.transform.childCount; i++)
        {
            this.gameObject.transform.GetChild(i).gameObject.SetActive(true);
        }
    }

}
