using System.Collections.Generic;
using UnityEngine;
using KatanaSlice.KatanaData;
using KatanaSlice.KatanaRay;
using KatanaSlice.KatanaMesh.Separation;
using KatanaSlice.KatanaBlade;

namespace KatanaSlice.KatanaCore
{
    /// <summary>
    /// 슬라이싱 작업의 중앙 관리자
    /// - 타겟 추적
    /// - Triangle 데이터 캐싱
    /// - 자동 슬라이스 트리거
    /// </summary>
    public class KatanaSliceManager : MonoBehaviour
    {
        public static KatanaSliceManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] private KatanaRaycaster _raycaster;
        [SerializeField] private KatanaSlicer _slicer;

        // Triangle 캐시 (성능 최적화)
        private Dictionary<int, KatanaCachedMeshData> _meshCache = new Dictionary<int, KatanaCachedMeshData>();

        // 관통 추적
        private KatanaPenetrationTracker _penetrationTracker;

        // 현재 슬라이스 컨텍스트
        private KatanaSliceContext _currentContext;

        void Awake()
        {
            // 싱글톤
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            // 관통 추적기 초기화
            _penetrationTracker = new KatanaPenetrationTracker();
            _penetrationTracker.OnPenetrationCompleted += OnPenetrationCompleted;
        }

        void Update()
        {
            if (_raycaster == null) return;

            // Raycaster 상태 확인
            bool hasFrontHit = _raycaster.HasFrontHit;
            bool hasBackHit = _raycaster.HasBackHit;
            GameObject currentTarget = _raycaster.CurrentTarget;

            // 관통 상태 업데이트
            _penetrationTracker.UpdateState(hasFrontHit, hasBackHit, currentTarget);
        }

        /// <summary>
        /// 관통 완료 시 자동 호출
        /// </summary>
        private void OnPenetrationCompleted(GameObject target)
        {
            if (target == null)
            {
                Debug.LogError("❌ Target이 null입니다!");
                return;
            }

            Debug.Log($"🔪 관통 완료, 자동 슬라이스 시작: {target.name}");

            // 자동 슬라이스 실행
            ExecuteAutoSlice(target);
        }

        /// <summary>
        /// 자동 슬라이스 실행
        /// </summary>
        private void ExecuteAutoSlice(GameObject target)
        {
            // 1. Context 준비
            _currentContext = PrepareContext(target);

            // 2. 데이터 검증
            if (!ValidateSliceData(_currentContext))
            {
                Debug.LogWarning("⚠️ 슬라이스 데이터 검증 실패");
                ClearCurrentSlice();
                return;
            }

            // 3. 그룹핑
            _currentContext.Grouper.PerformGrouping(
                _currentContext.Triangles,
                _currentContext.HitTriangles
            );

            // 4. 그룹 검증
            if (_currentContext.Grouper.GroupA.Count == 0 || _currentContext.Grouper.GroupB.Count == 0)
            {
                Debug.LogWarning("⚠️ 그룹핑 실패 (한쪽 그룹이 비어있음)");
                ClearCurrentSlice();
                return;
            }

            // 5. 슬라이스 실행
            try
            {
                var (objA, objB) = _slicer.ExecuteSlice(_currentContext);

                if (objA != null && objB != null)
                {
                    Debug.Log($"✅ 슬라이스 완료: {objA.name}, {objB.name}");

                    // 6. 원본 삭제
                    Destroy(target);
                }
                else
                {
                    Debug.LogError("❌ 슬라이스 실행 중 오류 발생");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"❌ 슬라이스 예외 발생: {e.Message}\n{e.StackTrace}");
            }

            // 7. 정리
            ClearCurrentSlice();
        }

        /// <summary>
        /// 슬라이스 컨텍스트 준비
        /// </summary>
        private KatanaSliceContext PrepareContext(GameObject target)
        {
            MeshFilter meshFilter = target.GetComponent<MeshFilter>();
            if (meshFilter == null)
            {
                Debug.LogError($"❌ MeshFilter가 없습니다: {target.name}");
                return null;
            }

            // Triangle 데이터 가져오기 (캐시 활용)
            int instanceID = target.GetInstanceID();
            KatanaCachedMeshData cachedData = GetOrCreateMeshData(instanceID, meshFilter);

            // Context 생성
            KatanaSliceContext context = new KatanaSliceContext
            {
                Target = target,
                Triangles = new List<Triangle>(cachedData.Triangles),
                Grouper = new MeshGrouper(),
                FrontHitPoints = new List<Vector3>(_raycaster.FrontHitPoints),
                BackHitPoints = new List<Vector3>(_raycaster.BackHitPoints),
                FrontHitDic = new Dictionary<int, Vector3>(_raycaster.FrontHitDic),
                BackHitDic = new Dictionary<int, Vector3>(_raycaster.BackHitDic),
                HitTriangles = new List<int>(_raycaster.HitTriangles)
            };

            return context;
        }

