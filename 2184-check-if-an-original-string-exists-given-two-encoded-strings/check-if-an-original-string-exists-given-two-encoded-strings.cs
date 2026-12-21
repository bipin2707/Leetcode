
public class Solution
{
    private HashSet<(int, int, int)> memo = new();

    public bool PossiblyEquals(string s1, string s2)
    {
        memo.Clear();
        return DFS(s1, s2, 0, 0, 0);
    }

    private bool DFS(string s1, string s2, int i, int j, int diff)
    {
        // Both strings completely processed
        if (i == s1.Length && j == s2.Length)
            return diff == 0;

        // Already visited this state
        if (!memo.Add((i, j, diff)))
            return false;

        // Process digits in s1
        if (i < s1.Length && char.IsDigit(s1[i]))
        {
            int num = 0;

            for (int k = i; k < s1.Length &&
                 k < i + 3 && char.IsDigit(s1[k]); k++)
            {
                num = num * 10 + (s1[k] - '0');

                if (DFS(s1, s2, k + 1, j, diff + num))
                    return true;
            }
        }

        // Process digits in s2
        if (j < s2.Length && char.IsDigit(s2[j]))
        {
            int num = 0;

            for (int k = j; k < s2.Length &&
                 k < j + 3 && char.IsDigit(s2[k]); k++)
            {
                num = num * 10 + (s2[k] - '0');

                if (DFS(s1, s2, i, k + 1, diff - num))
                    return true;
            }
        }

        // Extra unmatched characters in s1
        if (diff > 0)
        {
            if (j < s2.Length && char.IsLetter(s2[j]))
                return DFS(s1, s2, i, j + 1, diff - 1);
        }
        // Extra unmatched characters in s2
        else if (diff < 0)
        {
            if (i < s1.Length && char.IsLetter(s1[i]))
                return DFS(s1, s2, i + 1, j, diff + 1);
        }
        // Both sides have equal unmatched characters
        else
        {
            if (i < s1.Length && j < s2.Length &&
                char.IsLetter(s1[i]) &&
                char.IsLetter(s2[j]) &&
                s1[i] == s2[j])
            {
                return DFS(s1, s2, i + 1, j + 1, 0);
            }
        }

        return false;
    }
}
