using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.TextCore.Text;

namespace DesignPatterns.Quiz
{
    /// <summary>
    /// Full-screen UI Toolkit overlay that renders the quiz text (question +
    /// options) above the uGUI canvas. Labels are positioned to match their
    /// target uGUI RectTransform every LateUpdate, so they follow animations.
    /// The panel root and all labels use PickingMode.Ignore so clicks pass
    /// through to the uGUI buttons underneath.
    /// </summary>
    public class QuizTextOverlay : MonoBehaviour
    {
        public static QuizTextOverlay Instance { get; private set; }

        [Header("Panel")]
        [Tooltip("Must be higher than the quiz uGUI canvas sort order")]
        [SerializeField]
        private int sortingOrder = 200;

        [Header("Fonts (StreamingAssets/Fonts)")]
        [SerializeField]
        private string englishFontFile = "";

        [SerializeField]
        private string englishFontResources = "";

        [SerializeField]
        private string hindiFontFile = "Noto-Sans-Devanagari-Regular.ttf";

        [SerializeField]
        private string hindiFontResource = "HindiFonts/Noto-Sans-Devanagari-Regular";

        [SerializeField]
        private string teluguFontFile = "TeluguFonts/AnekTelugu-Regular.ttf";

        [SerializeField]
        private string teluguFontResource = "TeluguFonts/AnekTelugu-Regular";

        private struct TextEntry
        {
            public QuizTextElement element;
            public Label label;
            public VisualElement clipContainer;
            public RectTransform[] clipSources;
            public bool added;
            public string lastText;
            public int lastFontSize;
            public Color lastColor;
            public TextAnchor lastAlign;
            public FontStyle lastStyle;
            public float lastOpacity;
            public Font lastFont;
            public FontAsset lastFontAsset;
            public bool loggedRect;
            public string lastFitText;
            public float lastFitW;
            public float lastFitH;
            public int lastFitBase;
        }

        private PanelSettings panelSettings;
        private UIDocument uiDocument;
        private VisualElement root;
        private VisualElement contentRoot;
        private readonly Dictionary<int, TextEntry> entries = new Dictionary<int, TextEntry>();
        private string lastLanguage = "";
        private Font languageFont;
        private FontAsset languageFontAsset;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            CreatePanel();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        public static QuizTextOverlay EnsureExists()
        {
            if (Instance != null)
                return Instance;

            GameObject go = new GameObject("[QuizTextOverlay]");
            go.AddComponent<QuizTextOverlay>();
            return Instance;
        }

        private void CreatePanel()
        {
            panelSettings = Resources.Load<PanelSettings>("QuizPanelSettings");
            if (panelSettings == null)
            {
                panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
                Debug.LogWarning("[QuizTextOverlay] No 'Assets/Resources/QuizPanelSettings.asset' found. Create it via Assets > Create > UI Toolkit > Panel Settings Asset (default theme is auto-assigned) and put it in a Resources folder.");
            }

            panelSettings.targetTexture = null;
            panelSettings.sortingOrder = sortingOrder;
            panelSettings.scaleMode = PanelScaleMode.ConstantPixelSize;

            GameObject docGo = new GameObject("QuizUITK_TextOverlay");
            docGo.transform.SetParent(transform, false);

            docGo.SetActive(false);
            uiDocument = docGo.AddComponent<UIDocument>();
            uiDocument.panelSettings = panelSettings;

            VisualTreeAsset template = Resources.Load<VisualTreeAsset>("QuizUITKTextOverlay");
            if (template != null)
                uiDocument.visualTreeAsset = template;
            else
                Debug.LogWarning("[QuizTextOverlay] Could not load 'QuizUITKTextOverlay' from Resources. Add Assets/Resources/QuizUITKTextOverlay.uxml.");

            docGo.SetActive(true);

            Debug.Log($"[QuizTextOverlay] Panel created (sortingOrder={sortingOrder}). Quiz uGUI canvas sorting order must be LOWER than this.");
        }

