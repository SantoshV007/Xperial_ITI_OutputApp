using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.TextCore.Text;
using UnityEngine.UI;

namespace DesignPatterns.Quiz
{
    /// <summary>
    /// DevanagariTextElement - exact copy of QuizTextElement + CanvasScaler fix.
    /// Use this instead of QuizTextElement for Hindi/Telugu/any Devanagari text
    /// that must scale correctly with CanvasScaler (Scale With Screen Size) and
    /// different screen sizes / orientations.
    ///
    /// FIX: QuizTextElement caches RectTransform.lossyScale once in Awake() as
    /// BaseLossyScale and uses it as PixelScaleFactor. When CanvasScaler changes
    /// Canvas.scaleFactor (resolution/orientation change), text stays at the old
    /// pixel size. This element exposes LIVE canvas scale via CurrentCanvasScaleFactor
    /// and LIVE animation scale, and pairs with DevanagariTextOverlay which uses
    /// those live values. No modification to QuizTextElement / QuizTextOverlay.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class DevanagariTextElement : MonoBehaviour
    {
        [SerializeField]
        private string defaultText = "";

        [SerializeField]
        private int fontSize = 32;

        [SerializeField]
        private Color fontColor = Color.white;

        [SerializeField]
        private TextAnchor textAlign = TextAnchor.MiddleCenter;

        [SerializeField]
        private FontStyle fontStyle = FontStyle.Normal;

        [Tooltip("Optional CanvasGroup whose alpha drives the label opacity (e.g. the layout's fade group)")]
        [SerializeField]
        private CanvasGroup fadeSource;

        [Tooltip("When enabled, the font is shrunk so the text never overflows the element's width or height.")]
        [SerializeField]
        private bool bestFit;

        [Tooltip("Smallest allowed font size when best fit is enabled (element font units).")]
        [SerializeField]
        private int bestFitMinSize = 8;

        private RectTransform rectTransform;
        private bool registered;
        private bool hasExplicitText;
        private Vector3 initialBaseLossyScale = Vector3.one;

        // Live canvas lookup (not cached permanently - CanvasScaler can change scaleFactor at runtime)
        private Canvas cachedCanvas;
        private RectTransform cachedCanvasRect;

        public string Text { get; private set; }
        public int FontSize => fontSize;
        public Color Color => fontColor;
        public TextAnchor Align => textAlign;
        public FontStyle Style => fontStyle;

        /// <summary>
        /// Opacity of the label in the separate Devanagari overlay. The overlay
        /// is not a child of the UI hierarchy, so parent CanvasGroup alphas do
        /// not reach it automatically; multiply them here to match uGUI.
        /// </summary>
        public float FadeAlpha
        {
            get
            {
                float alpha = 1f;
                bool fadeSourceApplied = false;

                for (Transform t = transform; t != null; t = t.parent)
                {
                    CanvasGroup group = t.GetComponent<CanvasGroup>();
                    if (group == null)
                    {
                        continue;
                    }

                    if (group == fadeSource)
                    {
                        fadeSourceApplied = true;
                    }

                    alpha *= group.alpha;
                }

                // The fade source may be outside this element's parent chain.
                if (fadeSource != null && !fadeSourceApplied)
                {
                    alpha *= fadeSource.alpha;
                }

                return Mathf.Clamp01(alpha);
            }
        }

        public bool BestFit => bestFit;
        public int BestFitMinSize => bestFitMinSize;

        // Kept for API parity with QuizTextElement, but intentionally LIVE below.
        // Old QuizTextElement: return cached value from Awake.
        // Fixed: return parent Canvas's current lossyScale (includes CanvasScaler.scaleFactor live).
        public Vector3 BaseLossyScale
        {
            get
            {
                Canvas c = GetParentCanvas();
                if (c != null && cachedCanvasRect != null)
                    return cachedCanvasRect.lossyScale;
                if (c != null)
                    return Vector3.one * Mathf.Max(0.0001f, c.scaleFactor);
                return initialBaseLossyScale;
            }
        }

        // Live effective pixel scale for font size. Uses the product of scaleFactors
        // up the canvas chain so text inside nested canvases (no own scaler,
        // scaleFactor 1) still uses the root CanvasScaler value.
        public float CurrentCanvasScaleFactor
        {
            get
            {
                float s = 1f;
                bool any = false;
                for (Transform t = transform; t != null; t = t.parent)
                {
                    Canvas c = t.GetComponent<Canvas>();
                    if (c != null) { s *= Mathf.Max(0.0001f, c.scaleFactor); any = true; }
                }
                return any ? Mathf.Max(0.0001f, s) : 1f;
            }
        }

        // Animation scale isolated from CanvasScaler (1 = no tween, 1.2 = DOTween scale etc.)
        public Vector2 CurrentAnimScale
        {
            get
            {
                Canvas c = GetParentCanvas();
                Vector3 lossy = RectTransform.lossyScale;
                Vector3 canvasLossy = (c != null && cachedCanvasRect != null) ? cachedCanvasRect.lossyScale : Vector3.one * CurrentCanvasScaleFactor;
                float ax = canvasLossy.x > 0.0001f ? lossy.x / canvasLossy.x : 1f;
                float ay = canvasLossy.y > 0.0001f ? lossy.y / canvasLossy.y : 1f;
                if (ax <= 0.0001f) ax = 1f;
                if (ay <= 0.0001f) ay = 1f;
                return new Vector2(ax, ay);
            }
        }

        public RectTransform RectTransform
        {
            get
            {
                if (rectTransform == null)
                    rectTransform = GetComponent<RectTransform>();
                return rectTransform;
            }
        }

        private Canvas GetParentCanvas()
        {
            // Re-resolve if hierarchy changed or canvas recreated (e.g., quiz prefab pooling, scene reload)
            if (cachedCanvas == null || cachedCanvasRect == null || !cachedCanvas.gameObject.activeInHierarchy)
            {
                cachedCanvas = GetComponentInParent<Canvas>();
                cachedCanvasRect = cachedCanvas != null ? cachedCanvas.transform as RectTransform : null;
            }
            return cachedCanvas;
        }

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();

            // SetText may already have been called while this element was
            // inactive (for example the score card applies its values on Start
            // before its page is enabled). Do not overwrite that value.
            if (!hasExplicitText)
            {
                Text = defaultText;
            }

            initialBaseLossyScale = rectTransform.lossyScale;
            GetParentCanvas();

            setInitText();

        }

