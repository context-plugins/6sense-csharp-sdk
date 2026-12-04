using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sense6.Core.Extensions;
using Sense6.Core.Models;
using Sense6.Models.Enums;

namespace Sense6.Models;

public record Company
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company_match")]
    public CompanyMatch? CompanyMatch { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("additional_comment")]
    public string? AdditionalComment { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("companyId")]
    public string? CompanyId { get; init; }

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
    [JsonPropertyName("country_iso_code")]
    public string? CountryIsoCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state")]
    public string? State { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("state_code")]
    public string? StateCode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("city")]
    public string? City { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("address")]
    public string? Address { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("zip")]
    public string? Zip { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industry")]
    public string? Industry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("industry_v2")]
    public IReadOnlyList<IndustryV2>? IndustryV2 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("employee_range")]
    public string? EmployeeRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("employee_count")]
    public int? EmployeeCount { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revenue_range")]
    public string? RevenueRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("annual_revenue")]
    public double? AnnualRevenue { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_blacklisted")]
    public bool? IsBlacklisted { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_6qa")]
    public bool? Is6Qa { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoIP_country")]
    public string? GeoIpCountry { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoIP_state")]
    public string? GeoIpState { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("geoIP_city")]
    public string? GeoIpCity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sic")]
    public string? Sic { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sic_description")]
    public string? SicDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("naics")]
    public string? Naics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("naics_description")]
    public string? NaicsDescription { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Company? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CompanyMatch.ValueEquals(other.CompanyMatch)
            && AdditionalComment.ValueEquals(other.AdditionalComment)
            && CompanyId.ValueEquals(other.CompanyId)
            && Domain.ValueEquals(other.Domain)
            && Name.ValueEquals(other.Name)
            && Region.ValueEquals(other.Region)
            && Country.ValueEquals(other.Country)
            && CountryIsoCode.ValueEquals(other.CountryIsoCode)
            && State.ValueEquals(other.State)
            && StateCode.ValueEquals(other.StateCode)
            && City.ValueEquals(other.City)
            && Address.ValueEquals(other.Address)
            && Zip.ValueEquals(other.Zip)
            && Phone.ValueEquals(other.Phone)
            && Industry.ValueEquals(other.Industry)
            && IndustryV2.ValueEquals(other.IndustryV2)
            && EmployeeRange.ValueEquals(other.EmployeeRange)
            && EmployeeCount.ValueEquals(other.EmployeeCount)
            && RevenueRange.ValueEquals(other.RevenueRange)
            && AnnualRevenue.ValueEquals(other.AnnualRevenue)
            && IsBlacklisted.ValueEquals(other.IsBlacklisted)
            && Is6Qa.ValueEquals(other.Is6Qa)
            && GeoIpCountry.ValueEquals(other.GeoIpCountry)
            && GeoIpState.ValueEquals(other.GeoIpState)
            && GeoIpCity.ValueEquals(other.GeoIpCity)
            && Sic.ValueEquals(other.Sic)
            && SicDescription.ValueEquals(other.SicDescription)
            && Naics.ValueEquals(other.Naics)
            && NaicsDescription.ValueEquals(other.NaicsDescription)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CompanyMatch);
        hash.AddValue(AdditionalComment);
        hash.AddValue(CompanyId);
        hash.AddValue(Domain);
        hash.AddValue(Name);
        hash.AddValue(Region);
        hash.AddValue(Country);
        hash.AddValue(CountryIsoCode);
        hash.AddValue(State);
        hash.AddValue(StateCode);
        hash.AddValue(City);
        hash.AddValue(Address);
        hash.AddValue(Zip);
        hash.AddValue(Phone);
        hash.AddValue(Industry);
        hash.AddValue(IndustryV2);
        hash.AddValue(EmployeeRange);
        hash.AddValue(EmployeeCount);
        hash.AddValue(RevenueRange);
        hash.AddValue(AnnualRevenue);
        hash.AddValue(IsBlacklisted);
        hash.AddValue(Is6Qa);
        hash.AddValue(GeoIpCountry);
        hash.AddValue(GeoIpState);
        hash.AddValue(GeoIpCity);
        hash.AddValue(Sic);
        hash.AddValue(SicDescription);
        hash.AddValue(Naics);
        hash.AddValue(NaicsDescription);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
