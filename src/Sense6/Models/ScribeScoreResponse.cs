using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sense6.Core.Extensions;
using Sense6.Core.Models;

namespace Sense6.Models;

public record ScribeScoreResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scores")]
    public IReadOnlyList<ProductScore6SensePeopleApi>? Scores { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ScribeScoreResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Scores.ValueEquals(other.Scores)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Scores);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
