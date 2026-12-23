// first approach (swapping)
public class Solution {
    public void MoveZeroes(int[] nums) {
        int left = 0, right = 1;
        
        while(right < nums.Length){
            while(left < nums.Length && nums[left] != 0){
                left++;
                
            }
            if(left >= nums.Length - 1){
                break;
            }

            right = left + 1;
            while(right < nums.Length && nums[right] == 0){
                right++;
            }
            if(right == nums.Length){
                break;
            }
            else if(right < nums.Length){
                (nums[left], nums[right]) = (nums[right], nums[left]);
            }
        }
    }
}

// Optimized approach(overwriting)
public class Solution {
    public void MoveZeroes(int[] nums) {
        int write = 0;
        
        for(int read = 0; read < nums.Length; read++){
            if(nums[read] != 0){
                nums[write++] = nums[read];
            }
        }

        while(write < nums.Length){
            nums[write++] = 0;
        }
    }
}