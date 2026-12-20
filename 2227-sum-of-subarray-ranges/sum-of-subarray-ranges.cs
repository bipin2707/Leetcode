
public class Solution
{
    public long SubArrayRanges(int[] nums)
    {
        int n = nums.Length;

        long sumMax = 0;
        long sumMin = 0;

        int[] stack = new int[n + 1];
        int top;

        // Calculate sum of subarray maximums
        top = -1;

        for (int i = 0; i <= n; i++)
        {
            while (top >= 0 &&
                  (i == n || nums[stack[top]] < nums[i]))
            {
                int mid = stack[top--];

                int left = top >= 0 ? stack[top] : -1;
                int right = i;

                long count = (long)(mid - left) * (right - mid);

                sumMax += count * nums[mid];
            }

            if (i < n)
                stack[++top] = i;
        }

        // Calculate sum of subarray minimums
        top = -1;

        for (int i = 0; i <= n; i++)
        {
            while (top >= 0 &&
                  (i == n || nums[stack[top]] > nums[i]))
            {
                int mid = stack[top--];

                int left = top >= 0 ? stack[top] : -1;
                int right = i;

                long count = (long)(mid - left) * (right - mid);

                sumMin += count * nums[mid];
            }

            if (i < n)
                stack[++top] = i;
        }

        return sumMax - sumMin;
    }
}
