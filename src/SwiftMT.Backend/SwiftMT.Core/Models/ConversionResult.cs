namespace SwiftMT.Core.Models;

public sealed record ConversionResult
{
    public bool Success { get; init; }
    public MessageType? DetectedType { get; init; }
    public MxMessageType? TargetType { get; init; }
    public string? Xml {get; init; }
    public IReadOnlyList<FieldMapping> Mappings {get; init; } = [];
    public IReadOnlyList<string> Errors {get; init; } = [];
    public IReadOnlyList<string> Warnings {get; init; } = [];

}
