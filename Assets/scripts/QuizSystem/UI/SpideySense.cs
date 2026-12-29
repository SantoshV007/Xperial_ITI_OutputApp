using UnityEngine;
using UnityEngine.UI;

namespace DesignPatterns.Quiz
{
    /// <summary>
    /// UI-only "Spider-Sense" warning effect drawn with OnPopulateMesh (no sprites needed).
    /// Renders a set of cartoonish electric lightning bolts on the LEFT and RIGHT sides,
    /// each one's sharp tip pointing at a central aim point (the head / body centre).
    /// Mirrored between sides, vibrating and flickering like live current.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class SpideySense : Graphic
    {
        [Header("Bolt Count & Sides")]
        [Tooltip("Electric bolts shown on the left edge.")]
        [SerializeField]
        private bool leftSide = true;

        [Tooltip("Electric bolts shown on the right edge.")]
        [SerializeField]
        private bool rightSide = true;

        [Tooltip("Number of bolts on EACH side (3 left + 3 right = 6).")]
        [SerializeField]
        private int boltsPerSide = 3;

        [Header("Placement")]
        [Tooltip("Stretch a RectTransform here (e.g. over the character or just the head). Leave null to use this object's own rect.")]
        [SerializeField]
        private RectTransform burstArea;

        [Tooltip("How far the bolt bases sit from the left/right screen edges (fraction of half width).")]
        [SerializeField]
        [Range(0f, 0.9f)]
        private float sideInsetFraction = 0.05f;

        [Tooltip("Gap between each bolt on a side (fraction of half height). Bolts are spaced evenly around the aim point.")]
        [SerializeField]
        [Range(0.05f, 0.9f)]
        private float boltSpacingFraction = 0.45f;

        [Tooltip("Horizontal position (fraction of the width, 0.5 = centre) all bolt tips aim at.")]
        [SerializeField]
        [Range(0f, 1f)]
        private float aimXFraction = 0.5f;

        [Tooltip("Vertical position (fraction of half height, 0 = centre, + = up) all bolt tips aim at. Put this on the head.")]
        [SerializeField]
        [Range(-1f, 1f)]
        private float aimYFraction = 0f;

        [Tooltip("How far each bolt's tip reaches toward the aim point (fraction of the distance to it).")]
        [SerializeField]
        [Range(0.2f, 1.05f)]
        private float tipReachFraction = 0.8f;

        [Header("Bolt Shape")]
        [Tooltip("Width of a bolt's base (fraction of half height).")]
        [SerializeField]
        [Range(0.01f, 0.2f)]
        private float baseWidthFraction = 0.045f;

        [Tooltip("How sharply the bolt narrows to its point. Higher = needle tip.")]
        [SerializeField]
        [Range(0.5f, 4f)]
        private float taperPower = 1.6f;

        [Tooltip("Number of zig-zag corners along each bolt.")]
        [SerializeField]
        [Range(2, 12)]
        private int zigzagSteps = 6;

        [Tooltip("Strength of the zig-zag kinks (fraction of the bolt length).")]
        [SerializeField]
        [Range(0f, 0.5f)]
        private float zigzagAmount = 0.12f;

        [Tooltip("Random per-vertex unevenness of the zig-zag (0 = smooth kinks, 1 = chaotic). Mirrored between sides.")]
        [SerializeField]
        [Range(0f, 1f)]
        private float zigzagChaos = 0.2f;

        [Header("Side Branch (fork)")]
        [Tooltip("Give each bolt a crooked side branch, like classic cartoon lightning.")]
        [SerializeField]
        private bool forkEnabled = true;

        [Tooltip("How long the fork is (fraction of the main bolt length).")]
        [SerializeField]
        [Range(0.1f, 1f)]
        private float forkLengthFraction = 0.45f;

        [Tooltip("Angle the fork breaks off at (degrees from the main bolt).")]
        [SerializeField]
        [Range(0f, 90f)]
        private float forkAngle = 22f;

        [Tooltip("Where the fork starts along the main bolt (0 = base, 1 = tip).")]
        [SerializeField]
        [Range(0f, 0.8f)]
        private float forkStartFraction = 0.35f;

        [Tooltip("Width of the fork relative to the main bolt.")]
        [SerializeField]
        [Range(0.2f, 1f)]
        private float forkWidthScale = 0.55f;

        [Header("Outer Glow")]
        [Tooltip("Second, larger bolt drawn behind the main one to act as an electric halo. 0 = off.")]
        [SerializeField]
        [Range(0f, 3f)]
        private float glowScale = 1.5f;

        [Tooltip("Opacity of the outer glow halo (fraction of the bolt alpha).")]
        [SerializeField]
        [Range(0f, 1f)]
        private float glowAlpha = 0.35f;

        [Header("Vibration")]
        [Tooltip("How fast the bolts shiver (cycles of the sine).")]
        [SerializeField]
        [Range(0.5f, 30f)]
        private float vibrationSpeed = 14f;

        [Tooltip("How far each bolt wiggles sideways (fraction of base width).")]
        [SerializeField]
        [Range(0f, 3f)]
        private float vibrationAmount = 0.7f;

        [Tooltip("Random phase offset between bolts so they don't all shiver in unison.")]
        [SerializeField]
        [Range(0f, 1f)]
        private float vibrationJitter = 0.4f;

        [Tooltip("Independent wobble of the sharp tip on top of the shiver (fraction of half height).")]
        [SerializeField]
        [Range(0f, 0.03f)]
        private float tipVibration = 0.004f;

        [Header("Flicker")]
        [Tooltip("How fast each bolt's brightness flickers (Hz).")]
        [SerializeField]
        [Range(0f, 30f)]
        private float flickerSpeed = 16f;

        [Tooltip("How strongly the brightness flickers (1 = near blackout peaks).")]
        [SerializeField]
        [Range(0f, 0.9f)]
        private float flickerAmount = 0.25f;

        [Header("Colours")]
        [Tooltip("Colour at the base (outer) end of each bolt.")]
        [SerializeField]
        private Color outerColor = new Color(0.1f, 0.5f, 1f);

        [Tooltip("Colour of the sharp tip (usually a hot white-blue).")]
        [SerializeField]
        private Color tipColor = new Color(0.85f, 0.95f, 1f);

        [Tooltip("Additive tint used by the outer glow halo.")]
        [SerializeField]
        private Color glowColor = new Color(0.2f, 0.6f, 1f);

        [Header("Lifecycle")]
        [Tooltip("Play automatically in Start. Turn OFF when triggered from code (e.g. QuizManager).")]
        [SerializeField]
        private bool playOnStart = false;

        [Tooltip("Keep vibrating forever until Stop() is called. If off, the effect auto-stops after Lifetime Seconds.")]
        [SerializeField]
        private bool sustainForever = true;

        [Tooltip("Total lifetime when Sustain Forever is off.")]
        [SerializeField]
        private float lifetimeSeconds = 2f;

        [Header("Appear / Disappear Animation")]
        [Tooltip("Delay after Play()/PlayForDuration() before the bolts start appearing (seconds).")]
        [SerializeField]
        private float showDelay = 0f;

        [Tooltip("Seconds for the bolts to zap in (power surge feel).")]
        [SerializeField]
        private float appearDuration = 0.22f;

        [Tooltip("Scale overshoot during the zap-in (1 = no overshoot). Creates the electric pop.")]
        [SerializeField]
        [Range(1f, 2.2f)]
        private float appearOvershoot = 1.35f;

        [Tooltip("Extra lightning crackle added while appearing (fraction).")]
        [SerializeField]
        [Range(0f, 2f)]
        private float appearChaos = 0.4f;

        [Tooltip("Seconds for the bolts to fizzle out (electric death jitter).")]
        [SerializeField]
        private float disappearDuration = 0.5f;

        [Tooltip("How fast the brightness blinks while dying (Hz).")]
        [SerializeField]
        [Range(0f, 60f)]
        private float disappearFlickerSpeed = 28f;

        [Tooltip("How much the dying bolts bend and jitter (fraction).")]
        [SerializeField]
        [Range(0f, 2f)]
        private float disappearChaos = 0.7f;

        [Tooltip("Bolts die one after another instead of all at once (fraction of disappear duration).")]
        [SerializeField]
        [Range(0f, 0.8f)]
        private float disappearStagger = 0.2f;

        private enum SensePhase
        {
            Idle,
            Appearing,
            Active,
            Fizzling
        }

        private struct Bolt
        {
            public int side;
            public float seed;
            public float yOffset;
        }

        private Bolt[] bolts;
        private int boltCount;
        private RectTransform currentArea;
        private bool active;
        private float playTime;
        private SensePhase phase = SensePhase.Idle;
        private float phaseTime;
        private Coroutine autoStopRoutine;
        private Coroutine showRoutine;

        private static Texture2D sharedTexture;
        private static Material sharedMaterial;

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
            if (playOnStart)
                Play();
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (currentArea != null)
            {
                RebuildBolts();
                SetVerticesDirty();
            }
        }
#endif

