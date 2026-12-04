using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sense6.Core.Extensions;
using Sense6.Core.Models;
using Sense6.Core.Validation.Attributes;

namespace Sense6.Models;

public record Firmographs
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("domain")]
    public string? Domain { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("country")]
    public string? Country { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("countryISOCode")]
    public string? CountryIsoCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public string? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("city")]
    public string? City { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("streetAddress")]
    public string? StreetAddress { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("postalCode")]
    public string? PostalCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companyPhone")]
    public string? CompanyPhone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industry")]
    public string? Industry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("employeeRange")]
    public string? EmployeeRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revenueRange")]
    public string? RevenueRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("employeeCount")]
    public string? EmployeeCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("annualRevenue")]
    public string? AnnualRevenue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("segments")]
    [UniqueItems]
    public IReadOnlyList<string>? Segments { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industryV2RankedList")]
    public IReadOnlyList<string>? IndustryV2RankedList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("siccode")]
    public string? Siccode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("naicscode")]
    public string? Naicscode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sicdescription")]
    public string? Sicdescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("naicsdescription")]
    public string? Naicsdescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("naciscode")]
    public string? Naciscode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industry_v2")]
    public IReadOnlyList<string>? IndustryV2 { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Firmographs? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Domain.ValueEquals(other.Domain)
            && Name.ValueEquals(other.Name)
            && Region.ValueEquals(other.Region)
            && Country.ValueEquals(other.Country)
            && CountryIsoCode.ValueEquals(other.CountryIsoCode)
            && State.ValueEquals(other.State)
            && City.ValueEquals(other.City)
            && StreetAddress.ValueEquals(other.StreetAddress)
            && PostalCode.ValueEquals(other.PostalCode)
            && CompanyPhone.ValueEquals(other.CompanyPhone)
            && Industry.ValueEquals(other.Industry)
            && EmployeeRange.ValueEquals(other.EmployeeRange)
            && RevenueRange.ValueEquals(other.RevenueRange)
            && EmployeeCount.ValueEquals(other.EmployeeCount)
            && AnnualRevenue.ValueEquals(other.AnnualRevenue)
            && Segments.ValueEquals(other.Segments)
            && IndustryV2RankedList.ValueEquals(other.IndustryV2RankedList)
            && Siccode.ValueEquals(other.Siccode)
            && Naicscode.ValueEquals(other.Naicscode)
            && Sicdescription.ValueEquals(other.Sicdescription)
            && Naicsdescription.ValueEquals(other.Naicsdescription)
            && Naciscode.ValueEquals(other.Naciscode)
            && IndustryV2.ValueEquals(other.IndustryV2)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Domain);
        hash.AddValue(Name);
        hash.AddValue(Region);
        hash.AddValue(Country);
        hash.AddValue(CountryIsoCode);
        hash.AddValue(State);
        hash.AddValue(City);
        hash.AddValue(StreetAddress);
        hash.AddValue(PostalCode);
        hash.AddValue(CompanyPhone);
        hash.AddValue(Industry);
        hash.AddValue(EmployeeRange);
        hash.AddValue(RevenueRange);
        hash.AddValue(EmployeeCount);
        hash.AddValue(AnnualRevenue);
        hash.AddValue(Segments);
        hash.AddValue(IndustryV2RankedList);
        hash.AddValue(Siccode);
        hash.AddValue(Naicscode);
        hash.AddValue(Sicdescription);
        hash.AddValue(Naicsdescription);
        hash.AddValue(Naciscode);
        hash.AddValue(IndustryV2);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
