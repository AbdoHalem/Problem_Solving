// First Approach: using HashSet<char> to prevent duplication
public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int left = 0, right = 0;    // Sliding window approach
        HashSet<char> uniqueSubStr = new HashSet<char>(s.Length);
        int maxLength = 0;

        for(int i = 0; i < s.Length; i++){
            if(uniqueSubStr.Add(s[i]) == true){    // Not exists => add it
                right++;
            }
            else{
                while(s[i] != s[left]){
                    uniqueSubStr.Remove(s[left++]);
                }
                left++;
            }
            maxLength = Math.Max(maxLength, uniqueSubStr.Count);
        }
        return maxLength;
    }
}

// Second approach(Best Optimal approach): using array[128]
public class Solution {
    public int LengthOfLongestSubstring(string s) {
        int longestSub = 0;
        // Sliding Window Pattern
        // Use an array to store the last seen index + 1 of each ASCII character
        int[] charIndex = new int[128]; 
        int left = 0;
        for (int right = 0; right < s.Length; right++) {
            char currentChar = s[right];
            // If we have seen this character and it's inside our current window
            if (charIndex[currentChar] > left) {
                // Jump the left pointer directly after the previous occurrence
                left = charIndex[currentChar];
            }
            // Calculate current window length and update max
            int currentLength = right - left + 1;
            if (currentLength > longestSub) {
                longestSub = currentLength;
            }
            // Store the NEXT index to jump to if we see this character again
            charIndex[currentChar] = right + 1;
        }
        return longestSub;
    }
}