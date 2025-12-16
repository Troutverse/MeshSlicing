using System.Collections.Generic;
using UnityEngine;
using KatanaSlice.KatanaMesh.Separation;

namespace KatanaSlice.KatanaData
{
    /// <summary>
    /// 슬라이스 작업에 필요한 모든 데이터
    /// </summary>
    public class KatanaSliceContext
    {
        // 타겟 오브젝트
        public GameObject Target { get; set; }

        // Triangle 데이터
        public List<Triangle> Triangles { get; set; }

        // 그룹핑 담당
        public MeshGrouper Grouper { get; set; }

        // Hit 데이터
        public List<Vector3> FrontHitPoints { get; set; }
        public List<Vector3> BackHitPoints { get; set; }
        public Dictionary<int, Vector3> FrontHitDic { get; set; }
        public Dictionary<int, Vector3> BackHitDic { get; set; }
        public List<int> HitTriangles { get; set; }

        public KatanaSliceContext()
        {
            Grouper = new MeshGrouper();
            FrontHitPoints = new List<Vector3>();
            BackHitPoints = new List<Vector3>();
            FrontHitDic = new Dictionary<int, Vector3>();
            BackHitDic = new Dictionary<int, Vector3>();
            HitTriangles = new List<int>();
        }
    }
}