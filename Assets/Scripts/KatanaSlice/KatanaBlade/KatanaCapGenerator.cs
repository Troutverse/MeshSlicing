using System.Collections.Generic;
using UnityEngine;
using KatanaSlice.KatanaData;
using KatanaSlice.KatanaMesh.Find;

namespace KatanaSlice.KatanaBlade
{
    /// <summary>
    /// Cap 메시 생성 전담 클래스
    /// - CreateCapMesh: Front/Back Cap
    /// - CreateSideCapMesh: 시작/끝 Side Cap
    /// </summary>
    public static class KatanaCapGenerator
    {
        /// <summary>
        /// Cap 메시 생성 (Front 또는 Back)
        /// </summary>
        public static Mesh CreateCapMesh(
            HashSet<int> group,
            Dictionary<int, Vector3> hitData,
            List<(Vector3, Vector3)> boundaryEdges,
            Transform meshTransform,
            List<Vector3> orderedHitPoints,
            List<Triangle> triangles,
            Mesh originalMesh)
        {
            if (boundaryEdges.Count == 0) return null;

            // World 좌표를 Local 좌표로 변환
            List<(Vector3, Vector3)> localBoundaryEdges = new List<(Vector3, Vector3)>();
            foreach (var edge in boundaryEdges)
            {
                Vector3 localP1 = meshTransform.InverseTransformPoint(edge.Item1);
                Vector3 localP2 = meshTransform.InverseTransformPoint(edge.Item2);
                localBoundaryEdges.Add((localP1, localP2));
            }

            // HitPoints도 Local 좌표로 변환
            List<Vector3> localHitPoints = new List<Vector3>();
            foreach (var point in orderedHitPoints)
            {
                localHitPoints.Add(meshTransform.InverseTransformPoint(point));
            }

            // Group Center도 Local 좌표로
            Vector3 groupCenterWorld = FindGroupsCenter.FindGroupCenter(group, meshTransform.GetComponent<MeshFilter>(), triangles);
            Vector3 localGroupCenter = meshTransform.InverseTransformPoint(groupCenterWorld);

            List<Vector3> vertices = new List<Vector3>();
            List<int> triangleIndices = new List<int>();

            List<Vector3> boundaryChain = OrderBoundaryEdgesToChain(localBoundaryEdges);
            boundaryChain = AlignChainToHitPath(boundaryChain, localHitPoints);

            HashSet<string> createdTriangles = new HashSet<string>();
            StripTriangulate(vertices, triangleIndices, boundaryChain, localHitPoints, localGroupCenter, createdTriangles);

            if (vertices.Count == 0) return null;

            List<Vector2> uvs = GenerateUVs(vertices);
            Mesh mesh = new Mesh();
            mesh.vertices = vertices.ToArray();
            mesh.triangles = triangleIndices.ToArray();
            mesh.uv = uvs.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            return mesh;
        }

