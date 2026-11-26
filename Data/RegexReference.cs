namespace DotNetRegexLab.Data;

public sealed record RegexReferenceItem(string Category, string Token, string Description);

public static class RegexReference
{
    public static readonly IReadOnlyList<RegexReferenceItem> Items =
    [
        new("Groups", "(?<name>…)", "Named capturing group"),
        new("Groups", "(?:…)", "Noncapturing group"),
        new("Groups", "(?<open-open2>…)", ".NET balancing group"),
        new("References", @"\k<name>", "Named backreference in a pattern"),
        new("Assertions", "(?=…)", "Positive lookahead"),
        new("Assertions", "(?<=…)", "Positive lookbehind"),
        new("Assertions", "(?>…)", "Atomic group"),
        new("Classes", @"\p{L}", "Any Unicode letter"),
        new("Classes", @"\d", "Decimal digit"),
        new("Anchors", @"\A", "Absolute start of input"),
        new("Anchors", @"\z", "Absolute end of input"),
        new("Anchors", @"\b", "Word boundary"),
        new("Quantifiers", "*?", "Lazy zero-or-more quantifier"),
        new("Quantifiers", "{n,m}", "Between n and m repetitions")
    ];

    public static readonly IReadOnlyList<RegexReferenceItem> Replacements =
    [
        new("Replacement", "$1", "Last capture of numbered group 1"),
        new("Replacement", "${name}", "Last capture of a named group"),
        new("Replacement", "$$", "Literal dollar sign"),
        new("Replacement", "$&", "Entire match"),
        new("Replacement", "$`", "Text before the match"),
        new("Replacement", "$'", "Text after the match"),
        new("Replacement", "$+", "Last captured group"),
        new("Replacement", "$_", "Entire input string")
    ];
}
