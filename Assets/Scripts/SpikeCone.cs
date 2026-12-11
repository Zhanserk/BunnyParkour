using System.Collections.Generic;
using UnityEngine;

// Острый шип: строит конус (основание радиусом 0.5 в y = 0, вершина в y = 1) и ставит его в MeshFilter.
// Размер и высота задаются обычным Scale объекта. Работает и в редакторе, и в игре, импортировать модель не нужно.
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter))]
public class SpikeCone : MonoBehaviour
{
    [SerializeField, Range(3, 16)] int sides = 8;

    static readonly Dictionary<int, Mesh> Cache = new Dictionary<int, Mesh>();

    void OnEnable()
    {
        GetComponent<MeshFilter>().sharedMesh = GetMesh(sides);
    }

    void OnValidate()
    {
        if (isActiveAndEnabled) GetComponent<MeshFilter>().sharedMesh = GetMesh(sides);
    }

    static Mesh GetMesh(int sides)
    {
        Mesh m;
        if (Cache.TryGetValue(sides, out m) && m != null) return m;

        const float radius = 0.5f;
        const float height = 1f;
        Vector3 apex = new Vector3(0f, height, 0f);
        Vector3 center = new Vector3(0f, height * 0.3f, 0f);

        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();

        for (int i = 0; i < sides; i++)
        {
            float a0 = i / (float)sides * Mathf.PI * 2f;
            float a1 = (i + 1) / (float)sides * Mathf.PI * 2f;
            Vector3 a = new Vector3(Mathf.Cos(a0) * radius, 0f, Mathf.Sin(a0) * radius);
            Vector3 b = new Vector3(Mathf.Cos(a1) * radius, 0f, Mathf.Sin(a1) * radius);

            // грань должна смотреть наружу; если нет, меняем порядок вершин
            Vector3 n = Vector3.Cross(b - a, apex - a);
            Vector3 mid = (a + b + apex) / 3f;
            if (Vector3.Dot(n, mid - center) < 0f)
            {
                Vector3 tmp = a;
                a = b;
                b = tmp;
            }

            int k = verts.Count;
            verts.Add(a);
            verts.Add(b);
            verts.Add(apex);
            tris.Add(k);
            tris.Add(k + 1);
            tris.Add(k + 2);
        }

        m = new Mesh();
        m.name = "SpikeCone";
        m.hideFlags = HideFlags.HideAndDontSave;   // не сохранять в префаб и сцену, скрипт создаёт его заново
        m.SetVertices(verts);
        m.SetTriangles(tris, 0);
        m.RecalculateNormals();   // вершины у граней не общие, поэтому грани получаются плоскими (low-poly)
        m.RecalculateBounds();
        Cache[sides] = m;
        return m;
    }
}
