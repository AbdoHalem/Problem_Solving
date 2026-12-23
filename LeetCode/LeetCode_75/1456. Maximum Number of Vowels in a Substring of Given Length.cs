public class Solution {
    public int MaxVowels(string s, int k) {
        char[] vowels = {'a', 'e', 'i', 'o', 'u'};
        int count = 0, maxCount = 0;

        for(int i = 0; i < k; i++){
            if(vowels.Contains(s[i])){
                count++;
            }
        }
        maxCount = count;

        for(int right = k, left = 0; right < s.Length; right++, left++){
            if(vowels.Contains(s[left]))
                count--;
            if(vowels.Contains(s[right]))
                count++;

            if(count > maxCount)
                maxCount = count;
        }

        return maxCount;
    }
}