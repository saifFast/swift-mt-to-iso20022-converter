namespace SwiftMT.Core.Canonical;

public sealed record PaymentTransaction
{
    public string? InstructionId { get; init; }
    public string? EndToEndId { get; init; }
    public string? RelatedReference { get; init; }
    public Money? SettlementAmount { get; init; }
    public DateOnly? SettlementDate { get; init; }

    public Money? InstructedAmount { get; init; }
    public decimal? ExchangeRate { get; init; }
    public ChargeBearer? ChargeBearer { get; init; }

    public Party? Debtor { get; init; }
    public Account? DebtorAccount { get; init; }
    public Agent? DebtorAgent { get; init; }
    public Agent? IntermediaryAgent1 { get; init; }
    public Agent? CreditorAgent { get; init; }
    public Party? Creditor { get; init; }
    public Account? CreditorAccount { get; init; }

    public IReadOnlyList<string> RemittanceInfo { get; init; } = [];
    public string? RegulatoryReporting { get; init; }   // :77B:

    public PaymentTransaction? UnderlyingTransfer { get; init; }
};