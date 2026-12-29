// First Solution: using List as a Stack
public class Solution {
    public string DecodeString(string s) {
        List<string> strStack = new List<string>();
        List<int> kStack = new List<int>();
        int currentCount = 0;
        StringBuilder currentStr = new StringBuilder(s.Length);

        for(int i = 0; i < s.Length; i++)
        {
            if(Char.IsDigit(s[i]))
            {
                currentCount = currentCount * 10 + (s[i] - '0');
            }
            else if(Char.IsAsciiLetter(s[i]))
            {
                currentStr.Append(s[i]);
            }
            else if(s[i] == '['){
                kStack.Add(currentCount);
                strStack.Add(currentStr.ToString());
                currentCount = 0; currentStr.Clear(); 
            }
            else if (s[i] == ']')
            {
                int k = kStack[kStack.Count - 1];
                kStack.RemoveAt(kStack.Count - 1);
                string prevStr = strStack[strStack.Count - 1];
                strStack.RemoveAt(strStack.Count - 1);
                string innerStr = currentStr.ToString();
                currentStr.Clear();
                currentStr.Append(prevStr);
                for(int j = 0; j < k; j++)
                    currentStr.Append(innerStr);
            }
        }
        return currentStr.ToString();
    }
}

// Second solution: using Stack<T>
public class Solution {
    public string DecodeString(string s) {
        Stack<string> strStack = new Stack<string>();
        Stack<int> kStack = new Stack<int>();
        StringBuilder currentStr = new StringBuilder(s.Length);
        int currentCount = 0;

        for (int i = 0; i < s.Length; i++) {
            char c = s[i];

            if (char.IsAsciiDigit(c)) {
                // Accumulate multi-digit repeat count directly in an int
                currentCount = currentCount * 10 + (c - '0');
            } else if (char.IsAsciiLetter(c)) {
                currentStr.Append(c);
            } else if (c == '[') {
                kStack.Push(currentCount);
                strStack.Push(currentStr.ToString());
                currentCount = 0;
                currentStr.Clear();
            } else if (c == ']') {
                int k = kStack.Pop();
                string prevStr = strStack.Pop();
                string innerStr = currentStr.ToString();

                currentStr.Clear();
                currentStr.Append(prevStr);

                for (int j = 0; j < k; j++) {
                    currentStr.Append(innerStr);
                }
            }
        }

        return currentStr.ToString();
    }
}