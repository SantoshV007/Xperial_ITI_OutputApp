using UnityEngine;
using TMPro;

public class TMPWaveEffect : MonoBehaviour
{
    public TMP_Text textMesh;

    [Header("Wave Settings")]
    public float amplitude = 10f;
    public float frequency = 1f;
    public float waveSpeed = 5f; // how fast wave travels

    [Header("Reveal Settings")]
    public float revealSpeed = 20f;

    private TMP_TextInfo textInfo;
    private Vector3[][] originalVertices;

    private float visibleCount = 0f;

    private bool waveTriggered = false;
    private float waveTime = 0f;

    public float wavelength = 0.05f; // distance between wave peaks

    void Start()
    {
        textMesh.ForceMeshUpdate();
        textInfo = textMesh.textInfo;

        // Cache original vertices
        originalVertices = new Vector3[textInfo.meshInfo.Length][];
        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            originalVertices[i] = textInfo.meshInfo[i].vertices.Clone() as Vector3[];
        }

        textMesh.maxVisibleCharacters = 0;
    }

    void Update()
    {
        textMesh.ForceMeshUpdate();
        textInfo = textMesh.textInfo;

        // Step 1: Reveal characters
        if (!waveTriggered)
        {
            visibleCount += Time.deltaTime * revealSpeed;
            int currentVisible = Mathf.FloorToInt(visibleCount);

            textMesh.maxVisibleCharacters = currentVisible;

            if (currentVisible >= textInfo.characterCount)
            {
                waveTriggered = true;
                waveTime = 0f;
            }
        }
        else
        {
            waveTime += Time.deltaTime * waveSpeed;
        }

        // Step 2: Animate characters
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            if (!textInfo.characterInfo[i].isVisible)
                continue;

            int materialIndex = textInfo.characterInfo[i].materialReferenceIndex;
            int vertexIndex = textInfo.characterInfo[i].vertexIndex;

            Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;
            Color32[] colors = textInfo.meshInfo[materialIndex].colors32;

            // Reset vertices
            vertices[vertexIndex + 0] = originalVertices[materialIndex][vertexIndex + 0];
            vertices[vertexIndex + 1] = originalVertices[materialIndex][vertexIndex + 1];
            vertices[vertexIndex + 2] = originalVertices[materialIndex][vertexIndex + 2];
            vertices[vertexIndex + 3] = originalVertices[materialIndex][vertexIndex + 3];

            // Fade-in during reveal
            float fadeProgress = Mathf.Clamp01(visibleCount - i);
            byte alpha = (byte)(fadeProgress * 255);

            colors[vertexIndex + 0].a = alpha;
            colors[vertexIndex + 1].a = alpha;
            colors[vertexIndex + 2].a = alpha;
            colors[vertexIndex + 3].a = alpha;

            // Step 3: Single wave pass AFTER reveal
            if (waveTriggered)
            {
                float wavePosition = waveTime - i * wavelength;

                if (wavePosition > 0 && wavePosition < Mathf.PI)
                {
                    float wave = Mathf.Sin(wavePosition) * amplitude;

                    Vector3 offset = new Vector3(0, wave, 0);

                    vertices[vertexIndex + 0] += offset;
                    vertices[vertexIndex + 1] += offset;
                    vertices[vertexIndex + 2] += offset;
                    vertices[vertexIndex + 3] += offset;
                }
            }
        }

        // Apply mesh changes
        for (int i = 0; i < textInfo.meshInfo.Length; i++)
        {
            textInfo.meshInfo[i].mesh.vertices = textInfo.meshInfo[i].vertices;
            textInfo.meshInfo[i].mesh.colors32 = textInfo.meshInfo[i].colors32;

            textMesh.UpdateGeometry(textInfo.meshInfo[i].mesh, i);
        }
    }
}