// Prefix sum algorithm but for multiplication with O(n) time and O(n) space
public class Solution {
    public int[] ProductExceptSelf(int[] nums) {
        int[] answers = new int[nums.Length];
        
         Calculate the prefix product array
         Each prefix product here is the product of all the previous elements
        answers[0] = 1;
        for(int  i = 1; i  nums.Length; i++){
            answers[i] = answers[i-1]  nums[i-1];
        }

        
         Same process again but for suffix
        int suffixProd = 1;
        for(int i = nums.Length - 1; i = 0; i--){
            answers[i] = answers[i]  suffixProd;
            suffixProd = nums[i]; 
        }

        return answers;
    }
}