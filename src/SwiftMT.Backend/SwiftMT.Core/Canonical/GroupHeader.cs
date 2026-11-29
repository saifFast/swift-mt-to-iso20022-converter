namespace SwiftMT.Core.Canonical;

public sealed record GroupHeader
{
    public required string Reference { get; init; }          // :20:
    public DateTime CreationDateTime { get; init; }          // UTC, generated at conversion time
    public int NumberOfTransactions { get; init; }
    public string SettlementMethod { get; init; } = "INDA";  // assumed, the mapper warns about it
    public DateOnly? SettlementDate { get; init; }           // MT102: from Sequence C :32A:
    public Money? TotalSettlementAmount { get; init; }       // MT102: from Sequence C :32A:
}