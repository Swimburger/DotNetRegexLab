using System.Text.RegularExpressions;
using DotNetRegexLab.Core;

namespace DotNetRegexLab.Data;

public sealed record RegexExample(
    string Key,
    string Label,
    string Description,
    string Pattern,
    string Input,
    RegexOptions Options = RegexOptions.None,
    RegexLabMode Mode = RegexLabMode.Match,
    string Replacement = "");

public static class RegexExamples
{
    public static readonly IReadOnlyList<RegexExample> All =
    [
        new(
            "named-log-fields",
            "Named log fields",
            "Extract structured fields from log lines with named groups.",
            @"^(?<timestamp>\d{4}-\d{2}-\d{2}T\S+)\s+(?<level>INFO|WARN|ERROR)\s+(?<message>.+)$",
            "2026-11-26T09:14:00Z INFO Application started\n2026-11-26T09:15:12Z ERROR Connection failed",
            RegexOptions.Multiline),
        new(
            "capture-history",
            "Repeated capture history",
            ".NET retains every capture made by a repeated group, not only the final value.",
            @"(?<word>\w+)(?:,\s*(?<word>\w+))*",
            "red, green, blue"),
        new(
            "duplicate-words",
            "Named backreference",
            "Find adjacent duplicate words with a .NET named backreference.",
            @"\b(?<word>\w+)\s+\k<word>\b",
            "This is is a sentence with with duplicate words.",
            RegexOptions.IgnoreCase),
        new(
            "mixed-lines",
            "Multiline anchors",
            "See how ^ and $ behave for each line when Multiline is enabled.",
            @"^(?<level>INFO|WARN|ERROR):\s*(?<message>.+)$",
            "INFO: Ready\r\nWARN: Cache is cold\nERROR: Request failed",
            RegexOptions.Multiline),
        new(
            "nonbacktracking",
            "NonBacktracking engine",
            "Use the linear-time engine for a compatible pattern.",
            @"\b[a-z]+\d+\b",
            "Orders AB12, ticket xy987, and plain text.",
            RegexOptions.IgnoreCase | RegexOptions.NonBacktracking),
        new(
            "balancing-groups",
            "Balancing groups",
            "A .NET-specific capture stack verifies balanced parentheses.",
            @"^((?<Open>\()|(?<-Open>\)))*(?(Open)(?!))$",
            "(()())"),
        new(
            "named-replacement",
            "Named replacement",
            "Reorder names with .NET replacement tokens.",
            @"(?<last>\w+),\s*(?<first>\w+)",
            "Lovelace, Ada\nHopper, Grace",
            RegexOptions.None,
            RegexLabMode.Replace,
            "${first} ${last}")
    ];
}
