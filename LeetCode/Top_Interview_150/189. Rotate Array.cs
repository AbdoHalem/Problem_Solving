// Solution 1: Reversal Array Pattern with O(n) time
public class Solution {
    public void Rotate(int[] nums, int k) {
        if(k == 0)
            return;

        int rotateCount = k % nums.Length;
        ReverseArray(nums, 0, nums.Length - 1);
        ReverseArray(nums, 0, rotateCount - 1);
        ReverseArray(nums, rotateCount, nums.Length - 1);
    }
    
    public void ReverseArray(int[] nums, int left, int right){
        while(left < right){
            (nums[left], nums[right]) = (nums[right], nums[left]);
            left++; right--;
        }
    }
}