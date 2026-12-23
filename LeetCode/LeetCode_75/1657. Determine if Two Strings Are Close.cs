// First Approach: using Hash Table with O(n) time and O(n) space
public class Solution {
    public bool CloseStrings(string word1, string word2) {
        if(word2.Length != word1.Length){
            return false;
        }

        Dictionary<char, int> word1Counter = new Dictionary<char, int>(word1.Length);
        Dictionary<char, int> word2Counter = new Dictionary<char, int>(word2.Length);
        for(int i = 0; i < word1.Length; i++){
            word1Counter.TryGetValue(word1[i], out int count);
                word1Counter[word1[i]] = count + 1;
            word2Counter.TryGetValue(word2[i], out count);
                word2Counter[word2[i]] = count + 1;
        }
        // Check that each set has the same unique charachter set
        if(word1Counter.Count != word2Counter.Count){
            return false;
        }
        foreach(var key in word2Counter.Keys){
            if(!word1Counter.ContainsKey(key))
                return false;
        }

        Dictionary<int, int> freqCounter = new Dictionary<int, int>();
        foreach(int freq in word1Counter.Values){
            freqCounter[freq] = freqCounter.GetValueOrDefault(freq) + 1;
        }
        foreach(int freq in word2Counter.Values){
            if(freqCounter.TryGetValue(freq, out int count) == false || count == 0)
                return false;
            else
                freqCounter[freq]--;
        }

        return true;
    }
}


// Second Approach: usign fixed size Array of 26 element ('a' to 'z') with optimized O(n) time and O(1) space