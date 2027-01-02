public class Solution {
    public int SecondHighest(string s) {
        int first = -1, second = -1;

        foreach (char c in s) {
            if (c >= '0' && c <= '9') {
                int digit = c - '0';

                if (digit > first) {
                    second = first;
                    first = digit;
                }
                else if (digit > second && digit < first) {
                    second = digit;
                }
            }
        }

        return second;
    }
}