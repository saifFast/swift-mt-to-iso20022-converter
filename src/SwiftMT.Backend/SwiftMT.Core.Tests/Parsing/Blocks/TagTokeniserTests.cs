using SwiftMT.Core.Parsing.Blocks;

namespace SwiftMT.Core.Tests.Parsing.Blocks;

public class TagTokeniserTests
{
    [Fact]
    public void Tokenise_SingleLineTags_ReturnsNameAndValue()
    {
        var block4 = ":20:REF123\n:23B:CRED\n";

        var tags = TagTokeniser.Tokenise(block4);

        Assert.Equal(2, tags.Count);
        Assert.Equal(new MtTag("20", "REF123"), tags[0]);
        Assert.Equal(new MtTag("23B", "CRED"), tags[1]);
    }

    [Fact]
    public void Tokenise_MultiLineValue_JoinsLinesWithNewline()
    {
        var block4 = ":50K:/12345678\r\nJOHN DOE\r\n123 MAIN STREET\r\n:70:INVOICE 1\r\n";

        var tags = TagTokeniser.Tokenise(block4);

        Assert.Equal(2, tags.Count);
        Assert.Equal(new MtTag("50K", "/12345678\nJOHN DOE\n123 MAIN STREET"), tags[0]);
        Assert.Equal(new MtTag("70", "INVOICE 1"), tags[1]);
    }
}