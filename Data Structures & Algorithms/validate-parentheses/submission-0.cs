public class Solution {
    public bool IsValid(string s) {
        // Pattern: Stack + Hashmap (close -> open)

        var charStack = new Stack<char>();
        var closeToOpen = new Dictionary<char, char>() {
            {')','('},
            {'}','{'},
            {']','['},
        };

        foreach (char c in s)
        {
            if (charStack.Count > 0 && closeToOpen.ContainsKey(c))
            {
                // If the top of the stack does not contain a matching opening to this close character
                // we return false
                if (charStack.Peek() != closeToOpen[c])
                    return false;
                
                // Else it's a match so we pop the character from the stack
                charStack.Pop();
            }
            else
            {
                // We add each character into the stack
                charStack.Push(c);
            }
        }

        // We check if the stack is completely empty, that means all of the closing and opening brackets are match
        return charStack.Count == 0;
    }
}
