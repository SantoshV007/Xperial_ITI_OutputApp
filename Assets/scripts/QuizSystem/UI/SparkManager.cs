using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DesignPatterns.Quiz
{
    /// <summary>
    /// Watches a set of SparkBurst effects. Whenever any of them plays a burst,
    /// this manager flickers the alpha of the assigned bloom images (a glow
    /// sprite, radial gradient, etc.) for the duration of the spark burst.
    /// Overlapping bursts from multiple sparks extend the flicker sum.
    /// </summary>
    public class SparkManager : MonoBehaviour
    {
        [Header("Sparks")]
        [Tooltip("All spark effects this manager listens to. Any of them calling Play() flicks the images.")]
        [SerializeField]
        private SparkBurst[] sparks = new SparkBurst[0];

        [Header("Bloom Images")]
        [Tooltip("Images whose alpha gets flickered. Any Graphic works (Image, RawImage, ...).")]
        [SerializeField]
        private Graphic[] flickerImages = new Graphic[0];

        [Tooltip("Alpha the images rest at while no spark is firing.")]
        [SerializeField]
        [Range(0f, 1f)]
        private float idleAlpha = 1f;

        [Tooltip("Lowest alpha reached during the flicker (0 = image fully dark).")]
        [SerializeField]
        [Range(0f, 1f)]
        private float flickerMinAlpha = 0.08f;

        [Tooltip("Highest alpha reached during the flicker.")]
        [SerializeField]
        [Range(0f, 1f)]
        private float flickerMaxAlpha = 1f;

        [Tooltip("Min time between alpha steps of the random flicker.")]
        [SerializeField]
        private float intervalMinSeconds = 0.03f;

        [Tooltip("Max time between alpha steps of the random flicker.")]
        [SerializeField]
        private float intervalMaxSeconds = 0.12f;

        [Tooltip("Seconds of flicker this manager applies per spark trigger. Overlapping triggers extend it.")]
        [SerializeField]
        private float flickerDurationSeconds = 1f;

        [Tooltip("Seconds to fade back to idle after the last spark stops.")]
        [SerializeField]
        private float fadeSeconds = 0.3f;

        private float[] flickerEndTimes;
        private Coroutine[] flickerRoutines;

        private void Reset()
        {
            sparks = GetComponentsInChildren<SparkBurst>(true);
        }

        private void OnEnable()
        {
            BindSparks(true);
            flickerEndTimes = new float[flickerImages.Length];
            flickerRoutines = new Coroutine[flickerImages.Length];
        }

        private void OnDisable()
        {
            BindSparks(false);

            if (flickerRoutines != null)
            {
                foreach (Coroutine c in flickerRoutines)
                    if (c != null) StopCoroutine(c);
                flickerRoutines = null;
                flickerEndTimes = null;
            }

            RestoreIdle();
        }

        private void BindSparks(bool subscribe)
        {
            if (sparks == null)
                return;

            foreach (SparkBurst spark in sparks)
            {
                if (spark == null)
                    continue;

                if (subscribe)
                    spark.OnPlayed += OnSparkPlayed;
                else
                    spark.OnPlayed -= OnSparkPlayed;
            }
        }

        /// <summary>
        /// Convenience: plays every registered spark (each one flicks the images).
        /// </summary>
        public void PlayAll()
        {
            if (sparks == null)
                return;

            foreach (SparkBurst spark in sparks)
                if (spark != null) spark.Play();
        }

        private void OnSparkPlayed()
        {
            if (flickerImages == null || flickerImages.Length == 0)
                return;

            if (flickerEndTimes == null || flickerRoutines == null)
            {
                flickerEndTimes = new float[flickerImages.Length];
                flickerRoutines = new Coroutine[flickerImages.Length];
            }

            float end = Time.time + Mathf.Max(0f, flickerDurationSeconds);

            for (int i = 0; i < flickerImages.Length; i++)
            {
                if (flickerImages[i] == null)
                    continue;

                bool running = flickerRoutines[i] != null;
                flickerEndTimes[i] = Mathf.Max(flickerEndTimes[i], end);

                if (!running)
                    flickerRoutines[i] = StartCoroutine(FlickerLoop(i));
            }
        }

        private IEnumerator FlickerLoop(int index)
        {
            Graphic img = flickerImages[index];
            if (img == null)
            {
                flickerRoutines[index] = null;
                yield break;
            }

            Color baseColor = img.color;

            while (Time.time < flickerEndTimes[index])
            {
                float a = Random.Range(flickerMinAlpha, flickerMaxAlpha);
                if (img == null)
                    yield break;

                Color c = baseColor;
                c.a = a;
                img.color = c;

                yield return new WaitForSeconds(Random.Range(intervalMinSeconds, intervalMaxSeconds));
            }

            if (img == null)
            {
                flickerRoutines[index] = null;
                yield break;
            }

            float elapsed = 0f;
            while (elapsed < fadeSeconds)
            {
                elapsed += Time.deltaTime;
                float a = Mathf.Lerp(img.color.a, idleAlpha, elapsed / Mathf.Max(0.01f, fadeSeconds));
                Color c = baseColor;
                c.a = a;
                img.color = c;
                yield return null;
            }

            Color final = baseColor;
            final.a = idleAlpha;
            img.color = final;

            flickerRoutines[index] = null;
        }

        private void RestoreIdle()
        {
            if (flickerImages == null)
                return;

            foreach (Graphic img in flickerImages)
            {
                if (img == null)
                    continue;

                Color c = img.color;
                c.a = idleAlpha;
                img.color = c;
            }
        }
    }
}