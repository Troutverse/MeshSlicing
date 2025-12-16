using System.Collections.Generic;
using UnityEngine;

namespace KatanaSlice.KatanaRay
{
    /// <summary>
    /// 칼날의 Ray 감지
    /// - Front Ray: 칼의 앞면
    /// - Back Ray: 칼의 뒷면
    /// - 하나라도 Hit 시 타겟 추적 시작
    /// </summary>
    public class KatanaRaycaster : MonoBehaviour
    {
        [SerializeField] private Transform _katanaRay;
        [SerializeField] private float _katanaRayLength = 1.5f;
        [SerializeField] private LayerMask _sliceTargetLayer = -1;

        // Hit 데이터
        public List<int> HitTriangles { get; private set; } = new List<int>();
        public Dictionary<int, Vector3> FrontHitDic { get; private set; } = new Dictionary<int, Vector3>();
        public Dictionary<int, Vector3> BackHitDic { get; private set; } = new Dictionary<int, Vector3>();
        public List<Vector3> FrontHitPoints { get; private set; } = new List<Vector3>();
        public List<Vector3> BackHitPoints { get; private set; } = new List<Vector3>();

        // ⭐ 타겟 추적 (public으로!)
        public GameObject CurrentTarget { get; private set; }
        public bool HasFrontHit { get; private set; }
        public bool HasBackHit { get; private set; }

        void Update()
        {
            // 프레임 시작 시 초기화
            HasFrontHit = false;
            HasBackHit = false;

            CastFrontRay();
            CastBackRay();
        }

        private void CastFrontRay()
        {
            Ray frontRay = new Ray(_katanaRay.position, _katanaRay.forward);
            RaycastHit frontHit;

            if (Physics.Raycast(frontRay, out frontHit, _katanaRayLength, _sliceTargetLayer))
            {
                HasFrontHit = true;
                ProcessHit(frontHit, FrontHitDic, FrontHitPoints);
            }
        }

        private void CastBackRay()
        {
            Vector3 backRayStartPoint = _katanaRay.position + _katanaRay.forward * _katanaRayLength;
            Vector3 backDirection = -_katanaRay.forward;
            Ray backRay = new Ray(backRayStartPoint, backDirection);
            RaycastHit backHit;

            if (Physics.Raycast(backRay, out backHit, _katanaRayLength, _sliceTargetLayer))
            {
                HasBackHit = true;
                ProcessHit(backHit, BackHitDic, BackHitPoints);
            }
        }

        private void ProcessHit(RaycastHit hit, Dictionary<int, Vector3> hitDataDict, List<Vector3> hitPointsList)
        {
            GameObject hitObject = hit.collider.gameObject;

            // CurrentTarget 설정
            if (CurrentTarget == null)
            {
                CurrentTarget = hitObject;
                Debug.Log($"🎯 새 타겟: {hitObject.name}");
            }
            else if (CurrentTarget != hitObject)
            {
                // 다른 오브젝트는 무시 (현재 타겟에만 집중)
                return;
            }

            int triIndex = hit.triangleIndex;

            if (!HitTriangles.Contains(triIndex))
            {
                HitTriangles.Add(triIndex);
            }

            if (!hitDataDict.ContainsKey(triIndex))
            {
                hitDataDict[triIndex] = hit.point;
                hitPointsList.Add(hit.point);
            }
        }

        public void ClearPath()
        {
            HitTriangles.Clear();
            FrontHitDic.Clear();
            BackHitDic.Clear();
            FrontHitPoints.Clear();
            BackHitPoints.Clear();
            CurrentTarget = null;
            HasFrontHit = false;
            HasBackHit = false;
        }

        private void OnDrawGizmos()
        {
            if (_katanaRay == null) return;

            // Front Ray (노란색)
            Gizmos.color = Color.yellow;
            Vector3 rayStart = _katanaRay.position;
            Vector3 rayEnd = rayStart + _katanaRay.forward * _katanaRayLength;
            Gizmos.DrawLine(rayStart, rayEnd);
            Gizmos.DrawWireSphere(rayStart, 0.02f);

            // Back Ray (빨간색)
            Gizmos.color = Color.red;
            Vector3 backRayStart = _katanaRay.position + _katanaRay.forward * _katanaRayLength;
            Vector3 backRayEnd = backRayStart - _katanaRay.forward * _katanaRayLength;
            Gizmos.DrawLine(backRayStart, backRayEnd);
            Gizmos.DrawWireSphere(backRayStart, 0.02f);

            // 현재 타겟 표시 (초록색 박스)
            if (CurrentTarget != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireCube(CurrentTarget.transform.position, CurrentTarget.transform.localScale);
            }

            // ⭐⭐⭐ Hit된 삼각형 그리기 (Cyan 색) ⭐⭐⭐
            if (CurrentTarget != null && HitTriangles.Count > 0)
            {
                MeshFilter meshFilter = CurrentTarget.GetComponent<MeshFilter>();
                if (meshFilter != null && meshFilter.sharedMesh != null)
                {
                    Mesh mesh = meshFilter.sharedMesh;
                    Vector3[] vertices = mesh.vertices;
                    int[] triangles = mesh.triangles;
                    Transform meshTransform = CurrentTarget.transform;

                    Gizmos.color = Color.cyan;

                    foreach (int triIdx in HitTriangles)
                    {
                        if (triIdx < 0 || triIdx >= triangles.Length / 3) continue;

                        int v0 = triangles[triIdx * 3 + 0];
                        int v1 = triangles[triIdx * 3 + 1];
                        int v2 = triangles[triIdx * 3 + 2];

                        Vector3 p0 = meshTransform.TransformPoint(vertices[v0]);
                        Vector3 p1 = meshTransform.TransformPoint(vertices[v1]);
                        Vector3 p2 = meshTransform.TransformPoint(vertices[v2]);

                        Gizmos.DrawLine(p0, p1);
                        Gizmos.DrawLine(p1, p2);
                        Gizmos.DrawLine(p2, p0);
                    }
                }
            }

            // ⭐⭐⭐ Front Hit Points (파란색 구) ⭐⭐⭐
            Gizmos.color = Color.blue;
            foreach (Vector3 point in FrontHitPoints)
            {
                Gizmos.DrawSphere(point, 0.02f);
            }

            // ⭐⭐⭐ Back Hit Points (빨간색 구) ⭐⭐⭐
            Gizmos.color = Color.red;
            foreach (Vector3 point in BackHitPoints)
            {
                Gizmos.DrawSphere(point, 0.02f);
            }
        }
    }
}