
public class Solution
{
    public int MinDeletion(string s, int k)
    {
        int[] freq = new int[26];

        foreach (char c in s)
        {
            freq[c - 'a']++;
        }

        int distinct = 0;

        foreach (int count in freq)
        {
            if (count > 0)
                distinct++;
        }

        if (distinct <= k)
            return 0;

        Array.Sort(freq);

        int deletions = 0;
        int remove = distinct - k;

        for (int i = 0; i < 26 && remove > 0; i++)
        {
            if (freq[i] > 0)
            {
                deletions += freq[i];
                remove--;
            }
        }

        return deletions;
    }
}
