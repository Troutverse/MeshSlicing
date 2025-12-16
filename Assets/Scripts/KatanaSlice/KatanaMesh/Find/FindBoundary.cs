using System.Collections.Generic;
using UnityEngine;
using KatanaSlice.KatanaData;

namespace KatanaSlice.KatanaMesh.Find
{
    public static class FindBoundary
    {
        public static List<(Vector3, Vector3)> FindGroupBoundary(
            HashSet<int> group,         
            List<int> hitTriangles,  
            List<Triangle> allTriangles,
            Mesh targetMesh,            
            Transform meshTransform)    
        {
            List<(Vector3, Vector3)> boundaryEdgesList = new List<(Vector3, Vector3)>();

            Vector3[] vertices = targetMesh.vertices;

            foreach (int triIdx in group)
            {
                if (triIdx < 0 || triIdx >= allTriangles.Count) continue;

                Triangle tri = allTriangles[triIdx];

                for (int edgeIdx = 0; edgeIdx < 3; edgeIdx++)
                {
                    int neighborIdx = tri.GetNeighbor(edgeIdx);

                    if (hitTriangles.Contains(neighborIdx))
                    {
                        int v0, v1;

                        switch (edgeIdx)
                        {
                            case 0: v0 = tri.v0; v1 = tri.v1; break;
                            case 1: v0 = tri.v1; v1 = tri.v2; break;
                            case 2: v0 = tri.v2; v1 = tri.v0; break;
                            default: continue;
                        }

                        Vector3 p0 = meshTransform.TransformPoint(vertices[v0]);
                        Vector3 p1 = meshTransform.TransformPoint(vertices[v1]);

                        boundaryEdgesList.Add((p0, p1));
                    }
                }
            }

            return boundaryEdgesList;
        }
    }
}