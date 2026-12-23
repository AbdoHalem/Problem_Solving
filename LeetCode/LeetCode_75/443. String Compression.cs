// Two pointer approach with O(n) time and O(1) space
public class Solution {
    public int Compress(char[] chars) {
        if (chars == null || chars.Length == 0) {
            return 0;
        }

        int write = 0, read = 0;

        while(read < chars.Length){
            int count = 0;
            char currentChar = chars[read];
            while(read < chars.Length && chars[read] == currentChar){
                read++;
                count++;
            }

            chars[write++] = currentChar;
            if(count > 1){
                foreach(char c in count.ToString()){
                    chars[write++] = c;
                }
            }
        }

        return write;
    }
}