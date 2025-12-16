using System.Collections.Generic;
using UnityEngine;

namespace KatanaSlice.KatanaMesh.Create
{
    public static class CreateCutPlane
    {
        public static Mesh CreateCutPlaneMesh(List<Vector3> frontHitPoints, List<Vector3> backHitPoints, Transform meshTransform)
        {
            int pairCount = Mathf.Min(frontHitPoints.Count, backHitPoints.Count);
            if (pairCount < 2) return null;

            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            List<Vector2> uvs = new List<Vector2>();
            List<Vector3> normals = new List<Vector3>();

            for (int i = 0; i < pairCount - 1; i++)
            {
                int vertexStart = vertices.Count;

                Vector3 localFront_i = meshTransform.InverseTransformPoint(frontHitPoints[i]);
                Vector3 localBack_i = meshTransform.InverseTransformPoint(backHitPoints[i]);
                Vector3 localBack_i1 = meshTransform.InverseTransformPoint(backHitPoints[i + 1]);
                Vector3 localFront_i1 = meshTransform.InverseTransformPoint(frontHitPoints[i + 1]);

                vertices.Add(localFront_i);
                vertices.Add(localBack_i);
                vertices.Add(localBack_i1);
                vertices.Add(localFront_i1);

                Vector3 normalFront = Vector3.Cross(localBack_i - localFront_i, localBack_i1 - localFront_i).normalized;
                normals.Add(normalFront);
                normals.Add(normalFront);
                normals.Add(normalFront);
                normals.Add(normalFront);

                float u0 = (float)i / (pairCount - 1);
                float u1 = (float)(i + 1) / (pairCount - 1);
                uvs.Add(new Vector2(u0, 0));
                uvs.Add(new Vector2(u0, 1));
                uvs.Add(new Vector2(u1, 1));
                uvs.Add(new Vector2(u1, 0));

                triangles.Add(vertexStart + 0);
                triangles.Add(vertexStart + 1);
                triangles.Add(vertexStart + 2);
                triangles.Add(vertexStart + 0);
                triangles.Add(vertexStart + 2);
                triangles.Add(vertexStart + 3);

                triangles.Add(vertexStart + 0);
                triangles.Add(vertexStart + 2);
                triangles.Add(vertexStart + 1);
                triangles.Add(vertexStart + 0);
                triangles.Add(vertexStart + 3);
                triangles.Add(vertexStart + 2);
            }

            if (vertices.Count == 0) return null;

            Mesh planeMesh = new Mesh();
            planeMesh.vertices = vertices.ToArray();
            planeMesh.triangles = triangles.ToArray();
            planeMesh.uv = uvs.ToArray();
            planeMesh.normals = normals.ToArray();

            planeMesh.RecalculateBounds();
            return planeMesh;
        }
    }
}