        public void Play()
        {
            RectTransform area = burstArea != null ? burstArea : rectTransform;
            currentArea = area;
            if (area == null)
                return;

            RebuildBolts();

            active = true;
            playTime = 0f;
            phase = SensePhase.Idle;
            phaseTime = 0f;

            if (autoStopRoutine != null)
            {
                StopCoroutine(autoStopRoutine);
                autoStopRoutine = null;
            }
            if (showRoutine != null)
            {
                StopCoroutine(showRoutine);
                showRoutine = null;
            }

            if (showDelay > 0f)
                showRoutine = StartCoroutine(ShowAfterDelay());
            else
                BeginAppear();

            SetVerticesDirty();
        }

        private System.Collections.IEnumerator ShowAfterDelay()
        {
            yield return new WaitForSeconds(showDelay);
            if (active)
            {
                BeginAppear();
                SetVerticesDirty();
            }
            showRoutine = null;
        }

        private void BeginAppear()
        {
            phase = SensePhase.Appearing;
            phaseTime = 0f;
        }

        /// <summary>
        /// Plays the effect for a fixed total duration, then automatically fizzles it out.
        /// Useful for one-shot triggers (e.g. wrong-answer feedback).
        /// </summary>
        public void PlayForDuration(float durationSeconds)
        {
            Play();
            autoStopRoutine = StartCoroutine(AutoStopAfter(Mathf.Max(0f, durationSeconds)));
        }

