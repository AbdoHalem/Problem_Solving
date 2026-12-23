// Two pointers approach with O(n) time and O(1) space
public class Solution {
    public bool IsSubsequence(string s, string t) {
        int left = 0, right = 0;
        
        while(right < t.Length && left < s.Length){
            if(t[right] == s[left]){
                left++;
            }
            right++;
        }
        if(left == s.Length){
            return true;
        }
        else{
            return false;
        }
    }
}