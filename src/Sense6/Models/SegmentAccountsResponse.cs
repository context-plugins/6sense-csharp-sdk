using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sense6.Core.Extensions;
using Sense6.Core.Models;

namespace Sense6.Models;

public record SegmentAccountsResponse
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public int? Count { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accounts")]
    public IReadOnlyList<Account>? Accounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SegmentAccountsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Count.ValueEquals(other.Count)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && Accounts.ValueEquals(other.Accounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Count);
        hash.AddValue(CreatedAt);
        hash.AddValue(Accounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
