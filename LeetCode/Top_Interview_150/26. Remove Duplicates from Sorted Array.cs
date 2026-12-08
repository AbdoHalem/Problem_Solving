public class Solution {
    public int RemoveDuplicates(int[] nums) {
        // Two Pointers (Fast & Slow) Pattern
        int left = 0;
        for(int right = 1; right < nums.Length; right++){
            if(nums[left] != nums[right]){
                left++;
                nums[left] = nums[right];
            }
        }
        return left + 1;
    }
}