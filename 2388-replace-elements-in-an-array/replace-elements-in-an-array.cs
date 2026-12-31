public class Solution
{
    public int[] ArrayChange(int[] nums, int[][] operations)
    {
        Dictionary<int, int> map = new Dictionary<int, int>();

        for (int i = 0; i < nums.Length; i++)
            map[nums[i]] = i;

        foreach (var op in operations)
        {
            int index = map[op[0]];
            nums[index] = op[1];

            map.Remove(op[0]);
            map[op[1]] = index;
        }

        return nums;
    }
}