        /// <summary>
        /// Side Cap 메시 생성 (시작 또는 끝)
        /// </summary>
        public static Mesh CreateSideCapMesh(
            HashSet<int> group,
            List<(Vector3, Vector3)> frontBoundaryEdges,
            List<(Vector3, Vector3)> backBoundaryEdges,
            List<Vector3> frontHitPoints,
            List<Vector3> backHitPoints,
            Transform meshTransform,
            List<Triangle> triangles,
            Mesh originalMesh,
            bool isStartCap)
        {
            if (frontBoundaryEdges.Count == 0 || backBoundaryEdges.Count == 0) return null;
            if (frontHitPoints.Count == 0 || backHitPoints.Count == 0) return null;

            // World 좌표를 Local 좌표로 변환
            List<(Vector3, Vector3)> localFrontBoundaryEdges = new List<(Vector3, Vector3)>();
            foreach (var edge in frontBoundaryEdges)
            {
                Vector3 localP1 = meshTransform.InverseTransformPoint(edge.Item1);
                Vector3 localP2 = meshTransform.InverseTransformPoint(edge.Item2);
                localFrontBoundaryEdges.Add((localP1, localP2));
            }

            List<(Vector3, Vector3)> localBackBoundaryEdges = new List<(Vector3, Vector3)>();
            foreach (var edge in backBoundaryEdges)
            {
                Vector3 localP1 = meshTransform.InverseTransformPoint(edge.Item1);
                Vector3 localP2 = meshTransform.InverseTransformPoint(edge.Item2);
                localBackBoundaryEdges.Add((localP1, localP2));
            }

            List<Vector3> localFrontHitPoints = new List<Vector3>();
            foreach (var point in frontHitPoints)
            {
                localFrontHitPoints.Add(meshTransform.InverseTransformPoint(point));
            }

            List<Vector3> localBackHitPoints = new List<Vector3>();
            foreach (var point in backHitPoints)
            {
                localBackHitPoints.Add(meshTransform.InverseTransformPoint(point));
            }

            Vector3 groupCenterWorld = FindGroupsCenter.FindGroupCenter(group, meshTransform.GetComponent<MeshFilter>(), triangles);
            Vector3 localGroupCenter = meshTransform.InverseTransformPoint(groupCenterWorld);

            List<Vector3> vertices = new List<Vector3>();
            List<int> triangleIndices = new List<int>();

            List<Vector3> frontChain = OrderBoundaryEdgesToChain(localFrontBoundaryEdges);
            List<Vector3> backChain = OrderBoundaryEdgesToChain(localBackBoundaryEdges);

            if (frontChain.Count < 2 || backChain.Count < 2) return null;

            frontChain = AlignChainToHitPath(frontChain, localFrontHitPoints);
            backChain = AlignChainToHitPath(backChain, localBackHitPoints);

            Vector3 frontHitPoint, backHitPoint, frontBoundaryPoint, backBoundaryPoint;

            if (isStartCap)
            {
                frontHitPoint = localFrontHitPoints[0];
                backHitPoint = localBackHitPoints[0];
                frontBoundaryPoint = frontChain[0];
                backBoundaryPoint = backChain[0];
            }
            else
            {
                frontHitPoint = localFrontHitPoints[localFrontHitPoints.Count - 1];
                backHitPoint = localBackHitPoints[localBackHitPoints.Count - 1];
                frontBoundaryPoint = frontChain[frontChain.Count - 1];
                backBoundaryPoint = backChain[backChain.Count - 1];
            }

            AddCapTriangle(vertices, triangleIndices, frontBoundaryPoint, backBoundaryPoint, frontHitPoint, localGroupCenter);
            AddCapTriangle(vertices, triangleIndices, backBoundaryPoint, backHitPoint, frontHitPoint, localGroupCenter);

            if (vertices.Count == 0) return null;

            List<Vector2> uvs = GenerateUVs(vertices);
            Mesh mesh = new Mesh();
            mesh.vertices = vertices.ToArray();
            mesh.triangles = triangleIndices.ToArray();
            mesh.uv = uvs.ToArray();
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            return mesh;
        }

        // ========== 헬퍼 메서드들 ==========

        private static List<Vector3> AlignChainToHitPath(List<Vector3> boundaryChain, List<Vector3> hitPoints)
        {
            if (boundaryChain.Count < 2 || hitPoints.Count < 2) return boundaryChain;

            Vector3 hitStart = hitPoints[0];
            Vector3 hitEnd = hitPoints[hitPoints.Count - 1];
            float closedDist = Vector3.Distance(boundaryChain[0], boundaryChain[boundaryChain.Count - 1]);
            bool isClosed = closedDist < 0.01f;

            int closestToStart = 0, closestToEnd = 0;
            float minDistToStart = float.MaxValue, minDistToEnd = float.MaxValue;

            for (int i = 0; i < boundaryChain.Count; i++)
            {
                float distToStart = Vector3.Distance(boundaryChain[i], hitStart);
                float distToEnd = Vector3.Distance(boundaryChain[i], hitEnd);

                if (distToStart < minDistToStart)
                {
                    minDistToStart = distToStart;
                    closestToStart = i;
                }
                if (distToEnd < minDistToEnd)
                {
                    minDistToEnd = distToEnd;
                    closestToEnd = i;
                }
            }

            List<Vector3> result;

            if (isClosed)
            {
                List<Vector3> forwardArc = new List<Vector3>();
                List<Vector3> backwardArc = new List<Vector3>();

                int idx = closestToStart;
                int safetyCount = 0;
                while (safetyCount < boundaryChain.Count + 1)
                {
                    forwardArc.Add(boundaryChain[idx]);
                    if (idx == closestToEnd) break;
                    idx = (idx + 1) % boundaryChain.Count;
                    safetyCount++;
                }

                idx = closestToStart;
                safetyCount = 0;
                while (safetyCount < boundaryChain.Count + 1)
                {
                    backwardArc.Add(boundaryChain[idx]);
                    if (idx == closestToEnd) break;
                    idx = (idx - 1 + boundaryChain.Count) % boundaryChain.Count;
                    safetyCount++;
                }

                Vector3 hitDir = (hitEnd - hitStart).normalized;
                Vector3 forwardDir = forwardArc.Count >= 2 ? (forwardArc[forwardArc.Count - 1] - forwardArc[0]).normalized : Vector3.zero;
                Vector3 backwardDir = backwardArc.Count >= 2 ? (backwardArc[backwardArc.Count - 1] - backwardArc[0]).normalized : Vector3.zero;

                float forwardScore = Vector3.Dot(forwardDir, hitDir);
                float backwardScore = Vector3.Dot(backwardDir, hitDir);

                result = forwardScore >= backwardScore ? forwardArc : backwardArc;
            }
            else
            {
                result = new List<Vector3>();

                if (closestToStart <= closestToEnd)
                {
                    for (int i = closestToStart; i <= closestToEnd; i++)
                        result.Add(boundaryChain[i]);
                }
                else
                {
                    for (int i = closestToStart; i >= closestToEnd; i--)
                        result.Add(boundaryChain[i]);
                }
            }

            if (result.Count >= 2)
            {
                float distFirstToHitStart = Vector3.Distance(result[0], hitStart);
                float distLastToHitStart = Vector3.Distance(result[result.Count - 1], hitStart);

                if (distLastToHitStart < distFirstToHitStart)
                {
                    result.Reverse();
                }
            }

            return result;
        }

