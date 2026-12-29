using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;


public class ITI_OBJ_EndPage : MonoBehaviour
{
    [SerializeField]
    private Button revisit_Button;

    [SerializeField]
    private Button nextLevel_Button;

    public void revisit_Button_Click()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        revisit_Button.gameObject.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack);
        nextLevel_Button.gameObject.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack);

    }

    public void nextLevel_Button_Click()
    {
        /////
        /// ////
        /// ///


        revisit_Button.gameObject.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack);
        nextLevel_Button.gameObject.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.InBack);

        SceneManager.LoadScene("ITI_Obj_5A_A");
    }
}
