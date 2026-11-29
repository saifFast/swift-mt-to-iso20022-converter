using SwiftMT.Core.Models;

namespace SwiftMT.Core.Canonical;

public sealed record CanonicalPayment
{
    public MessageType SourceType { get; init; }
    public required GroupHeader Group { get; init; }
    public IReadOnlyList<PaymentTransaction> Transactions { get; init; } = [];
}