        private void EnsureRoot()
        {
            if (root != null)
                return;

            if (uiDocument == null)
                return;

            root = uiDocument.rootVisualElement;
            if (root == null)
                return;

            contentRoot = root.Q<VisualElement>("QuizOverlayRoot");
            if (contentRoot == null)
                contentRoot = root;

            Debug.Log("[QuizTextOverlay] UI root ready.");
            root.style.position = Position.Absolute;
            root.style.left = 0f;
            root.style.top = 0f;
            root.style.right = 0f;
            root.style.bottom = 0f;
            root.pickingMode = PickingMode.Ignore;
            contentRoot.style.flexGrow = 1f;
            contentRoot.pickingMode = PickingMode.Ignore;
        }

        public void Register(QuizTextElement element)
        {
            if (element == null)
                return;

            int id = element.GetInstanceID();
            if (entries.ContainsKey(id))
                return;

            Debug.Log($"[QuizTextOverlay] Registered text element '{element.name}' on '{element.transform.root.name}'.");

            EnsureRoot();

            Label label = new Label();
            label.pickingMode = PickingMode.Ignore;
            label.style.position = Position.Absolute;
            label.style.whiteSpace = WhiteSpace.Normal;
            label.style.overflow = Overflow.Hidden;
            label.style.transformOrigin = new TransformOrigin(0f, 0f);
            label.usageHints |= UsageHints.DynamicTransform;

            VisualElement clipContainer = new VisualElement();
            clipContainer.name = "QuizTextClip_" + element.name;
            clipContainer.pickingMode = PickingMode.Ignore;
            clipContainer.style.position = Position.Absolute;
            clipContainer.style.overflow = Overflow.Hidden;
            clipContainer.usageHints |= UsageHints.DynamicTransform;
            clipContainer.Add(label);

            TextEntry entry = new TextEntry
            {
                element = element,
                label = label,
                clipContainer = clipContainer,
                clipSources = CollectClipSources(element),
                added = contentRoot != null,
                lastAlign = (TextAnchor)(-1),
                lastStyle = (FontStyle)(-1),
                lastOpacity = -1f
            };

            if (entry.added)
                contentRoot.Add(clipContainer);

            entries[id] = entry;
        }

        public void Unregister(QuizTextElement element)
        {
            if (element == null)
                return;

            int id = element.GetInstanceID();
            if (entries.TryGetValue(id, out TextEntry entry))
            {
                if (entry.added && contentRoot != null)
                    contentRoot.Remove(entry.clipContainer);
                entries.Remove(id);
            }
        }

