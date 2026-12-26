
public class Solution {
    public IList<int> ToggleLightBulbs(IList<int> bulbs) {
        HashSet<int> on = new HashSet<int>();

        foreach (int bulb in bulbs) {
            if (!on.Add(bulb)) {
                on.Remove(bulb);
            }
        }

        return on.OrderBy(x => x).ToList();
    }
}
