namespace KatanaSlice.KatanaData
{
    public struct Triangle
    {
        public int v0, v1, v2;
        public int neighbor0, neighbor1, neighbor2;

        public Triangle(int vertex0, int vertex1, int vertex2)
        {
            v0 = vertex0;
            v1 = vertex1;
            v2 = vertex2;
            neighbor0 = -1;
            neighbor1 = -1;
            neighbor2 = -1;
        }

        public int GetVertex(int index)
        {
            if (index == 0) return v0;
            if (index == 1) return v1;
            return v2;
        }

        public int GetNeighbor(int index)
        {
            if (index == 0) return neighbor0;
            if (index == 1) return neighbor1;
            return neighbor2;
        }

        public void SetNeighbor(int index, int neighborTriIndex)
        {
            if (index == 0) neighbor0 = neighborTriIndex;
            else if (index == 1) neighbor1 = neighborTriIndex;
            else neighbor2 = neighborTriIndex;
        }
    }
}