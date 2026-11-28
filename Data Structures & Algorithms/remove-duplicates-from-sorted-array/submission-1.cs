public class Solution {
    public int RemoveDuplicates(int[] nums) {
        // Pattern: Fast Slow Two pointers
        // The solution require inplace array update

        // We initialize slow pointer at 0. And start a loop of fast pointer, from 1 to length - 1;
        // If the items at pointer positions are non-matching, we increment the slow pointer by slow++, and assign the fast pointer value to ths slow pointer position.
        // Return the slow pointer position + 1, as it started from 0.

        if (nums.Length <= 1)
            return nums.Length;

        int slow = 0;
        for (int fast = 1; fast < nums.Length; fast++)
        {
            if (nums[slow] != nums[fast])
            {
                slow++;
                nums[slow] = nums[fast];
            }
        }

        return slow + 1;
    }
}