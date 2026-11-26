using System.Text.RegularExpressions;
using DotNetRegexLab.Core;

namespace DotNetRegexLab.Tests;

public sealed class RegexLabEngineTests
{
    private readonly RegexLabEngine engine = new();

    [Fact]
    public void PreservesEveryCaptureFromARepeatedGroup()
    {
        var result = engine.Evaluate(new RegexLabRequest(
            @"(?<word>\w+)(?:,\s*(?<word>\w+))*",
            "red, green, blue",
            RegexOptions.None,
            250));

        Assert.True(result.Success);
        var word = Assert.Single(result.Matches).Groups.Single(group => group.Name == "word");
        Assert.Equal(["red", "green", "blue"], word.Captures.Select(capture => capture.Value));
    }

    [Fact]
    public void ReplacesUsingDotNetNamedGroupSyntax()
    {
        var result = engine.Evaluate(new RegexLabRequest(
            @"(?<last>\w+),\s*(?<first>\w+)",
            "Lovelace, Ada",
            RegexOptions.None,
            250,
            RegexLabMode.Replace,
            "${first} ${last}"));

        Assert.True(result.Success);
        Assert.Equal("Ada Lovelace", result.ReplacementOutput);
    }

    [Fact]
    public void ReturnsActionableErrorsForInvalidPatterns()
    {
        var result = engine.Evaluate(new RegexLabRequest("(", "text", RegexOptions.None, 250));

        Assert.False(result.Success);
        Assert.Contains("Invalid pattern", result.Error, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void LimitsTheNumberOfMaterializedMatches()
    {
        var result = engine.Evaluate(new RegexLabRequest(@"\w", new string('a', 600), RegexOptions.None, 250));

        Assert.True(result.Success);
        Assert.Equal(RegexLabEngine.MaximumMatches, result.Matches.Count);
        Assert.True(result.Truncated);
    }

    [Fact]
    public void GeneratesEscapedRuntimeAndSourceGeneratedCode()
    {
        var request = new RegexLabRequest(@"\b(?<word>\w+)\b", "one\ntwo", RegexOptions.IgnoreCase, 500);

        Assert.Contains("RegexOptions.IgnoreCase", RegexCodeGenerator.Runtime(request));
        Assert.Contains("\\\\b", RegexCodeGenerator.Generated(request));
        Assert.Contains("matchTimeoutMilliseconds: 500", RegexCodeGenerator.Generated(request));
    }
}
