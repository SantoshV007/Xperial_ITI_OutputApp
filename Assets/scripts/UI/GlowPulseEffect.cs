using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GlowPulseEffect : MonoBehaviour
{
    [SerializeField]
    private Image glowImage;

    [SerializeField]
    private float pulseSpeed = 3f;

    [SerializeField]
    private float pulseMinScale = 1.02f;

    [SerializeField]
    private float pulseMaxScale = 1.08f;

    [SerializeField]
    private float pulseMinAlpha = 0.35f;

    [SerializeField]
    private float pulseMaxAlpha = 1f;

    [SerializeField]
    private float phaseOffset = 0f;

    private Coroutine pulseRoutine;
    private Color glowColor = Color.white;
    private bool visible;

    public bool IsVisible => visible;

    private void Awake()
    {
        if (glowImage == null)
            glowImage = GetComponent<Image>();
    }

    public void Show(Color color)
    {
        glowColor = color;
        Show();
    }

    public void Show()
    {
        if (glowImage == null)
            return;

        visible = true;
        glowImage.gameObject.SetActive(true);
        glowImage.color = new Color(glowColor.r, glowColor.g, glowColor.b, pulseMaxAlpha);
        StartPulse();
    }

    public void Hide()
    {
        visible = false;
        StopPulse();

        if (glowImage != null)
            glowImage.gameObject.SetActive(false);
    }

    public void SetGlowColor(Color color)
    {
        glowColor = color;

        if (visible && glowImage != null)
        {
            Color c = glowImage.color;
            glowImage.color = new Color(color.r, color.g, color.b, c.a);
        }
    }

    private void StartPulse()
    {
        StopPulse();

        if (glowImage != null)
            pulseRoutine = StartCoroutine(PulseRoutine());
    }

    private void StopPulse()
    {
        if (pulseRoutine != null)
        {
            StopCoroutine(pulseRoutine);
            pulseRoutine = null;
        }

        if (glowImage != null)
        {
            glowImage.transform.localScale = Vector3.one;
            Color c = glowImage.color;
            c.a = pulseMaxAlpha;
            glowImage.color = c;
        }
    }

    private IEnumerator PulseRoutine()
    {
        while (true)
        {
            float t = (Mathf.Sin(Time.time * pulseSpeed + phaseOffset) + 1f) * 0.5f;
            float scale = Mathf.Lerp(pulseMinScale, pulseMaxScale, t);
            float alpha = Mathf.Lerp(pulseMinAlpha, pulseMaxAlpha, t);

            glowImage.transform.localScale = new Vector3(scale, scale, 1f);

            Color c = glowImage.color;
            c.a = alpha;
            glowImage.color = c;

            yield return null;
        }
    }
}
