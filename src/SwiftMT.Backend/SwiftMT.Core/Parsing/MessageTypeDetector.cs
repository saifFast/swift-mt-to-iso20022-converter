using SwiftMT.Core.Models;
using SwiftMT.Core.Parsing.Blocks;

namespace SwiftMT.Core.Parsing;

public static class MessageTypeDetector
{
    public static MessageType? Detect(MtBlocks blocks)
    {
        var header = blocks.Application;
        if (header is null || header.Length < 4)
            return null;

        return header[1..4] switch
        {
            "103" => MessageType.Mt103,
            "102" => MessageType.Mt102,
            "202" => MessageType.Mt202,
            _ => null
        };
    }
}