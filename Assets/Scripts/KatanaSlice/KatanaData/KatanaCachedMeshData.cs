using System;
using System.Collections.Generic;
using UnityEngine;
using KatanaSlice.KatanaData;

namespace KatanaSlice.KatanaData
{
    /// <summary>
    /// 메시의 Triangle 데이터 캐시
    /// - 중복 계산 방지
    /// - 성능 최적화
    /// </summary>
    public class KatanaCachedMeshData
    {
        public List<Triangle> Triangles { get; set; }
        public Vector3[] OriginalVertices { get; set; }
        public int[] OriginalTriangles { get; set; }
        public DateTime CachedTime { get; set; }
        public Transform MeshTransform { get; set; }
        public KatanaCachedMeshData()
        {
            Triangles = new List<Triangle>();
            CachedTime = DateTime.Now;
        }
    }
}