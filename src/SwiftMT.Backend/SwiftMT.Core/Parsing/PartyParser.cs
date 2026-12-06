using SwiftMT.Core.Canonical;

namespace SwiftMT.Core.Parsing;

public sealed record ParsedParty(Party Party, Account? Account);

public static class PartyParser
{
    public static ParsedParty ParseFreeText(string value)
    {
        var lines = value.Split('\n').Select(l => l.TrimEnd('\r')).ToList();

        Account? account = null;
        if (lines.Count > 0 && lines[0].StartsWith('/'))
        {
            account = new Account(lines[0][1..]);
            lines.RemoveAt(0);
        }

        var party = new Party
        {
            Name = lines.FirstOrDefault(),
            AddressLines = lines.Skip(1).ToList()
        };

        return new ParsedParty(party, account);
    }
}