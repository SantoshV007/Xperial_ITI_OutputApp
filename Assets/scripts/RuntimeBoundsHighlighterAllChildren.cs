using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;


[DisallowMultipleComponent]
public class RuntimeBoundsHighlighterAllChildren : MonoBehaviour
{
    // [Header("Visibility")]
    // public bool showBounds = true; // ✅ toggle on/off

    // [Header("Display Settings")]
    // public Color lineColor = Color.red;
    // public float lineWidth = 0.02f;
    // public bool includeInactive = false;
    // public bool useCollidersIfNoRenderers = true;
    // public bool updateEveryFrame = true;

    // private LineRenderer lineRenderer;

    // void Awake()
    // {
    //     SetupLineRenderer();
    // }

    // void Start()
    // {
    //     UpdateBounds();
    // }

    // void Update()
    // {
    //     if (!showBounds)
    //     {
    //         if (lineRenderer != null)
    //             lineRenderer.enabled = false;
    //         return;
    //     }

    //     if (updateEveryFrame)
    //         UpdateBounds();
    // }

    // void SetupLineRenderer()
    // {
    //     lineRenderer = GetComponent<LineRenderer>();
    //     if (lineRenderer == null)
    //         lineRenderer = gameObject.AddComponent<LineRenderer>();

    //     lineRenderer.useWorldSpace = true;
    //     lineRenderer.loop = false;
    //     lineRenderer.startWidth = lineWidth;
    //     lineRenderer.endWidth = lineWidth;
    //     lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
    //     lineRenderer.startColor = lineColor;
    //     lineRenderer.endColor = lineColor;
    //     lineRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    //     lineRenderer.receiveShadows = false;
    // }

    // public void ToggleBounds(bool state)
    // {
    //     showBounds = state;
    //     if (lineRenderer != null)
    //         lineRenderer.enabled = state;

    //     if (state)
    //         UpdateBounds();
    // }

    // void UpdateBounds()
    // {
    //     Bounds? combinedBounds = GetCombinedBounds();
    //     if (combinedBounds == null)
    //     {
    //         lineRenderer.enabled = false;
    //         return;
    //     }

    //     if (lineRenderer.enabled != showBounds)
    //     {
    //         lineRenderer.startColor = lineColor;
    //         lineRenderer.endColor = lineColor;
    //     }

    //     Bounds b = combinedBounds.Value;
    //     Vector3[] corners = new Vector3[8];
    //     corners[0] = new Vector3(b.min.x, b.min.y, b.min.z);
    //     corners[1] = new Vector3(b.max.x, b.min.y, b.min.z);
    //     corners[2] = new Vector3(b.max.x, b.min.y, b.max.z);
    //     corners[3] = new Vector3(b.min.x, b.min.y, b.max.z);
    //     corners[4] = new Vector3(b.min.x, b.max.y, b.min.z);
    //     corners[5] = new Vector3(b.max.x, b.max.y, b.min.z);
    //     corners[6] = new Vector3(b.max.x, b.max.y, b.max.z);
    //     corners[7] = new Vector3(b.min.x, b.max.y, b.max.z);

    //     Vector3[] positions = new Vector3[]
    //     {
    //         // bottom loop
    //         corners[0], corners[1], corners[2], corners[3], corners[0],
    //         // top loop
    //         corners[4], corners[5], corners[6], corners[7], corners[4],
    //         // verticals
    //         //corners[0], corners[4], corners[1], corners[5], corners[2], corners[6], corners[3], corners[7]
    //         corners[4], corners[0], corners[3], corners[7], corners[4],
    //         corners[0], corners[1], corners[2], corners[6], corners[5], corners[1],
    //     };

    //     lineRenderer.positionCount = positions.Length;
    //     lineRenderer.SetPositions(positions);
    //     lineRenderer.enabled = showBounds;
    // }

    // Bounds? GetCombinedBounds()
    // {
    //     // Renderer[] renderers = GetComponentsInChildren<Renderer>(includeInactive);
    //     // if (renderers.Length > 0)
    //     // {
    //     //     Bounds combined = renderers[0].bounds;
    //     //     for (int i = 1; i < renderers.Length; i++)
    //     //         combined.Encapsulate(renderers[i].bounds);
    //     //     return combined;
    //     // }

    //     // if (useCollidersIfNoRenderers)
    //     {
    //         Collider[] colliders = GetComponentsInChildren<Collider>(includeInactive);
    //         if (colliders.Length > 0)
    //         {
    //             Bounds combined = colliders[0].bounds;
    //             for (int i = 1; i < colliders.Length; i++)
    //                 combined.Encapsulate(colliders[i].bounds);
    //             return combined;
    //         }
    //     }

    //     return null;
    // }


















    public bool showBounds = false;
    private bool showBoundsPrev = false;

    private Outline partOutline;

    private DismantleMechanics dismantleMechanics;

    void Start()
    {
        startProcedure();
    }

    void startProcedure()
    {
        if (dismantleMechanics == null)
        {
            dismantleMechanics = GameObject.FindFirstObjectByType<DismantleMechanics>();
        }
        
        if (partOutline == null)
        {
            partOutline = gameObject.GetComponent<Outline>();
            if (partOutline == null)
            {
                partOutline = gameObject.AddComponent<Outline>();
            }
            partOutline.OutlineMode = Outline.Mode.OutlineVisible;
            partOutline.OutlineColor = dismantleMechanics.SelectionColor;
            partOutline.OutlineWidth = 15f;
            if (showBounds)
            {
                partOutline.enabled = true;
            }
            else
            {
                partOutline.enabled = false;
            }

            showBoundsPrev = showBounds;

        }
        else
        {
            partOutline.OutlineColor = dismantleMechanics.SelectionColor;
            if (showBounds)
            {
                partOutline.enabled = true;
            }
            else
            {
                partOutline.enabled = false;
            }

            showBoundsPrev = showBounds;

        }
    }
    
    void turnOnOffOutline()
    {
        if (showBounds)
        {
            partOutline.enabled = true;
        }
        else
        {
            partOutline.enabled = false;
        }

        showBoundsPrev = showBounds;
    }

    void OnEnable()
    {
        startProcedure();
    }



    void LateUpdate()
    {
        if (showBoundsPrev != showBounds)
        {
            turnOnOffOutline();
        }
        
    }
    
}
