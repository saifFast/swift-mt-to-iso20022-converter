using SwiftMT.Core.Models;
using SwiftMT.Core.Parsing;
using SwiftMT.Core.Parsing.Blocks;

namespace SwiftMT.Core.Tests.Parsing;

public class MessageTypeDetectorTests
{
    [Theory]
    [InlineData("I103BANKDEFFXXXXN", MessageType.Mt103)]
    [InlineData("O1031200240115BANKDEFFXXXX", MessageType.Mt103)]
    [InlineData("I102BANKDEFFXXXXN", MessageType.Mt102)]
    [InlineData("I202BANKDEFFXXXXN", MessageType.Mt202)]
    public void Detect_KnownType_ReturnsMessageType(string header, MessageType expected)
    {
        var blocks = new MtBlocks(null, header, null);

        Assert.Equal(expected, MessageTypeDetector.Detect(blocks));
    }

    [Theory]
    [InlineData("I999BANKDEFFXXXXN")]
    [InlineData("I1")]
    [InlineData(null)]
    public void Detect_UnknownOrMissing_ReturnsNull(string? header)
    {
        var blocks = new MtBlocks(null, header, null);

        Assert.Null(MessageTypeDetector.Detect(blocks));
    }
}