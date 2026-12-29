using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using DG.Tweening;

/// <summary>
/// Toolbox category -> submenu. Click category opens its submenu, Back closes it.
/// </summary>
public class Sub_menu_Controller : MonoBehaviour
{
    [System.Serializable]
    public class CategoryEntry
    {
        public Button categoryButton;
        public GameObject subMenuPanel;
        [HideInInspector] public RectTransform subMenuRect;
    }

    [Header("Panels")]
    public GameObject mainPanel;
    public CategoryEntry[] categories;

    [Header("Back Button")]
    public Button backButton;
    public RectTransform backButtonRect;
    public float showDuration = 0.25f;
    public float hideDuration = 0.18f;
    public Ease showEase = Ease.OutBack;
    public Ease hideEase = Ease.InBack;

    [Header("Submenu Animation")]
    public float openDuration = 0.28f;
    public float closeDuration = 0.22f;
    public Ease openEase = Ease.OutBack;
    public Ease closeEase = Ease.InBack;

    [Header("Events")]
    public UnityEvent<int> onCategoryOpened;
    public UnityEvent onSubMenuClosed;

    private int openIndex = -1;
    private Tween backTween;

    private void Awake()
    {
        if (backButton != null && backButtonRect == null)
            backButtonRect = backButton.transform as RectTransform;

        for (int i = 0; i < categories.Length; i++)
        {
            var c = categories[i];
            if (c == null) continue;
            if (c.subMenuPanel != null)
            {
                c.subMenuRect = c.subMenuPanel.transform as RectTransform;
                c.subMenuPanel.SetActive(false);
            }
        }

        for (int i = 0; i < categories.Length; i++)
        {
            int idx = i;
            var b = categories[i]?.categoryButton;
            if (b != null)
            {
                b.onClick.RemoveAllListeners();
                b.onClick.AddListener(() => OpenCategory(idx));
            }
        }

        if (backButton != null)
        {
            backButton.onClick.RemoveAllListeners();
            backButton.onClick.AddListener(CloseSubMenu);
        }

        if (mainPanel != null) mainPanel.SetActive(true);
        if (backButtonRect != null) backButtonRect.localScale = Vector3.zero;
        if (backButton != null) backButton.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        for (int i = 0; i < categories.Length; i++)
            categories[i]?.categoryButton?.onClick.RemoveAllListeners();
        backButton?.onClick.RemoveAllListeners();
        backTween?.Kill();
    }

    public void OpenCategory(int index)
    {
        if (index < 0 || index >= categories.Length) return;
        var entry = categories[index];
        if (entry == null || entry.subMenuPanel == null) return;

        if (openIndex >= 0 && openIndex != index && openIndex < categories.Length)
        {
            var prev = categories[openIndex];
            if (prev?.subMenuPanel != null) prev.subMenuPanel.SetActive(false);
        }

        openIndex = index;
        if (mainPanel != null) mainPanel.SetActive(false);

        entry.subMenuPanel.SetActive(true);
        if (entry.subMenuRect != null)
        {
            entry.subMenuRect.DOKill();
            entry.subMenuRect.localScale = Vector3.zero;
            entry.subMenuRect.DOScale(Vector3.one, openDuration).SetEase(openEase).SetUpdate(true);
        }

        if (backButton != null && backButtonRect != null)
        {
            backButton.gameObject.SetActive(true);
            backTween?.Kill();
            backButtonRect.localScale = Vector3.zero;
            backTween = backButtonRect.DOScale(Vector3.one, showDuration).SetEase(showEase).SetUpdate(true);
        }
        else if (backButton != null) backButton.gameObject.SetActive(true);

        onCategoryOpened?.Invoke(index);
    }

    public void CloseSubMenu()
    {
        var entry = (openIndex >= 0 && openIndex < categories.Length) ? categories[openIndex] : null;
        openIndex = -1;

        if (entry?.subMenuPanel != null)
        {
            if (entry.subMenuRect != null)
            {
                entry.subMenuRect.DOKill();
                entry.subMenuRect.DOScale(Vector3.zero, closeDuration).SetEase(closeEase).SetUpdate(true)
                    .OnComplete(() =>
                    {
                        entry.subMenuPanel.SetActive(false);
                        if (mainPanel != null) mainPanel.SetActive(true);
                    });
            }
            else
            {
                entry.subMenuPanel.SetActive(false);
                if (mainPanel != null) mainPanel.SetActive(true);
            }
        }
        else if (mainPanel != null) mainPanel.SetActive(true);

        if (backButton != null && backButtonRect != null)
        {
            backTween?.Kill();
            backTween = backButtonRect.DOScale(Vector3.zero, hideDuration).SetEase(hideEase).SetUpdate(true)
                .OnComplete(() => backButton.gameObject.SetActive(false));
        }
        else if (backButton != null) backButton.gameObject.SetActive(false);

        onSubMenuClosed?.Invoke();
    }

    public bool IsSubMenuOpen() => openIndex >= 0;
}
