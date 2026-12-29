using UnityEngine;

// Performant wire for multimeter probes. No physics engine, GC-free.
// Start = multimeter jack (mostly static), End = probe handle (dragged).
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class ProbeWire : MonoBehaviour
{
    [Header("Ends")]
    public Transform startPoint;
    public Transform endPoint;

    [Header("Rope - keep LOW for mobile")]
    [Range(8, 24)] public int segments = 14;
    [Range(1, 6)] public int iterations = 3;
    [Range(1.05f, 1.6f)] public float slack = 1.25f; // 1.25 = 25% longer than distance
    public float radius = 0.004f; // 4mm wire
    [Range(3, 8)] public int radialSegments = 5;
    public Vector3 gravity = new Vector3(0, -9.8f, 0);
    [Range(0.1f, 0.999f)] public float damping = 0.98f;

    [Header("Collision (cheap)")]
    public bool useGroundClamp = true;
    public float groundY = 0.0f;

    [Header("Collision Vs Objects — least heavy method")]
    [Tooltip("Enable cheap per-point sphere push-out so wire slides over tables/objects instead of going through.")]
    public bool useCollision = true;
    [Tooltip("Only put Table/Multimeter/Obstacles on this layer. Fewer layers = cheaper query.")]
    public LayerMask collisionMask = ~0;
    [Tooltip("Collision sphere = wire radius + this margin. Keep 1-3mm.")]
    public float collisionMargin = 0.002f;
    [Tooltip("Extra push beyond surface to avoid z-fighting / sticking.")]
    public float collisionPush = 0.001f;
    [Range(1, 3)] public int collisionIterations = 1;
    [Tooltip("Check collision every N frames (1=every frame, 2=every other). Use 2 for extra perf on mobile.")]
    [Range(1, 4)] public int collisionEveryNFrames = 1;

    [Header("Plastic wire (stiffer than string)")]
    [Tooltip("0 = limp string, 1 = stiff plastic lab lead. 0.55-0.75 looks like real multimeter probe.")]
    [Range(0f, 1f)] public float bendStiffness = 0.65f;
    [Range(1, 3)] public int bendIterations = 2;
    [Tooltip("Plastic has less sag. 1.08-1.15 is realistic. Old string default was 1.25.")]
    public bool usePlasticSlack = true;

    [Header("Adaptive Slack — never cut through")]
    [Tooltip("If true, wire STRETCHES to go around objects instead of cutting through to preserve slack. Real probe wire has 20-80% give.")]
    public bool adaptiveSlack = true;
    [Range(1.1f, 2.5f)] public float maxStretch = 2.0f; // 2x = allows going around large tables without cutting
    [Tooltip("How fast wire shrinks back after obstacle cleared (1/s). Higher = snappier.")]
    public float slackRecovery = 4f;
    [Tooltip("Segment-aware collision: also check midpoints + linecasts so wire can't tunnel between points.")]
    public bool segmentCollision = true;
    [Tooltip("Log when collider setup is wrong (mask hits nothing).")]
    public bool debugCollision = false;

    [Header("Perf")]
    public float sleepThreshold = 0.0005f; // skip sim when idle
    public int sleepFrames = 200;

    Vector3[] points;
    Vector3[] prevPoints;
    Mesh mesh;
    Vector3[] verts;
    Vector3[] normals;
    Vector2[] uvs;
    int[] tris;
    Vector3 lastStartPos, lastEndPos;
    int idleFrames;
    float segmentLength;
    float restLength;
    float baseRestLength;   // never-cut-through: original length to recover to
    float baseSegmentLength;
    Collider[] hitBuf = new Collider[8]; // reuse — zero GC
    RaycastHit[] hitRayBuf = new RaycastHit[4];
    int frameCounter;

    void Awake()
    {
        mesh = new Mesh();
        mesh.MarkDynamic();
        GetComponent<MeshFilter>().mesh = mesh;
        Alloc();
    }

    void Alloc()
    {
        points = new Vector3[segments + 1];
        prevPoints = new Vector3[segments + 1];
        verts = new Vector3[(segments + 1) * radialSegments];
        normals = new Vector3[verts.Length];
        uvs = new Vector2[verts.Length];
        tris = new int[segments * radialSegments * 6];

        // UVs + triangles are static, build once
        int t = 0;
        for (int i = 0; i < segments; i++)
        {
            for (int j = 0; j < radialSegments; j++)
            {
                int a = i * radialSegments + j;
                int b = i * radialSegments + (j + 1) % radialSegments;
                int c = (i + 1) * radialSegments + j;
                int d = (i + 1) * radialSegments + (j + 1) % radialSegments;
                tris[t++] = a; tris[t++] = c; tris[t++] = b;
                tris[t++] = b; tris[t++] = c; tris[t++] = d;
            }
        }
        for (int i = 0; i <= segments; i++)
            for (int j = 0; j < radialSegments; j++)
                uvs[i * radialSegments + j] = new Vector2((float)j / radialSegments, (float)i / segments);

        ResetWire();
    }

    public void ResetWire()
    {
        if (startPoint == null || endPoint == null) return;
        float effectiveSlack = usePlasticSlack ? Mathf.Clamp(slack, 1.05f, 1.18f) : slack;
        // plastic wire: less slack already helps stiffness
        if (usePlasticSlack && slack > 1.18f) effectiveSlack = 1.12f;
        restLength = Vector3.Distance(startPoint.position, endPoint.position) * effectiveSlack;
        baseRestLength = restLength;
        segmentLength = restLength / segments;
        baseSegmentLength = segmentLength;
        for (int i = 0; i <= segments; i++)
        {
            points[i] = Vector3.Lerp(startPoint.position, endPoint.position, (float)i / segments);
            // plastic: much less initial sag (string 0.10 -> plastic 0.02-0.04)
            float sag = Mathf.Lerp(0.10f, 0.025f, bendStiffness);
            points[i].y -= Mathf.Sin(Mathf.PI * i / segments) * sag;
            prevPoints[i] = points[i];
        }
        lastStartPos = startPoint.position;
        lastEndPos = endPoint.position;
        idleFrames = 0;
    }

    void LateUpdate()
    {
        if (startPoint == null || endPoint == null) return;
        float dt = Mathf.Min(Time.deltaTime, 1f / 30f);
        if (dt <= 0) return;

        // Sleep optimization: biggest win on mobile when probes idle
        // NOTE: we still pin ends even while sleeping, otherwise you see an offset
        float movedSq = (startPoint.position - lastStartPos).sqrMagnitude +
                        (endPoint.position - lastEndPos).sqrMagnitude;
        bool moved = movedSq >= sleepThreshold * sleepThreshold;
        if (!moved)
        {
            if (++idleFrames > sleepFrames)
            {
                // Still keep ends exactly on sockets without running full sim
                points[0] = startPoint.position;
                points[segments] = endPoint.position;
                BuildTube();
                return;
            }
        }
        else idleFrames = 0;

        lastStartPos = startPoint.position;
        lastEndPos = endPoint.position;

        Simulate(dt);
        BuildTube();
    }

    void Simulate(float dt)
    {
        float dt2 = dt * dt;

        // 1. Integrate
        for (int i = 1; i < segments; i++) // skip ends, they are pinned
        {
            Vector3 p = points[i];
            Vector3 vel = (p - prevPoints[i]) * damping;
            prevPoints[i] = p;
            p += vel + gravity * dt2;

            if (useGroundClamp && p.y < groundY + radius)
                p.y = groundY + radius;

            points[i] = p;
        }

        points[0] = startPoint.position;
        points[segments] = endPoint.position;

        // Dynamic segment length: allow stretch so collision wins over slack
        float straightDist = Vector3.Distance(startPoint.position, endPoint.position);
        // base length is the "desired" length; we allow up to maxStretch * base when forced around objects
        float maxSegLen = baseSegmentLength * maxStretch;
        float effectiveSegLen;
        if (adaptiveSlack)
            effectiveSegLen = Mathf.Clamp(Mathf.Max(baseSegmentLength, straightDist / segments), baseSegmentLength, maxSegLen);
        else
            effectiveSegLen = Mathf.Max(segmentLength, straightDist / segments);

        bool doCollision = useCollision && (++frameCounter % collisionEveryNFrames == 0);
        float colRadius = radius + collisionMargin;

        if (adaptiveSlack)
        {
            // INTERLEAVED SOLVER: distance + collision together so slack yields to collision.
            // FIX for tunneling: we now check 1) points 2) segment midpoints 3) linecast per segment
            // so a segment can't cut through an object between two points that are both outside.
            int totalHitsThisFrame = 0;
            for (int k = 0; k < iterations; k++)
            {
                // distance
                points[0] = startPoint.position;
                points[segments] = endPoint.position;
                for (int i = 0; i < segments; i++)
                {
                    Vector3 a = points[i];
                    Vector3 b = points[i + 1];
                    Vector3 delta = b - a;
                    float d = delta.magnitude;
                    if (d < 1e-6f) continue;
                    float diff = (d - effectiveSegLen) / d;
                    if (i == 0) points[i + 1] -= delta * diff;
                    else if (i + 1 == segments) points[i] += delta * diff;
                    else { points[i] += delta * diff * 0.5f; points[i + 1] -= delta * diff * 0.5f; }
                }

                // collision inside loop -> wire can lengthen via effectiveSegLen growth
                if (doCollision)
                {
                    // 1) point spheres — catches points inside objects
                    for (int i = 1; i < segments; i++)
                    {
                        Vector3 p = points[i];
                        int n = Physics.OverlapSphereNonAlloc(p, colRadius, hitBuf, collisionMask, QueryTriggerInteraction.Ignore);
                        if (n == 0) continue;
                        totalHitsThisFrame += n;
                        for (int h = 0; h < n; h++)
                        {
                            Collider col = hitBuf[h];
                            if (col == null) continue;
                            Vector3 closest = col.ClosestPoint(p);
                            Vector3 dir = p - closest;
                            float d = dir.magnitude;
                            if (d < 1e-4f)
                            {
                                Vector3 fallback = (p - col.bounds.center);
                                if (fallback.sqrMagnitude < 1e-6f) fallback = Vector3.up;
                                dir = fallback.normalized; d = 0f;
                            }
                            else dir /= d;
                            if (d < colRadius) p += dir * ((colRadius - d) + collisionPush);
                        }
                        points[i] = p;
                    }

                    // 2) segment midpoints + linecasts — catches tunneling between points
                    if (segmentCollision)
                    {
                        for (int i = 0; i < segments; i++)
                        {
                            Vector3 a = points[i];
                            Vector3 b = points[i + 1];
                            // midpoint sphere
                            Vector3 mid = (a + b) * 0.5f;
                            int n = Physics.OverlapSphereNonAlloc(mid, colRadius, hitBuf, collisionMask, QueryTriggerInteraction.Ignore);
                            if (n > 0)
                            {
                                totalHitsThisFrame += n;
                                // push the nearest interior point(s) away from the collider
                                // we push the midpoint outward then distribute to a/b (or the single interior neighbor)
                                for (int h = 0; h < n; h++)
                                {
                                    Collider col = hitBuf[h];
                                    if (col == null) continue;
                                    Vector3 closest = col.ClosestPoint(mid);
                                    Vector3 dir = mid - closest;
                                    float d = dir.magnitude;
                                    if (d < 1e-4f) { Vector3 fb = mid - col.bounds.center; if (fb.sqrMagnitude < 1e-6f) fb = Vector3.up; dir = fb.normalized; d = 0f; } else dir /= d;
                                    if (d < colRadius)
                                    {
                                        Vector3 push = dir * ((colRadius - d) + collisionPush);
                                        // distribute to the two points of the segment (if not pinned)
                                        if (i > 0) points[i] += push * 0.5f;
                                        if (i + 1 < segments) points[i + 1] += push * 0.5f;
                                        // if segment is at an end, give all push to the single interior point
                                        if (i == 0 && segments > 1) points[1] += push * 0.5f;
                                        if (i + 1 == segments && segments > 1) points[segments - 1] += push * 0.5f;
                                    }
                                }
                            }

                            // linecast / spherecast — catches thin edges where even midpoint is outside
                            Vector3 ab = b - a;
                            float len = ab.magnitude;
                            if (len > 1e-4f)
                            {
                                RaycastHit hit;
                                // spherecast with wire radius so thick wire can't clip edge
                                if (Physics.SphereCast(a, radius * 0.9f, ab / len, out hit, len, collisionMask, QueryTriggerInteraction.Ignore))
                                {
                                    totalHitsThisFrame++;
                                    Vector3 pushDir = hit.normal;
                                    if (pushDir.sqrMagnitude < 1e-6f) pushDir = (mid - hit.point).normalized;
                                    if (pushDir.sqrMagnitude < 1e-6f) pushDir = Vector3.up;
                                    Vector3 push = pushDir.normalized * (colRadius + collisionPush);
                                    if (i > 0) points[i] += push * 0.5f;
                                    if (i + 1 < segments) points[i + 1] += push * 0.5f;
                                    if (i == 0 && segments > 1) points[1] += push * 0.5f;
                                    if (i + 1 == segments && segments > 1) points[segments - 1] += push * 0.5f;
                                }
                                else if (Physics.Linecast(a, b, out hit, collisionMask, QueryTriggerInteraction.Ignore))
                                {
                                    totalHitsThisFrame++;
                                    Vector3 pushDir = hit.normal;
                                    if (pushDir.sqrMagnitude < 1e-6f) pushDir = (mid - hit.point).normalized;
                                    if (pushDir.sqrMagnitude < 1e-6f) pushDir = Vector3.up;
                                    Vector3 push = pushDir.normalized * (colRadius + collisionPush);
                                    if (i > 0) points[i] += push * 0.5f;
                                    if (i + 1 < segments) points[i + 1] += push * 0.5f;
                                    if (i == 0 && segments > 1) points[1] += push * 0.5f;
                                    if (i + 1 == segments && segments > 1) points[segments - 1] += push * 0.5f;
                                }
                            }
                        }
                    }

                    points[0] = startPoint.position;
                    points[segments] = endPoint.position;

                    // if detour made polyline longer, grow effectiveSegLen so next distance pass doesn't pull back through
                    float polyLen = 0f;
                    for (int i = 0; i < segments; i++) polyLen += (points[i + 1] - points[i]).magnitude;
                    float neededSeg = polyLen / segments;
                    if (neededSeg > effectiveSegLen)
                        effectiveSegLen = Mathf.Min(neededSeg * 1.02f, maxSegLen); // 2% buffer avoids oscillation
                }
            }

            if (debugCollision && doCollision && totalHitsThisFrame == 0 && useCollision)
            {
                // hint if mask hits nothing while wire is clearly intersecting — usually layer/mask misconfig
                // we only log once per 60 frames to avoid spam
                if (frameCounter % 60 == 0)
                {
                    // do a broad test at wire center to see if any collider exists at all
                    Vector3 center = (points[segments / 2] + points[segments / 2 + 1]) * 0.5f;
                    int any = Physics.OverlapSphereNonAlloc(center, colRadius * 5f, hitBuf, collisionMask, QueryTriggerInteraction.Ignore);
                    int anyAll = Physics.OverlapSphereNonAlloc(center, colRadius * 5f, hitBuf, ~0, QueryTriggerInteraction.Ignore);
                    if (any == 0 && anyAll > 0)
                        Debug.LogWarning($"[ProbeWire] collisionMask {collisionMask.value} hits 0 but ~0 hits {anyAll}. Put obstacles on included layer or set mask to Everything.", this);
                }
            }

            // remember actual length for bounds + keep base for next frame
            float finalPoly = 0f;
            for (int i = 0; i < segments; i++) finalPoly += (points[i + 1] - points[i]).magnitude;
            restLength = Mathf.Max(baseRestLength, finalPoly); // visual bounds
            segmentLength = effectiveSegLen; // for gizmos/debug; next frame recomputes from base anyway
            // No lerp here — effectiveSegLen is recomputed fresh each frame from baseSegmentLength.
            // When obstacle clears, finalPoly naturally shrinks so wire relaxes via Verlet without snap.
        }
        else // legacy fixed-slack path (not adaptive)
        {
            for (int k = 0; k < iterations; k++)
            {
                points[0] = startPoint.position;
                points[segments] = endPoint.position;
                for (int i = 0; i < segments; i++)
                {
                    Vector3 a = points[i]; Vector3 b = points[i + 1]; Vector3 delta = b - a;
                    float d = delta.magnitude; if (d < 1e-6f) continue;
                    float diff = (d - effectiveSegLen) / d;
                    if (i == 0) points[i + 1] -= delta * diff;
                    else if (i + 1 == segments) points[i] += delta * diff;
                    else { points[i] += delta * diff * 0.5f; points[i + 1] -= delta * diff * 0.5f; }
                }
            }
            if (doCollision)
            {
                for (int iter = 0; iter < collisionIterations; iter++)
                {
                    for (int i = 1; i < segments; i++)
                    {
                        Vector3 p = points[i];
                        int n = Physics.OverlapSphereNonAlloc(p, colRadius, hitBuf, collisionMask, QueryTriggerInteraction.Ignore);
                        if (n == 0) continue;
                        for (int h = 0; h < n; h++)
                        {
                            Collider col = hitBuf[h]; if (col == null) continue;
                            Vector3 closest = col.ClosestPoint(p); Vector3 dir = p - closest; float d = dir.magnitude;
                            if (d < 1e-4f) { Vector3 fb = p - col.bounds.center; if (fb.sqrMagnitude < 1e-6f) fb = Vector3.up; dir = fb.normalized; d = 0f; } else dir /= d;
                            if (d < colRadius) p += dir * ((colRadius - d) + collisionPush);
                        }
                        points[i] = p;
                    }
                    points[0] = startPoint.position; points[segments] = endPoint.position;
                }
            }
        }

        // 3. Bend constraint — plastic stiffness (applied AFTER distance+collision so it doesn't fight adaptive stretch)
        if (bendStiffness > 0.01f)
        {
            for (int k = 0; k < bendIterations; k++)
            {
                for (int i = 1; i < segments; i++)
                {
                    Vector3 prev = points[i - 1];
                    Vector3 next = points[i + 1];
                    Vector3 mid = (prev + next) * 0.5f;
                    points[i] = Vector3.Lerp(points[i], mid, bendStiffness * 0.5f);
                }
                // light re-project to keep length close to effectiveSegLen (not forced to base)
                for (int i = 0; i < segments; i++)
                {
                    Vector3 a = points[i]; Vector3 b = points[i + 1]; Vector3 delta = b - a;
                    float d = delta.magnitude; if (d < 1e-6f) continue;
                    // only correct if stretched beyond allowed (don't pull through object again)
                    if (d > effectiveSegLen * 1.02f)
                    {
                        float diff = (d - effectiveSegLen) / d;
                        if (i == 0) points[i + 1] -= delta * diff;
                        else if (i + 1 == segments) points[i] += delta * diff;
                        else { points[i] += delta * diff * 0.5f; points[i + 1] -= delta * diff * 0.5f; }
                    }
                }
                // re-push after bend (bend can push back into collider)
                if (doCollision)
                {
                    for (int i = 1; i < segments; i++)
                    {
                        Vector3 p = points[i];
                        int n = Physics.OverlapSphereNonAlloc(p, colRadius, hitBuf, collisionMask, QueryTriggerInteraction.Ignore);
                        if (n == 0) continue;
                        for (int h = 0; h < n; h++)
                        {
                            Collider c = hitBuf[h]; if (c == null) continue;
                            Vector3 closest = c.ClosestPoint(p); Vector3 dir = p - closest; float d = dir.magnitude;
                            if (d < 1e-4f) { Vector3 fb = p - c.bounds.center; if (fb.sqrMagnitude < 1e-6f) fb = Vector3.up; dir = fb.normalized; d = 0f; } else dir /= d;
                            if (d < colRadius) p += dir * ((colRadius - d) + collisionPush);
                        }
                        points[i] = p;
                    }
                }
            }
        }
    }

    // Parallel-transport frames: no twist, normals = (vert-center), no RecalculateNormals()
    Vector3 prevTangent = Vector3.forward;
    void BuildTube()
    {
        // Mesh vertices/normals/bounds are in LOCAL space of this transform.
        // We simulate in world space (points[] are world), so convert to local here.
        // This fixes the classic offset where wire ends appear away from sockets
        // if the ProbeWire GameObject is not at (0,0,0) or has rotation/scale.

        Vector3 tangent, normal = Vector3.up, binormal;
        // pick stable initial normal
        tangent = (points[1] - points[0]).normalized;
        normal = Vector3.Cross(tangent, Mathf.Abs(tangent.y) > 0.9f ? Vector3.right : Vector3.up).normalized;

        for (int i = 0; i <= segments; i++)
        {
            Vector3 p = points[i];
            if (i == 0) tangent = (points[1] - points[0]).normalized;
            else if (i == segments) tangent = (points[segments] - points[segments - 1]).normalized;
            else tangent = (points[i + 1] - points[i - 1]).normalized;

            // propagate frame to avoid twisting
            normal = (normal - tangent * Vector3.Dot(normal, tangent)).normalized;
            if (normal.sqrMagnitude < 0.5f)
                normal = Vector3.Cross(tangent, Mathf.Abs(tangent.y) > 0.9f ? Vector3.right : Vector3.up).normalized;
            binormal = Vector3.Cross(tangent, normal);

            for (int j = 0; j < radialSegments; j++)
            {
                float a = (float)j / radialSegments * Mathf.PI * 2f;
                Vector3 dir = normal * Mathf.Cos(a) + binormal * Mathf.Sin(a);
                int vi = i * radialSegments + j;
                // world -> local conversion is what removes the offset
                verts[vi] = transform.InverseTransformPoint(p + dir * radius);
                normals[vi] = transform.InverseTransformDirection(dir).normalized;
            }
        }

        mesh.Clear();
        mesh.SetVertices(verts);
        mesh.SetNormals(normals);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        // bounds is also local space
        Vector3 worldCenter = (points[0] + points[segments]) * 0.5f;
        Vector3 localCenter = transform.InverseTransformPoint(worldCenter);
        float localExtent = (restLength + 1f) * Mathf.Max(1f, transform.lossyScale.magnitude);
        mesh.bounds = new Bounds(localCenter, Vector3.one * localExtent);
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        segments = Mathf.Clamp(segments, 8, 24);
        radialSegments = Mathf.Clamp(radialSegments, 3, 8);
    }
#endif
}