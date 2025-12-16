using KatanaSlice.KatanaData;
using System.Collections.Generic;

namespace KatanaSlice.KatanaMesh.Separation
{
    public class MeshGrouper
    {
        public HashSet<int> GroupA { get; private set; } = new HashSet<int>();
        public HashSet<int> GroupB { get; private set; } = new HashSet<int>();

        public void PerformGrouping(List<Triangle> allTriangles, List<int> barrierTriangles)
        {
            GroupA.Clear();
            GroupB.Clear();

            int startTriIdx = FindOptimalTriangle(allTriangles.Count, barrierTriangles);

            if (startTriIdx != -1)
            {
                FindGroupDFS(startTriIdx, GroupA, allTriangles, barrierTriangles, null);
            }

            startTriIdx = FindOptimalTriangle(allTriangles.Count, barrierTriangles, GroupA);

            if (startTriIdx != -1)
            {
                FindGroupDFS(startTriIdx, GroupB, allTriangles, barrierTriangles, GroupA);
            }
        }

        private int FindOptimalTriangle(int totalCount, List<int> barriers, HashSet<int> ignoreGroup = null)
        {
            for (int i = 0; i < totalCount; i++)
            {
                if (barriers.Contains(i)) continue;

                if (ignoreGroup != null && ignoreGroup.Contains(i)) continue;

                return i;
            }
            return -1;
        }

        private void FindGroupDFS(int startNode, HashSet<int> targetGroup, List<Triangle> allTriangles, List<int> barriers, HashSet<int> otherGroup)
        {
            Stack<int> stack = new Stack<int>();
            stack.Push(startNode);
            targetGroup.Add(startNode);

            while (stack.Count > 0)
            {
                int currentIdx = stack.Pop();
                Triangle currentTri = allTriangles[currentIdx];

                for (int i = 0; i < 3; i++)
                {
                    int neighborIdx = currentTri.GetNeighbor(i);

                    if (neighborIdx == -1) continue;

                    if (!barriers.Contains(neighborIdx) &&    
                        !targetGroup.Contains(neighborIdx) && 
                        (otherGroup == null || !otherGroup.Contains(neighborIdx)))
                    {
                        targetGroup.Add(neighborIdx);
                        stack.Push(neighborIdx);
                    }
                }
            }
        }

        public void ClearGroups()
        {
            GroupA.Clear();
            GroupB.Clear();
        }   
    }
}