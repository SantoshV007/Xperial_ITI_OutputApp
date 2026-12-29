using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
using UnityEngine.TextCore.Text;

namespace DesignPatterns.Quiz
{
    /// <summary>
    /// DevanagariTextOverlay - fixed copy of QuizTextOverlay for DevanagariTextElement.
    /// Fixes CanvasScaler / screen-size scaling without touching Quiz* scripts.
    ///
    /// What was fixed vs QuizTextOverlay:
    /// 1. PixelScaleFactor was BaseLossyScale.x cached at Awake (stale after resolution/orientation change).
    ///    Fixed: uses DevanagariTextElement.CurrentCanvasScaleFactor (= Canvas.scaleFactor LIVE, which is
    ///    the exact output of CanvasScaler for ScaleWithScreenSize / ConstantPhysicalSize / ConstantPixelSize).
    /// 2. Animation scale (DOTween etc.) was conflated with canvas scale via lossyScale/baseLossyScale.
    ///    Fixed: isolated as CurrentAnimScale = element.lossyScale / canvasRT.lossyScale, so font pixel size
    ///    depends only on CanvasScaler, and label transform scale depends only on animation.
    /// 3. GetScreenRect already queried live lossyScale each frame (correct), kept as-is but documented.
    /// Result: text pixel size, available width/height and best-fit all follow CanvasScaler on any device.
    /// </summary>
    public class DevanagariTextOverlay : MonoBehaviour
    {
        public static DevanagariTextOverlay Instance { get; private set; }

        [Header("Panel")]
        [Tooltip("Must be higher than the quiz uGUI canvas sort order")]
        [SerializeField]
        private int sortingOrder = 200;

        [Header("Alignment")]
        [Tooltip("Manual screen-pixel nudge applied after exact rect match. Use if the Devanagari font's baseline still looks off vs uGUI. X+ = right, Y+ = down.")]
        [SerializeField]
        private Vector2 pixelNudge = Vector2.zero;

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
            public DevanagariTextElement element;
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
        private Camera cachedProjectionCamera;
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

        public static DevanagariTextOverlay EnsureExists()
        {
            if (Instance != null)
                return Instance;
            GameObject go = new GameObject("[DevanagariTextOverlay]");
            // Keep overlay persistent? Not required - match QuizTextOverlay behaviour (per scene)
            go.AddComponent<DevanagariTextOverlay>();
            return Instance;
        }

        private void CreatePanel()
        {
            panelSettings = Resources.Load<PanelSettings>("QuizPanelSettings");
            if (panelSettings == null)
            {
                panelSettings = ScriptableObject.CreateInstance<PanelSettings>();
                Debug.LogWarning("[DevanagariTextOverlay] No 'Assets/Resources/QuizPanelSettings.asset' found. Create it via Assets > Create > UI Toolkit > Panel Settings Asset and put it in Resources.");
            }
            panelSettings.targetTexture = null;
            panelSettings.sortingOrder = sortingOrder;
            panelSettings.scaleMode = PanelScaleMode.ConstantPixelSize;

            GameObject docGo = new GameObject("DevanagariUITK_TextOverlay");
            docGo.transform.SetParent(transform, false);
            docGo.SetActive(false);
            uiDocument = docGo.AddComponent<UIDocument>();
            uiDocument.panelSettings = panelSettings;
            VisualTreeAsset template = Resources.Load<VisualTreeAsset>("QuizUITKTextOverlay");
            if (template != null)
                uiDocument.visualTreeAsset = template;
            else
                Debug.LogWarning("[DevanagariTextOverlay] Could not load 'QuizUITKTextOverlay' from Resources. Add Assets/Resources/QuizUITKTextOverlay.uxml.");
            docGo.SetActive(true);
            Debug.Log($"[DevanagariTextOverlay] Panel created (sortingOrder={sortingOrder}). Quiz uGUI canvas sorting order must be LOWER than this.");
        }

        private void EnsureRoot()
        {
            if (root != null) return;
            if (uiDocument == null) return;
            root = uiDocument.rootVisualElement;
            if (root == null) return;
            contentRoot = root.Q<VisualElement>("QuizOverlayRoot");
            if (contentRoot == null) contentRoot = root;
            Debug.Log("[DevanagariTextOverlay] UI root ready.");
            root.style.position = Position.Absolute;
            root.style.left = 0f; root.style.top = 0f; root.style.right = 0f; root.style.bottom = 0f;
            root.pickingMode = PickingMode.Ignore;
            contentRoot.style.flexGrow = 1f;
            contentRoot.pickingMode = PickingMode.Ignore;
        }

