// Greedy Approach
// first solution (most efficient) => O(n) time and O(1) space
public class Solution {
    public bool CanPlaceFlowers(int[] flowerbed, int n) {
        // Edge cases
        if(flowerbed.Length == 1 && n == 1){
            return flowerbed[0] == 0 ? true : false;
        }
        else if(flowerbed.Length == 2 && n == 1){
            return flowerbed[0] + flowerbed[1] == 0 ? true : false;
        }

        int left = 0, mid = 1, right = 2;
        while(right < flowerbed.Length && n > 0){
            if(flowerbed[left] + flowerbed[mid] + flowerbed[right] <= 1){
                if(flowerbed[right] == 1){
                    if(left == 0 || flowerbed[left - 1] == 0){
                        flowerbed[left] = 1;
                        n--;
                    }
                }
                else if(flowerbed[left] == 1){
                    if(right == (flowerbed.Length - 1) || flowerbed[right+1] == 0){
                        flowerbed[right] = 1;
                        n--;
                    }
                }
                else{   // flowerbed[left] = flowerbed[right] = 0
                    if(left == 0 && flowerbed[mid] != 1){
                        flowerbed[left] = 1;
                        n--;
                        continue;   // For case [0, 0, 0]
                    }
                    else if(flowerbed[mid] == 0){
                        flowerbed[mid] = 1;
                        n--;
                    }
                }
            }
            left = mid;
            mid = left + 1;
            right = mid + 1;
        }

        return n == 0 ? true : false;
    }
}

// Second approach (more clean and readable) => O(n) time and O(n) space
public class Solution {
    public bool CanPlaceFlowers(int[] flowerbed, int n) {
        int[] paddingArr = new int[flowerbed.Length + 2];
        Array.Copy(flowerbed, 0, paddingArr, 1, flowerbed.Length);

        for(int i = 1; i < paddingArr.Length - 1 && n > 0; i++){
            if(paddingArr[i] == 0 && paddingArr[i-1] == 0 && paddingArr[i+1] == 0){
                paddingArr[i] = 1;
                n--;
            }
        }
        return n == 0 ? true : false;
    }
}