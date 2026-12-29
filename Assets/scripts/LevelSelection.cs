using UnityEngine;

public class LevelSelection : MonoBehaviour
{

    public void LoadLevel1()
    {
        // Load Level 1 logic here
        FindCustom findCustom = new FindCustom();
        findCustom.findFirstGameObjectFromActiveScene("Login_Canvas").SetActive(true);

        Debug.Log("Loading Level 1...");
        UnityEngine.SceneManagement.SceneManager.LoadScene("Obj2_Level_1");
    }
    public void LoadLevel2()
    {
        // Load Level 2 logic here
        FindCustom findCustom = new FindCustom();
        findCustom.findFirstGameObjectFromActiveScene("Login_Canvas").SetActive(true);

        Debug.Log("Loading Level 2...");
        UnityEngine.SceneManagement.SceneManager.LoadScene("Obj2_Level_2");
    }

    public void LoadLevel3()
    {
        // Load Level 2 logic here
        FindCustom findCustom = new FindCustom();
        findCustom.findFirstGameObjectFromActiveScene("Login_Canvas").SetActive(true);

        Debug.Log("Loading Level 3...");
        UnityEngine.SceneManagement.SceneManager.LoadScene("Obj2_Level_3");
    }

    public void LoadLevel4()
    {
        // Load Level 2 logic here
        FindCustom findCustom = new FindCustom();
        findCustom.findFirstGameObjectFromActiveScene("Login_Canvas").SetActive(true);

        Debug.Log("Loading Level 4...");
        UnityEngine.SceneManagement.SceneManager.LoadScene("Obj2_Level_4");
    }


}
