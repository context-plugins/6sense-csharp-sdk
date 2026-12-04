namespace Sense6.Requests.CompanyApi;

/// <summary>
/// The inputs of the GetAccountsList1 operation.
/// </summary>
public sealed record GetAccountsList1Request
{
    public required int SegmentId { get; init; }
}
