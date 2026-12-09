namespace Assignment13_2;

public static class InputReader {
    public static int[]? ParseNumbers(string? text) {
        if (string.IsNullOrWhiteSpace(text)) {
            return Array.Empty<int>();
        }

        string[] parts = text.Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

        if (!parts.All(part => int.TryParse(part, out _))) {
            return null;
        }

        return parts.Select(int.Parse).ToArray();
    }
}
