// Two pointers approach with O(n) time and O(n) space
public class Solution {
    public int MaxArea(int[] height) {
        int maxArea = 0;
        int left = 0, right = height.Length - 1;
        
        while(left < right){
            if(maxArea < (right - left) * int.Min(height[left], height[right])){
                maxArea = (right - left) * int.Min(height[left], height[right]);
            }
            if(height[left] < height[right]){
                left++;
            }
            else{
                right--;
            }
        }

        return maxArea;
    }
}