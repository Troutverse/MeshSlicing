using System.Collections.Generic;
using UnityEngine;

namespace KatanaSlice.KatanaMesh.Merge
{
    public static class MergeMesh
    {
        public static Mesh MergeMeshes(Mesh meshA, Mesh meshB)
        {
            if (meshA == null) return meshB;
            if (meshB == null) return meshA;

            Vector3[] verticesA = meshA.vertices;
            int[] trianglesA = meshA.triangles;
            Vector3[] normalsA = meshA.normals;
            Vector2[] uvA = meshA.uv;

            Vector3[] verticesB = meshB.vertices;
            int[] trianglesB = meshB.triangles;
            Vector3[] normalsB = meshB.normals;
            Vector2[] uvB = meshB.uv;

            List<Vector3> newVertices = new List<Vector3>(verticesA);
            newVertices.AddRange(verticesB);

            List<Vector3> newNormals = new List<Vector3>(normalsA);
            if (normalsB.Length > 0)
                newNormals.AddRange(normalsB);

            List<Vector2> newUV = new List<Vector2>(uvA);
            if (uvB.Length > 0)
                newUV.AddRange(uvB);

            int vertexOffset = verticesA.Length;
            List<int> newTriangles = new List<int>(trianglesA);

            foreach (int tri in trianglesB)
            {
                newTriangles.Add(tri + vertexOffset);
            }

            Mesh mergedMesh = new Mesh();
            mergedMesh.vertices = newVertices.ToArray();
            mergedMesh.triangles = newTriangles.ToArray();

            if (newNormals.Count > 0)
                mergedMesh.normals = newNormals.ToArray();

            if (newUV.Count > 0)
                mergedMesh.uv = newUV.ToArray();

            mergedMesh.RecalculateBounds();

            return mergedMesh;
        }
    }
}
