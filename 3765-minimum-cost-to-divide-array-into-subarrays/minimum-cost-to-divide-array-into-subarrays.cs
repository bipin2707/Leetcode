
public class Solution
{
    public long MinimumCost(int[] nums, int[] cost, int k)
    {
        int n = nums.Length;

        long[] prefixNums = new long[n + 1];
        long[] prefixCost = new long[n + 1];

        for (int i = 0; i < n; i++)
        {
            prefixNums[i + 1] = prefixNums[i] + nums[i];
            prefixCost[i + 1] = prefixCost[i] + cost[i];
        }

        const long INF = long.MaxValue / 4;

        // prev[j] = minimum cost to divide first j elements
        // into exactly (i - 1) subarrays.
        long[] prev = new long[n + 1];
        Array.Fill(prev, INF);
        prev[0] = 0;

        long answer = INF;

        for (int i = 1; i <= n; i++)
        {
            long[] curr = new long[n + 1];
            Array.Fill(curr, INF);

            var hull = new ConvexHull();

            for (int r = i; r <= n; r++)
            {
                int t = r - 1;

                // Add transition from previous DP state.
                if (prev[t] != INF)
                {
                    hull.AddLine(
                        -prefixCost[t],
                        prev[t]
                    );
                }

                // Query x = prefixNums[r] + k * i
                long x = prefixNums[r] + (long)k * i;

                if (hull.Count > 0)
                {
                    curr[r] =
                        x * prefixCost[r] + hull.Query(x);
                }
            }

            answer = Math.Min(answer, curr[n]);
            prev = curr;
        }

        return answer;
    }

    private class ConvexHull
    {
        private readonly List<(long m, long b)> lines = new();

        private int head = 0;

        public int Count => lines.Count - head;

        private long Evaluate((long m, long b) line, long x)
        {
            return line.m * x + line.b;
        }

        private bool IsRedundant(
            (long m, long b) a,
            (long m, long b) b,
            (long m, long b) c)
        {
            return (Int128)(b.b - a.b) * (b.m - c.m)
                >= (Int128)(c.b - b.b) * (a.m - b.m);
        }

        public void AddLine(long m, long b)
        {
            // Handle equal slopes.
            if (Count > 0 && lines[^1].m == m)
            {
                if (lines[^1].b <= b)
                    return;

                lines.RemoveAt(lines.Count - 1);
            }

            while (Count >= 2 &&
                   IsRedundant(
                       lines[^2],
                       lines[^1],
                       (m, b)))
            {
                lines.RemoveAt(lines.Count - 1);
            }

            lines.Add((m, b));
        }

        public long Query(long x)
        {
            while (Count >= 2 &&
                   Evaluate(lines[head + 1], x)
                   <= Evaluate(lines[head], x))
            {
                head++;
            }

            return Evaluate(lines[head], x);
        }
    }
}
