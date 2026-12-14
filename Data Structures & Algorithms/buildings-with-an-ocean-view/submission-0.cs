public class Solution {
    public int[] FindBuildings(int[] heights) {
        // Pattern: Right loop + Max height
        
        int maxHeight = -1;
        var oceanViews = new List<int>();

        for (int i = heights.Length - 1; i >= 0; i--)
        {
            if (heights[i] > maxHeight)
            {
                maxHeight = heights[i];
                oceanViews.Add(i);
            }
        }

        oceanViews.Reverse();
        return oceanViews.ToArray();

    }
}