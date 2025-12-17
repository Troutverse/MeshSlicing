using System;
using System.Collections;
using UnityEngine;

namespace KatanaAnimation
{
    /// <summary>
    /// 검도 수직 베기 애니메이션
    /// - 전시 위치 → 베기 시작 위치 (순간이동)
    /// - 수직 베기 애니메이션 (위 → 아래, 회전 포함)
    /// - 전시 위치 복귀
    /// </summary>
    public class KatanaVerticalSlash : MonoBehaviour
    {
        [Header("Display Position (전시 위치)")]
        [SerializeField] private Vector3 _displayPosition = new Vector3(5f, 2f, 0f);
        [SerializeField] private Vector3 _displayRotation = new Vector3(45f, 0f, 0f);

        [Header("Slash Start (베기 시작)")]
        [SerializeField] private Vector3 _slashStartPosition = new Vector3(0f, 3f, 0f);
        [SerializeField] private Vector3 _slashStartRotation = new Vector3(0f, 0f, 0f);

        [Header("Slash End (베기 끝)")]
        [SerializeField] private Vector3 _slashEndPosition = new Vector3(0f, 0.5f, 0f);
        [SerializeField] private Vector3 _slashEndRotation = new Vector3(45f, 0f, 0f);

        [Header("Timing")]
        [Tooltip("베기 애니메이션 시간 (초)")]
        [SerializeField] private float _slashDuration = 0.3f;

        [Tooltip("베기 완료 후 정지 시간 (초)")]
        [SerializeField] private float _holdDuration = 0.1f;

        [Tooltip("전시 위치로 복귀 시간 (초)")]
        [SerializeField] private float _returnDuration = 0.2f;

        [Header("Animation Curves")]
        [Tooltip("위치 이동 곡선 (검도의 가속/감속)")]
        [SerializeField] private AnimationCurve _positionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        [Tooltip("회전 곡선 (손목 꺾임)")]
        [SerializeField] private AnimationCurve _rotationCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Coroutine _currentSlashCoroutine = null;

        void Start()
        {
            // 시작 시 전시 위치로 초기화
            transform.position = _displayPosition;
            transform.rotation = Quaternion.Euler(_displayRotation);
        }

        /// <summary>
        /// 수직 베기 실행
        /// </summary>
        /// <param name="onComplete">완료 콜백</param>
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
        /// 베기 시퀀스
        /// </summary>
        private IEnumerator SlashSequence(Action onComplete)
        {
            // 1. 베기 시작 위치로 순간이동
            transform.position = _slashStartPosition;
            transform.rotation = Quaternion.Euler(_slashStartRotation);

            Debug.Log("⚡ 베기 위치로 이동");

            // 2. 수직 베기 애니메이션 (위 → 아래)
            yield return StartCoroutine(SlashAnimation());

            // 3. 잠깐 정지
            yield return new WaitForSeconds(_holdDuration);

            // 4. 전시 위치로 복귀
            yield return StartCoroutine(ReturnToDisplay());

            Debug.Log("🏠 전시 위치 복귀 완료");

            _currentSlashCoroutine = null;
            onComplete?.Invoke();
        }

        /// <summary>
        /// 수직 베기 애니메이션 (검도 모션)
        /// </summary>
        private IEnumerator SlashAnimation()
        {
            float elapsedTime = 0f;
            Vector3 startPos = _slashStartPosition;
            Vector3 endPos = _slashEndPosition;
            Quaternion startRot = Quaternion.Euler(_slashStartRotation);
            Quaternion endRot = Quaternion.Euler(_slashEndRotation);

            while (elapsedTime < _slashDuration)
            {
                elapsedTime += Time.deltaTime;
                float t = elapsedTime / _slashDuration;

                // Curve 적용
                float posT = _positionCurve.Evaluate(t);
                float rotT = _rotationCurve.Evaluate(t);

                // 위치 보간 (위 → 아래)
                transform.position = Vector3.Lerp(startPos, endPos, posT);

                // 회전 보간 (검도 손목 꺾임)
                transform.rotation = Quaternion.Slerp(startRot, endRot, rotT);

                yield return null;
            }

            // 최종 위치 보정
            transform.position = endPos;
            transform.rotation = endRot;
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

            // 최종 위치 보정
            transform.position = endPos;
            transform.rotation = endRot;
        }

        /// <summary>
        /// 강제 중단 (필요시)
        /// </summary>
        public void ForceStop()
        {
            if (_currentSlashCoroutine != null)
            {
                StopCoroutine(_currentSlashCoroutine);
                _currentSlashCoroutine = null;
            }

            // 전시 위치로 복귀
            transform.position = _displayPosition;
            transform.rotation = Quaternion.Euler(_displayRotation);
        }

        // ========== Gizmo (Scene 뷰에서 위치 확인) ==========

        void OnDrawGizmosSelected()
        {
            // 전시 위치 (초록)
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(_displayPosition, 0.2f);
            DrawLabel(_displayPosition, "전시 위치");

            // 베기 시작 (파랑)
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(_slashStartPosition, 0.2f);
            DrawLabel(_slashStartPosition, "베기 시작");

            // 베기 끝 (빨강)
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_slashEndPosition, 0.2f);
            DrawLabel(_slashEndPosition, "베기 끝");

            // 베기 경로 (노랑 선)
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(_slashStartPosition, _slashEndPosition);
        }

        private void DrawLabel(Vector3 position, string text)
        {
#if UNITY_EDITOR
            UnityEditor.Handles.Label(position + Vector3.up * 0.3f, text);
#endif
        }
    }
}