namespace Assignment13_2;

public static class NodeRemover {
    public static ListNode? RemoveFromTail(ListNode? head, int n) {
        List<int> values = LinkedListTools.ToList(head);
        values.RemoveAt(values.Count - n);
        return LinkedListTools.Create(values);
    }
}
