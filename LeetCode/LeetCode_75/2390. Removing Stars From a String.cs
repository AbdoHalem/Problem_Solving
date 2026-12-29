// Stack Approach using char[]
public class Solution {
    public string RemoveStars(string s) {
        char[] stack = new char[s.Length];
        int top = 0;
        for(int i = 0; i < s.Length; i++){
            if(s[i] != '*'){
                stack[top++] = s[i];
            }
            else{
                top--;
            }
        }
        return new string(stack, 0, top);
    }
}