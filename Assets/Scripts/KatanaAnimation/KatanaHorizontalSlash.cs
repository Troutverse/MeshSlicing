using System;
using System.Collections;
using UnityEngine;

namespace KatanaAnimation
{
    /// <summary>
    /// 수평 베기 애니메이션 (왼쪽 → 오른쪽)
    /// - 순수하게 수평으로만 이동
    /// - 회전은 수평 자세 유지
    /// </summary>
    public class KatanaHorizontalSlash : MonoBehaviour
    {
        [Header("Display Position (전시 위치)")]
        [SerializeField] private Vector3 _displayPosition = new Vector3(5f, 2f, 0f);
        [SerializeField] private Vector3 _displayRotation = new Vector3(45f, 0f, 0f);

        [Header("Horizontal Slash Start (수평 베기 시작 - 왼쪽)")]
        [SerializeField] private Vector3 _slashStartPosition = new Vector3(-1.5f, 1.5f, 0f);
        [SerializeField] private Vector3 _slashStartRotation = new Vector3(0f, 0f, 90f);

        [Header("Horizontal Slash End (수평 베기 끝 - 오른쪽)")]
        [SerializeField] private Vector3 _slashEndPosition = new Vector3(1.5f, 1.5f, 0f);
        [SerializeField] private Vector3 _slashEndRotation = new Vector3(0f, 0f, 90f);

        [Header("Timing")]
        [Tooltip("베기 애니메이션 시간 (초)")]
        [SerializeField] private float _slashDuration = 0.25f;

        [Tooltip("베기 완료 후 정지 시간 (초)")]
        [SerializeField] private float _holdDuration = 0.1f;

        [Tooltip("전시 위치로 복귀 시간 (초)")]
        [SerializeField] private float _returnDuration = 0.2f;

        [Header("Animation Curves")]
        [Tooltip("위치 이동 곡선")]
        [SerializeField] private AnimationCurve _positionCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Coroutine _currentSlashCoroutine = null;

        void Start()
        {
            transform.position = _displayPosition;
            transform.rotation = Quaternion.Euler(_displayRotation);
        }

        /// <summary>
        /// 수평 베기 실행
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
        /// 베기 시퀀스
        /// </summary>
        private IEnumerator SlashSequence(Action onComplete)
        {
            // 1. 베기 시작 위치로 순간이동
            transform.position = _slashStartPosition;
            transform.rotation = Quaternion.Euler(_slashStartRotation);

            Debug.Log("⚡ 수평 베기 위치로 이동");

            // 2. 수평 베기 애니메이션 (왼쪽 → 오른쪽)
            yield return StartCoroutine(SlashAnimation());

            // 3. 잠깐 정지
            yield return new WaitForSeconds(_holdDuration);

            // 4. 전시 위치로 복귀
            yield return StartCoroutine(ReturnToDisplay());

            Debug.Log("🏠 전시 위치 복귀 완료 (수평)");

            _currentSlashCoroutine = null;
            onComplete?.Invoke();
        }

        /// <summary>
        /// 수평 베기 애니메이션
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

                float posT = _positionCurve.Evaluate(t);

                // 수평 이동 (왼쪽 → 오른쪽)
                transform.position = Vector3.Lerp(startPos, endPos, posT);

                // 회전은 수평 자세 유지 (거의 변화 없음)
                transform.rotation = Quaternion.Slerp(startRot, endRot, posT);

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

            // 베기 시작 (파랑 - 왼쪽)
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(_slashStartPosition, 0.2f);
            DrawLabel(_slashStartPosition, "수평 시작 ←");

            // 베기 끝 (빨강 - 오른쪽)
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_slashEndPosition, 0.2f);
            DrawLabel(_slashEndPosition, "수평 끝 →");

            // 수평 경로 (시안색)
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(_slashStartPosition, _slashEndPosition);

            // 중간 지점 표시
            Vector3 midPoint = (_slashStartPosition + _slashEndPosition) / 2f;
            Gizmos.DrawWireSphere(midPoint, 0.1f);

            // Y축 일직선 강조 (수평임을 표시)
            Gizmos.color = Color.yellow;
            float y = _slashStartPosition.y;
            Gizmos.DrawLine(new Vector3(-2f, y, 0f), new Vector3(2f, y, 0f));
        }

        private void DrawLabel(Vector3 position, string text)
        {
#if UNITY_EDITOR
            UnityEditor.Handles.Label(position + Vector3.up * 0.3f, text);
#endif
        }
    }
}