using System.Collections.Generic;
using UnityEngine;

namespace KatanaSlice.KatanaMesh.Separation
{
    public static class MeshComposer
    {
        public static Mesh SeparateMeshFromGroup(HashSet<int> triangleIndices, Mesh originalMesh)
        {
            Vector3[] originalVertices = originalMesh.vertices;
            int[] originalTriangles = originalMesh.triangles;
            Vector3[] originalNormals = originalMesh.normals;
            Vector2[] originalUV = originalMesh.uv;

            HashSet<int> usedVertices = new HashSet<int>();
            foreach (int triIndex in triangleIndices)
            {
                int startIdx = triIndex * 3;
                usedVertices.Add(originalTriangles[startIdx]);
                usedVertices.Add(originalTriangles[startIdx + 1]);
                usedVertices.Add(originalTriangles[startIdx + 2]);
            }

            int vertexCount = usedVertices.Count;
            Dictionary<int, int> vertexRemap = new Dictionary<int, int>(vertexCount);
            List<Vector3> newVertices = new List<Vector3>(vertexCount);
            List<Vector3> newNormals = new List<Vector3>(vertexCount);
            List<Vector2> newUV = new List<Vector2>(vertexCount);

            int newIndex = 0;
            foreach (int oldIndex in usedVertices)
            {
                vertexRemap[oldIndex] = newIndex;
                newVertices.Add(originalVertices[oldIndex]);

                if (originalNormals.Length > oldIndex)
                    newNormals.Add(originalNormals[oldIndex]);

                if (originalUV.Length > oldIndex)
                    newUV.Add(originalUV[oldIndex]);

                newIndex++;
            }

            int triangleVertexCount = triangleIndices.Count * 3;
            List<int> newTriangles = new List<int>(triangleVertexCount);

            foreach (int triIndex in triangleIndices)
            {
                int startIdx = triIndex * 3;
                newTriangles.Add(vertexRemap[originalTriangles[startIdx]]);
                newTriangles.Add(vertexRemap[originalTriangles[startIdx + 1]]);
                newTriangles.Add(vertexRemap[originalTriangles[startIdx + 2]]);
            }

            Mesh newMesh = new Mesh();
            newMesh.vertices = newVertices.ToArray();
            newMesh.triangles = newTriangles.ToArray();

            if (newNormals.Count > 0)
                newMesh.normals = newNormals.ToArray();

            if (newUV.Count > 0)
                newMesh.uv = newUV.ToArray();

            newMesh.RecalculateBounds();

            if (newNormals.Count == 0)
                newMesh.RecalculateNormals();

            return newMesh;
        }
    }
}
