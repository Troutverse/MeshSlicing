using UnityEngine;
using System.Collections.Generic;
using KatanaSlice.KatanaData;

namespace KatanaSlice.KatanaMesh.Find
{
    public static class FindGroupsCenter 
    {
        public static Vector3 FindGroupCenter(HashSet<int> group, MeshFilter mesh, List<Triangle> triangles)
        {
            Vector3[] meshVertices = mesh.sharedMesh.vertices;
            Transform meshTransform = mesh.transform;

            Vector3 sum = Vector3.zero;
            int count = 0;

            foreach (int triIdx in group)
            {
                Triangle tri = triangles[triIdx];
                sum += meshTransform.TransformPoint(meshVertices[tri.v0]);
                sum += meshTransform.TransformPoint(meshVertices[tri.v1]);
                sum += meshTransform.TransformPoint(meshVertices[tri.v2]);
                count += 3;
            }

            return sum / count;
        }
    }
}