        private void LateUpdate()
        {
            EnsureRoot();
            if (root == null)
                return;

            ResolveLanguageFont();

            if (entries.Count == 0)
                return;

            int[] keys = new int[entries.Count];
            entries.Keys.CopyTo(keys, 0);

            foreach (int id in keys)
            {
                if (!entries.TryGetValue(id, out TextEntry entry))
                    continue;

                if (entry.element == null || entry.element.RectTransform == null || !entry.element.gameObject.activeInHierarchy)
                {
                    entry.clipContainer.style.display = DisplayStyle.None;
                    continue;
                }

                if (!entry.added)
                {
                    if (contentRoot == null)
                        continue;
                    contentRoot.Add(entry.clipContainer);
                    entry.added = true;
                }

                entry.clipContainer.style.display = DisplayStyle.Flex;

                Rect screenRect = GetScreenRect(entry.element.RectTransform);
                Rect clipRect = GetClippedRect(screenRect, entry.clipSources);

                if (clipRect.width <= 0.01f || clipRect.height <= 0.01f)
                {
                    entry.label.style.visibility = Visibility.Hidden;
                    entries[id] = entry;
                    continue;
                }

                entry.label.style.visibility = Visibility.Visible;

                Vector3 lossyScale = entry.element.RectTransform.lossyScale;
                Vector3 baseScale = entry.element.BaseLossyScale;
                float scaleX = baseScale.x != 0f ? lossyScale.x / baseScale.x : 1f;
                float scaleY = baseScale.y != 0f ? lossyScale.y / baseScale.y : 1f;
                if (scaleX <= 0.0001f)
                    scaleX = 1f;
                if (scaleY <= 0.0001f)
                    scaleY = 1f;

                if (!entry.loggedRect)
                {
                    entry.loggedRect = true;
                    Debug.Log($"[QuizTextOverlay] '{entry.element.name}' rect={screenRect} clip={clipRect} scale=({scaleX},{scaleY}) (Screen {Screen.width}x{Screen.height}, canvas origo check).");
                }

                float clipOffsetX = screenRect.x - clipRect.x;
                float clipOffsetY = screenRect.y - clipRect.y;

                entry.clipContainer.style.left = clipRect.x;
                entry.clipContainer.style.top = clipRect.y;
                entry.clipContainer.style.width = clipRect.width;
                entry.clipContainer.style.height = clipRect.height;

                entry.label.style.left = clipOffsetX;
                entry.label.style.top = clipOffsetY;
                entry.label.style.width = screenRect.width / scaleX;
                entry.label.style.height = screenRect.height / scaleY;
                entry.label.style.scale = new Scale(new Vector2(scaleX, scaleY));

                float labelPixelWidth = screenRect.width / scaleX;
                float labelPixelHeight = screenRect.height / scaleY;

                ApplyStyleIfChanged(ref entry, labelPixelWidth, labelPixelHeight);

                entries[id] = entry;
            }
        }

        private static int PixelFontSize(QuizTextElement element)
        {
            return Mathf.Max(1, Mathf.RoundToInt(element.FontSize * PixelScaleFactor(element)));
        }

        private static float PixelScaleFactor(QuizTextElement element)
        {
            float baseScale = element.BaseLossyScale.x;
            return baseScale > 0.0001f ? baseScale : 1f;
        }

        private void ApplyStyleIfChanged(ref TextEntry entry, float availableWidth, float availableHeight)
        {
            QuizTextElement element = entry.element;

            if (entry.lastText != element.Text)
            {
                entry.label.text = element.Text;
                entry.lastText = element.Text;
            }

            if (entry.lastColor != element.Color)
            {
                entry.label.style.color = element.Color;
                entry.lastColor = element.Color;
            }

            if (entry.lastAlign != element.Align)
            {
                entry.label.style.unityTextAlign = element.Align;
                entry.lastAlign = element.Align;
            }

            if (entry.lastStyle != element.Style)
            {
                entry.label.style.unityFontStyleAndWeight = element.Style;
                entry.lastStyle = element.Style;
            }

            float alpha = element.FadeAlpha;
            if (Mathf.Abs(entry.lastOpacity - alpha) > 0.001f)
            {
                entry.label.style.opacity = alpha;
                entry.lastOpacity = alpha;
            }

            if (languageFont != null)
            {
                if (entry.lastFont != languageFont)
                {
                    entry.label.style.unityFontDefinition = new StyleFontDefinition(languageFont);
                    entry.lastFont = languageFont;
                }
            }
            else
            {
                if (entry.lastFontAsset != languageFontAsset)
                {
                    if (languageFontAsset != null)
                        entry.label.style.unityFontDefinition = new StyleFontDefinition(languageFontAsset);
                    entry.lastFontAsset = languageFontAsset;
                }
            }

            ApplyFontSize(ref entry, availableWidth, availableHeight);
        }

