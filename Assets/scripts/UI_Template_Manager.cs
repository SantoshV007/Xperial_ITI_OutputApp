using UnityEngine;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class UI_Template_Manager : MonoBehaviour
{
    [SerializeField]
    public Camera template_Camera;
    [SerializeField]
    public Template_Scene currentTemplateScene;
    [SerializeField]
    public Template_Scene previousTemplateScene;
    [SerializeField]
    Material houseLampOffMaterial;
    [SerializeField]
    Material houseLampOnMaterial;
    [SerializeField]
    GameObject ExitWindow;
    [SerializeField]
    GameObject WorkCompleteWindow;
    [SerializeField]
    private GameObject toolBox;

    [SerializeField]
    private GameObject switchBoard;




    [SerializeField]
    private List<GameObject> allUIelements;


    [SerializeField]
    private List<Template_Scene> template_Scenes = new List<Template_Scene>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 120;

    }

    // Update is called once per frame
    void Update()
    {

    }

    /// <summary>
    /// Forces the mobile screen to portrait orientation and disables the
    /// landscape auto-rotate directions so the device stays in portrait.
    /// </summary>
    public void ForcePortraitOrientation()
    {
        Screen.autorotateToPortrait = true;
        Screen.autorotateToPortraitUpsideDown = false;
        Screen.autorotateToLandscapeLeft = false;
        Screen.autorotateToLandscapeRight = false;
        Screen.orientation = ScreenOrientation.Portrait;
    }

    public void toolBox_Toggle()
    {
        if (toolBox.transform.localPosition.x == -130)
        {
            toolBox.transform.DOLocalMoveX(400, 0.5f);
        }
        else
        {
            toolBox.transform.DOLocalMoveX(-130, 0.5f);
        }
    }

    private void toolBox_Hide()
    {
        toolBox.transform.DOLocalMoveX(400, 0.5f);
    }

    public void switchBoard_Toggle()
    {
        if (switchBoard.transform.localPosition.x == -400)
        {
            switchBoard.transform.DOLocalMoveX(270, 0.5f);
        }
        else
        {
            switchBoard.transform.DOLocalMoveX(-400, 0.5f);
        }
    }

    private void switchBoard_Hide()
    {
        switchBoard.transform.DOLocalMoveX(-400, 0.5f);
    }

    private void showAllUIElements()
    {
        foreach (GameObject g in allUIelements)
        {
            if (g == null)
                continue;

            // Disable all Selectable-based UI
            Selectable selectable = g.GetComponent<Selectable>();
            if (selectable != null)
            {
                selectable.interactable = true;
            }

            // TMP Dropdown (inherits from Selectable, but kept for clarity if extended)
            TMP_Dropdown tmpDropdown = g.GetComponent<TMP_Dropdown>();
            if (tmpDropdown != null)
            {
                tmpDropdown.interactable = true;
            }

            g.transform.DOScale(Vector3.one, 0.5f);
        }
    }

    public void hideAllUIElements()
    {
        foreach (GameObject g in allUIelements)
        {
            if (g == null)
                continue;

            // Disable all Selectable-based UI
            Selectable selectable = g.GetComponent<Selectable>();
            if (selectable != null)
            {
                selectable.interactable = false;
            }

            // TMP Dropdown (inherits from Selectable, but kept for clarity if extended)
            TMP_Dropdown tmpDropdown = g.GetComponent<TMP_Dropdown>();
            if (tmpDropdown != null)
            {
                tmpDropdown.interactable = false;
            }

            g.transform.DOScale(Vector3.zero, 0.5f);
        }
    }

    public void travelToScene(string sceneName)
    {
        Template_Scene scene = null;
        foreach (Template_Scene s in template_Scenes)
        {
            if (s.SceneName == sceneName)
            {
                scene = s;
            }
        }

        if (scene == null)
        {
            Debug.LogError("Template_Scene not found: " + sceneName);
            return;
        }

        previousTemplateScene = currentTemplateScene;
        currentTemplateScene = scene;

        hideSecondaryUIElements();

        currentTemplateScene.travelStart();
    }

    private void hideSecondaryUIElements()
    {
        toolBox_Hide();
        switchBoard_Hide();
    }

    public void ExitWindow_Toggle()
    {
        StartCoroutine(ExitWindow_Toggle_Runner());
    }

    private IEnumerator ExitWindow_Toggle_Runner()
    {
        if (ExitWindow.activeSelf == false)
        {
            ExitWindow.SetActive(true);
            ExitWindow.transform.DOScale(Vector3.one, 0.25f);
        }
        else
        {
            ExitWindow.transform.DOScale(Vector3.zero, 0.25f);
            yield return new WaitForSeconds(0.25f);
            ExitWindow.SetActive(false);
        }
    }

    public void WorkCompleteWindow_Toggle()
    {
        StartCoroutine(WorkCompleteWindow_Toggle_Runner());
    }

    private IEnumerator WorkCompleteWindow_Toggle_Runner()
    {
        if (WorkCompleteWindow.activeSelf == false)
        {
            WorkCompleteWindow.SetActive(true);
            WorkCompleteWindow.transform.DOScale(Vector3.one, 0.25f);
        }
        else
        {
            WorkCompleteWindow.transform.DOScale(Vector3.zero, 0.25f);
            yield return new WaitForSeconds(0.25f);
            WorkCompleteWindow.SetActive(false);
        }
    }

    public void ExitWindow_Close()
    {
        StartCoroutine(ExitWindow_Close_Runner());
    }

    private IEnumerator ExitWindow_Close_Runner()
    {
        ExitWindow.transform.DOScale(Vector3.zero, 0.25f);
        yield return new WaitForSeconds(0.25f);
        ExitWindow.SetActive(false);
    }

    public virtual void ExitWindow_Yes()
    {
        Application.Quit();
    }

}

