using UnityEngine;
using UnityEngine.UI;

namespace DesignPatterns.Quiz
{
    [RequireComponent(typeof(RectTransform))]
    public class ConfettiBurst : Graphic
    {
        [Header("Burst")]
        [Tooltip("Confetti pieces emitted from EACH corner (bottom-left and bottom-right).")]
        [SerializeField]
        private int particlesPerSide = 150;

        [Tooltip("Total life of the effect: pop to fully gone. Everything is tuned for this value.")]
        [SerializeField]
        private float lifetimeSeconds = 3f;

        [Tooltip("How strongly the pieces burst upward and inward.")]
        [SerializeField]
        [Range(0.2f, 5f)]
        private float burstForce = 1f;

        [Tooltip("Gravity on the pieces. Lower = floats more like paper before falling.")]
        [SerializeField]
        [Range(0f, 5f)]
        private float gravityModifier = 1f;

        [Header("Placement (relative to the full-screen area)")]
        [Tooltip("Stretch the object's RectTransform across the screen. This defines the burst area.")]
        [SerializeField]
        private RectTransform burstArea;

        [Tooltip("How far the emitters sit from the left/right screen edges (fraction of half width).")]
        [SerializeField]
        [Range(0f, 0.3f)]
        private float sideMarginFraction = 0.06f;

        [Tooltip("Vertical position of the emitters (fraction of half height above center). Negative = below center.")]
        [SerializeField]
        [Range(-1f, 1f)]
        private float emitterHeightFraction = -0.9f;

        [Tooltip("Minor randomness added to the emitter height so both sides look natural.")]
        [SerializeField]
        [Range(0f, 0.5f)]
        private float emitterHeightJitter = 0.06f;

        [Tooltip("Size of a confetti strip relative to half of the area height.")]
        [SerializeField]
        [Range(0.01f, 0.12f)]
        private float pieceSizeFraction = 0.04f;

        [Header("Paper Behaviour")]
        [Tooltip("How fast the pieces sway left/right while falling.")]
        [SerializeField]
        [Range(1f, 8f)]
        private float flutterSpeed = 3.5f;

        [Tooltip("How wide the side-to-side sway is (fraction of half height).")]
        [SerializeField]
        [Range(0.05f, 1f)]
        private float flutterAmount = 0.5f;

        [Tooltip("How hard the pieces rock back and forth (degrees).")]
        [SerializeField]
        [Range(5f, 90f)]
        private float flapAmount = 40f;

        [Tooltip("Colors sampled for the confetti pieces. Leave empty for the bright default palette.")]
        [SerializeField]
        private Color[] confettiColors = new Color[0];

        [Tooltip("Play automatically in Start.")]
        [SerializeField]
        private bool playOnStart = true;

        private struct Particle
        {
            public Vector2 pos;
            public Vector2 vel;
            public float flutterPhase;
            public float flutterFreq;
            public float flutterAmp;
            public float bobPhase;
            public float bobFreq;
            public float bobAmp;
            public float flapPhase;
            public float flapFreq;
            public float flapDegrees;
            public float tumblePhase;
            public float tumbleFreq;
            public float baseRotation;
            public float spin;
            public float dragMod;
            public float gravityMod;
            public float fallScale;
            public float halfWidth;
            public float halfHeight;
            public Color color;
            public float age;
        }

        private Particle[] particles;
        private int particleCount;
        private RectTransform currentArea;
        private bool active;
        private float remainingTime;

        private static Texture2D sharedTexture;
        private static Material sharedMaterial;

        protected override void Awake()
        {
            base.Awake();
            raycastTarget = false;
            EnsureRendererMaterial();
        }

        private void Start()
        {
            if (playOnStart)
                Play();
        }

