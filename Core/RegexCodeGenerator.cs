using System.Text;
using System.Text.RegularExpressions;

namespace DotNetRegexLab.Core;

public static class RegexCodeGenerator
{
    public static string Runtime(RegexLabRequest request)
    {
        var options = FormatOptions(request.Options);
        var operation = request.Mode == RegexLabMode.Replace
            ? $"var output = regex.Replace(input, {Literal(request.Replacement)});"
            : "var matches = regex.Matches(input);";

        return $$"""
            using System.Text.RegularExpressions;

            var input = {{Literal(request.Input)}};
            var regex = new Regex(
                {{Literal(request.Pattern)}},
                {{options}},
                TimeSpan.FromMilliseconds({{request.TimeoutMilliseconds}}));

            {{operation}}
            """;
    }

    public static string Generated(RegexLabRequest request)
    {
        var options = FormatOptions(request.Options & ~RegexOptions.Compiled);
        var operation = request.Mode == RegexLabMode.Replace
            ? $"var output = Pattern().Replace(input, {Literal(request.Replacement)});"
            : "var matches = Pattern().Matches(input);";

        return $$"""
            using System.Text.RegularExpressions;

            partial class Regexes
            {
                [GeneratedRegex({{Literal(request.Pattern)}}, {{options}}, matchTimeoutMilliseconds: {{request.TimeoutMilliseconds}})]
                private static partial Regex Pattern();

                public static void Run(string input)
                {
                    {{operation}}
                }
            }
            """;
    }

    public static string FormatOptions(RegexOptions options)
    {
        if (options == RegexOptions.None) return "RegexOptions.None";

        var values = Enum.GetValues<RegexOptions>()
            .Where(value => value != RegexOptions.None && options.HasFlag(value))
            .Select(value => $"RegexOptions.{value}");
        return string.Join(" | ", values);
    }

    public static string Literal(string value)
    {
        var builder = new StringBuilder(value.Length + 2).Append('"');
        foreach (var character in value)
        {
            builder.Append(character switch
            {
                '\\' => "\\\\",
                '"' => "\\\"",
                '\r' => "\\r",
                '\n' => "\\n",
                '\t' => "\\t",
                '\0' => "\\0",
                _ when char.IsControl(character) => $"\\u{(int)character:x4}",
                _ => character
            });
        }

        return builder.Append('"').ToString();
    }
}
