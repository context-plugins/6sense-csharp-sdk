namespace Sense6.Requests.CompanyApi;

/// <summary>
/// The inputs of the GetCompanyDetails operation.
/// </summary>
public sealed record GetCompanyDetailsRequest
{
    /// <summary>
    /// Visitor IP address (IPv4 or IPv6).
    /// </summary>
    public required string Ip { get; init; }

    /// <summary>
    /// 6sense visitor tracking cookie.
    /// </summary>
    public string? EpsilonCookie { get; init; }

    /// <summary>
    /// Custom client-supplied identifier for tracking.
    /// </summary>
    public string? X6SCustomId { get; init; }
}
