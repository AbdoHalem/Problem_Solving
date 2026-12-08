// Solution 1
// time -> O(n), space -> O(1)
public class Solution {
    public int RemoveElement(int[] nums, int val) {
        int left = 0, right = 0;
        int k = 0;

        while(right < nums.Length){
            if(nums[right] == val && nums[left] == val){
                k++;
            }
            else if(nums[left] != val){
                left++;
            }
            else if(nums[right] != val){    // Swap
                int temp = nums[left];
                nums[left] = nums[right];
                nums[right] = temp;
                left++;
            }
            right++;
        }
        return nums.Length - k;
    }
}

// Solution 2
// time -> O(n), space -> O(1) (optimized)
public class Solution {
    public int RemoveElement(int[] nums, int val) {
        int left = 0;
        
        for (int right = 0; right < nums.Length; right++) {
            if (nums[right] != val) {
                nums[left] = nums[right];
                left++;
            }
        }
        return left;
    }
}