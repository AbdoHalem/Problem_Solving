// First Approach (Best Memory efficeint): using 3 nested loops to loop over each element in the array 
public class Solution {
    public int EqualPairs(int[][] grid) {
        int equalPairs = 0;
        
        for(int row = 0; row < grid.Length; row++){
            for(int col = 0; col < grid.Length; col++){
                bool isEqual = true;
                for(int i = 0; i < grid.Length; i++){
                    if(grid[row][i] != grid[i][col]){
                        isEqual = false;
                        break;
                    }
                }
                if(isEqual)
                    equalPairs++;
            }
        }
        return equalPairs;
    }
}

// Second Approach (using Dictionary): More time efficeint than solution 1 for large n
public class Solution {
    public int EqualPairs(int[][] grid) {
        int equalPairs = 0;
        StringBuilder sb = new StringBuilder(grid.Length);
        Dictionary<string, int> rowsDict = new Dictionary<string, int>(grid.Length);

        for(int row = 0; row < grid.Length; row++){
            for(int col = 0; col < grid.Length; col++){
                sb.Append(grid[row][col]).Append('.');
            }
            string key = sb.ToString();
            rowsDict[key] = rowsDict.GetValueOrDefault(key) + 1;
            sb.Clear();
        }

        for(int col = 0; col < grid.Length; col++){
            for(int row = 0; row < grid.Length; row++){
                sb.Append(grid[row][col]).Append('.');
            }
            string key = sb.ToString();
            if (rowsDict.TryGetValue(key, out int count)) {
                equalPairs += count;
            }
            sb.Clear();
        }
        return equalPairs;
    }
}

// Third Approach (Optimal Solution and Best time efficeint): using hashcode keys for Dictionary<int, int>
public class Solution {
    public int EqualPairs(int[][] grid) {
        int equalPairs = 0;
        var rowsDict = new Dictionary<int, int>(grid.Length);

        // Compute hash for each row and count frequencies
        for (int row = 0; row < grid.Length; row++) {
            HashCode hc = new HashCode();
            for (int col = 0; col < grid.Length; col++) {
                hc.Add(grid[row][col]);
            }
            int rowHash = hc.ToHashCode();
            rowsDict[rowHash] = rowsDict.GetValueOrDefault(rowHash) + 1;
        }

        // Compute hash for each column and match directly against rowsDict
        for (int col = 0; col < grid.Length; col++) {
            HashCode hc = new HashCode();
            for (int row = 0; row < grid.Length; row++) {
                hc.Add(grid[row][col]);
            }
            int colHash = hc.ToHashCode();
            if (rowsDict.TryGetValue(colHash, out int count)) {
                equalPairs += count;
            }
        }

        return equalPairs;
    }
}