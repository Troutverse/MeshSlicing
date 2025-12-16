using UnityEngine;
using KatanaSlice.KatanaData;

namespace KatanaSlice.KatanaRay
{
    /// <summary>
    /// Ray 기반 관통 상태 추적
    /// - Front 또는 Back Ray 중 하나라도 Hit → 타겟 등록
    /// - 둘 다 Miss → 관통 완료
    /// </summary>
    public class KatanaPenetrationTracker
    {
        private KatanaPenetrationData _data = new KatanaPenetrationData();

        // 이벤트: 관통 완료 시 발생
        public event System.Action<GameObject> OnPenetrationCompleted;

        /// <summary>
        /// 매 프레임 상태 업데이트
        /// </summary>
        /// <param name="hasFrontHit">Front Ray Hit 여부</param>
        /// <param name="hasBackHit">Back Ray Hit 여부</param>
        /// <param name="currentTarget">현재 Hit한 타겟</param>
        public void UpdateState(bool hasFrontHit, bool hasBackHit, GameObject currentTarget)
        {
            bool hasAnyHit = hasFrontHit || hasBackHit;

            // Case 1: Hit 중 (Front 또는 Back)
            if (hasAnyHit && currentTarget != null)
            {
                // 새로운 타겟 진입
                if (_data.Target == null)
                {
                    _data.Activate(currentTarget);
                    Debug.Log($"🎯 타겟 등록: {currentTarget.name}");
                }
                // 같은 타겟 계속 Hit
                else if (_data.Target == currentTarget)
                {
                    _data.FrameCount++;
                }
                // 다른 타겟으로 전환 (이전 것 무시)
                else
                {
                    Debug.LogWarning($"⚠️ 타겟 전환: {_data.Target.name} → {currentTarget.name}");
                    _data.Activate(currentTarget);
                }
            }
            // Case 2: 둘 다 Miss → 관통 완료
            else if (!hasAnyHit && _data.IsActive)
            {
                // 최소 프레임 체크 (너무 짧은 관통 무시)
                if (_data.FrameCount >= 2)
                {
                    Debug.Log($"✅ 관통 완료: {_data.Target.name} ({_data.FrameCount} frames)");
                    OnPenetrationCompleted?.Invoke(_data.Target);
                }
                else
                {
                    Debug.LogWarning($"⚠️ 관통 시간 부족: {_data.FrameCount} frames (최소 2 필요)");
                }

                _data.Reset();
            }
        }

        public GameObject GetCurrentTarget()
        {
            return _data.Target;
        }

        public bool IsActive()
        {
            return _data.IsActive;
        }

        public void ForceReset()
        {
            _data.Reset();
        }
    }
}