        private System.Collections.IEnumerator AutoStopAfter(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            if (active)
                Stop();
            autoStopRoutine = null;
        }

        public void Stop()
        {
            if (!active)
                return;

            if (phase == SensePhase.Idle)
            {
                active = false;
                SetVerticesDirty();
                return;
            }

            FizzleOut();
        }

        private void FizzleOut()
        {
            if (phase == SensePhase.Fizzling)
                return;
            phase = SensePhase.Fizzling;
            phaseTime = 0f;
            SetVerticesDirty();
        }

        private void RebuildBolts()
        {
            int count = Mathf.Max(0, boltsPerSide) * 2;
            if (bolts == null || bolts.Length < count)
                bolts = new Bolt[count];
            boltCount = 0;

            int sideCount = Mathf.Max(1, boltsPerSide);
            if (leftSide)
                AddSideBolts(-1, sideCount, ref boltCount);
            if (rightSide)
                AddSideBolts(1, sideCount, ref boltCount);
        }

        private void AddSideBolts(int side, int count, ref int index)
        {
            for (int i = 0; i < count; i++)
            {
                Bolt b = new Bolt();
                b.side = side;
                b.seed = i * 12.9898f;
                float t = count == 1 ? 0.5f : i / (float)(count - 1);
                b.yOffset = Mathf.Lerp(-boltSpacingFraction, boltSpacingFraction, t);
                bolts[index++] = b;
            }
        }

        private void LateUpdate()
        {
            if (!active)
                return;

            float dt = Time.deltaTime;
            playTime += dt;
            phaseTime += dt;

            switch (phase)
            {
                case SensePhase.Appearing:
                    if (phaseTime >= appearDuration)
                    {
                        phase = SensePhase.Active;
                        phaseTime = 0f;
                    }
                    break;

                case SensePhase.Active:
                    if (!sustainForever && playTime >= lifetimeSeconds)
                        FizzleOut();
                    break;

                case SensePhase.Fizzling:
                    if (phaseTime >= disappearDuration * (1f + disappearStagger))
                        active = false;
                    break;
            }

            if (active)
                SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (!active || bolts == null || boltCount == 0)
                return;

            Rect rect = currentArea.rect;
            float halfW = Mathf.Max(1f, rect.width * 0.5f);
            float halfH = Mathf.Max(1f, rect.height * 0.5f);

            Vector2 aim = new Vector2(
                (aimXFraction * 2f - 1f) * halfW,
                aimYFraction * halfH);

            float time = Time.time;
            float flicker = 1f - flickerAmount * (0.5f + 0.5f * Mathf.Sin(time * flickerSpeed));

            for (int i = 0; i < boltCount; i++)
            {
                Bolt b = bolts[i];
                float boltTime = BoltPhaseTime(b);
                float bAlpha = FxAlpha(boltTime);
                if (bAlpha <= 0f)
                    continue;

                float boltFlicker = 1f - flickerAmount * (0.5f + 0.5f * Mathf.Sin(time * flickerSpeed + b.seed * 9f));
                float masterA = bAlpha * Mathf.Lerp(flicker, boltFlicker, 0.5f);
                float bScale = FxScale(boltTime);
                float bChaos = FxChaos(boltTime);
                DrawBolt(vh, b, aim, halfW, halfH, masterA, time, bScale, bChaos);
            }
        }

