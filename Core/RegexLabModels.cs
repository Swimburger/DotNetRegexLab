using System.Text.RegularExpressions;

namespace DotNetRegexLab.Core;

public enum RegexLabMode
{
    Match,
    Replace
}

public sealed record RegexLabRequest(
    string Pattern,
    string Input,
    RegexOptions Options,
    int TimeoutMilliseconds,
    RegexLabMode Mode = RegexLabMode.Match,
    string Replacement = "");

public sealed record CaptureResult(int Index, int Length, string Value);

public sealed record GroupResult(
    int Number,
    string Name,
    bool Success,
    int Index,
    int Length,
    string Value,
    IReadOnlyList<CaptureResult> Captures);

public sealed record MatchResult(
    int Number,
    int Index,
    int Length,
    string Value,
    IReadOnlyList<GroupResult> Groups);

public sealed record RegexLabResult(
    IReadOnlyList<MatchResult> Matches,
    string? ReplacementOutput,
    TimeSpan Elapsed,
    bool Truncated,
    string? Error)
{
    public bool Success => Error is null;
}