        private void ApplyFontSize(ref TextEntry entry, float availableWidth, float availableHeight)
        {
            QuizTextElement element = entry.element;
            int basePixel = PixelFontSize(element);

            if (!element.BestFit)
            {
                if (entry.lastFontSize != basePixel)
                {
                    entry.label.style.fontSize = basePixel;
                    entry.lastFontSize = basePixel;
                }
                return;
            }

            if (availableWidth <= 1f || availableHeight <= 1f)
                return;

            bool dimsChanged = Mathf.Abs(entry.lastFitW - availableWidth) > 0.75f
                            || Mathf.Abs(entry.lastFitH - availableHeight) > 0.75f;
            bool contentChanged = entry.lastFitText != element.Text || entry.lastFitBase != basePixel;

            if (!contentChanged && !dimsChanged)
                return;

            int minPixel = Mathf.Clamp(Mathf.RoundToInt(element.BestFitMinSize * PixelScaleFactor(element)), 1, basePixel);
            int applied = ComputeBestFitFontSize(entry, basePixel, availableWidth, availableHeight, minPixel);

            entry.lastFitW = availableWidth;
            entry.lastFitH = availableHeight;
            entry.lastFitText = element.Text;
            entry.lastFitBase = basePixel;

            if (entry.lastFontSize != applied)
            {
                entry.label.style.fontSize = applied;
                entry.lastFontSize = applied;
            }
        }

