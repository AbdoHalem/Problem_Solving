// First approach(optimal approach): using sliding window approach with O(n) time, and O(1) space
public class Solution {
    public int MinSubArrayLen(int target, int[] nums) {
        int minLength = Int32.MaxValue;
        int left = 0, sum = 0;    // Sliding Window approach
        for(int right = 0; right < nums.Length; right++){
            sum += nums[right];
            while(sum >= target){
                minLength = Math.Min(minLength, right - left + 1);
                sum -= nums[left++];
            }
        }
        return minLength == Int32.MaxValue ? 0 : minLength;
    }
}