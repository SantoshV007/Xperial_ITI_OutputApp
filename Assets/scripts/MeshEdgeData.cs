using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class MeshEdgeData : MonoBehaviour
{
    public struct Edge
    {
        public int v0, v1;
        public Vector3 faceNormalA; // local space
        public Vector3 faceNormalB; // local space (zero if boundary)
        public bool hasB;
    }

    public Vector3[] vertices;   // local
    public List<Edge> edges = new List<Edge>();

    void Awake()
    {
        var mesh = GetComponent<MeshFilter>().sharedMesh;
        vertices = mesh.vertices;
        var tris = mesh.triangles;

        var triNormals = new Vector3[tris.Length / 3];
        for (int t = 0; t < triNormals.Length; t++)
        {
            int i0 = tris[t*3+0], i1 = tris[t*3+1], i2 = tris[t*3+2];
            var a = vertices[i0];
            var b = vertices[i1];
            var c = vertices[i2];
            triNormals[t] = Vector3.Normalize(Vector3.Cross(b - a, c - a));
        }

        var map = new Dictionary<(int,int), (int triA, int triB)>();
        for (int t = 0; t < triNormals.Length; t++)
        {
            int i0 = tris[t*3+0], i1 = tris[t*3+1], i2 = tris[t*3+2];
            AddEdge(map, i0, i1, t);
            AddEdge(map, i1, i2, t);
            AddEdge(map, i2, i0, t);
        }

        foreach (var kv in map)
        {
            var (i, j) = kv.Key;
            var (a, b) = kv.Value;
            Edge e = new Edge { v0 = i, v1 = j, hasB = b >= 0 };
            e.faceNormalA = triNormals[a];
            e.faceNormalB = e.hasB ? triNormals[b] : Vector3.zero;
            edges.Add(e);
        }
    }

    static void AddEdge(Dictionary<(int,int),(int,int)> map, int i, int j, int tri)
    {
        var key = i < j ? (i, j) : (j, i);
        if (!map.TryGetValue(key, out var val)) map[key] = (tri, -1);
        else map[key] = (val.Item1, tri);
    }
}
