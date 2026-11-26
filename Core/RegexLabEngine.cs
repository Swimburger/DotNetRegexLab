using System.Diagnostics;
using System.Text.RegularExpressions;

namespace DotNetRegexLab.Core;

public sealed class RegexLabEngine
{
    public const int MaximumPatternLength = 4_000;
    public const int MaximumInputLength = 250_000;
    public const int MaximumReplacementLength = 20_000;
    public const int MaximumMatches = 500;
    public const int MaximumCapturesPerGroup = 1_000;
    public const int MaximumOutputLength = 500_000;
    public const int MaximumTimeoutMilliseconds = 5_000;

    public RegexLabResult Evaluate(RegexLabRequest request)
    {
        var validationError = Validate(request);
        if (validationError is not null)
        {
            return Failed(validationError);
        }

        var stopwatch = Stopwatch.StartNew();
        try
        {
            var regex = new Regex(
                request.Pattern,
                request.Options,
                TimeSpan.FromMilliseconds(request.TimeoutMilliseconds));

            var groupNumbers = regex.GetGroupNumbers();
            var groupNames = regex.GetGroupNames();
            var namesByNumber = groupNumbers
                .Select((number, index) => (number, name: groupNames[index]))
                .ToDictionary(item => item.number, item => item.name);

            var matches = new List<MatchResult>();
            var current = regex.Match(request.Input);
            var truncated = false;

            while (current.Success)
            {
                if (matches.Count == MaximumMatches)
                {
                    truncated = true;
                    break;
                }

                matches.Add(ToResult(current, matches.Count + 1, groupNumbers, namesByNumber));
                current = current.NextMatch();
            }

            string? replacementOutput = null;
            if (request.Mode == RegexLabMode.Replace)
            {
                replacementOutput = regex.Replace(request.Input, request.Replacement);
                if (replacementOutput.Length > MaximumOutputLength)
                {
                    replacementOutput = replacementOutput[..MaximumOutputLength];
                    truncated = true;
                }
            }

            stopwatch.Stop();
            return new RegexLabResult(matches, replacementOutput, stopwatch.Elapsed, truncated, null);
        }
        catch (RegexMatchTimeoutException)
        {
            stopwatch.Stop();
            return new RegexLabResult([], null, stopwatch.Elapsed, false,
                $"Matching exceeded the {request.TimeoutMilliseconds} ms timeout. Simplify the pattern, reduce the input, or try NonBacktracking when the pattern supports it.");
        }
        catch (ArgumentException exception)
        {
            stopwatch.Stop();
            return new RegexLabResult([], null, stopwatch.Elapsed, false, exception.Message);
        }
    }

    private static MatchResult ToResult(
        Match match,
        int number,
        int[] groupNumbers,
        IReadOnlyDictionary<int, string> namesByNumber)
    {
        var groups = new List<GroupResult>(groupNumbers.Length);
        foreach (var groupNumber in groupNumbers)
        {
            var group = match.Groups[groupNumber];
            var captures = group.Captures
                .Cast<Capture>()
                .Take(MaximumCapturesPerGroup)
                .Select(capture => new CaptureResult(capture.Index, capture.Length, capture.Value))
                .ToArray();
            groups.Add(new GroupResult(
                groupNumber,
                namesByNumber[groupNumber],
                group.Success,
                group.Index,
                group.Length,
                group.Value,
                captures));
        }

        return new MatchResult(number, match.Index, match.Length, match.Value, groups);
    }

    private static string? Validate(RegexLabRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Pattern)) return "Enter a regular expression pattern.";
        if (request.Pattern.Length > MaximumPatternLength) return $"Keep the pattern under {MaximumPatternLength:N0} characters.";
        if (request.Input.Length > MaximumInputLength) return $"Keep the test input under {MaximumInputLength:N0} characters.";
        if (request.Replacement.Length > MaximumReplacementLength) return $"Keep the replacement under {MaximumReplacementLength:N0} characters.";
        if (request.TimeoutMilliseconds is < 1 or > MaximumTimeoutMilliseconds)
        {
            return $"Choose a timeout from 1 to {MaximumTimeoutMilliseconds:N0} milliseconds.";
        }

        return null;
    }

    private static RegexLabResult Failed(string message) => new([], null, TimeSpan.Zero, false, message);
}
