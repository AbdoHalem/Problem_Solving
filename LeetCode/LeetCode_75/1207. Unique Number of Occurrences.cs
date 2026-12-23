public class Solution {
    public bool UniqueOccurrences(int[] arr) {
        Dictionary<int, int> dict = new Dictionary<int, int>(arr.Length);
        foreach(int num in arr){
            dict.TryGetValue(num, out int count);
            dict[num] = count + 1;
        }

        HashSet<int> uniqueValues = new HashSet<int>(dict.Count);
        foreach(int val in dict.Values){
            if(uniqueValues.Add(val) == false){
                return false;
            }
        }
        return true;
    }
}