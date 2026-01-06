class Solution {
    fun secondHighest(s: String): Int {
        var largest = -1
        var secondLargest = -1
        for (ch in s) {
            if (ch.isDigit()) {
                val num = ch - '0'
                if (num > largest) {
                    secondLargest = largest
                    largest = num
                } else if (num < largest && num > secondLargest) {
                    secondLargest = num
                }
            }
        }
        return secondLargest
    }
}
