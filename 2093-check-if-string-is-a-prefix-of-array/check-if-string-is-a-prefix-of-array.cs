
public class Solution
{
    public bool IsPrefixString(string s, string[] words)
    {
        int index = 0;

        foreach (string word in words)
        {
            foreach (char c in word)
            {
                if (index >= s.Length || s[index] != c)
                    return false;

                index++;
            }

            if (index == s.Length)
                return true;
        }

        return false;
    }
}
