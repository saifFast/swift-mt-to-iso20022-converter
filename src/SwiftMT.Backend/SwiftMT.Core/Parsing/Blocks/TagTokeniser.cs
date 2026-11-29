using System.Text.RegularExpressions;

namespace SwiftMT.Core.Parsing.Blocks;

public static partial class TagTokeniser
{
    // A tag starts a line: ":" + 2 digits + optional option letter + ":" + value
    [GeneratedRegex(@"^:(\d{2}[A-Z]?):(.*)$")]
    private static partial Regex TagStart();

    public static IReadOnlyList<MtTag> Tokenise(string block4)
    {
        var tags = new List<MtTag>();
        string? name = null;
        var value = new List<string>();

        foreach (var rawLine in block4.Split('\n'))
        {
            var line = rawLine.TrimEnd('\r');
            var match = TagStart().Match(line);

            if (match.Success)
            {
                if (name is not null)
                    tags.Add(Build(name, value));

                name = match.Groups[1].Value;
                value = [match.Groups[2].Value];
            }
            else if (name is not null)
            {
                value.Add(line);
            }
        }

        if (name is not null)
            tags.Add(Build(name, value));

        return tags;
    }

    private static MtTag Build(string name, List<string> lines)
    {
        while (lines.Count > 1 && lines[^1].Length == 0)
            lines.RemoveAt(lines.Count - 1);

        return new MtTag(name, string.Join('\n', lines));
    }
}