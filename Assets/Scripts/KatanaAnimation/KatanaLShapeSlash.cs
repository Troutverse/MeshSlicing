using System;
using System.Collections;
using UnityEngine;

namespace KatanaAnimation
{
    /// <summary>
    /// L자 베기 애니메이션 (수직 → 수평)
    /// - 1단계: 위에서 중간까지 수직 하강
    /// - 2단계: 꺾이는 지점에서 90도 회전
    /// - 3단계: 오른쪽으로 수평 이동
    /// </summary>
    public class KatanaLShapeSlash : MonoBehaviour
    {
        [Header("Display Position (전시 위치)")]
        [SerializeField] private Vector3 _displayPosition = new Vector3(5f, 2f, 0f);
        [SerializeField] private Vector3 _displayRotation = new Vector3(45f, 0f, 0f);

        [Header("L-Shape Path (L자 경로)")]
        [Tooltip("시작 지점 (위)")]
        [SerializeField] private Vector3 _startPosition = new Vector3(0f, 3f, 0f);
        [SerializeField] private Vector3 _startRotation = new Vector3(0f, 0f, 0f);

        [Tooltip("꺾이는 지점 (중간)")]
        [SerializeField] private Vector3 _cornerPosition = new Vector3(0f, 1.5f, 0f);
        [SerializeField] private Vector3 _cornerRotation = new Vector3(0f, 0f, 0f);

        [Tooltip("끝 지점 (오른쪽)")]
        [SerializeField] private Vector3 _endPosition = new Vector3(1.5f, 1.5f, 0f);
        [SerializeField] private Vector3 _endRotation = new Vector3(0f, 0f, 90f);

        [Header("Timing")]
        [Tooltip("수직 하강 시간 (초)")]
        [SerializeField] private float _verticalDuration = 0.2f;

        [Tooltip("꺾이는 지점 정지 시간 (초)")]
        [SerializeField] private float _cornerPauseDuration = 0.05f;

        [Tooltip("수평 이동 시간 (초)")]
        [SerializeField] private float _horizontalDuration = 0.25f;

        [Tooltip("끝 지점 정지 시간 (초)")]
        [SerializeField] private float _holdDuration = 0.1f;

        [Tooltip("전시 위치로 복귀 시간 (초)")]
        [SerializeField] private float _returnDuration = 0.2f;

