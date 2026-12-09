using Assignment13_2;

Console.WriteLine("Assignment 13.2");
Console.WriteLine();
Console.WriteLine("Remove a Node From End of List");
Console.WriteLine("Builds a singly linked list from your numbers and removes the node that is n places from the end.");
Console.WriteLine();
Console.WriteLine("Examples:");
ShowRemoved(new[] { 1, 2, 3, 4, 5 }, 2);
ShowRemoved(new[] { 1 }, 1);
ShowRemoved(new[] { 1, 2 }, 1);
Console.WriteLine();
Console.WriteLine("Enter numbers separated by commas, then n (q to quit):");

while (true) {
    Console.Write("List> ");
    string? line = Console.ReadLine();

    if ((line != null && line.Trim().ToLower() == "q") || line == "" || line == null) {
        break;
    }

    int[]? values = InputReader.ParseNumbers(line);
    if (values == null) {
        Console.WriteLine("Please enter whole numbers separated by commas. Example: 1,2,3,4,5.");
        continue;
    }

    if (values.Length == 0) {
        Console.WriteLine("Please enter at least one number.");
        continue;
    }

    Console.Write("Number from end to remove> ");
    string? removeNum = Console.ReadLine();

    if ((removeNum != null && removeNum.Trim().ToLower() == "q") || removeNum == "" || removeNum == null) {
        break;
    }

    if (!int.TryParse(removeNum, out int num) || num < 1 || num > values.Length) {
        Console.WriteLine($"Please enter a whole number from 1 to {values.Length}.");
        continue;
    }

    ShowRemoved(values, num);
}

static void ShowRemoved(int[] values, int n) {
    ListNode? head = LinkedListTools.Create(values);
    ListNode? newHead = NodeRemover.RemoveFromTail(head, n);
    Console.WriteLine($"\nInput  = {LinkedListTools.Format(head)}, n = {n}\n\nOutput = {LinkedListTools.Format(newHead)}");
}
