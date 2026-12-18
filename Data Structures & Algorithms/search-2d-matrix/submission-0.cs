public class Solution {
    public bool SearchMatrix(int[][] matrix, int target) {
        int rows = matrix.Length;
        int cols = matrix[0].Length;
        int l = 0;
        int r = rows * cols - 1;
        
        while (l <= r) {
            int m = l + ((r - l) / 2);
            int row = m / cols;
            int col = m % cols;
            if (matrix[row][col] < target) {
                l = m + 1;
            } else if (matrix[row][col] > target) {
                r = m - 1;
            } else {
                return true;
            }
        }

        return false;
    }
}