        public void Register(DevanagariTextElement element)
        {
            if (element == null) return;
            int id = element.GetInstanceID();
            if (entries.ContainsKey(id)) return;
            Debug.Log($"[DevanagariTextOverlay] Registered '{element.name}' on '{element.transform.root.name}'.");
            EnsureRoot();
            Label label = new Label();
            label.pickingMode = PickingMode.Ignore;
            label.style.position = Position.Absolute;
            label.style.whiteSpace = WhiteSpace.Normal;
            label.style.overflow = Overflow.Hidden;
            label.style.marginLeft = 0f; label.style.marginRight = 0f;
            label.style.marginTop = 0f; label.style.marginBottom = 0f;
            label.style.paddingLeft = 0f; label.style.paddingRight = 0f;
            label.style.paddingTop = 0f; label.style.paddingBottom = 0f;
            label.style.borderLeftWidth = 0f; label.style.borderRightWidth = 0f;
            label.style.borderTopWidth = 0f; label.style.borderBottomWidth = 0f;
            label.style.transformOrigin = new TransformOrigin(0.5f, 0.5f, 0f);
            label.usageHints |= UsageHints.DynamicTransform;

            VisualElement clipContainer = new VisualElement();
            clipContainer.name = "DevanagariTextClip_" + element.name;
            clipContainer.pickingMode = PickingMode.Ignore;
            clipContainer.style.position = Position.Absolute;
            clipContainer.style.overflow = Overflow.Hidden;
            clipContainer.style.marginLeft = 0f; clipContainer.style.marginRight = 0f;
            clipContainer.style.marginTop = 0f; clipContainer.style.marginBottom = 0f;
            clipContainer.style.paddingLeft = 0f; clipContainer.style.paddingRight = 0f;
            clipContainer.style.paddingTop = 0f; clipContainer.style.paddingBottom = 0f;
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
            if (entry.added) contentRoot.Add(clipContainer);
            entries[id] = entry;
        }

        public void Unregister(DevanagariTextElement element)
        {
            if (element == null) return;
            int id = element.GetInstanceID();
            if (entries.TryGetValue(id, out TextEntry entry))
            {
                if (entry.added && contentRoot != null) contentRoot.Remove(entry.clipContainer);
                entries.Remove(id);
            }
        }

