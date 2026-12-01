public class Solution {
    public int LengthOfLongestSubstring(string s) {
        // Pattern: Sliding Window + Hashmap character frequency
        // Goal is to check if the current window doesn't contain the character more than once.
        // if so, then shrink the left pointer to move to the right by the last seen index of that character in the hashmap, within that window.
        // Two pointers starting at 0, and a best variable to hold the best window size computed so far.
        var charIndex = new Dictionary<char, int>();
        int left = 0;
        int best = 0;

        for (int right = 0; right < s.Length; right ++)
        {
            // Check if the character is in the hashmap, and whether it;s last recorded index is
            // within the window,
            if (charIndex.ContainsKey(s[right]) && charIndex[s[right]] >= left)
            {
                // Update the left pointer to be on the last seen index + 1
                left = charIndex[s[right]] + 1;
            }

            // Update the current character index and update the best window size.
            charIndex[s[right]] = right;
            best = Math.Max(right - left + 1, best);
        }

        return best;
    }
}
