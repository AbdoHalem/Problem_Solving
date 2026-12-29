// First approach: iterate the array to count number of colors repetitions, then iterate to overwrite the array based on the counting of these colors, with O(n) time and O(1) space.
public class Solution {
    public void SortColors(int[] nums) {
        int redCount = 0, whiteCount = 0, blueCount = 0;
        foreach(int num in nums){
            if(num == 0)
                redCount++;
            else if(num == 1)
                whiteCount++;
            else if(num == 2)
                blueCount++;
        }

        for(int i = 0; i < redCount + whiteCount + blueCount; i++){
            if(i < redCount)
                nums[i] = 0;
            else if(i < redCount + whiteCount)
                nums[i] = 1;
            else
                nums[i] = 2;
        }
    }
}

// Second Approach (best performance): one pass algorithm using two pointers approach with O(n) time and O(1) space.
public class Solution {
    public void SortColors(int[] nums) {
        int left = 0, i = 0, right = nums.Length - 1;
        while(i <= right){
            if(nums[i] == 0){
                (nums[left], nums[i]) = (nums[i], nums[left]);
                left++; i++;
            }
            else if(nums[i] == 2){
                (nums[right], nums[i]) = (nums[i], nums[right]);
                right--;
            }
            else if(nums[i] == 1){
                i++;
            }
        }
    }
}