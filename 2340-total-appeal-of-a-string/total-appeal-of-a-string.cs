
public class Solution
{
    public long AppealSum(string s)
    {
        int[] last = new int[26];
        Array.Fill(last, -1);

        long currentAppeal = 0;
        long totalAppeal = 0;

        for (int i = 0; i < s.Length; i++)
        {
            int index = s[i] - 'a';

            currentAppeal += i - last[index];

            totalAppeal += currentAppeal;

            last[index] = i;
        }

        return totalAppeal;
    }
}
