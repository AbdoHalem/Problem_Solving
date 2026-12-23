// First approach: using string built-in methods with O(n) time and O(n) space
public class Solution {
    public string ReverseWords(string s) {
        StringBuilder res = new StringBuilder(s.Length);
        string[] splittedWords = s.Split(' ');

        for(int i = splittedWords.Length - 1; i >= 0; i--){
            if(!String.IsNullOrEmpty(splittedWords[i])){
                res.Append(splittedWords[i]);
                res.Append(" ");
            }
        }
        return res.ToString().TrimEnd(' ');
    }
}

Second approach(memory efficient): using two pointers with O(n) time and O(n) space but more optimized