        private static void StripTriangulate(
            List<Vector3> vertices,
            List<int> triangles,
            List<Vector3> boundaryChain,
            List<Vector3> hitPoints,
            Vector3 groupCenter,
            HashSet<string> createdTriangles)
        {
            if (boundaryChain.Count == 0 || hitPoints.Count == 0) return;

            List<float> boundaryArcLength = new List<float>();
            List<float> hitArcLength = new List<float>();

            boundaryArcLength.Add(0);
            for (int i = 1; i < boundaryChain.Count; i++)
            {
                float dist = Vector3.Distance(boundaryChain[i - 1], boundaryChain[i]);
                boundaryArcLength.Add(boundaryArcLength[i - 1] + dist);
            }

            hitArcLength.Add(0);
            for (int i = 1; i < hitPoints.Count; i++)
            {
                float dist = Vector3.Distance(hitPoints[i - 1], hitPoints[i]);
                hitArcLength.Add(hitArcLength[i - 1] + dist);
            }

            float totalBoundaryLength = boundaryArcLength[boundaryArcLength.Count - 1];
            float totalHitLength = hitArcLength[hitArcLength.Count - 1];

            if (totalBoundaryLength < 0.0001f || totalHitLength < 0.0001f) return;

            int bIdx = 0, hIdx = 0;
            int bCount = boundaryChain.Count, hCount = hitPoints.Count;
            int maxIterations = bCount + hCount + 10, iterations = 0;

            while ((bIdx < bCount - 1 || hIdx < hCount - 1) && iterations < maxIterations)
            {
                iterations++;

                Vector3 bCurrent = boundaryChain[bIdx];
                Vector3 hCurrent = hitPoints[hIdx];

                bool advanceBoundary = false, advanceHit = false;

                if (bIdx >= bCount - 1)
                {
                    advanceHit = true;
                }
                else if (hIdx >= hCount - 1)
                {
                    advanceBoundary = true;
                }
                else
                {
                    float bProgress = boundaryArcLength[bIdx] / totalBoundaryLength;
                    float hProgress = hitArcLength[hIdx] / totalHitLength;
                    float bNextProgress = boundaryArcLength[bIdx + 1] / totalBoundaryLength;
                    float hNextProgress = hitArcLength[hIdx + 1] / totalHitLength;

                    float boundaryAdvanceDiff = Mathf.Abs(bNextProgress - hProgress);
                    float hitAdvanceDiff = Mathf.Abs(bProgress - hNextProgress);

                    if (boundaryAdvanceDiff < hitAdvanceDiff)
                    {
                        advanceBoundary = true;
                    }
                    else if (hitAdvanceDiff < boundaryAdvanceDiff)
                    {
                        advanceHit = true;
                    }
                    else
                    {
                        Vector3 bNext = boundaryChain[bIdx + 1];
                        Vector3 hNext = hitPoints[hIdx + 1];

                        float distBoundaryAdvance = Vector3.Distance(bNext, hCurrent);
                        float distHitAdvance = Vector3.Distance(bCurrent, hNext);

                        advanceBoundary = distBoundaryAdvance <= distHitAdvance;
                        advanceHit = !advanceBoundary;
                    }
                }

                if (advanceBoundary && bIdx < bCount - 1)
                {
                    Vector3 bNext = boundaryChain[bIdx + 1];
                    string key = GetTriangleKey(bCurrent, bNext, hCurrent);
                    if (!createdTriangles.Contains(key))
                    {
                        AddCapTriangle(vertices, triangles, bCurrent, bNext, hCurrent, groupCenter);
                        createdTriangles.Add(key);
                    }
                    bIdx++;
                }

                if (advanceHit && hIdx < hCount - 1)
                {
                    Vector3 hNext = hitPoints[hIdx + 1];
                    string key = GetTriangleKey(hCurrent, hNext, bCurrent);
                    if (!createdTriangles.Contains(key))
                    {
                        AddCapTriangle(vertices, triangles, bCurrent, hCurrent, hNext, groupCenter);
                        createdTriangles.Add(key);
                    }
                    hIdx++;
                }
            }
        }

