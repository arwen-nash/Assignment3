using System.Collections.Generic;
using UnityEngine;
//made with ai
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class CrystalTargetMesh : MonoBehaviour
{
    [Header("Shape (size now comes from Transform Scale)")]
    [Range(0f, 0.5f)] public float jaggedness = 0.3f;
    public Vector3 minStretch = new Vector3(0.7f, 0.9f, 0.7f);
    public Vector3 maxStretch = new Vector3(1.1f, 1.6f, 1.1f);
    public bool randomOrientation = false;

    const float T = 1.6180339887f;

    static readonly Vector3[] OctaVerts =
    {
        Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back
    };
    static readonly int[][] OctaFaces =
    {
        new[]{0,2,4}, new[]{1,2,4}, new[]{1,3,4}, new[]{0,3,4},
        new[]{0,2,5}, new[]{1,2,5}, new[]{1,3,5}, new[]{0,3,5}
    };

    static readonly Vector3[] IcoVerts =
    {
        new Vector3(-1,  T,  0), new Vector3( 1,  T,  0), new Vector3(-1, -T,  0), new Vector3( 1, -T,  0),
        new Vector3( 0, -1,  T), new Vector3( 0,  1,  T), new Vector3( 0, -1, -T), new Vector3( 0,  1, -T),
        new Vector3( T,  0, -1), new Vector3( T,  0,  1), new Vector3(-T,  0, -1), new Vector3(-T,  0,  1)
    };
    static readonly int[][] IcoFaces =
    {
        new[]{0,11,5}, new[]{0,5,1},  new[]{0,1,7},  new[]{0,7,10}, new[]{0,10,11},
        new[]{1,5,9},  new[]{5,11,4}, new[]{11,10,2}, new[]{10,7,6}, new[]{7,1,8},
        new[]{3,9,4},  new[]{3,4,2},  new[]{3,2,6},  new[]{3,6,8},  new[]{3,8,9},
        new[]{4,9,5},  new[]{2,4,11}, new[]{6,2,10}, new[]{8,6,7},  new[]{9,8,1}
    };

    Mesh mesh;

    void Awake()
    {
        bool octa = Random.value < 0.5f;   // randomly pick a 6-point or 12-point base shape
        Vector3[] baseVerts = octa ? OctaVerts : IcoVerts;
        int[][] faces = octa ? OctaFaces : IcoFaces;

        Vector3 stretch = new Vector3(
            Random.Range(minStretch.x, maxStretch.x),
            Random.Range(minStretch.y, maxStretch.y),
            Random.Range(minStretch.z, maxStretch.z));

        // nudge every corner in direction and distance so no two crystals match
        var v = new Vector3[baseVerts.Length];
        for (int i = 0; i < v.Length; i++)
        {
            Vector3 dir = (baseVerts[i].normalized + Random.insideUnitSphere * jaggedness).normalized;
            float r = Random.Range(1f - jaggedness, 1f + jaggedness);
            v[i] = Vector3.Scale(dir * r, stretch);
        }

        // fit the shape exactly into a 1 x 1 x 1 box, so Transform Scale = real size
        Vector3 min = v[0], max = v[0];
        foreach (var corner in v) { min = Vector3.Min(min, corner); max = Vector3.Max(max, corner); }
        Vector3 size = max - min, centre = (min + max) * 0.5f;
        for (int i = 0; i < v.Length; i++)
        {
            Vector3 c = v[i] - centre;
            v[i] = new Vector3(c.x / size.x, c.y / size.y, c.z / size.z);
        }

        // unshared vertices per triangle = flat, faceted shading
        var verts = new List<Vector3>();
        var uvs = new List<Vector2>();
        var tris = new List<int>();
        foreach (var f in faces)
        {
            Vector3 a = v[f[0]], b = v[f[1]], c = v[f[2]];
            Vector3 centroid = (a + b + c) / 3f;
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), centroid) < 0f) { var tmp = b; b = c; c = tmp; }

            int n = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            uvs.Add(new Vector2(0, 0)); uvs.Add(new Vector2(1, 0)); uvs.Add(new Vector2(0.5f, 1));
            tris.Add(n); tris.Add(n + 1); tris.Add(n + 2);
        }

        mesh = new Mesh { name = "CrystalTarget" };
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = mesh;

        // swap the old box collider for one that matches the new shape
        foreach (var col in GetComponents<Collider>())
            if (!(col is MeshCollider)) Destroy(col);
        var mc = GetComponent<MeshCollider>();
        if (mc == null) mc = gameObject.AddComponent<MeshCollider>();
        mc.sharedMesh = mesh;
        mc.convex = true;

        if (randomOrientation)
            transform.rotation = Quaternion.Euler(Random.Range(-20f, 20f), Random.Range(0f, 360f), Random.Range(-20f, 20f));
    }

    void OnDestroy()
    {
        if (mesh != null) Destroy(mesh);
    }
}