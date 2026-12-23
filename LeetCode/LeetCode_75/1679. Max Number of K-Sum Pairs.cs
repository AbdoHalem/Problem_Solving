// first approach: using Dictionary with O(n) time and (n) space
public class Solution {
    public int MaxOperations(int[] nums, int k) {
        Dictionary<int, int> dict = new Dictionary<int, int>();
        int maxOperations = 0;

        for(int i = 0; i < nums.Length; i++){
            int remain = k - nums[i];
            if(dict.ContainsKey(remain) && dict[remain] > 0){
                maxOperations++;
                dict[remain]--;
            }
            else{
                if(dict.ContainsKey(nums[i]))
                    dict[nums[i]]++;
                else
                    dict.Add(nums[i], 1); 
            }
        }

        return maxOperations;
    }
}

