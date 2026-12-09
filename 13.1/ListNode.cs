namespace Assignment13_1;

public class ListNode {
    public int Value;
    public ListNode? Next;

    public ListNode(int value, ListNode? next = null) {
        Value = value;
        Next = next;
    }
}

public static class LinkedListTools {
    public static ListNode? Create(IEnumerable<int> values) {
        if (!values.Any()) {
            return null;
        }

        ListNode head = new ListNode(values.First());
        values.Skip(1).Aggregate(head, (currentNode, nextValue) => currentNode.Next = new ListNode(nextValue));
        return head;
    }

    public static List<int> ToList(ListNode? head) {
        List<int> values = new();

        for (ListNode? current = head; current != null; current = current.Next) {
            values.Add(current.Value);
        }

        return values;
    }

    public static string Format(ListNode? head) {
        return $"[{string.Join(",", ToList(head))}]";
    }
}
