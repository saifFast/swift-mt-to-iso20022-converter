namespace SwiftMT.Core.Models;

public sealed record FieldMapping
{
    public required string SourceTag { get; init; }
    public int? TransactionIndex { get; init; }
    public string? Sequence { get; init; }
    public string? SourceValue { get; init; }
    public string? TargetPath { get; init; }
    public string? TargetValue { get; init; }
    public required MappingStatus Status { get; init; }
    public double? Confidence { get; init; }
    public string? Note { get; init; }
};