        private void OnEnable()
        {
            if (!registered)
            {
                DevanagariTextOverlay overlay = DevanagariTextOverlay.EnsureExists();
                if (overlay != null)
                {
                    overlay.Register(this);
                    registered = true;
                }
                setInitText();
            }
        }

        private void OnDisable()
        {
            if (registered)
            {
                if (DevanagariTextOverlay.Instance != null)
                    DevanagariTextOverlay.Instance.Unregister(this);
                registered = false;
            }
        }

        void setInitText()
        {
            if (hasExplicitText)
            {
                return;
            }

            if (string.IsNullOrEmpty(Text.Trim()))
            {
                Text = defaultText;
            }
        }

        // Invalidate canvas cache when re-parented (quiz option moved to another canvas)
        private void OnTransformParentChanged()
        {
            cachedCanvas = null;
            cachedCanvasRect = null;
        }

        public void SetText(string text)
        {
            Text = text ?? "";
            hasExplicitText = true;
        }

        public void SetFontSize(int size)
        {
            fontSize = Mathf.Max(1, size);
        }

        public void SetColor(Color color)
        {
            fontColor = color;
        }

        public void SetAlignment(TextAnchor align)
        {
            textAlign = align;
        }

        public void SetFadeSource(CanvasGroup cg)
        {
            fadeSource = cg;
        }
    }
}
