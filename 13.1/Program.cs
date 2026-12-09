using Assignment13_1;

Console.WriteLine("Assignment 13.1");
Console.WriteLine();
Console.WriteLine("Add Two Numbers");
Console.WriteLine("Two sets of numbers will be reversed, then added together.\nThe sum will then also be reversed.");
Console.WriteLine();
Console.WriteLine("Examples:");
ShowSum(new[] { 2, 4, 3 }, new[] { 5, 6, 4 });
ShowSum(new[] { 0 }, new[] { 0 });
ShowSum(new[] { 9, 9, 9, 9, 9, 9, 9 }, new[] { 9, 9, 9, 9 });
Console.WriteLine();
Console.WriteLine("Enter digits 0 to 9 separated by commas for each list (q to quit):");

while (true) {
    Console.Write("List 1> ");
    string? firstLine = Console.ReadLine();

    if ((firstLine != null && firstLine.Trim().ToLower() == "q") || firstLine == "" || firstLine == null) {
        break;
    }

    int[]? firstNums = InputReader.ParseNumbers(firstLine);
    if (firstNums == null || !firstNums.All(digit => digit >= 0 && digit <= 9)) {
        Console.WriteLine("Please enter only digits 0 to 9, separated by commas. Example: 2,4,3.");
        continue;
    }

    if (firstNums.Length == 0) {
        Console.WriteLine("Please enter at least one digit.");
        continue;
    }

    Console.Write("List 2> ");
    string? secondLine = Console.ReadLine();

    if ((secondLine != null && secondLine.Trim().ToLower() == "q") || secondLine == "" || secondLine == null) {
        break;
    }

    int[]? secondNums = InputReader.ParseNumbers(secondLine);
    if (secondNums == null || !secondNums.All(digit => digit >= 0 && digit <= 9)) {
        Console.WriteLine("Please enter only digits 0 to 9, separated by commas. Example: 5,6,4.");
        continue;
    }

    if (secondNums.Length == 0) {
        Console.WriteLine("Please enter at least one digit.");
        continue;
    }

    ShowSum(firstNums, secondNums);
}

static void ShowSum(int[] firstNums, int[] secondNums) {
    ListNode? firstList = LinkedListTools.Create(firstNums);
    ListNode? secondList = LinkedListTools.Create(secondNums);
    ListNode? sumList = LinkedAddition.SumLists(firstList, secondList);
    Console.WriteLine($"\nList 1 {LinkedListTools.Format(firstList)} ({LinkedAddition.LinkToNum(firstList)}) + List 2 {LinkedListTools.Format(secondList)} ({LinkedAddition.LinkToNum(secondList)}) = {LinkedListTools.Format(sumList)} ({LinkedAddition.LinkToNum(sumList)})");
}
