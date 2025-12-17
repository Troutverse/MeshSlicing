using UnityEngine;

namespace KatanaAnimation
{
    public class KatanaSlashController : MonoBehaviour
    {
        [Header("Slash Components")]
        [SerializeField] private KatanaVerticalSlash _verticalSlash;
        [SerializeField] private KatanaDiagonalSlash _diagonalSlash;
        [SerializeField] private KatanaLShapeSlash _lShapeSlash;
        [SerializeField] private KatanaHorizontalSlash _horizontalSlash;

        [Header("Target Spawn")]
        [Tooltip("생성할 Sphere Prefab")]
        [SerializeField] private GameObject _targetPrefab;

        [Tooltip("생성 위치")]
        [SerializeField] private Vector3 _spawnPosition = new Vector3(0f, 1.52f, 1.92f);

        [Tooltip("생성 회전")]
        [SerializeField] private Vector3 _spawnRotation = new Vector3(0f, 0f, 0f);

        private bool _isAnimating = false;
        private GameObject _currentTarget;

        void Update()
        {
            if (_isAnimating) return;

            // 스페이스바: 수직 베기
            if (Input.GetKeyDown(KeyCode.Space))
            {
                SpawnTargetAndSlash(StartVerticalSlash);
            }

            // Q 키: 대각선 베기
            if (Input.GetKeyDown(KeyCode.Q))
            {
                SpawnTargetAndSlash(StartDiagonalSlash);
            }

            // W 키: L자 베기
            if (Input.GetKeyDown(KeyCode.W))
            {
                SpawnTargetAndSlash(StartLShapeSlash);
            }

            // E 키: 수평 베기
            if (Input.GetKeyDown(KeyCode.E))
            {
                SpawnTargetAndSlash(StartHorizontalSlash);
            }
        }

        /// <summary>
        /// 타겟 생성 후 베기 실행
        /// </summary>
        private void SpawnTargetAndSlash(System.Action slashAction)
        {
            _currentTarget = Instantiate(
                _targetPrefab,
                _spawnPosition,
                Quaternion.Euler(_spawnRotation)
            );

            StartCoroutine(WaitAndSlash(slashAction));
        }

        private System.Collections.IEnumerator WaitAndSlash(System.Action slashAction)
        {
            yield return null;

            slashAction?.Invoke();
        }

        private void StartVerticalSlash()
        {
            _isAnimating = true;
            _verticalSlash.ExecuteSlash(() =>
            {
                _isAnimating = false;
                _currentTarget = null;
            });
        }

        private void StartDiagonalSlash()
        {
            _isAnimating = true;
            _diagonalSlash.ExecuteSlash(() =>
            {
                _isAnimating = false;
                _currentTarget = null;
            });
        }

        private void StartLShapeSlash()
        {
            _isAnimating = true;
            _lShapeSlash.ExecuteSlash(() =>
            {
                _isAnimating = false;
                _currentTarget = null;
            });
        }

        private void StartHorizontalSlash()
        {
            _isAnimating = true;
            _horizontalSlash.ExecuteSlash(() =>
            {
                _isAnimating = false;
                _currentTarget = null;
            });
        }

        public bool IsAnimating()
        {
            return _isAnimating;
        }


        void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(_spawnPosition, 0.5f);

#if UNITY_EDITOR
            UnityEditor.Handles.Label(_spawnPosition + Vector3.up * 0.7f, "타겟 생성 위치");
#endif
        }
    }
}