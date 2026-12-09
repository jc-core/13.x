using System.Numerics;

namespace Assignment13_1;

public static class LinkedAddition {
    public static ListNode? SumLists(ListNode? firstList, ListNode? secondList) {
        BigInteger sum = LinkToNum(firstList) + LinkToNum(secondList);
        return LinkedListTools.Create(sum.ToString().Reverse().Select(strNum => int.Parse(strNum.ToString())));
    }

    public static BigInteger LinkToNum(ListNode? list) {
        List<int> digits = LinkedListTools.ToList(list);
        digits.Reverse();
        return BigInteger.Parse(string.Concat(digits));
    }
}
