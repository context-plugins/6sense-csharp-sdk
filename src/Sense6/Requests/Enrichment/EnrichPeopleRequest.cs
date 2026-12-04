using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Sense6.Models;

namespace Sense6.Requests.Enrichment;

/// <summary>
/// The inputs of the EnrichPeople operation.
/// </summary>
public sealed record EnrichPeopleRequest
{
    [MaxLength(25)]
    public required IReadOnlyList<EnrichmentRequest> Body { get; init; }
}
