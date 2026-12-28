
public class Solution {
    public long MaxProduct(int[] nums) {
        long max1 = 0, max2 = 0;

        foreach (int num in nums) {
            long x = Math.Abs((long)num);

            if (x >= max1) {
                max2 = max1;
                max1 = x;
            }
            else if (x > max2) {
                max2 = x;
            }
        }

        return max1 * max2 * 100000;
    }
}