[System.Serializable]
public class Template_Scene
{
    [SerializeField]
    UI_Template_Manager manager;
    [SerializeField]
    public string SceneName;
    [SerializeField]
    Vector3 CameraPosition;
    [SerializeField]
    Vector3 CameraRotation;
    [SerializeField]
    List<GameObject> TravelPoints;
    [SerializeField]
    float TravelTimeBetweenPoints = 1f;
    [SerializeField]
    float LookAtTimeBetweenPoints = 0.5f;
    [SerializeField]
    List<GameObject> UIelements;
    [SerializeField]
    bool showPlayerAutoTravelAnimation = true;

    private void showUIElements()
    {
        foreach (GameObject g in UIelements)
        {
            if (g == null)
                continue;

            // Disable all Selectable-based UI
            Selectable selectable = g.GetComponent<Selectable>();
            if (selectable != null)
            {
                selectable.interactable = true;
            }

            // TMP Dropdown (inherits from Selectable, but kept for clarity if extended)
            TMP_Dropdown tmpDropdown = g.GetComponent<TMP_Dropdown>();
            if (tmpDropdown != null)
            {
                tmpDropdown.interactable = true;
            }

            g.transform.DOScale(Vector3.one, 0.5f);
        }
    }

    private void hideUIElements()
    {
        foreach (GameObject g in UIelements)
        {
            if (g == null)
                continue;

            // Disable all Selectable-based UI
            Selectable selectable = g.GetComponent<Selectable>();
            if (selectable != null)
            {
                selectable.interactable = false;
            }

            // TMP Dropdown (inherits from Selectable, but kept for clarity if extended)
            TMP_Dropdown tmpDropdown = g.GetComponent<TMP_Dropdown>();
            if (tmpDropdown != null)
            {
                tmpDropdown.interactable = false;
            }

            // Hide
            g.transform.DOScale(Vector3.zero, 0.5f);
        }
    }

    public void travelStart()
    {
        manager.hideAllUIElements();
        if (this.showPlayerAutoTravelAnimation)
        {
            manager.StartCoroutine(travel());
        }
        else
        {
            travelEnded();
        }
    }

    private IEnumerator travel()
    {
        for (int i = 0; i < TravelPoints.Count; i++)
        {
            this.manager.template_Camera.transform.DOLookAt(TravelPoints[i].transform.position, LookAtTimeBetweenPoints);
            yield return new WaitForSeconds(LookAtTimeBetweenPoints);

            this.manager.template_Camera.transform.DOMove(TravelPoints[i].transform.position, TravelTimeBetweenPoints);
            yield return new WaitForSeconds(TravelTimeBetweenPoints);

        }

        travelEnded();
    }

    private void travelEnded()
    {
        if (this.showPlayerAutoTravelAnimation)
        {
            this.manager.template_Camera.transform.DOLocalRotate(CameraRotation, 0.5f);
            this.manager.template_Camera.transform.DOMove(CameraPosition, 0.5f);
        }
        else
        {
            this.manager.template_Camera.transform.DOLocalRotate(CameraRotation, 0f);
            this.manager.template_Camera.transform.DOMove(CameraPosition, 0f);
        }



        showUIElements();
    }



}