        private int ComputeBestFitFontSize(TextEntry entry, int basePixel, float availableWidth, float availableHeight, int minPixel)
        {
            if (TextFitsAt(entry, basePixel, availableWidth, availableHeight))
                return basePixel;

            int low = minPixel;
            int high = basePixel;

            Vector2 natural = MeasureAt(entry, basePixel);
            float ratio = Mathf.Min(availableWidth / Mathf.Max(1f, natural.x), availableHeight / Mathf.Max(1f, natural.y));
            low = Mathf.Clamp(Mathf.RoundToInt(basePixel * ratio), minPixel, basePixel);

            int result = low;
            while (low <= high)
            {
                int mid = (low + high) / 2;
                if (TextFitsAt(entry, mid, availableWidth, availableHeight))
                {
                    result = mid;
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            return Mathf.Clamp(result, minPixel, basePixel);
        }

        private static bool TextFitsAt(TextEntry entry, int pixelSize, float availableWidth, float availableHeight)
        {
            entry.label.style.fontSize = pixelSize;
            Vector2 measured = entry.label.MeasureTextSize(entry.label.text, availableWidth, VisualElement.MeasureMode.Exactly, 0f, VisualElement.MeasureMode.Undefined);
            return measured.y <= availableHeight + 0.5f;
        }

        private static Vector2 MeasureAt(TextEntry entry, int pixelSize)
        {
            entry.label.style.fontSize = pixelSize;
            return entry.label.MeasureTextSize(entry.label.text, 0f, VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined);
        }

        private Rect GetScreenRect(RectTransform rt)
        {
            Canvas canvas = rt.GetComponentInParent<Canvas>();
            if (canvas == null)
                return new Rect(0, 0, 0, 0);

            if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                Vector3[] corners = new Vector3[4];
                rt.GetWorldCorners(corners);
                if (canvas.worldCamera != null)
                {
                    for (int i = 0; i < 4; i++)
                        corners[i] = canvas.worldCamera.WorldToScreenPoint(corners[i]);
                }

                float minX = float.MaxValue, maxX = float.MinValue;
                float minY = float.MaxValue, maxY = float.MinValue;
                for (int i = 0; i < 4; i++)
                {
                    minX = Mathf.Min(minX, corners[i].x);
                    maxX = Mathf.Max(maxX, corners[i].x);
                    minY = Mathf.Min(minY, corners[i].y);
                    maxY = Mathf.Max(maxY, corners[i].y);
                }

                return new Rect(minX, Screen.height - maxY, maxX - minX, maxY - minY);
            }

            RectTransform canvasRT = canvas.transform as RectTransform;
            if (canvasRT == null)
                return new Rect(0, 0, 0, 0);

            Vector3[] worldCorners = new Vector3[4];
            rt.GetWorldCorners(worldCorners);

            float localMinX = float.MaxValue, localMaxX = float.MinValue;
            float localMinY = float.MaxValue, localMaxY = float.MinValue;
            for (int i = 0; i < 4; i++)
            {
                Vector3 local = canvasRT.InverseTransformPoint(worldCorners[i]);
                localMinX = Mathf.Min(localMinX, local.x);
                localMaxX = Mathf.Max(localMaxX, local.x);
                localMinY = Mathf.Min(localMinY, local.y);
                localMaxY = Mathf.Max(localMaxY, local.y);
            }

            Rect canvasLocal = canvasRT.rect;
            float scaleX = canvasRT.lossyScale.x;
            float scaleY = canvasRT.lossyScale.y;

            float leftLocal = localMinX + canvasLocal.width * canvasRT.pivot.x;
            float topLocal = canvasLocal.height - (localMaxY + canvasLocal.height * canvasRT.pivot.y);

            return new Rect(
                leftLocal * scaleX,
                topLocal * scaleY,
                (localMaxX - localMinX) * scaleX,
                (localMaxY - localMinY) * scaleY);
        }

        private RectTransform[] CollectClipSources(QuizTextElement element)
        {
            List<RectTransform> clips = new List<RectTransform>();
            Transform walk = element.transform.parent;
            while (walk != null)
            {
                if (walk.GetComponent<ScrollRect>() != null)
                {
                    ScrollRect scroll = walk.GetComponent<ScrollRect>();
                    RectTransform viewport = scroll.viewport != null ? scroll.viewport : walk as RectTransform;
                    if (viewport != null)
                        clips.Add(viewport);
                }

                if (walk.GetComponent<RectMask2D>() != null)
                {
                    RectTransform maskRt = walk as RectTransform;
                    if (maskRt != null)
                        clips.Add(maskRt);
                }

                Mask mask = walk.GetComponent<Mask>();
                if (mask != null && mask.showMaskGraphic == false)
                {
                    RectTransform maskRt = walk as RectTransform;
                    if (maskRt != null)
                        clips.Add(maskRt);
                }

                walk = walk.parent;
            }
            return clips.ToArray();
        }

        private Rect GetClippedRect(Rect screenRect, RectTransform[] clipSources)
        {
            Rect clipped = new Rect(0f, 0f, Screen.width, Screen.height);
            clipped = Intersect(clipped, screenRect);
            if (clipSources != null)
            {
                for (int i = 0; i < clipSources.Length && clipped.width > 0.01f && clipped.height > 0.01f; i++)
                {
                    Rect clipScreen = GetScreenRect(clipSources[i]);
                    clipped = Intersect(clipped, clipScreen);
                }
            }
            return clipped;
        }

        private static Rect Intersect(Rect a, Rect b)
        {
            float minX = Mathf.Max(a.xMin, b.xMin);
            float minY = Mathf.Max(a.yMin, b.yMin);
            float maxX = Mathf.Min(a.xMax, b.xMax);
            float maxY = Mathf.Min(a.yMax, b.yMax);
            return new Rect(minX, minY, Mathf.Max(0f, maxX - minX), Mathf.Max(0f, maxY - minY));
        }

        private void ResolveLanguageFont()
        {
            string lang = "";
            try
            {
                lang = CommonScript.Languagesstr ?? "";
            }
            catch
            {
                // CommonScript not available; fall back to English font
            }

            lang = lang.Trim().ToLowerInvariant();

            if (lang == lastLanguage)
                return;

            lastLanguage = lang;

            string fontResource = englishFontResources;
            string fontFile = englishFontFile;

            if (lang.Contains("hindi"))
            {
                fontResource = hindiFontResource;
                fontFile = hindiFontFile;
            }
            else if (lang.Contains("telugu"))
            {
                fontResource = teluguFontResource;
                fontFile = teluguFontFile;
            }

            languageFont = string.IsNullOrEmpty(fontResource) ? null : Resources.Load<Font>(fontResource);
            languageFontAsset = null;

            if (languageFont == null)
                languageFontAsset = QuizFontManager.GetFont(fontFile, fontResource);
        }
    }
}