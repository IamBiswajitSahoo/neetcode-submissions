public class Solution {
    public void MoveZeroes(int[] nums) {
        // Pattern: Slow and Fast Two Pointers
        // Slow pointer and fast pointer to initialize at 0.
        // Loop fast pointer to find a non-zero element.
        // If the fast pointer finds the non-zero element at the same index as slow pointer,
        // that means the slow pointer holds a valid non-zero element, and we can move the slow pointer forward.
        // If doesn't that means the fast pointer has found a non-zero element else-where, which we
        // can swap onto the slow pointer's position and we set the fast pointer position element to 0.
        // In the end we will have all of the unique non-zero elements to the left and all 0s to the right.

        int i = 0;
        for (int j = 0; j < nums.Length; j++)
        {
            // If we encountered a non-zero element, and only if the j'th position is not the same as i'th position
            if (nums[j] != 0)
            {
                // We only replace if j is not at the same position at i, otherwise we will replace
                // ith non-zero element.
                if (j != i)
                {
                    // Assign nums[i] with the fast position element 
                    nums[i] = nums[j];
                    // Assign the fast position element as 0
                    nums[j] = 0;
                }

                i++;
            }
        }
    }
}