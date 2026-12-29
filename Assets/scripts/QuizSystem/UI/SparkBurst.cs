using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DesignPatterns.Quiz
{
    [RequireComponent(typeof(RectTransform))]
    public class SparkBurst : Graphic
    {
        [Header("Burst")]
        [Tooltip("Number of sparks (and flashes) emitted per burst.")]
        [SerializeField]
        private int sparkCount = 60;

        [Tooltip("Total life of the effect. Individual sparks die much sooner.")]
        [SerializeField]
        private float lifetimeSeconds = 0.9f;

        [Tooltip("How far sparks fly (fraction of half the area height).")]
        [SerializeField]
        [Range(0.05f, 0.8f)]
        private float travelRange = 0.35f;

        [Tooltip("Angular spread of the burst in degrees. 360 = full circle around the origin.")]
        [SerializeField]
        [Range(0f, 360f)]
        private float spreadAngle = 360f;

        [Tooltip("Central direction in degrees (0 = up, 90 = right). Used only when spreadAngle < 360.")]
        [SerializeField]
        [Range(-180f, 180f)]
        private float baseDirection = -90f;

        [Header("Placement")]
        [Tooltip("Stretch the object's RectTransform across the screen. This defines the burst area.")]
        [SerializeField]
        private RectTransform burstArea;

        [Tooltip("Origin of the sparks. X in [0,1] (0 = left edge), Y in [-1,1] (-1 = bottom).")]
        [SerializeField]
        private Vector2 originFraction = new Vector2(0.5f, 0f);

        [Tooltip("Minor randomness added to the origin.")]
        [SerializeField]
        [Range(0f, 0.5f)]
        private float originJitter = 0.02f;

        [Header("Appearance")]
        [Tooltip("Colors of the sparks. Empty = electric spark palette.")]
        [SerializeField]
        private Color[] sparkColors = new Color[0];

        [Tooltip("Length of a spark streak (fraction of half the area height).")]
        [SerializeField]
        [Range(0.01f, 0.2f)]
        private float sparkLengthFraction = 0.06f;

        [Tooltip("Thickness of a spark streak (fraction of half the area height).")]
        [SerializeField]
        [Range(0.001f, 0.02f)]
        private float sparkWidthFraction = 0.004f;

        [Tooltip("How fast sparks flicker on/off while alive.")]
        [SerializeField]
        [Range(5f, 80f)]
        private float flickerSpeed = 45f;

        [Header("Glow")]
        [Tooltip("Size of the soft glow halo relative to each spark. 0 = no glow.")]
        [SerializeField]
        [Range(0f, 4f)]
        private float glowAmount = 1.6f;

        [Tooltip("Alpha of the glow halo relative to the spark's core.")]
        [SerializeField]
        [Range(0f, 1f)]
        private float glowAlpha = 0.5f;

        [Tooltip("Repeatedly play bursts at random times within the interval range for ambient background life.")]
        [SerializeField]
        private bool autoRandom = true;

        [Tooltip("Minimum wait between random ambient bursts (seconds).")]
        [SerializeField]
        private float minIntervalSeconds = 3f;

        [Tooltip("Maximum wait between random ambient bursts (seconds).")]
        [SerializeField]
        private float maxIntervalSeconds = 9f;

        /// <summary>
        /// Raised whenever a burst is played. Subscribers (e.g. SparkManager)
        /// decide how long any linked effect stays alive; the burst duration is
        /// not passed so listeners fully control their own timings.
        /// </summary>
        public event System.Action OnPlayed;

        private struct Spark
        {
            public Vector2 pos;
            public Vector2 dir;
            public float speed;
            public float life;
            public float age;
            public float flickerPhase;
            public float flickerFreq;
            public float dragMod;
            public float fallScale;
            public float lengthFactor;
            public float widthFactor;
            public float grow;
            public float startScale;
            public Color color;
        }

        private Spark[] sparks;
        private int particleCount;
        private RectTransform currentArea;
        private Vector2 spawnOrigin;
        private float areaHalfW;
        private float areaHalfH;
        private bool active;
        private float remainingTime;

        private static Texture2D sharedTexture;
        private static Material sharedMaterial;

        // Minimum reference half-height so sparks stay visible even when the
        // burst area is a small rect. Without this, sub-pixel streaks render nothing.
        private const float MinReferenceHalfSize = 150f;

        /// <summary>
        /// Return the soft gradient so flashes render as glowing blobs, not raw solid
        /// squares. Graphic.UpdateMaterial forces SetTexture(mainTexture), so without
        /// this override sparks draw with the default white texture.
        /// </summary>
        public override Texture mainTexture
        {
            get { return GetSharedTexture(); }
        }

        protected override void Awake()
        {
            base.Awake();
            raycastTarget = false;
            if (GetComponent<CanvasRenderer>() == null)
                gameObject.AddComponent<CanvasRenderer>();
            EnsureRendererMaterial();
        }

        private void Start()
        {
            if (autoRandom)
                StartCoroutine(RandomPlayLoop());
        }

        private IEnumerator RandomPlayLoop()
        {
            float min = Mathf.Min(minIntervalSeconds, maxIntervalSeconds);
            float max = Mathf.Max(minIntervalSeconds, maxIntervalSeconds);

            while (enabled && gameObject.activeInHierarchy)
            {
                yield return new WaitForSeconds(Random.Range(min, max));
                Play();
            }
        }

        public void Play()
        {
            RectTransform area = burstArea != null ? burstArea : rectTransform;
            currentArea = area;
            if (area == null)
                return;

            Rect rect = area.rect;
            float rawHalfW = rect.width * 0.5f;
            float rawHalfH = rect.height * 0.5f;
            areaHalfW = Mathf.Max(MinReferenceHalfSize, rawHalfW);
            areaHalfH = Mathf.Max(MinReferenceHalfSize, rawHalfH);

            #if UNITY_EDITOR
            if (rawHalfH < MinReferenceHalfSize * 0.4f)
            {
                Debug.LogWarning($"[SparkBurst] Burst area is very small ({rect.width:F0}x{rect.height:F0}). " +
                    "Spark sizes scale off the area height, so assign a full-screen/background RectTransform to 'Burst Area' " +
                    "or the sparks render as sub-pixel streaks.", this);
            }
#endif

            spawnOrigin = new Vector2(
                areaHalfW * Mathf.Clamp01(originFraction.x) * 2f - areaHalfW,
                areaHalfH * Mathf.Clamp(originFraction.y, -1f, 1f));

            int count = Mathf.Max(0, sparkCount);
            if (sparks == null || sparks.Length < count)
                sparks = new Spark[count];
            particleCount = count;

            for (int i = 0; i < count; i++)
                sparks[i] = SpawnSpark(i);

            remainingTime = lifetimeSeconds;
            active = true;

            OnPlayed?.Invoke();
            SetVerticesDirty();
        }

        private Spark SpawnSpark(int index)
        {
            Spark s = new Spark();

            Vector2 origin = spawnOrigin + new Vector2(
                Random.Range(-areaHalfW, areaHalfW) * originJitter,
                Random.Range(-areaHalfH, areaHalfH) * originJitter);

            bool isFlash = (index % 8 == 0);

            if (isFlash)
            {
                s.pos = origin;
                s.dir = Vector2.zero;
                s.speed = 0f;
                s.grow = Random.Range(1.5f, 3f);
                s.startScale = areaHalfH * Random.Range(0.015f, 0.03f);
                s.color = RandomColor(true);
                s.flickerFreq = flickerSpeed * Random.Range(0.8f, 1.2f);
                s.flickerPhase = Random.Range(0f, Mathf.PI * 2f);
                s.life = Random.Range(0.08f, 0.22f);
                s.lengthFactor = 1f;
                s.widthFactor = 1f;
                s.dragMod = 1f;
                s.fallScale = 1f;
                s.age = 0f;
                return s;
            }

            float angle = (baseDirection + Random.Range(-spreadAngle * 0.5f, spreadAngle * 0.5f)) * Mathf.Deg2Rad;
            s.pos = origin;
            s.dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)).normalized;
            s.speed = areaHalfH * travelRange * Random.Range(1.8f, 3.6f);
            s.grow = 0f;
            s.startScale = 0f;
            s.color = RandomColor(false);
            s.flickerFreq = flickerSpeed * Random.Range(0.6f, 1.5f);
            s.flickerPhase = Random.Range(0f, Mathf.PI * 2f);
            s.life = Random.Range(0.25f, 0.7f);
            s.lengthFactor = Random.Range(0.6f, 1.5f);
            s.widthFactor = Random.Range(0.6f, 1.6f);
            s.dragMod = Random.Range(0.7f, 1.4f);
            s.fallScale = Random.Range(0.4f, 1.4f);
            s.age = 0f;
            return s;
        }

        private void LateUpdate()
        {
            if (!active)
                return;

            float dt = Time.deltaTime;
            const float drag = 6f;
            float fall = areaHalfH * 0.18f;

            int safeCount = sparks == null ? 0 : Mathf.Min(particleCount, sparks.Length);
            for (int i = 0; i < safeCount; i++)
            {
                Spark s = sparks[i];
                if (s.age >= s.life)
                    continue;

                s.age += dt;

                if (s.grow <= 0f)
                {
                    s.speed *= Mathf.Exp(-drag * s.dragMod * dt);
                    s.pos += s.dir * s.speed * dt;
                    s.pos.y -= fall * s.fallScale * dt;
                }

                sparks[i] = s;
            }

            remainingTime -= dt;
            if (remainingTime <= 0f)
                active = false;

            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            int safeCount = sparks == null ? 0 : Mathf.Min(particleCount, sparks.Length);
            for (int i = 0; i < safeCount; i++)
            {
                Spark s = sparks[i];
                float t = s.life > 0f ? s.age / s.life : 1f;
                if (t >= 1f)
                    continue;

                float flicker = 0.35f + 0.65f * (0.5f + 0.5f * Mathf.Sin(s.flickerPhase + s.flickerFreq * s.age));
                Color col = s.color;
                col.a = AlphaAt(t) * flicker;

                if (s.grow > 0f)
                {
                    float scale = s.startScale * (1f + s.grow * t);
                    AddGlow(vh, s.pos, scale * glowAmount, col);
                    AddQuad(vh,
                        s.pos + new Vector2(-scale, -scale),
                        s.pos + new Vector2(scale, -scale),
                        s.pos + new Vector2(scale, scale),
                        s.pos + new Vector2(-scale, scale),
                        col);
                }
                else
                {
                    Vector2 fwd = s.dir;
                    Vector2 perp = new Vector2(-fwd.y, fwd.x);
                    float halfLen = areaHalfH * sparkLengthFraction * s.lengthFactor;
                    float halfWid = areaHalfH * sparkWidthFraction * s.widthFactor;

                    AddGlow(vh, s.pos, halfLen * glowAmount, col);
                    AddQuad(vh,
                        s.pos - fwd * halfLen - perp * halfWid,
                        s.pos + fwd * halfLen - perp * halfWid,
                        s.pos + fwd * halfLen + perp * halfWid,
                        s.pos - fwd * halfLen + perp * halfWid,
                        col);
                }
            }
        }

        private void AddQuad(VertexHelper vh, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Color color)
        {
            int idx = vh.currentVertCount;
            vh.AddVert(p0, color, new Vector2(0f, 0f));
            vh.AddVert(p1, color, new Vector2(1f, 0f));
            vh.AddVert(p2, color, new Vector2(1f, 1f));
            vh.AddVert(p3, color, new Vector2(0f, 1f));
            vh.AddTriangle(idx, idx + 1, idx + 2);
            vh.AddTriangle(idx, idx + 2, idx + 3);
        }

        /// <summary>
        /// Renders the soft radial halo beneath a spark. Drawn first so the
        /// bright core blends over its dimmer glow.
        /// </summary>
        private void AddGlow(VertexHelper vh, Vector2 pos, float size, Color color)
        {
            if (size <= 0.0001f)
                return;

            Color glow = color;
            glow.a *= glowAlpha;
            AddQuad(vh,
                pos + new Vector2(-size, -size),
                pos + new Vector2(size, -size),
                pos + new Vector2(size, size),
                pos + new Vector2(-size, size),
                glow);
        }

        private static float AlphaAt(float t)
        {
            float fadeIn = Mathf.Clamp01(t / 0.05f);
            float fadeOut = Mathf.Clamp01((1f - t) / 0.3f);
            return fadeIn * fadeOut;
        }

        private Color RandomColor(bool isFlash)
        {
            if (sparkColors != null && sparkColors.Length > 0)
                return sparkColors[Random.Range(0, sparkColors.Length)];

            if (isFlash)
                return Random.ColorHSV(0.30f, 0.60f, 0f, 0f, 0.75f, 1f);

            Color[] palette =
            {
                new Color(1f, 1f, 1f),
                new Color(1f, 0.88f, 0.30f),
                new Color(1f, 0.55f, 0.12f),
                new Color(0.42f, 0.80f, 1f)
            };
            Color c = palette[Random.Range(0, palette.Length)];
            c *= Random.Range(0.85f, 1.1f);
            return c;
        }

        private void EnsureRendererMaterial()
        {
            if (sharedMaterial == null)
            {
                Shader shader = Shader.Find("UI/Default");
                if (shader != null)
                {
                    Material mat = new Material(shader);
                    mat.mainTexture = GetSharedTexture();
                    sharedMaterial = mat;
                }
            }

            if (sharedMaterial != null)
                material = sharedMaterial;
        }

        private Texture2D GetSharedTexture()
        {
            if (sharedTexture != null)
                return sharedTexture;

            const int size = 16;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;

            Color[] pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float px = (x - (size - 1) * 0.5f) / (size * 0.5f);
                    float py = (y - (size - 1) * 0.5f) / (size * 0.5f);
                    float r = Mathf.Sqrt(px * px + py * py);
                    float a = Mathf.Clamp01(1f - r);
                    pixels[y * size + x] = new Color(1f, 1f, 1f, a * a);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            sharedTexture = tex;
            return tex;
        }
    }
}