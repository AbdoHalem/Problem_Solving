public class Solution {
    public int LargestAltitude(int[] gain) {
        int maxAltitude = 0;
        int prevAltitude = 0;

        for(int i = 0; i < gain.Length; i++){
            int currentAltitude = gain[i] + prevAltitude;
            if(maxAltitude < currentAltitude){
                maxAltitude = currentAltitude;
            }
            prevAltitude = currentAltitude;
        }
        return maxAltitude;
    }
}