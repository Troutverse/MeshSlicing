using UnityEngine;

namespace KatanaSlice.KatanaData
{
    struct EdgeKey : System.IEquatable<EdgeKey>
    {
        public Vector3 pos0, pos1;
        private const float THRESHOLD = 0.001f;

        public EdgeKey(Vector3 position0, Vector3 position1)
        {
            if (position0.x < position1.x ||
                (Mathf.Abs(position0.x - position1.x) < THRESHOLD && position0.y < position1.y) ||
                (Mathf.Abs(position0.x - position1.x) < THRESHOLD && Mathf.Abs(position0.y - position1.y) < THRESHOLD && position0.z < position1.z))
            {
                pos0 = position0;
                pos1 = position1;
            }
            else
            {
                pos0 = position1;
                pos1 = position0;
            }
        }

        public bool Equals(EdgeKey other)
        {
            return Vector3.Distance(pos0, other.pos0) < THRESHOLD &&
                   Vector3.Distance(pos1, other.pos1) < THRESHOLD;
        }

        public override int GetHashCode()
        {
            int hash0 = Mathf.RoundToInt(pos0.x / THRESHOLD) ^
                        (Mathf.RoundToInt(pos0.y / THRESHOLD) << 2) ^
                        (Mathf.RoundToInt(pos0.z / THRESHOLD) >> 2);
            int hash1 = Mathf.RoundToInt(pos1.x / THRESHOLD) ^
                        (Mathf.RoundToInt(pos1.y / THRESHOLD) << 2) ^
                        (Mathf.RoundToInt(pos1.z / THRESHOLD) >> 2);
            return hash0 ^ (hash1 << 2);
        }
    }
}