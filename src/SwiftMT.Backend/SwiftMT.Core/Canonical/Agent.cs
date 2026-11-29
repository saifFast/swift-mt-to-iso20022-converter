namespace SwiftMT.Core.Canonical;

public sealed record Agent
{
    public string? Bic { get; init; }
    public string? Name { get; init; }
    public IReadOnlyList<string> AddressLines { get; init; } = [];
}