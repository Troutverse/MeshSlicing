using UnityEngine;

namespace KatanaSlice.KatanaData
{
    /// <summary>
    /// 칼의 관통 상태 데이터
    /// </summary>
    public class KatanaPenetrationData
    {
        public GameObject Target { get; set; }
        public bool IsActive { get; set; }
        public int FrameCount { get; set; }
        public float StartTime { get; set; }

        public KatanaPenetrationData()
        {
            Reset();
        }

        public void Reset()
        {
            Target = null;
            IsActive = false;
            FrameCount = 0;
            StartTime = 0f;
        }

        public void Activate(GameObject target)
        {
            Target = target;
            IsActive = true;
            FrameCount = 0;
            StartTime = Time.time;
        }
    }
}