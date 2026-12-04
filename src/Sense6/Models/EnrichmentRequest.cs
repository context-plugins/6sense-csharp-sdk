using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sense6.Core.Extensions;
using Sense6.Core.Models;

namespace Sense6.Models;

/// <summary>
/// At least one of email, linkedInUrl, or peopleId is required.
/// </summary>
public record EnrichmentRequest
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkedInUrl")]
    public string? LinkedInUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("peopleId")]
    public string? PeopleId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referenceKeys")]
    public IReadOnlyDictionary<string, string>? ReferenceKeys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnrichmentRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Email.ValueEquals(other.Email)
            && LinkedInUrl.ValueEquals(other.LinkedInUrl)
            && PeopleId.ValueEquals(other.PeopleId)
            && ReferenceKeys.ValueEquals(other.ReferenceKeys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Email);
        hash.AddValue(LinkedInUrl);
        hash.AddValue(PeopleId);
        hash.AddValue(ReferenceKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
