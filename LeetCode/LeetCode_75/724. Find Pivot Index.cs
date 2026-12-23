public class Solution {
    public int PivotIndex(int[] nums) {
        int[] prefixSum = new int[nums.Length + 2];
        // Claculate the prefix sum array
        for (int i = 0; i < nums.Length; i++)
        {
            prefixSum[i+1] = prefixSum[i] + nums[i];
        }
        // Search for the pivotIndex
        for(int i = 0; i < nums.Length; i++){
            if(prefixSum[i] == prefixSum[nums.Length] - prefixSum[i + 1]){
                return i;   // i = leftmost pivot index
            }
        }

        return -1;
    }
}