        /// <summary>
        /// Phase time used for a single bolt. During the fizzle each bolt starts
        /// dying slightly later than the previous one (organic electric death).
        /// </summary>
        private float BoltPhaseTime(Bolt b)
        {
            if (phase != SensePhase.Fizzling)
                return phaseTime;

            float stagger = disappearDuration * disappearStagger * (b.seed % 1f);
            return Mathf.Max(0f, phaseTime - stagger);
        }

        private float FxAlpha(float timeInPhase)
        {
            switch (phase)
            {
                case SensePhase.Idle:
                    return 0f;

                case SensePhase.Appearing:
                {
                    float t = Mathf.Clamp01(timeInPhase / Mathf.Max(0.001f, appearDuration));
                    float ease = 1f - Mathf.Pow(1f - t, 3f);
                    return ease;
                }

                case SensePhase.Active:
                    return 1f;

                case SensePhase.Fizzling:
                default:
                {
                    float t = Mathf.Clamp01(timeInPhase / Mathf.Max(0.001f, disappearDuration));
                    float flick = 0.5f + 0.5f * Mathf.Sin(timeInPhase * disappearFlickerSpeed);
                    return Mathf.Clamp01((1f - t) * Mathf.Lerp(0.25f, 1f, flick));
                }
            }
        }

        /// <summary>
        /// Scale applied to the whole effect: springs past 1 while appearing
        /// (electric pop) and shrinks quickly while fizzling out.
        /// </summary>
        private float FxScale(float timeInPhase)
        {
            switch (phase)
            {
                case SensePhase.Appearing:
                {
                    float t = Mathf.Clamp01(timeInPhase / Mathf.Max(0.001f, appearDuration));
                    float ease = 1f - Mathf.Pow(1f - t, 3f);
                    float pop = 1f + (appearOvershoot - 1f) * Mathf.Sin(t * Mathf.PI * 0.5f);
                    return Mathf.Max(0.05f, ease * 0.5f + pop * 0.5f);
                }

                case SensePhase.Fizzling:
                {
                    float t = Mathf.Clamp01(timeInPhase / Mathf.Max(0.001f, disappearDuration));
                    return Mathf.Max(0.02f, 1f - t * t);
                }

                default:
                    return 1f;
            }
        }

        /// <summary>
        /// Extra lightning chaos: crackle fades in while appearing, and the dying
        /// bolts calm down as they shrink (fraction, 0 when steady).
        /// </summary>
        private float FxChaos(float timeInPhase)
        {
            if (phase == SensePhase.Appearing)
            {
                float t = Mathf.Clamp01(timeInPhase / Mathf.Max(0.001f, appearDuration));
                return appearChaos * (1f - t);
            }
            if (phase == SensePhase.Fizzling)
            {
                float t = Mathf.Clamp01(timeInPhase / Mathf.Max(0.001f, disappearDuration));
                return disappearChaos * (1f - t);
            }
            return 0f;
        }

