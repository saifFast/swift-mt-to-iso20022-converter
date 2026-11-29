using System.Text.RegularExpressions;

namespace SwiftMT.Core.Parsing.Blocks;

public static partial class BlockSplitter
{
    // {1:...} {2:...} {4:...}; SWIFT text never contains braces, so [^}]* is safe
    [GeneratedRegex(@"\{(\d):([^}]*)\}")]
    private static partial Regex Block();

    // The "-" that closes block 4 sits on its own line
    [GeneratedRegex(@"\r?\n-\s*$")]
    private static partial Regex TextTerminator();

    public static MtBlocks Split(string message)
    {
        string? basic = null, application = null, text = null;

        foreach (Match m in Block().Matches(message))
        {
            var content = m.Groups[2].Value;
            switch (m.Groups[1].Value)
            {
                case "1": basic = content; break;
                case "2": application = content; break;
                case "4":
                    text = TextTerminator().Replace(content, "").TrimStart('\r', '\n');
                    break;
            }
        }

        return new MtBlocks(basic, application, text);
    }
}