        [Header("Animation Curves")]
        [Tooltip("수직 하강 곡선")]
        [SerializeField] private AnimationCurve _verticalCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Tooltip("수평 이동 곡선")]
        [SerializeField] private AnimationCurve _horizontalCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Tooltip("회전 곡선")]
        [SerializeField] private AnimationCurve _rotationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Coroutine _currentSlashCoroutine = null;

        void Start()
        {
            transform.position = _displayPosition;
            transform.rotation = Quaternion.Euler(_displayRotation);
        }

        /// <summary>
        /// L자 베기 실행
        /// </summary>
        public void ExecuteSlash(Action onComplete = null)
        {
            if (_currentSlashCoroutine != null)
            {
                Debug.LogWarning("⚠️ 이미 애니메이션 실행 중!");
                return;
            }

            _currentSlashCoroutine = StartCoroutine(SlashSequence(onComplete));
        }

        /// <summary>
        /// L자 베기 시퀀스
        /// </summary>
        private IEnumerator SlashSequence(Action onComplete)
        {
            // 1. 시작 위치로 순간이동
            transform.position = _startPosition;
            transform.rotation = Quaternion.Euler(_startRotation);

            Debug.Log("⚡ L자 베기 시작 위치로 이동");

            // 2. 수직 하강 (위 → 중간)
            yield return StartCoroutine(VerticalSlash());

            // 3. 꺾이는 지점에서 잠깐 정지
            yield return new WaitForSeconds(_cornerPauseDuration);

            // 4. 수평 이동 (중간 → 오른쪽)
            yield return StartCoroutine(HorizontalSlash());

            // 5. 끝 지점에서 정지
            yield return new WaitForSeconds(_holdDuration);

            // 6. 전시 위치로 복귀
            yield return StartCoroutine(ReturnToDisplay());

            Debug.Log("🏠 전시 위치 복귀 완료 (L자)");

            _currentSlashCoroutine = null;
            onComplete?.Invoke();
        }

        /// <summary>
        /// 1단계: 수직 하강 (위 → 중간)
        /// </summary>
        private IEnumerator VerticalSlash()
        {
            float elapsedTime = 0f;
            Vector3 startPos = _startPosition;
            Vector3 endPos = _cornerPosition;
            Quaternion startRot = Quaternion.Euler(_startRotation);
            Quaternion endRot = Quaternion.Euler(_cornerRotation);

            while (elapsedTime < _verticalDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / _verticalDuration;

                float posT = _verticalCurve.Evaluate(t);
                float rotT = _rotationCurve.Evaluate(t);

                // 수직 하강
                transform.position = Vector3.Lerp(startPos, endPos, posT);
                transform.rotation = Quaternion.Slerp(startRot, endRot, rotT);

                yield return null;
            }

            // 최종 위치 보정
            transform.position = endPos;
            transform.rotation = endRot;

            Debug.Log("🔽 수직 하강 완료 → 꺾이는 지점");
        }

        /// <summary>
        /// 2단계: 수평 이동 (중간 → 오른쪽)
        /// </summary>
        private IEnumerator HorizontalSlash()
        {
            float elapsedTime = 0f;
            Vector3 startPos = _cornerPosition;
            Vector3 endPos = _endPosition;
            Quaternion startRot = Quaternion.Euler(_cornerRotation);
            Quaternion endRot = Quaternion.Euler(_endRotation);

            while (elapsedTime < _horizontalDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / _horizontalDuration;

                float posT = _horizontalCurve.Evaluate(t);
                float rotT = _rotationCurve.Evaluate(t);

                // 수평 이동 (오른쪽으로)
                transform.position = Vector3.Lerp(startPos, endPos, posT);
                transform.rotation = Quaternion.Slerp(startRot, endRot, rotT);

                yield return null;
            }

            // 최종 위치 보정
            transform.position = endPos;
            transform.rotation = endRot;

            Debug.Log("➡️ 수평 이동 완료");
        }

        /// <summary>
        /// 전시 위치로 복귀
        /// </summary>
        private IEnumerator ReturnToDisplay()
        {
            float elapsedTime = 0f;
            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;
            Vector3 endPos = _displayPosition;
            Quaternion endRot = Quaternion.Euler(_displayRotation);

            while (elapsedTime < _returnDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / _returnDuration;

                transform.position = Vector3.Lerp(startPos, endPos, t);
                transform.rotation = Quaternion.Slerp(startRot, endRot, t);

                yield return null;
            }

            transform.position = endPos;
            transform.rotation = endRot;
        }

        /// <summary>
        /// 강제 중단
        /// </summary>
        public void ForceStop()
        {
            if (_currentSlashCoroutine != null)
            {
                StopCoroutine(_currentSlashCoroutine);
                _currentSlashCoroutine = null;
            }

            transform.position = _displayPosition;
            transform.rotation = Quaternion.Euler(_displayRotation);
        }

        // ========== Gizmo ==========

        void OnDrawGizmosSelected()
        {
            // 전시 위치 (초록)
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(_displayPosition, 0.2f);
            DrawLabel(_displayPosition, "전시");

            // 시작 지점 (파랑 - 위)
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(_startPosition, 0.2f);
            DrawLabel(_startPosition, "시작 ↑");

            // 꺾이는 지점 (노랑 - 중간)
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(_cornerPosition, 0.25f);
            DrawLabel(_cornerPosition, "꺾임 ⌞");

            // 끝 지점 (빨강 - 오른쪽)
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_endPosition, 0.2f);
            DrawLabel(_endPosition, "끝 →");

            // 수직 경로 (파랑 선)
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(_startPosition, _cornerPosition);

            // 수평 경로 (빨강 선)
            Gizmos.color = Color.red;
            Gizmos.DrawLine(_cornerPosition, _endPosition);

            // L자 완전 경로 (흰색 굵은 선)
            Gizmos.color = Color.white;
            Gizmos.DrawLine(_startPosition, _cornerPosition);
            Gizmos.DrawLine(_cornerPosition, _endPosition);
        }

        private void DrawLabel(Vector3 position, string text)
        {
#if UNITY_EDITOR
            UnityEditor.Handles.Label(position + Vector3.up * 0.3f, text);
#endif
        }
    }
}