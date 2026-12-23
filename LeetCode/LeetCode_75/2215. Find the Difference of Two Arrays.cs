public class Solution {
    public IList<IList<int>> FindDifference(int[] nums1, int[] nums2) {
        IList<IList<int>> answer = new List<IList<int>>();
        answer.Add(new List<int>());
        answer.Add(new List<int>());
        HashSet<int> distNums1 = new HashSet<int>(nums1.Length);
        HashSet<int> distNums2 = new HashSet<int>(nums2.Length);

        for(int i = 0; i < nums1.Length || i < nums2.Length; i++){
            if(i < nums1.Length) distNums1.Add(nums1[i]);
            if(i < nums2.Length) distNums2.Add(nums2[i]);
        }
        foreach(int num1 in distNums1){
            if(distNums2.Contains(num1) == false){
                answer[0].Add(num1);
            }
        }
        foreach(int num2 in distNums2){
            if(distNums1.Contains(num2) == false){
                answer[1].Add(num2);
            }
        }
        return answer;
    }
}