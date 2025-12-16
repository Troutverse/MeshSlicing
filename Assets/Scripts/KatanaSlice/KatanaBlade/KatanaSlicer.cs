using KatanaSlice.KatanaMesh.Create;
using KatanaSlice.KatanaMesh.Find;
using KatanaSlice.KatanaMesh.Merge;
using KatanaSlice.KatanaMesh.Separation;
using KatanaSlice.KatanaData;
using System.Collections.Generic;
using UnityEngine;

namespace KatanaSlice.KatanaBlade
{
    /// <summary>
    /// 메시 슬라이싱 실행
    /// - Manager로부터 SliceContext를 받아서 실행
    /// - Start, Update 제거 (Manager가 관리)
    /// </summary>
    public class KatanaSlicer : MonoBehaviour
    {
        private float _markerSize = 0.02f;

        // Gizmo 표시용
        private List<(Vector3, Vector3)> _boundaryEdgesA_Front = new List<(Vector3, Vector3)>();
        private List<(Vector3, Vector3)> _boundaryEdgesA_Back = new List<(Vector3, Vector3)>();
        private List<(Vector3, Vector3)> _boundaryEdgesB_Front = new List<(Vector3, Vector3)>();
        private List<(Vector3, Vector3)> _boundaryEdgesB_Back = new List<(Vector3, Vector3)>();
        private List<int> _frontHitTriangles = new List<int>();
        private List<int> _backHitTriangles = new List<int>();

        // Gizmo 표시용 (임시)
        private KatanaSliceContext _lastContext;