        public void Play()
        {
            RectTransform area = burstArea != null ? burstArea : rectTransform;
            currentArea = area;
            if (area == null)
                return;

            Rect rect = area.rect;
            float halfW = Mathf.Max(1f, rect.width * 0.5f);
            float halfH = Mathf.Max(1f, rect.height * 0.5f);

            int count = Mathf.Max(0, particlesPerSide) * 2;
            if (particles == null || particles.Length < count)
                particles = new Particle[count];
            particleCount = count;

            SpawnCorner(0, particlesPerSide, -1, rect, halfW, halfH);
            SpawnCorner(particlesPerSide, particlesPerSide, 1, rect, halfW, halfH);

            remainingTime = lifetimeSeconds;
            active = true;

            SetVerticesDirty();
        }

        private void SpawnCorner(int startIndex, int count, int sideSign, Rect rect, float halfW, float halfH)
        {
            float margin = halfW * sideMarginFraction;
            float emitterX = (halfW - margin) * sideSign;
            float emitterY = halfH * (emitterHeightFraction + Random.Range(-emitterHeightJitter, emitterHeightJitter));

            for (int i = 0; i < count; i++)
            {
                Particle p = new Particle();

                p.pos = new Vector2(emitterX + (sideSign * Random.Range(-8f, 8f)), emitterY + Random.Range(-14f, 14f));
                float crossTime = Random.Range(1.4f, 3.6f);
                p.vel = new Vector2(-p.pos.x / crossTime, 0f);
                p.vel.x *= Random.Range(0.25f, 1.5f) * burstForce;
                p.vel.y = halfH * Random.Range(0.9f, 2.7f) * burstForce;

                p.flutterPhase = Random.Range(0f, Mathf.PI * 2f);
                p.flutterFreq = flutterSpeed * Random.Range(0.5f, 1.9f);
                p.flutterAmp = halfH * flutterAmount * Random.Range(0.35f, 1.8f);

                p.bobPhase = Random.Range(0f, Mathf.PI * 2f);
                p.bobFreq = Random.Range(0.9f, 3.6f);
                p.bobAmp = halfH * 0.12f * Random.Range(0.4f, 1.8f);

                p.flapPhase = Random.Range(0f, Mathf.PI * 2f);
                p.flapFreq = Random.Range(1.2f, 5.2f);
                p.flapDegrees = flapAmount * Random.Range(0.4f, 1.7f);

                p.tumblePhase = Random.Range(0f, Mathf.PI * 2f);
                p.tumbleFreq = Random.Range(1.2f, 4.8f);

                p.baseRotation = Random.Range(0f, 360f);
                p.spin = Random.Range(-170f, 170f);

                p.dragMod = Random.Range(0.55f, 1.6f);
                p.gravityMod = Random.Range(0.65f, 1.55f);
                p.fallScale = Random.Range(0.55f, 1.55f);

                float baseSize = halfH * pieceSizeFraction * Random.Range(0.5f, 1.8f);
                p.halfWidth = baseSize;
                p.halfHeight = baseSize * 0.28f;

                p.color = RandomColor();
                p.age = 0f;

                particles[startIndex + i] = p;
            }
        }

        private void LateUpdate()
        {
            if (!active)
                return;

            float dt = Time.deltaTime;
            float halfH = Mathf.Max(1f, currentArea.rect.height * 0.5f);
            float gravity = halfH * 0.8f * gravityModifier;
            float maxFallSpeed = halfH * 0.7f;
            const float horizontalDrag = 0.5f;

            for (int i = 0; i < particleCount; i++)
            {
                Particle p = particles[i];
                if (p.age >= lifetimeSeconds)
                    continue;

                p.flutterPhase += p.flutterFreq * dt;
                p.bobPhase += p.bobFreq * dt;
                p.flapPhase += p.flapFreq * dt;
                p.tumblePhase += p.tumbleFreq * dt;
                p.baseRotation += p.spin * dt;

                float drag = horizontalDrag * p.dragMod;
                p.vel.x *= Mathf.Exp(-drag * dt);
                p.vel.y -= gravity * p.gravityMod * dt;
                p.vel.y = Mathf.Max(p.vel.y, -maxFallSpeed * p.fallScale);
                p.pos.x += (p.vel.x + Mathf.Sin(p.flutterPhase) * p.flutterAmp) * dt;
                p.pos.y += (p.vel.y + Mathf.Sin(p.bobPhase) * p.bobAmp) * dt;
                p.age += dt;

                particles[i] = p;
            }

            remainingTime -= dt;
            if (remainingTime <= 0f)
                active = false;

            SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();

            for (int i = 0; i < particleCount; i++)
            {
                Particle p = particles[i];
                float lifeFrac = lifetimeSeconds > 0f ? p.age / lifetimeSeconds : 1f;
                if (lifeFrac >= 1f)
                    continue;

                float alpha = AlphaAt(lifeFrac);
                Color col = p.color;
                col.a = alpha;

                float tumble = Mathf.Cos(p.tumblePhase);
                float effHalfW = p.halfWidth * (0.3f + 0.7f * Mathf.Abs(tumble));
                float sideLight = 0.72f + 0.28f * tumble;
                col.r *= sideLight;
                col.g *= sideLight;
                col.b *= sideLight;

                float rot = p.baseRotation + Mathf.Sin(p.flapPhase) * p.flapDegrees;
                float cosA = Mathf.Cos(rot * Mathf.Deg2Rad);
                float sinA = Mathf.Sin(rot * Mathf.Deg2Rad);

                AddQuad(vh, p.pos, cosA, sinA, effHalfW, p.halfHeight, col);
            }
        }

