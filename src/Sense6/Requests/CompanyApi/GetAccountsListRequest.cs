namespace Sense6.Requests.CompanyApi;

/// <summary>
/// The inputs of the GetAccountsList operation.
/// </summary>
public sealed record GetAccountsListRequest
{
    public required int SegmentId { get; init; }
}