        private static List<Vector3> OrderBoundaryEdgesToChain(List<(Vector3, Vector3)> edges)
        {
            if (edges.Count == 0) return new List<Vector3>();

            List<Vector3> chain = new List<Vector3>();
            HashSet<int> usedEdges = new HashSet<int>();

            chain.Add(edges[0].Item1);
            chain.Add(edges[0].Item2);
            usedEdges.Add(0);

            bool foundForward = true;
            while (foundForward && usedEdges.Count < edges.Count)
            {
                foundForward = false;
                Vector3 lastVertex = chain[chain.Count - 1];

                for (int i = 0; i < edges.Count; i++)
                {
                    if (usedEdges.Contains(i)) continue;

                    var edge = edges[i];
                    if (Vector3.Distance(edge.Item1, lastVertex) < 0.001f)
                    {
                        chain.Add(edge.Item2);
                        usedEdges.Add(i);
                        foundForward = true;
                        break;
                    }
                    else if (Vector3.Distance(edge.Item2, lastVertex) < 0.001f)
                    {
                        chain.Add(edge.Item1);
                        usedEdges.Add(i);
                        foundForward = true;
                        break;
                    }
                }
            }

            bool foundBackward = true;
            while (foundBackward && usedEdges.Count < edges.Count)
            {
                foundBackward = false;
                Vector3 firstVertex = chain[0];

                for (int i = 0; i < edges.Count; i++)
                {
                    if (usedEdges.Contains(i)) continue;

                    var edge = edges[i];
                    if (Vector3.Distance(edge.Item1, firstVertex) < 0.001f)
                    {
                        chain.Insert(0, edge.Item2);
                        usedEdges.Add(i);
                        foundBackward = true;
                        break;
                    }
                    else if (Vector3.Distance(edge.Item2, firstVertex) < 0.001f)
                    {
                        chain.Insert(0, edge.Item1);
                        usedEdges.Add(i);
                        foundBackward = true;
                        break;
                    }
                }
            }

            return chain;
        }

        private static string GetTriangleKey(Vector3 p0, Vector3 p1, Vector3 p2)
        {
            List<string> points = new List<string>
            {
                $"{p0.x:F3},{p0.y:F3},{p0.z:F3}",
                $"{p1.x:F3},{p1.y:F3},{p1.z:F3}",
                $"{p2.x:F3},{p2.y:F3},{p2.z:F3}"
            };
            points.Sort();
            return string.Join("|", points);
        }

        private static List<Vector2> GenerateUVs(List<Vector3> vertices)
        {
            List<Vector2> uvs = new List<Vector2>();
            if (vertices.Count == 0) return uvs;

            Vector3 min = vertices[0];
            Vector3 max = vertices[0];
            foreach (Vector3 v in vertices)
            {
                min = Vector3.Min(min, v);
                max = Vector3.Max(max, v);
            }

            Vector3 size = max - min;
            float maxSize = Mathf.Max(size.x, size.y, size.z, 0.001f);

            foreach (Vector3 v in vertices)
            {
                float u = (v.x - min.x) / maxSize;
                float vCoord = (v.z - min.z) / maxSize;
                uvs.Add(new Vector2(u, vCoord));
            }

            return uvs;
        }

        private static void AddCapTriangle(
            List<Vector3> vertices,
            List<int> triangles,
            Vector3 p0,
            Vector3 p1,
            Vector3 p2,
            Vector3 groupCenter)
        {
            Vector3 triCenter = (p0 + p1 + p2) / 3f;
            Vector3 tempNormal = Vector3.Cross(p1 - p0, p2 - p0).normalized;
            Vector3 outwardDir = (triCenter - groupCenter).normalized;
            bool shouldReverse = Vector3.Dot(tempNormal, outwardDir) < 0;

            int baseIdx = vertices.Count;
            vertices.Add(p0);
            vertices.Add(p1);
            vertices.Add(p2);

            if (!shouldReverse)
            {
                triangles.Add(baseIdx);
                triangles.Add(baseIdx + 1);
                triangles.Add(baseIdx + 2);
            }
            else
            {
                triangles.Add(baseIdx);
                triangles.Add(baseIdx + 2);
                triangles.Add(baseIdx + 1);
            }
        }
    }
}