        private void AddQuad(VertexHelper vh, Vector2 center, float cosA, float sinA, float halfW, float halfH, Color color)
        {
            int startIndex = vh.currentVertCount;

            Vector2 o0 = Rotate(new Vector2(-halfW, -halfH), cosA, sinA);
            Vector2 o1 = Rotate(new Vector2(halfW, -halfH), cosA, sinA);
            Vector2 o2 = Rotate(new Vector2(halfW, halfH), cosA, sinA);
            Vector2 o3 = Rotate(new Vector2(-halfW, halfH), cosA, sinA);

            vh.AddVert(new Vector3(center.x + o0.x, center.y + o0.y, 0f), color, new Vector2(0f, 0f));
            vh.AddVert(new Vector3(center.x + o1.x, center.y + o1.y, 0f), color, new Vector2(1f, 0f));
            vh.AddVert(new Vector3(center.x + o2.x, center.y + o2.y, 0f), color, new Vector2(1f, 1f));
            vh.AddVert(new Vector3(center.x + o3.x, center.y + o3.y, 0f), color, new Vector2(0f, 1f));

            vh.AddTriangle(startIndex, startIndex + 1, startIndex + 2);
            vh.AddTriangle(startIndex, startIndex + 2, startIndex + 3);
        }

        private static Vector2 Rotate(Vector2 p, float cosA, float sinA)
        {
            return new Vector2(p.x * cosA - p.y * sinA, p.x * sinA + p.y * cosA);
        }

        private static float AlphaAt(float lifeFrac)
        {
            float fadeIn = Mathf.Clamp01(lifeFrac / 0.08f);
            float fadeOut = Mathf.Clamp01((1f - lifeFrac) / 0.22f);
            return fadeIn * fadeOut;
        }

        private Color RandomColor()
        {
            Color[] palette = confettiColors != null && confettiColors.Length > 0
                ? confettiColors
                : new Color[]
                {
                    new Color(1f, 0.16f, 0.32f),
                    new Color(1f, 0.40f, 0.05f),
                    new Color(1f, 0.80f, 0.05f),
                    new Color(0.18f, 0.95f, 0.38f),
                    new Color(0.05f, 0.85f, 1f),
                    new Color(0.30f, 0.45f, 1f),
                    new Color(0.92f, 0.28f, 1f),
                    new Color(1f, 0.55f, 0.85f),
                    new Color(0.55f, 1f, 0.92f),
                    new Color(1f, 1f, 1f)
                };
            Color c = palette[Random.Range(0, palette.Length)];
            c *= Random.Range(0.9f, 1.1f);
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
                    float dx = Mathf.Abs(x - (size - 1) * 0.5f) / (size * 0.5f);
                    float dy = Mathf.Abs(y - (size - 1) * 0.5f) / (size * 0.5f);
                    float edge = Mathf.Max(dx, dy);
                    float a = Mathf.Clamp01((1f - edge) * 4f);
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