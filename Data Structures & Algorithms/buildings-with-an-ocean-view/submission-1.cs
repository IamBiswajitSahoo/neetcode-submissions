public class Solution {
    public int[] FindBuildings(int[] heights) {
        // Pattern: Right loop + Max height
        
        // int maxHeight = -1;
        // var oceanViews = new List<int>();

        // for (int i = heights.Length - 1; i >= 0; i--)
        // {
        //     if (heights[i] > maxHeight)
        //     {
        //         maxHeight = heights[i];
        //         oceanViews.Add(i);
        //     }
        // }

        // oceanViews.Reverse();
        // return oceanViews.ToArray();

        // or via monotonic decreasing stack, right to left

        var stack = new Stack<int>();
        var oceanViews = new List<int>();

        for (int i = heights.Length - 1; i >= 0; i--)
        {
            while (stack.Count > 0 && heights[stack.Peek()] < heights[i])
            {
                stack.Pop();
            }

            // If the stack is empty (right-most element)
            if (stack.Count == 0)
                oceanViews.Add(i);

            stack.Push(i);
        }

        oceanViews.Reverse();
        return oceanViews.ToArray();
    }
}