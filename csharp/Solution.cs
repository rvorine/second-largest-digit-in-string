public class Solution {
    public int SecondHighest(string s) {
        int largest = -1, secondLargest = -1;
        foreach (char ch in s) {
            if (char.IsDigit(ch)) {
                int num = ch - '0';
                if (num > largest) {
                    secondLargest = largest;
                    largest = num;
                } else if (num < largest && num > secondLargest) {
                    secondLargest = num;
                }
            }
        }
        return secondLargest;
    }
}
