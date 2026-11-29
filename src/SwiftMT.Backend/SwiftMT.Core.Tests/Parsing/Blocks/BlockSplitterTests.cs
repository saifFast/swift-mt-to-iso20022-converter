using SwiftMT.Core.Parsing.Blocks;

namespace SwiftMT.Core.Tests.Parsing.Blocks;

public class BlockSplitterTests
{
    [Fact]
    public void Split_FullMessage_ReturnsAllThreeBlocks()
    {
        var message = "{1:F01BANKUS33AXXX0000000000}{2:I103BANKDEFFXXXXN}{4:\r\n:20:REF1\r\n:23B:CRED\r\n-}";

        var blocks = BlockSplitter.Split(message);

        Assert.Equal("F01BANKUS33AXXX0000000000", blocks.Basic);
        Assert.Equal("I103BANKDEFFXXXXN", blocks.Application);
        Assert.Equal(":20:REF1\r\n:23B:CRED", blocks.Text);
    }

    [Fact]
    public void Split_NoBlock4_ReturnsNullText()
    {
        var blocks = BlockSplitter.Split("{1:F01BANKUS33AXXX0000000000}{2:I103BANKDEFFXXXXN}");

        Assert.Null(blocks.Text);
    }
}