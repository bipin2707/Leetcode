
public class Solution
{
    public int[] SortItems(int n, int m, int[] group, IList<IList<int>> beforeItems)
    {
        // Step 1: Assign unique groups to ungrouped items
        for (int i = 0; i < n; i++)
        {
            if (group[i] == -1)
            {
                group[i] = m++;
            }
        }

        // Step 2: Create item and group graphs
        List<int>[] itemGraph = new List<int>[n];
        List<int>[] groupGraph = new List<int>[m];

        for (int i = 0; i < n; i++)
            itemGraph[i] = new List<int>();

        for (int i = 0; i < m; i++)
            groupGraph[i] = new List<int>();

        int[] itemIndegree = new int[n];
        int[] groupIndegree = new int[m];

        // Step 3: Build both graphs
        for (int i = 0; i < n; i++)
        {
            foreach (int before in beforeItems[i])
            {
                if (group[before] == group[i])
                {
                    // Dependency within the same group
                    itemGraph[before].Add(i);
                    itemIndegree[i]++;
                }
                else
                {
                    // Dependency between different groups
                    groupGraph[group[before]].Add(group[i]);
                    groupIndegree[group[i]]++;
                }
            }
        }

        // Step 4: Topological sort of groups
        List<int> sortedGroups =
            TopologicalSort(groupGraph, groupIndegree);

        if (sortedGroups.Count != m)
            return Array.Empty<int>();

        // Step 5: Topological sort of items
        List<int> sortedItems =
            TopologicalSort(itemGraph, itemIndegree);

        if (sortedItems.Count != n)
            return Array.Empty<int>();

        // Step 6: Group sorted items together
        List<int>[] groupItems = new List<int>[m];

        for (int i = 0; i < m; i++)
            groupItems[i] = new List<int>();

        foreach (int item in sortedItems)
        {
            groupItems[group[item]].Add(item);
        }

        // Step 7: Construct final answer
        List<int> result = new List<int>();

        foreach (int g in sortedGroups)
        {
            result.AddRange(groupItems[g]);
        }

        return result.ToArray();
    }

    // Kahn's Algorithm (BFS)
    private List<int> TopologicalSort(
        List<int>[] graph,
        int[] indegree)
    {
        Queue<int> queue = new Queue<int>();
        List<int> result = new List<int>();

        // Add all nodes with indegree 0
        for (int i = 0; i < indegree.Length; i++)
        {
            if (indegree[i] == 0)
                queue.Enqueue(i);
        }

        while (queue.Count > 0)
        {
            int node = queue.Dequeue();

            result.Add(node);

            foreach (int neighbor in graph[node])
            {
                indegree[neighbor]--;

                if (indegree[neighbor] == 0)
                {
                    queue.Enqueue(neighbor);
                }
            }
        }

        return result;
    }
}
