public class Solution {
    public string ReverseVowels(string s) {
        if(s.Length <= 1)
            return s;

        int left = 0, right = s.Length - 1;
        HashSet<char> vowels = new() {'a', 'e', 'i', 'o', 'u',
                                      'A','E','I','O','U'};
        char[] res = s.ToCharArray();

        while(left < right){
            while(left < right && vowels.Contains(s[left]) == false){
                left++;
            }
            while(left < right && vowels.Contains(s[right]) == false){
                right--;
            }
            // Swap
            if(left < right){
                (res[left], res[right]) = (res[right], res[left]);
                left++; right--;
            }  
        }

        return new string(res);
    }
}