
public class Solution
{
    public bool MatchReplacement(string s, string sub, char[][] mappings)
    {
        bool[,] map = new bool[128, 128];

        foreach (var m in mappings)
        {
            map[m[0], m[1]] = true;
        }

        int n = s.Length;
        int mLen = sub.Length;

        for (int i = 0; i <= n - mLen; i++)
        {
            bool match = true;

            for (int j = 0; j < mLen; j++)
            {
                char a = sub[j];
                char b = s[i + j];

                
                if (a != b && !map[a, b])
                {
                    match = false;
                    break;
                }
            }

            if (match)
                return true;
        }

        return false;
    }
}
