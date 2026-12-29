using UnityEngine;
using UnityEngine.UI;

namespace DesignPatterns.UI
{
    /// <summary>
    /// Shows/hides up/down arrows based on whether ACTIVE children of
    /// content are clipped above/below the viewport. Both can be visible at once.
    /// Drag scrolling is untouched - this only toggles arrow GameObjects.
    /// </summary>
    public class ScrollArrowVisibility : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("ScrollRect to monitor. Auto-found on this GameObject if null.")]
        [SerializeField]
        private ScrollRect scrollRect;

        [Tooltip("Viewport RectTransform. Auto-taken from ScrollRect.viewport if null.")]
        [SerializeField]
        private RectTransform viewport;

        [Tooltip("Content RectTransform. Auto-taken from ScrollRect.content if null.")]
        [SerializeField]
        private RectTransform content;

        [Header("Arrows")]
        [Tooltip("Shown when content is hidden ABOVE the viewport.")]
        [SerializeField]
        private GameObject upArrow;

        [Tooltip("Shown when content is hidden BELOW the viewport.")]
        [SerializeField]
        private GameObject downArrow;

        [Header("Settings")]
        [Tooltip("Tolerance in canvas units before an arrow shows/hides. Avoids flicker at edges.")]
        [SerializeField]
        private float threshold = 1f;

        [Tooltip("If true, checks all descendants of content. If false, only direct children.")]
        [SerializeField]
        private bool includeNestedChildren = true;

        [Tooltip("Keep refreshing in LateUpdate. Required if content height animates (e.g. ExpandableMenu). Turn off for static content.")]
        [SerializeField]
        private bool updateEveryFrame = true;

        private readonly Vector3[] childWorldCorners = new Vector3[4];

        private void Awake()
        {
            ResolveReferences();
        }

        private void OnEnable()
        {
            ResolveReferences();
            if (scrollRect != null)
                scrollRect.onValueChanged.AddListener(OnScrollChanged);
            Refresh();
        }

        private void OnDisable()
        {
            if (scrollRect != null)
                scrollRect.onValueChanged.RemoveListener(OnScrollChanged);
        }

        private void Start()
        {
            Refresh();
        }

        private void LateUpdate()
        {
            if (updateEveryFrame)
                Refresh();
        }

        private void OnRectTransformDimensionsChange()
        {
            Refresh();
        }

        private void ResolveReferences()
        {
            if (scrollRect == null)
                scrollRect = GetComponent<ScrollRect>();
            if (scrollRect == null)
                scrollRect = GetComponentInParent<ScrollRect>();

            if (viewport == null && scrollRect != null)
                viewport = scrollRect.viewport;

            if (content == null && scrollRect != null)
                content = scrollRect.content;
        }

        private void OnScrollChanged(Vector2 _)
        {
            Refresh();
        }

        /// <summary>Call manually after adding/removing content or after expand/collapse.</summary>
        [ContextMenu("Refresh")]
        public void Refresh()
        {
            if (viewport == null || content == null)
                return;

            bool hiddenAbove = false;
            bool hiddenBelow = false;

            float viewMinY = viewport.rect.yMin;
            float viewMaxY = viewport.rect.yMax;

            CheckTransform(content, ref hiddenAbove, ref hiddenBelow, viewMinY, viewMaxY);

            SetArrow(upArrow, hiddenAbove);
            SetArrow(downArrow, hiddenBelow);
        }

        private void CheckTransform(Transform parent, ref bool hiddenAbove, ref bool hiddenBelow, float viewMinY, float viewMaxY)
        {
            if (hiddenAbove && hiddenBelow) return;

            foreach (Transform child in parent)
            {
                if (hiddenAbove && hiddenBelow) return;
                if (child == null || !child.gameObject.activeInHierarchy) continue;

                // Skip the arrows themselves in case they live under content.
                if (child.gameObject == upArrow || child.gameObject == downArrow) continue;

                RectTransform rt = child as RectTransform;
                if (rt != null && rt != content)
                {
                    // Skip zero-size layout spacers.
                    if (rt.rect.width > 0.01f && rt.rect.height > 0.01f)
                    {
                        rt.GetWorldCorners(childWorldCorners);

                        float childMinY = float.MaxValue;
                        float childMaxY = float.MinValue;
                        for (int i = 0; i < 4; i++)
                        {
                            Vector3 local = viewport.InverseTransformPoint(childWorldCorners[i]);
                            if (local.y < childMinY) childMinY = local.y;
                            if (local.y > childMaxY) childMaxY = local.y;
                        }

                        if (childMaxY > viewMaxY + threshold)
                            hiddenAbove = true;
                        if (childMinY < viewMinY - threshold)
                            hiddenBelow = true;

                        if (hiddenAbove && hiddenBelow) return;
                    }
                }

                // Recurse into children (e.g. sub-buttons inside containers).
                if (includeNestedChildren && child.childCount > 0)
                    CheckTransform(child, ref hiddenAbove, ref hiddenBelow, viewMinY, viewMaxY);
            }
        }

        private static void SetArrow(GameObject arrow, bool visible)
        {
            if (arrow == null) return;
            if (arrow.activeSelf != visible)
                arrow.SetActive(visible);
        }
    }
}
