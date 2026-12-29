using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Switches between a fixed set of pages. Opening a page enables exactly that
/// page and disables every other page in the list, so a page's OnEnable /
/// OnDisable animations (for example <see cref="ScoreCardPageAnimator"/>) play
/// and reset automatically.
///
/// Wire a Button's OnClick to OpenPage(int), OpenPageObject(GameObject) or
/// OpenPageById(string).
/// </summary>
public class PageSwitcher : MonoBehaviour
{
    [System.Serializable]
    public class Page
    {
        [Tooltip("Page root that is enabled when this page is opened.")]
        public GameObject root;

        [Tooltip("Optional id used by OpenPageById, for example 'main' or 'details'.")]
        public string pageId;

        [Tooltip("Invoked after this page has been enabled.")]
        public UnityEvent onOpened;
    }

    [Header("Pages")]
    [Tooltip("All pages managed by this switcher. Opening one disables the rest.")]
    [SerializeField]
    private List<Page> pages = new List<Page>();

    [Header("Startup")]
    [Tooltip("Open the default page when the scene starts.")]
    [SerializeField]
    private bool openDefaultPageOnAwake;

    [Tooltip("Index of the page opened on Awake when Open Default Page On Awake is enabled.")]
    [SerializeField]
    private int defaultPageIndex;

    [Header("Behaviour")]
    [Tooltip("When the requested page is already open, close and reopen it so its reveal animation plays again.")]
    [SerializeField]
    private bool replayCurrentPage;

    private int currentPageIndex = -1;

    public int CurrentPageIndex => currentPageIndex;

    public GameObject CurrentPage =>
        IsValidIndex(currentPageIndex) ? pages[currentPageIndex].root : null;

    private void Awake()
    {
        if (openDefaultPageOnAwake)
        {
            OpenPage(defaultPageIndex);
            return;
        }

        RefreshCurrentPageIndex();
    }

    /// <summary>Opens the page at the given index and disables all other pages.</summary>
    public void OpenPage(int index)
    {
        if (!IsValidIndex(index) || pages[index].root == null)
        {
            return;
        }

        if (index == currentPageIndex && pages[index].root.activeSelf)
        {
            if (!replayCurrentPage)
            {
                return;
            }

            // Toggle so OnDisable resets the page animation and OnEnable plays it again.
            pages[index].root.SetActive(false);
        }

        for (int i = 0; i < pages.Count; i++)
        {
            Page page = pages[i];
            if (page == null || page.root == null)
            {
                continue;
            }

            page.root.SetActive(i == index);
        }

        currentPageIndex = index;
        pages[index].onOpened?.Invoke();
    }

    /// <summary>Opens the page whose root matches the given GameObject.</summary>
    public void OpenPageObject(GameObject pageRoot)
    {
        int index = FindPageIndex(pageRoot);
        if (index >= 0)
        {
            OpenPage(index);
        }
    }

    /// <summary>Opens the page whose pageId matches the given id.</summary>
    public void OpenPageById(string pageId)
    {
        if (string.IsNullOrEmpty(pageId))
        {
            return;
        }

        for (int i = 0; i < pages.Count; i++)
        {
            Page page = pages[i];
            if (page != null && page.pageId == pageId)
            {
                OpenPage(i);
                return;
            }
        }
    }

    /// <summary>Opens the next page, wrapping around to the first page.</summary>
    public void OpenNextPage()
    {
        if (pages.Count == 0)
        {
            return;
        }

        OpenPage((currentPageIndex + 1) % pages.Count);
    }

    /// <summary>Opens the previous page, wrapping around to the last page.</summary>
    public void OpenPreviousPage()
    {
        if (pages.Count == 0)
        {
            return;
        }

        if (currentPageIndex < 0)
        {
            OpenPage(pages.Count - 1);
            return;
        }

        OpenPage((currentPageIndex - 1 + pages.Count) % pages.Count);
    }

    /// <summary>Disables every page managed by this switcher.</summary>
    public void CloseAllPages()
    {
        for (int i = 0; i < pages.Count; i++)
        {
            Page page = pages[i];
            if (page != null && page.root != null)
            {
                page.root.SetActive(false);
            }
        }

        currentPageIndex = -1;
    }

    /// <summary>Re-opens the page that is currently open.</summary>
    public void ReplayCurrentPage()
    {
        if (IsValidIndex(currentPageIndex))
        {
            OpenPage(currentPageIndex);
        }
    }

    private void RefreshCurrentPageIndex()
    {
        currentPageIndex = -1;

        for (int i = 0; i < pages.Count; i++)
        {
            Page page = pages[i];
            if (page != null && page.root != null && page.root.activeSelf)
            {
                currentPageIndex = i;
                return;
            }
        }
    }

    private int FindPageIndex(GameObject pageRoot)
    {
        if (pageRoot == null)
        {
            return -1;
        }

        for (int i = 0; i < pages.Count; i++)
        {
            Page page = pages[i];
            if (page != null && page.root == pageRoot)
            {
                return i;
            }
        }

        return -1;
    }

    private bool IsValidIndex(int index)
    {
        return index >= 0 && index < pages.Count;
    }

    private void OnValidate()
    {
        if (defaultPageIndex < 0)
        {
            defaultPageIndex = 0;
        }

        if (pages != null && pages.Count > 0 && defaultPageIndex >= pages.Count)
        {
            defaultPageIndex = pages.Count - 1;
        }
    }

    public void loadscene(string sceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(sceneName);
    }
}