        private void LateUpdate()
        {
            EnsureRoot();
            if (root == null) return;
            ResolveLanguageFont();
            if (entries.Count == 0) return;

            int[] keys = new int[entries.Count];
            entries.Keys.CopyTo(keys, 0);

            foreach (int id in keys)
            {
                if (!entries.TryGetValue(id, out TextEntry entry)) continue;
                if (entry.element == null || entry.element.RectTransform == null || !entry.element.gameObject.activeInHierarchy)
                {
                    entry.clipContainer.style.display = DisplayStyle.None;
                    continue;
                }
                if (!entry.added)
                {
                    if (contentRoot == null) continue;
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

                // FIX: isolate CanvasScaler (live canvas.scaleFactor) from animation scale
                Vector2 animScale = entry.element.CurrentAnimScale;
                float scaleX = animScale.x;
                float scaleY = animScale.y;

                if (!entry.loggedRect)
                {
                    entry.loggedRect = true;
                    Debug.Log($"[DevanagariTextOverlay] '{entry.element.name}' rect={screenRect} clip={clipRect} animScale=({scaleX},{scaleY}) canvasScale={entry.element.CurrentCanvasScaleFactor} (Screen {Screen.width}x{Screen.height})");
                }

                float clipOffsetX = screenRect.x - clipRect.x;
                float clipOffsetY = screenRect.y - clipRect.y;

                entry.clipContainer.style.left = clipRect.x;
                entry.clipContainer.style.top = clipRect.y;
                entry.clipContainer.style.width = clipRect.width;
                entry.clipContainer.style.height = clipRect.height;

                // screenRect comes from live world corners, so it already includes
                // any DOTween/layout scale. Place the label 1:1 on it with identity
                // scale - no division, no re-scale, so wrong animScale math cannot
                // offset it. Font size comes from canvasScale only (below).
                entry.label.style.left = clipOffsetX + pixelNudge.x;
                entry.label.style.top = clipOffsetY + pixelNudge.y;
                entry.label.style.width = screenRect.width;
                entry.label.style.height = screenRect.height;
                entry.label.style.scale = new Scale(Vector2.one);

                float labelPixelWidth = screenRect.width;
                float labelPixelHeight = screenRect.height;

                // WorldSpace canvases: screen size depends on camera distance, not on
                // Canvas.scaleFactor. Derive pixels-per-element-unit from the projected
                // box so the copy matches the rendered scale (and shrinks with the box
                // during scale-in instead of overflowing it). For Overlay canvases this
                // ratio equals the chain scaleFactor, so behaviour is unchanged there.
                float pixelScale = PixelScaleFactor(entry.element);
                Canvas entryCanvas = entry.element.RectTransform.GetComponentInParent<Canvas>();
                if (entryCanvas != null && entryCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
                {
                    float unitH = entry.element.RectTransform.rect.height;
                    if (unitH > 1f) pixelScale = screenRect.height / unitH;
                }

                ApplyStyleIfChanged(ref entry, labelPixelWidth, labelPixelHeight, pixelScale);
                entries[id] = entry;
            }
        }

        // FIX: use live Canvas.scaleFactor via element, not stale BaseLossyScale
        private static int PixelFontSize(DevanagariTextElement element, float pixelScale)
        {
            return Mathf.Max(1, Mathf.RoundToInt(element.FontSize * pixelScale));
        }

        private static float PixelScaleFactor(DevanagariTextElement element)
        {
            float s = element.CurrentCanvasScaleFactor;
            return s > 0.0001f ? s : 1f;
        }

        private void ApplyStyleIfChanged(ref TextEntry entry, float availableWidth, float availableHeight, float pixelScale)
        {
            DevanagariTextElement element = entry.element;
            if (entry.lastText != element.Text) { entry.label.text = element.Text; entry.lastText = element.Text; }
            if (entry.lastColor != element.Color) { entry.label.style.color = element.Color; entry.lastColor = element.Color; }
            if (entry.lastAlign != element.Align) { entry.label.style.unityTextAlign = element.Align; entry.lastAlign = element.Align; }
            if (entry.lastStyle != element.Style) { entry.label.style.unityFontStyleAndWeight = element.Style; entry.lastStyle = element.Style; }
            float alpha = element.FadeAlpha;
            if (Mathf.Abs(entry.lastOpacity - alpha) > 0.001f) { entry.label.style.opacity = alpha; entry.lastOpacity = alpha; }
            if (languageFont != null) { if (entry.lastFont != languageFont) { entry.label.style.unityFontDefinition = new StyleFontDefinition(languageFont); entry.lastFont = languageFont; } }
            else { if (entry.lastFontAsset != languageFontAsset) { if (languageFontAsset != null) entry.label.style.unityFontDefinition = new StyleFontDefinition(languageFontAsset); entry.lastFontAsset = languageFontAsset; } }
            ApplyFontSize(ref entry, availableWidth, availableHeight, pixelScale);
        }

        private void ApplyFontSize(ref TextEntry entry, float availableWidth, float availableHeight, float pixelScale)
        {
            DevanagariTextElement element = entry.element;
            int basePixel = PixelFontSize(element, pixelScale);
            if (!element.BestFit)
            {
                if (entry.lastFontSize != basePixel) { entry.label.style.fontSize = basePixel; entry.lastFontSize = basePixel; }
                return;
            }
            if (availableWidth <= 1f || availableHeight <= 1f) return;
            bool dimsChanged = Mathf.Abs(entry.lastFitW - availableWidth) > 0.75f || Mathf.Abs(entry.lastFitH - availableHeight) > 0.75f;
            bool contentChanged = entry.lastFitText != element.Text || entry.lastFitBase != basePixel;
            if (!contentChanged && !dimsChanged) return;
            int minPixel = Mathf.Clamp(Mathf.RoundToInt(element.BestFitMinSize * pixelScale), 1, basePixel);
            int applied = ComputeBestFitFontSize(entry, basePixel, availableWidth, availableHeight, minPixel);
            entry.lastFitW = availableWidth; entry.lastFitH = availableHeight; entry.lastFitText = element.Text; entry.lastFitBase = basePixel;
            if (entry.lastFontSize != applied) { entry.label.style.fontSize = applied; entry.lastFontSize = applied; }
        }

        private int ComputeBestFitFontSize(TextEntry entry, int basePixel, float availableWidth, float availableHeight, int minPixel)
        {
            if (TextFitsAt(entry, basePixel, availableWidth, availableHeight)) return basePixel;
            int low = minPixel; int high = basePixel;
            Vector2 natural = MeasureAt(entry, basePixel);
            float ratio = Mathf.Min(availableWidth / Mathf.Max(1f, natural.x), availableHeight / Mathf.Max(1f, natural.y));
            low = Mathf.Clamp(Mathf.RoundToInt(basePixel * ratio), minPixel, basePixel);
            int result = low;
            while (low <= high) { int mid = (low + high) / 2; if (TextFitsAt(entry, mid, availableWidth, availableHeight)) { result = mid; low = mid + 1; } else { high = mid - 1; } }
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

        // Outermost canvas in the hierarchy. Nested canvases (e.g. Table_Image's
        // own WorldSpace canvas inside Central_UI Overlay) must never be used as
        // the screen frame: their 500x150 rect + scaleFactor 1 produce unscaled,
        // unoffset coords, and every parent resize then moves the label.
        private static Canvas GetRootCanvas(RectTransform rt)
        {
            Canvas root = null;
            for (Transform t = rt.transform; t != null; t = t.parent)
            {
                Canvas c = t.GetComponent<Canvas>();
                if (c != null) root = c;
            }
            return root;
        }

        // Product of scaleFactors up the canvas chain (nested canvases without
        // their own scaler report 1, root reports the CanvasScaler value).
        private static float EffectivePixelScale(RectTransform rt)
        {
            float s = 1f;
            for (Transform t = rt.transform; t != null; t = t.parent)
            {
                Canvas c = t.GetComponent<Canvas>();
                if (c != null) s *= Mathf.Max(0.0001f, c.scaleFactor);
            }
            return Mathf.Max(0.0001f, s);
        }

        private Rect GetOverlayRect(RectTransform rt)
        {
            Canvas root = GetRootCanvas(rt);
            if (root == null) return new Rect(0, 0, 0, 0);
            RectTransform canvasRT = root.transform as RectTransform;
            if (canvasRT == null) return new Rect(0, 0, 0, 0);
            Vector3[] worldCorners = new Vector3[4];
            rt.GetWorldCorners(worldCorners);
            float localMinX = float.MaxValue, localMaxX = float.MinValue, localMinY = float.MaxValue, localMaxY = float.MinValue;
            for (int i = 0; i < 4; i++)
            {
                Vector3 local = canvasRT.InverseTransformPoint(worldCorners[i]);
                localMinX = Mathf.Min(localMinX, local.x);
                localMaxX = Mathf.Max(localMaxX, local.x);
                localMinY = Mathf.Min(localMinY, local.y);
                localMaxY = Mathf.Max(localMaxY, local.y);
            }
            Rect canvasLocal = canvasRT.rect;
            // Overlay: canvas units -> screen pixels via effective Canvas.scaleFactor,
            // NOT transform lossyScale (which ignores CanvasScaler).
            float px = EffectivePixelScale(rt);
            float leftLocal = localMinX + canvasLocal.width * canvasRT.pivot.x;
            float topLocal = canvasLocal.height - (localMaxY + canvasLocal.height * canvasRT.pivot.y);
            return new Rect(leftLocal * px, topLocal * px, (localMaxX - localMinX) * px, (localMaxY - localMinY) * px);
        }

        // Camera that renders a WorldSpace/ScreenSpaceCamera canvas. worldCamera is
        // usually unassigned on nested canvases and MainCamera may be disabled
        // during timeline cutscenes, so fall back to any active enabled camera.
        private Camera ResolveProjectionCamera(Canvas canvas)
        {
            if (canvas.worldCamera != null) return canvas.worldCamera;
            if (Camera.main != null) { cachedProjectionCamera = Camera.main; return cachedProjectionCamera; }
            if (cachedProjectionCamera != null && cachedProjectionCamera.isActiveAndEnabled)
                return cachedProjectionCamera;
            Camera[] all = Camera.allCameras;
            for (int i = 0; i < all.Length; i++)
            {
                if (all[i] != null && all[i].isActiveAndEnabled)
                {
                    cachedProjectionCamera = all[i];
                    return cachedProjectionCamera;
                }
            }
            return null;
        }

        private Rect GetScreenRect(RectTransform rt)
        {
            Canvas canvas = rt.GetComponentInParent<Canvas>();
            if (canvas == null) return new Rect(0, 0, 0, 0);
            if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
            {
                // WorldSpace / ScreenSpaceCamera (e.g. nested Table_Image canvas):
                // project with the camera that renders it. Previously raw world
                // units (meters) were used as pixels when worldCamera was null -
                // that placed text near the corner.
                Camera cam = ResolveProjectionCamera(canvas);
                if (cam != null)
                {
                    Vector3[] corners = new Vector3[4];
                    rt.GetWorldCorners(corners);
                    for (int i = 0; i < 4; i++) corners[i] = cam.WorldToScreenPoint(corners[i]);
                    // Behind the camera the projection mirrors - hide instead of
                    // placing mirrored text.
                    bool allBehind = true;
                    for (int i = 0; i < 4; i++) { if (corners[i].z >= 0f) { allBehind = false; break; } }
                    if (allBehind) return new Rect(0, 0, 0, 0);
                    float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
                    for (int i = 0; i < 4; i++) { minX = Mathf.Min(minX, corners[i].x); maxX = Mathf.Max(maxX, corners[i].x); minY = Mathf.Min(minY, corners[i].y); maxY = Mathf.Max(maxY, corners[i].y); }
                    return new Rect(minX, Screen.height - maxY, maxX - minX, maxY - minY);
                }
            }
            return GetOverlayRect(rt);
        }

        private RectTransform[] CollectClipSources(DevanagariTextElement element)
        {
            List<RectTransform> clips = new List<RectTransform>();
            Transform walk = element.transform.parent;
            while (walk != null)
            {
                if (walk.GetComponent<ScrollRect>() != null) { ScrollRect scroll = walk.GetComponent<ScrollRect>(); RectTransform viewport = scroll.viewport != null ? scroll.viewport : walk as RectTransform; if (viewport != null) clips.Add(viewport); }
                if (walk.GetComponent<RectMask2D>() != null) { RectTransform maskRt = walk as RectTransform; if (maskRt != null) clips.Add(maskRt); }
                Mask mask = walk.GetComponent<Mask>();
                if (mask != null && mask.showMaskGraphic == false) { RectTransform maskRt = walk as RectTransform; if (maskRt != null) clips.Add(maskRt); }
                walk = walk.parent;
            }
            return clips.ToArray();
        }

        private Rect GetClippedRect(Rect screenRect, RectTransform[] clipSources)
        {
            Rect clipped = new Rect(0f, 0f, Screen.width, Screen.height);
            clipped = Intersect(clipped, screenRect);
            if (clipSources != null) for (int i = 0; i < clipSources.Length && clipped.width > 0.01f && clipped.height > 0.01f; i++) { Rect clipScreen = GetScreenRect(clipSources[i]); clipped = Intersect(clipped, clipScreen); }
            return clipped;
        }

        private static Rect Intersect(Rect a, Rect b)
        {
            float minX = Mathf.Max(a.xMin, b.xMin); float minY = Mathf.Max(a.yMin, b.yMin);
            float maxX = Mathf.Min(a.xMax, b.xMax); float maxY = Mathf.Min(a.yMax, b.yMax);
            return new Rect(minX, minY, Mathf.Max(0f, maxX - minX), Mathf.Max(0f, maxY - minY));
        }

        private void ResolveLanguageFont()
        {
            string lang = "";
            try { lang = CommonScript.Languagesstr ?? ""; } catch { }
            lang = lang.Trim().ToLowerInvariant();
            if (lang == lastLanguage) return;
            lastLanguage = lang;
            string fontResource = englishFontResources; string fontFile = englishFontFile;
            if (lang.Contains("hindi")) { fontResource = hindiFontResource; fontFile = hindiFontFile; }
            else if (lang.Contains("telugu")) { fontResource = teluguFontResource; fontFile = teluguFontFile; }
            languageFont = string.IsNullOrEmpty(fontResource) ? null : Resources.Load<Font>(fontResource);
            languageFontAsset = null;
            if (languageFont == null) languageFontAsset = QuizFontManager.GetFont(fontFile, fontResource);
        }
    }
}