        /// <summary>
        /// 슬라이스 실행 (Manager가 호출)
        /// </summary>
        public (GameObject, GameObject) ExecuteSlice(KatanaSliceContext context)
        {
            if (context == null || context.Target == null)
            {
                Debug.LogError("❌ Context 또는 Target이 null입니다!");
                return (null, null);
            }

            _lastContext = context;

            MeshFilter targetMesh = context.Target.GetComponent<MeshFilter>();
            if (targetMesh == null)
            {
                Debug.LogError("❌ MeshFilter가 없습니다!");
                return (null, null);
            }

            // Hit Triangle 분류
            (_frontHitTriangles, _backHitTriangles) = ClassifyHitTriangles(
                context.HitTriangles,
                context.FrontHitDic,
                context.BackHitDic
            );

            // 경계 찾기
            _boundaryEdgesA_Front = FindBoundary.FindGroupBoundary(
                context.Grouper.GroupA,
                _frontHitTriangles,
                context.Triangles,
                targetMesh.sharedMesh,
                targetMesh.transform
            );
            _boundaryEdgesA_Back = FindBoundary.FindGroupBoundary(
                context.Grouper.GroupA,
                _backHitTriangles,
                context.Triangles,
                targetMesh.sharedMesh,
                targetMesh.transform
            );
            _boundaryEdgesB_Front = FindBoundary.FindGroupBoundary(
                context.Grouper.GroupB,
                _frontHitTriangles,
                context.Triangles,
                targetMesh.sharedMesh,
                targetMesh.transform
            );
            _boundaryEdgesB_Back = FindBoundary.FindGroupBoundary(
                context.Grouper.GroupB,
                _backHitTriangles,
                context.Triangles,
                targetMesh.sharedMesh,
                targetMesh.transform
            );

            // 메시 분리
            Mesh meshA = MeshComposer.SeparateMeshFromGroup(context.Grouper.GroupA, targetMesh.sharedMesh);
            Mesh meshB = MeshComposer.SeparateMeshFromGroup(context.Grouper.GroupB, targetMesh.sharedMesh);

            // Cut Plane 생성
            Mesh cutPlaneA = CreateCutPlane.CreateCutPlaneMesh(
                context.FrontHitPoints,
                context.BackHitPoints,
                targetMesh.transform
            );
            Mesh cutPlaneB = CreateCutPlane.CreateCutPlaneMesh(
                context.FrontHitPoints,
                context.BackHitPoints,
                targetMesh.transform
            );

            // Cap 메시 생성 (KatanaCapGenerator 사용)
            Mesh capA_Front = KatanaCapGenerator.CreateCapMesh(
                context.Grouper.GroupA,
                context.FrontHitDic,
                _boundaryEdgesA_Front,
                targetMesh.transform,
                context.FrontHitPoints,
                context.Triangles,
                targetMesh.sharedMesh
            );

            Mesh capA_Back = KatanaCapGenerator.CreateCapMesh(
                context.Grouper.GroupA,
                context.BackHitDic,
                _boundaryEdgesA_Back,
                targetMesh.transform,
                context.BackHitPoints,
                context.Triangles,
                targetMesh.sharedMesh
            );

            Mesh capB_Front = KatanaCapGenerator.CreateCapMesh(
                context.Grouper.GroupB,
                context.FrontHitDic,
                _boundaryEdgesB_Front,
                targetMesh.transform,
                context.FrontHitPoints,
                context.Triangles,
                targetMesh.sharedMesh
            );

            Mesh capB_Back = KatanaCapGenerator.CreateCapMesh(
                context.Grouper.GroupB,
                context.BackHitDic,
                _boundaryEdgesB_Back,
                targetMesh.transform,
                context.BackHitPoints,
                context.Triangles,
                targetMesh.sharedMesh
            );

            // Side Cap 생성
            Mesh sideCapA_Start = KatanaCapGenerator.CreateSideCapMesh(
                context.Grouper.GroupA,
                _boundaryEdgesA_Front,
                _boundaryEdgesA_Back,
                context.FrontHitPoints,
                context.BackHitPoints,
                targetMesh.transform,
                context.Triangles,
                targetMesh.sharedMesh,
                true
            );

            Mesh sideCapA_End = KatanaCapGenerator.CreateSideCapMesh(
                context.Grouper.GroupA,
                _boundaryEdgesA_Front,
                _boundaryEdgesA_Back,
                context.FrontHitPoints,
                context.BackHitPoints,
                targetMesh.transform,
                context.Triangles,
                targetMesh.sharedMesh,
                false
            );

            Mesh sideCapB_Start = KatanaCapGenerator.CreateSideCapMesh(
                context.Grouper.GroupB,
                _boundaryEdgesB_Front,
                _boundaryEdgesB_Back,
                context.FrontHitPoints,
                context.BackHitPoints,
                targetMesh.transform,
                context.Triangles,
                targetMesh.sharedMesh,
                true
            );

            Mesh sideCapB_End = KatanaCapGenerator.CreateSideCapMesh(
                context.Grouper.GroupB,
                _boundaryEdgesB_Front,
                _boundaryEdgesB_Back,
                context.FrontHitPoints,
                context.BackHitPoints,
                targetMesh.transform,
                context.Triangles,
                targetMesh.sharedMesh,
                false
            );

            // 메시 병합
            meshA = MergeMesh.MergeMeshes(meshA, cutPlaneA);
            meshB = MergeMesh.MergeMeshes(meshB, cutPlaneB);

            if (capA_Front != null) meshA = MergeMesh.MergeMeshes(meshA, capA_Front);
            if (capA_Back != null) meshA = MergeMesh.MergeMeshes(meshA, capA_Back);
            if (sideCapA_Start != null) meshA = MergeMesh.MergeMeshes(meshA, sideCapA_Start);
            if (sideCapA_End != null) meshA = MergeMesh.MergeMeshes(meshA, sideCapA_End);

            if (capB_Front != null) meshB = MergeMesh.MergeMeshes(meshB, capB_Front);
            if (capB_Back != null) meshB = MergeMesh.MergeMeshes(meshB, capB_Back);
            if (sideCapB_Start != null) meshB = MergeMesh.MergeMeshes(meshB, sideCapB_Start);
            if (sideCapB_End != null) meshB = MergeMesh.MergeMeshes(meshB, sideCapB_End);

            // GameObject 생성
            GameObject objA = CreateMeshObjects.CreateMeshObject(meshA, "MeshA", targetMesh.transform);
            GameObject objB = CreateMeshObjects.CreateMeshObject(meshB, "MeshB", targetMesh.transform);

            // 슬라이스 가능하도록 설정
            SetupSliceableObject(objA);
            SetupSliceableObject(objB);

            return (objA, objB);
        }

