public class Solution {
    public int Trap(int[] height) {
        // Pattern: Two pointers
        // 1. The shortest height would determin the level of water that is stored between the any height.
        // 2. We loop from left to right, check if the height[left] is lesser than height[right].
        // 3. If the lesser height is greater than or equal to leftMaximum height we have seen so far, we update the leftMax to hold the maximum.
        // 4. If the height is not bigger, we compute the water accumulation by computing (leftMax - height[left])
        // 5. Same for right max

        int left = 0;
        int right = height.Length - 1;
        int leftMax = 0;
        int rightMax = 0;
        int water = 0;

        while (left < right)
        {
            // Check if left height is lesser than the right one
            // We accumulate and update the left pointer
            if (height[left] < height[right])
            {
                // We update the left height max, if we found a bigger elevation
                if (height[left] >= leftMax)
                    leftMax = height[left];
                
                // Else, we compute the water the current eleveation can store in between itself and the maximum elevation
                else
                    water += leftMax - height[left];

                left ++;
            }
            else
            {
                // Same for right to check and see if we have a bigger elevation
                if (height[right] >= rightMax)
                    rightMax = height[right];
                else
                    water += rightMax - height[right];

                right --;
            }
        }

        return water;
    }
}
