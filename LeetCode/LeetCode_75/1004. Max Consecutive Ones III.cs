// Sliding Window approach with O(n) time and O(n) space
public class Solution {
    public int LongestOnes(int[] nums, int k) {
        int maxCount = 0, zeros = 0;
        int left = 0;

        for(int right = 0; right < nums.Length; right++){
            if(nums[right] == 0){
                zeros++;
            }
            while(zeros > k){
                if(nums[left] == 0){
                    zeros--;
                }
                left++;
            }
            maxCount = Math.Max(maxCount, right - left + 1);
        }
        return maxCount;
    }
}