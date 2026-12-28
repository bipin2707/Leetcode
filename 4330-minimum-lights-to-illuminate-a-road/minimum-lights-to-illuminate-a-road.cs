
public class Solution {
    public int MinLights(int[] lights) {
        int n = lights.Length;
        int[] diff = new int[n];

       
        for (int i = 0; i < n; i++) {
            int v = lights[i];

            if (v > 0) {
                int left = Math.Max(0, i - v);
                int right = Math.Min(n - 1, i + v);

                diff[left]++;

                if (right + 1 < n) {
                    diff[right + 1]--;
                }
            }
        }

        int coverage = 0;
        int darkCount = 0;
        int answer = 0;

       
        for (int i = 0; i < n; i++) {
            coverage += diff[i];

            if (coverage == 0) {
                darkCount++;
            }
            else {
                answer += (darkCount + 2) / 3;
                darkCount = 0;
            }
        }

        
        answer += (darkCount + 2) / 3;

        return answer;
    }
}
