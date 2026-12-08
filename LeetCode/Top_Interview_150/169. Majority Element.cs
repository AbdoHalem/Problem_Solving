// Solution 1: using hash table -> O(n) time and O(n) space
public class Solution {
    public int MajorityElement(int[] nums) {
        Dictionary<int, int> table = new Dictionary<int, int>();
        int majorityElem = nums[0];
        
        for(int i = 0; i < nums.Length; i++){
            if(table.ContainsKey(nums[i])){
                table[nums[i]] += 1;
                if(table[nums[i]] > nums.Length / 2){
                    majorityElem = nums[i];
                }
            }
            else{
                table[nums[i]] = 1;
            }
        }
        return majorityElem;
    }
}

// Solutions 2: using counting -> O(n) time and O(1) space (Boyer–Moore Majority Vote Algorithm)
public class Solution {
    public int MajorityElement(int[] nums) {
        int majorityElem = nums[0];
        int count = 0;

        for(int i = 0; i < nums.Length; i++){
            if(count == 0){
                majorityElem = nums[i];
            }
            if(majorityElem == nums[i]){
                count++;
            }
            else{
                count--;
            }
        }
        return majorityElem;
    }
}