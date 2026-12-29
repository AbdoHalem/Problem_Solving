// Best Approach: using two queues one for 'D' and another for 'R' with O(n) time and O(n) space
public class Solution {
    public string PredictPartyVictory(string senate) {
        Queue<int> diresQ = new Queue<int>();
        Queue<int> radiantsQ = new Queue<int>();

        for(int i = 0; i < senate.Length; i++){
            if(senate[i] == 'D')
                diresQ.Enqueue(i);
            else
                radiantsQ.Enqueue(i);
        }
        
        while(diresQ.Count > 0 && radiantsQ.Count > 0){
            int dIndex = diresQ.Dequeue();
            int rIndex = radiantsQ.Dequeue();
            if(dIndex < rIndex)
                diresQ.Enqueue(dIndex + senate.Length);
            else
                radiantsQ.Enqueue(rIndex + senate.Length);

        }
        return radiantsQ.Count == 0 ? "Dire" : "Radiant";
    }
}