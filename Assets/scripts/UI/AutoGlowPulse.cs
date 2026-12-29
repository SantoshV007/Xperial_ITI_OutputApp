using UnityEngine;
using UnityEngine.UI;

public class AutoGlowPulse : MonoBehaviour
{
    [SerializeField]
    private GlowPulseEffect glowPulse;

    [SerializeField]
    private Color glowColor = new Color(0.49411765f, 0.14901961f, 0.8509804f, 1f);

    [SerializeField]
    private float pollInterval = 1f;

    private Selectable selectable;
    private bool wasInteractable;
    private float pollTimer;

    private void Awake()
    {
        selectable = GetComponent<Selectable>();
    }

    private void OnEnable()
    {
        if (glowPulse == null)
            glowPulse = GetComponentInChildren<GlowPulseEffect>();

        if (selectable == null)
        {
            if (glowPulse != null)
                glowPulse.Show(glowColor);
        }
        else
        {
            wasInteractable = selectable.interactable;
            pollTimer = 0f;
            SetPulseVisible(wasInteractable);
        }
    }

    private void OnDisable()
    {
        if (glowPulse != null)
            glowPulse.Hide();
    }

    private void Update()
    {
        if (selectable == null)
            return;

        pollTimer += Time.deltaTime;
        if (pollTimer < pollInterval)
            return;

        pollTimer = 0f;

        bool interactable = selectable.interactable;
        if (interactable != wasInteractable)
        {
            wasInteractable = interactable;
            SetPulseVisible(interactable);
        }
    }

    private void SetPulseVisible(bool visible)
    {
        if (glowPulse == null)
            return;

        if (visible)
            glowPulse.Show(glowColor);
        else
            glowPulse.Hide();
    }
}
