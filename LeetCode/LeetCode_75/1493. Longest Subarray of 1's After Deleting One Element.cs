// Sliding Window approach with O(n) time and O(n) space
public class Solution {
    public int LongestSubarray(int[] nums) {
        int left = 0, maxLength = 0;
        int zeros = 0;

        for(int right = 0; right < nums.Length; right++){
            if(nums[right] == 0){
                zeros++;
            }
            while(zeros > 1){
                if(nums[left] == 0){
                    zeros--;
                }
                left++;
            }
            maxLength = Math.Max(maxLength, right - left + 1);
        }

        return maxLength - 1;
    }
}