        private void DrawBolt(VertexHelper vh, Bolt b, Vector2 aim, float halfW, float halfH, float alpha, float time, float scale, float chaos)
        {
            Vector2 anchor = new Vector2(
                b.side * halfW * (1f - sideInsetFraction),
                b.yOffset * halfH);

            Vector2 toAim = aim - anchor;
            float fullDist = toAim.magnitude;
            float reachDist = fullDist * tipReachFraction * scale;
            if (reachDist < 1f)
                return;

            Vector2 dir = toAim.normalized;
            Vector2 perp = new Vector2(-dir.y, dir.x);

            float baseWidth = halfH * baseWidthFraction * scale;
            float jitterPhase = b.seed * vibrationJitter;
            float vib = Mathf.Sin(time * vibrationSpeed + jitterPhase) * vibrationAmount * baseWidth;
            float tipVib = Mathf.Sin(time * vibrationSpeed * 1.7f + jitterPhase * 3f) * tipVibration * halfH * scale;

            Color glow = glowColor;
            glow.a = alpha * glowAlpha;
            float chaosVib = chaos * Mathf.Sin(time * (vibrationSpeed * 2.3f) + b.seed * 5f) * baseWidth;

            if (glowScale > 0.01f)
                EmitBoltPolyline(vh, anchor, dir, perp, reachDist, baseWidth * glowScale, vib + chaosVib, tipVib, glow, true, alpha, b.side, chaos);
            EmitBoltPolyline(vh, anchor, dir, perp, reachDist, baseWidth, vib + chaosVib, tipVib, Color.white, false, alpha, b.side, chaos);

            if (forkEnabled)
            {
                float forkStart = forkStartFraction;
                Vector2 forkBase = anchor + dir * (reachDist * forkStart) + perp * (vib * b.side * (1f - forkStart * 0.5f));
                Vector2 forkDir = Rotate(dir, forkAngle * b.side);
                Vector2 forkPerp = new Vector2(-forkDir.y, forkDir.x);
                float forkReach = reachDist * forkLengthFraction;
                float forkW = baseWidth * forkWidthScale * scale;

                if (glowScale > 0.01f)
                    EmitBoltPolyline(vh, forkBase, forkDir, forkPerp, forkReach, forkW * glowScale, vib * 0.6f, tipVib * 0.5f, glow, true, alpha, b.side, chaos);
                EmitBoltPolyline(vh, forkBase, forkDir, forkPerp, forkReach, forkW, vib * 0.6f, tipVib * 0.5f, Color.white, false, alpha, b.side, chaos);
            }
        }

        private void EmitBoltPolyline(VertexHelper vh, Vector2 basePos, Vector2 dir, Vector2 perp,
            float length, float baseWidth, float vib, float tipVib, Color glowColor, bool isGlow, float boltAlpha, float side, float chaos)
        {
            int corners = zigzagSteps;
            int points = corners + 2;
            int baseV = vh.currentVertCount;

            for (int i = 0; i < points; i++)
            {
                float s = i / (float)(points - 1);

                Vector2 along = basePos + dir * (length * s);

                float kink = 0f;
                if (i > 0 && i < points - 1)
                {
                    float sign = (i % 2 == 0) ? 1f : -1f;
                    float chaosJitter = (Mathf.Sin(i * 7.13f + 3.7f) * 0.5f + 0.5f) * zigzagChaos;
                    float animJitter = (Mathf.Sin(i * 3.11f + 1.9f) * 0.5f + 0.5f) * chaos * 2f;
                    kink = sign * length * zigzagAmount * (1f - s) * (1f + chaosJitter + animJitter);
                }
                kink *= side;

                float width = baseWidth * Mathf.Pow(1f - s + 0.02f, taperPower);
                float kinkWobble = (Mathf.Sin(i * 4.31f) * 0.5f + 0.5f) * zigzagChaos * 0.5f;
                width *= 1f - kinkWobble * 0.5f;

                if (i == points - 1)
                    width = 0f;

                Color col;
                if (isGlow)
                {
                    col = glowColor;
                }
                else
                {
                    col = Color.Lerp(outerColor, tipColor, Mathf.Pow(s, 0.5f));
                    float tipGlow = Mathf.Lerp(0.35f, 1f, Mathf.Pow(s, 0.5f));
                    col = new Color(col.r * tipGlow, col.g * tipGlow, col.b * tipGlow);
                }
                col.a = isGlow ? glowColor.a : boltAlpha;

                Vector2 center = along + perp * (kink + vib * side * (1f - s * 0.5f));
                if (i == points - 1)
                    center += perp * tipVib * side;

                Vector2 left = center - perp * width;
                Vector2 right = center + perp * width;

                vh.AddVert(left, col, new Vector2(0.5f, 0.5f));
                vh.AddVert(right, col, new Vector2(0.5f, 0.5f));
            }

            for (int k = 0; k < points - 1; k++)
            {
                int i0 = baseV + k * 2;
                int i1 = baseV + k * 2 + 1;
                int i2 = baseV + k * 2 + 2;
                int i3 = baseV + k * 2 + 3;
                vh.AddTriangle(i0, i2, i1);
                vh.AddTriangle(i1, i2, i3);
            }
        }

        private static Vector2 Rotate(Vector2 v, float degrees)
        {
            float rad = degrees * Mathf.Deg2Rad;
            float c = Mathf.Cos(rad);
            float s = Mathf.Sin(rad);
            return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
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
                    pixels[y * size + x] = Color.white;
            }

            tex.SetPixels(pixels);
            tex.Apply(false, true);
            sharedTexture = tex;
            return tex;
        }
    }
}