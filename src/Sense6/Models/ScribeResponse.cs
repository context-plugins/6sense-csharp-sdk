using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sense6.Core.Extensions;
using Sense6.Core.Models;

namespace Sense6.Models;

public record ScribeResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company")]
    public Firmographs? Company { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scores")]
    public IReadOnlyList<ProductScore6SensePeopleApi>? Scores { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segments")]
    public Segments6SenseEnrichmentApi? Segments { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScribeResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Company.ValueEquals(other.Company)
            && Scores.ValueEquals(other.Scores)
            && Segments.ValueEquals(other.Segments)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Company);
        hash.AddValue(Scores);
        hash.AddValue(Segments);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
