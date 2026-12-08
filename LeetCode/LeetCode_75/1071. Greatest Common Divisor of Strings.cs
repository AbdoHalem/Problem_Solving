// Recursive Solution O(m * n) time, O(n) space
public class Solution {
    public string GcdOfStrings(string str1, string str2) {
        StringBuilder GCD = new StringBuilder();
        if(str1.Length < str2.Length){
            return GcdOfStrings(str2, str1);
        }

        if(!str1.StartsWith(str2)){
            return "";
        }

        if(str2.Length == 0){
            return str1;
        }
                    
        return GcdOfStrings(str1.Substring(str2.Length), str2);
    }
}

// Iterative solution using Euclidean Algorithm O(m + n) time, O(n + m) space
public class Solution {
    public string GcdOfStrings(string str1, string str2) {
        if(str1 + str2 != str2 + str1){
            return "";
        }
        
        int len = GcdofNumbers(str1.Length, str2.Length);     
        return str1.Substring(0, len);
    }

    public int GcdofNumbers(int num1, int num2){
        while(num2 != 0){
            int temp = num1 % num2;
            num1 = num2;
            num2 = temp;
        }
        return num1;
    }
}