        /// <summary>
        /// Hit Triangle 분류 (Front, Back)
        /// </summary>
        private (List<int>, List<int>) ClassifyHitTriangles(
            List<int> allHitTriangles,
            Dictionary<int, Vector3> frontHitDic,
            Dictionary<int, Vector3> backHitDic)
        {
            List<int> frontTriangles = new List<int>();
            List<int> backTriangles = new List<int>();

            foreach (int triIdx in allHitTriangles)
            {
                if (frontHitDic.ContainsKey(triIdx)) frontTriangles.Add(triIdx);
                if (backHitDic.ContainsKey(triIdx)) backTriangles.Add(triIdx);
            }

            return (frontTriangles, backTriangles);
        }

        /// <summary>
        /// 새로 생성된 조각을 슬라이스 가능하게 설정
        /// </summary>
        private void SetupSliceableObject(GameObject obj)
        {
            if (obj == null) return;

            // Tag 설정 (다시 자를 수 있도록)
            obj.tag = "Sliceable";

            // MeshCollider 수정
            MeshCollider mc = obj.GetComponent<MeshCollider>();
            if (mc != null)
            {
                mc.convex = true;  // ⭐ Convex로 변경!
            }

            // Rigidbody 추가 (중력)
            if (!obj.GetComponent<Rigidbody>())
            {
                Rigidbody rb = obj.AddComponent<Rigidbody>();
                rb.mass = 1f;
                rb.useGravity = true;
            }

            Debug.Log($"🔧 Sliceable 설정 완료: {obj.name}");
        }

        void OnDrawGizmos()
        {
            if (_lastContext == null) return;

            // ⭐ 삭제된 오브젝트 체크
            if (_lastContext.Target == null) return;

            MeshFilter meshFilter = _lastContext.Target.GetComponent<MeshFilter>();
            if (meshFilter == null || meshFilter.sharedMesh == null) return;

            Vector3[] vertices = meshFilter.sharedMesh.vertices;
            Transform meshTransform = _lastContext.Target.transform;

            // Front Hit Points (파란색)
            Gizmos.color = Color.blue;
            foreach (Vector3 point in _lastContext.FrontHitPoints)
            {
                Gizmos.DrawSphere(point, _markerSize);
            }

            // Back Hit Points (빨간색)
            Gizmos.color = Color.red;
            foreach (Vector3 point in _lastContext.BackHitPoints)
            {
                Gizmos.DrawSphere(point, _markerSize);
            }

            // Hit Triangles (청록색)
            Gizmos.color = Color.cyan;
            foreach (int triIdx in _lastContext.HitTriangles)
            {
                if (triIdx >= 0 && triIdx < _lastContext.Triangles.Count)
                {
                    DrawTriangle(triIdx, vertices, meshTransform, _lastContext.Triangles);
                }
            }

            // GroupA (파란색)
            Gizmos.color = Color.blue;
            foreach (int triIdx in _lastContext.Grouper.GroupA)
            {
                if (triIdx >= 0 && triIdx < _lastContext.Triangles.Count)
                {
                    DrawTriangle(triIdx, vertices, meshTransform, _lastContext.Triangles);
                }
            }

            // GroupB (빨간색)
            Gizmos.color = Color.red;
            foreach (int triIdx in _lastContext.Grouper.GroupB)
            {
                if (triIdx >= 0 && triIdx < _lastContext.Triangles.Count)
                {
                    DrawTriangle(triIdx, vertices, meshTransform, _lastContext.Triangles);
                }
            }
        }

        // ⭐ 추가
        public void ClearLastContext()
        {
            _lastContext = null;
        }

        private void DrawTriangle(int triIdx, Vector3[] vertices, Transform transform, List<Triangle> triangles)
        {
            Triangle tri = triangles[triIdx];
            Vector3 p0 = transform.TransformPoint(vertices[tri.v0]);
            Vector3 p1 = transform.TransformPoint(vertices[tri.v1]);
            Vector3 p2 = transform.TransformPoint(vertices[tri.v2]);

            Gizmos.DrawLine(p0, p1);
            Gizmos.DrawLine(p1, p2);
            Gizmos.DrawLine(p2, p0);
        }
    }
}