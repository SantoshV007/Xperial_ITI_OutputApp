using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.TextCore.Text;

namespace DesignPatterns.Quiz
{
    /// <summary>
    /// Hybrid text element. Attach to a RectTransform inside the uGUI canvas.
    /// The text is rendered by a UI Toolkit overlay label that tracks this
    /// RectTransform's screen position and size every frame, so it follows
    /// uGUI layout and DOTween animations automatically.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class QuizTextElement : MonoBehaviour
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
        private Vector3 baseLossyScale = Vector3.one;

        public string Text { get; private set; }
        public int FontSize => fontSize;
        public Color Color => fontColor;
        public TextAnchor Align => textAlign;
        public FontStyle Style => fontStyle;
        public float FadeAlpha => fadeSource != null ? fadeSource.alpha : 1f;
        public Vector3 BaseLossyScale => baseLossyScale;
        public bool BestFit => bestFit;
        public int BestFitMinSize => bestFitMinSize;

        public RectTransform RectTransform
        {
            get
            {
                if (rectTransform == null)
                    rectTransform = GetComponent<RectTransform>();
                return rectTransform;
            }
        }

        private void Awake()
        {
            rectTransform = GetComponent<RectTransform>();
            Text = defaultText;
            baseLossyScale = rectTransform.lossyScale;

            
        }

        private void OnEnable()
        {
            if (!registered)
            {
                QuizTextOverlay overlay = QuizTextOverlay.EnsureExists();
                if (overlay != null)
                {
                    overlay.Register(this);
                    registered = true;
                }
            }
        }

        private void OnDisable()
        {
            if (registered)
            {
                if (QuizTextOverlay.Instance != null)
                    QuizTextOverlay.Instance.Unregister(this);
                registered = false;
            }
        }

        public void SetText(string text)
        {
            Text = text ?? "";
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