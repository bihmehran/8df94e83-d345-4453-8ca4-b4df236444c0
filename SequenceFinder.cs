namespace LIS.Core;

/// <summary>
/// Finds the longest strictly increasing contiguous subsequence in a
/// space-separated string of integers.
/// </summary>
public static class SequenceFinder
{
    /// <summary>
    /// Returns the longest strictly increasing contiguous subsequence
    /// from the input string. If two subsequences share the longest
    /// length, the earliest one is returned.
    /// </summary>
    /// <param name="input">
    /// A string of integers separated by single whitespace, e.g. "6 1 5 9 2".
    /// </param>
    /// <returns>
    /// A space-separated string of the winning subsequence integers.
    /// </returns>
    /// <exception cref="ArgumentException">
    /// Thrown when the input is null, empty, or contains non-integer tokens.
    /// </exception>
    public static string FindLongestIncreasingSubsequence(string input)
    {
        var numbers = Parse(input);

        // Indexes marking the start and length of the best run found so far.
        int bestStart = 0;
        int bestLength = 1;

        // Indexes marking the start and length of the current run.
        int currentStart = 0;
        int currentLength = 1;

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > numbers[i - 1])
            {
                // Extend the current run.
                currentLength++;
            }
            else
            {
                // The run has broken — start a new one from i.
                currentStart = i;
                currentLength = 1;
            }

            // Only update the best if we strictly surpass it,
            // preserving the earliest run on a tie.
            if (currentLength > bestLength)
            {
                bestStart = currentStart;
                bestLength = currentLength;
            }
        }

        return string.Join(" ", numbers[bestStart..(bestStart + bestLength)]);
    }

    /// <summary>
    /// Splits the input string on whitespace and parses each token as an integer.
    /// </summary>
    private static int[] Parse(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            throw new ArgumentException("Input must not be null or empty.", nameof(input));

        var tokens = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var numbers = new int[tokens.Length];

        for (int i = 0; i < tokens.Length; i++)
        {
            if (!int.TryParse(tokens[i], out numbers[i]))
                throw new ArgumentException(
                    $"Token '{tokens[i]}' at position {i} is not a valid integer.", nameof(input));
        }

        return numbers;
    }
}
