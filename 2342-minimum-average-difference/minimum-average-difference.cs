
public class Solution
{
    public int MinimumAverageDifference(int[] nums)
    {
        long totalSum = 0;

        foreach (int num in nums)
        {
            totalSum += num;
        }

        long prefixSum = 0;
        long minDiff = long.MaxValue;
        int result = 0;
        int n = nums.Length;

        for (int i = 0; i < n; i++)
        {
            prefixSum += nums[i];

            long leftAvg = prefixSum / (i + 1);

            long rightAvg = 0;

            if (i < n - 1)
            {
                long rightSum = totalSum - prefixSum;
                rightAvg = rightSum / (n - i - 1);
            }

            long diff = Math.Abs(leftAvg - rightAvg);

            if (diff < minDiff)
            {
                minDiff = diff;
                result = i;
            }
        }

        return result;
    }
}