        /// <summary>
        /// Triangle 데이터 캐싱 (중복 계산 방지)
        /// </summary>
        private KatanaCachedMeshData GetOrCreateMeshData(int instanceID, MeshFilter meshFilter)
        {
            // 캐시에 있으면 반환
            if (_meshCache.ContainsKey(instanceID))
            {
                Debug.Log($"📦 Triangle 캐시 사용: {instanceID}");
                return _meshCache[instanceID];
            }

            // 새로 생성
            Debug.Log($"🔨 Triangle 데이터 생성 중: {meshFilter.gameObject.name}");
            KatanaCachedMeshData data = new KatanaCachedMeshData();
            data.Triangles = BuildTriangleData(meshFilter);
            data.OriginalVertices = meshFilter.sharedMesh.vertices;
            data.OriginalTriangles = meshFilter.sharedMesh.triangles;

            _meshCache[instanceID] = data;
            return data;
        }

        /// <summary>
        /// Triangle 데이터 생성 (KatanaSlicer의 SetTriangle 로직)
        /// </summary>
        private List<Triangle> BuildTriangleData(MeshFilter meshFilter)
        {
            Mesh mesh = meshFilter.sharedMesh;
            int[] triangles = mesh.triangles;
            Vector3[] vertices = mesh.vertices;
            Transform meshTransform = meshFilter.transform;

            List<Triangle> triangleList = new List<Triangle>();
            int triangleCount = triangles.Length / 3;

            // Triangle 생성
            for (int i = 0; i < triangleCount; i++)
            {
                int v0 = triangles[i * 3 + 0];
                int v1 = triangles[i * 3 + 1];
                int v2 = triangles[i * 3 + 2];
                triangleList.Add(new Triangle(v0, v1, v2));
            }

            // Neighbor 설정
            Dictionary<EdgeKey, List<int>> edgeToTriangles = new Dictionary<EdgeKey, List<int>>();

            for (int triIdx = 0; triIdx < triangleList.Count; triIdx++)
            {
                Triangle tri = triangleList[triIdx];
                EdgeKey[] edges = new EdgeKey[]
                {
                    new EdgeKey(meshTransform.TransformPoint(vertices[tri.v0]), meshTransform.TransformPoint(vertices[tri.v1])),
                    new EdgeKey(meshTransform.TransformPoint(vertices[tri.v1]), meshTransform.TransformPoint(vertices[tri.v2])),
                    new EdgeKey(meshTransform.TransformPoint(vertices[tri.v2]), meshTransform.TransformPoint(vertices[tri.v0]))
                };

                for (int edgeIdx = 0; edgeIdx < 3; edgeIdx++)
                {
                    EdgeKey edge = edges[edgeIdx];
                    if (!edgeToTriangles.ContainsKey(edge))
                    {
                        edgeToTriangles[edge] = new List<int>();
                    }
                    edgeToTriangles[edge].Add(triIdx);
                }
            }

            for (int triIdx = 0; triIdx < triangleList.Count; triIdx++)
            {
                Triangle tri = triangleList[triIdx];
                EdgeKey[] edges = new EdgeKey[]
                {
                    new EdgeKey(meshTransform.TransformPoint(vertices[tri.v0]), meshTransform.TransformPoint(vertices[tri.v1])),
                    new EdgeKey(meshTransform.TransformPoint(vertices[tri.v1]), meshTransform.TransformPoint(vertices[tri.v2])),
                    new EdgeKey(meshTransform.TransformPoint(vertices[tri.v2]), meshTransform.TransformPoint(vertices[tri.v0]))
                };

                for (int edgeIdx = 0; edgeIdx < 3; edgeIdx++)
                {
                    EdgeKey edge = edges[edgeIdx];
                    if (edgeToTriangles.ContainsKey(edge))
                    {
                        List<int> connectedTriangles = edgeToTriangles[edge];
                        foreach (int otherTriIdx in connectedTriangles)
                        {
                            if (otherTriIdx != triIdx)
                            {
                                tri.SetNeighbor(edgeIdx, otherTriIdx);
                                break;
                            }
                        }
                    }
                }
                triangleList[triIdx] = tri;
            }

            return triangleList;
        }

        /// <summary>
        /// 슬라이스 데이터 검증
        /// </summary>
        private bool ValidateSliceData(KatanaSliceContext context)
        {
            if (context == null)
            {
                Debug.LogWarning("Context가 null입니다");
                return false;
            }

            if (context.HitTriangles.Count < 2)
            {
                Debug.LogWarning($"Hit Triangle 개수 부족: {context.HitTriangles.Count} (최소 2개 필요)");
                return false;
            }

            if (context.FrontHitPoints.Count == 0 && context.BackHitPoints.Count == 0)
            {
                Debug.LogWarning("Hit Points가 없습니다");
                return false;
            }

            return true;
        }

        /// <summary>
        /// 현재 슬라이스 데이터 정리
        /// </summary>
        private void ClearCurrentSlice()
        {
            _raycaster.ClearPath();
            _currentContext = null;
            _slicer.ClearLastContext();
        }

        /// <summary>
        /// 캐시 초기화 (메모리 관리)
        /// </summary>
        public void ClearCache()
        {
            _meshCache.Clear();
            Debug.Log("🗑️ Triangle 캐시 초기화");
        }

        void OnDestroy()
        {
            if (_penetrationTracker != null)
            {
                _penetrationTracker.OnPenetrationCompleted -= OnPenetrationCompleted;
            }
        }
    }
}