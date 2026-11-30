using UnityEngine;
//made with ai
public static class ShardMesh
{
    // Distorted box: every corner is nudged, so no two pieces match
    public static Mesh JaggedBox(float jaggedness = 0.35f)
    {
        var c = new Vector3[8];
        for (int i = 0; i < 8; i++)
        {
            var p = new Vector3((i & 1) - 0.5f, ((i >> 1) & 1) - 0.5f, ((i >> 2) & 1) - 0.5f);
            c[i] = p + Random.insideUnitSphere * jaggedness;
        }
        int[][] faces = {
            new[]{0,2,6,4}, new[]{1,3,7,5}, new[]{0,1,5,4},
            new[]{2,3,7,6}, new[]{0,1,3,2}, new[]{4,5,7,6} };

        var b = new Builder(Centre(c));
        foreach (var f in faces)
        {
            b.Tri(c[f[0]], c[f[1]], c[f[2]]);
            b.Tri(c[f[0]], c[f[2]], c[f[3]]);
        }
        return b.Build();
    }

    // Four random points: sharp, triangular glass-style shard
    public static Mesh Tetra()
    {
        var p = new Vector3[4];
        for (int i = 0; i < 4; i++) p[i] = Random.insideUnitSphere * 0.5f;
        var b = new Builder(Centre(p));
        b.Tri(p[0], p[1], p[2]);
        b.Tri(p[0], p[3], p[1]);
        b.Tri(p[1], p[3], p[2]);
        b.Tri(p[2], p[3], p[0]);
        return b.Build();
    }

    static Vector3 Centre(Vector3[] pts)
    {
        Vector3 s = Vector3.zero;
        foreach (var v in pts) s += v;
        return s / pts.Length;
    }

    class Builder
    {
        readonly Vector3 centre;
        readonly System.Collections.Generic.List<Vector3> verts = new();
        readonly System.Collections.Generic.List<Vector2> uvs = new();
        readonly System.Collections.Generic.List<int> tris = new();

        public Builder(Vector3 centre) { this.centre = centre; }

        public void Tri(Vector3 a, Vector3 b, Vector3 c)
        {
            // make the triangle face outwards from the mesh centre
            Vector3 outward = (a + b + c) / 3f - centre;
            if (Vector3.Dot(Vector3.Cross(b - a, c - a), outward) < 0f) (b, c) = (c, b);

            int i = verts.Count;
            verts.Add(a); verts.Add(b); verts.Add(c);
            uvs.Add(new Vector2(a.x, a.y)); uvs.Add(new Vector2(b.x, b.y)); uvs.Add(new Vector2(c.x, c.y));
            tris.Add(i); tris.Add(i + 1); tris.Add(i + 2);
        }

        public Mesh Build()
        {
            var m = new Mesh { name = "Shard" };
            m.SetVertices(verts);
            m.SetUVs(0, uvs);
            m.SetTriangles(tris, 0);
            m.RecalculateNormals();   // vertices aren't shared, so faces shade flat
            m.RecalculateBounds();
            return m;
        }
    }
}