// First Approach: using Hash table
public class Solution {
    public int CharacterReplacement(string s, int k) {
        int left = 0, operations = 0;
        Dictionary<char, int> freqDict = new Dictionary<char, int>(s.Length); 
        int maxLength = 0, maxFreq = 0;

        for(int right = 0; right < s.Length; right++){
            if(freqDict.ContainsKey(s[right])){
                freqDict[s[right]]++;
            }
            else{
                freqDict[s[right]] = 1;
            }
            if(maxFreq < freqDict[s[right]])
                maxFreq = freqDict[s[right]];
            
            while((right - left + 1) - maxFreq > k){
                freqDict[s[left++]]--;
            }
            maxLength = Math.Max(maxLength, right - left + 1);
        }
        return maxLength;
    }
}


// Second approach (optimal approach): using frequency array
public class Solution {
    public int CharacterReplacement(string s, int k) {
        int maxLength = 0;
        // Sliding window pattern (dynamic window size)
        int[] freqArray = new int[26]; // Frequency array
        int left = 0;
        int maxFreq = 0;
        for(int right = 0; right < s.Length; right++){
            // 1. Add the new char to the window's frequency array
            int rightChar = s[right] - 'A';
            freqArray[rightChar]++;
            // 2. Check the highest frequency
            if(freqArray[rightChar] > maxFreq){
                maxFreq = freqArray[rightChar];
            }
            // 3. Validate the length of the window
            while((right - left + 1) - maxFreq > k){
                int leftChar = s[left] - 'A';
                freqArray[leftChar]--;
                left++;
            }
            // 4. Check max window length
            if(right - left + 1 > maxLength){
                maxLength = right - left + 1;
            }
        }
        return maxLength;
    }
}