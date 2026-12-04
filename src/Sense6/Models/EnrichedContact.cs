using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Sense6.Core.Extensions;
using Sense6.Core.Models;
using Sense6.Models.Enums;

namespace Sense6.Models;

public record EnrichedContact
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("id")]
    public string? Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    public string? Email { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emailConfidence")]
    public EmailConfidence? EmailConfidence { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fullName")]
    public string? FullName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstName")]
    public string? FirstName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastName")]
    public string? LastName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobTitle")]
    public string? JobTitle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobFunction")]
    public string? JobFunction { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobLevel")]
    public string? JobLevel { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("jobSeniority")]
    public string? JobSeniority { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phone")]
    public string? Phone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mobilePhone")]
    public string? MobilePhone { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkedinUrl")]
    public string? LinkedinUrl { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linkedinId")]
    public string? LinkedinId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("twitterHandle")]
    public string? TwitterHandle { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("location")]
    public string? Location { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("skills")]
    public IReadOnlyList<string>? Skills { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("education")]
    public IReadOnlyList<Education>? Education { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("company")]
    public Company6SenseEnrichmentApi? Company { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("referenceKeys")]
    public IReadOnlyDictionary<string, string>? ReferenceKeys
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EnrichedContact? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Id.ValueEquals(other.Id)
            && Email.ValueEquals(other.Email)
            && EmailConfidence.ValueEquals(other.EmailConfidence)
            && FullName.ValueEquals(other.FullName)
            && FirstName.ValueEquals(other.FirstName)
            && LastName.ValueEquals(other.LastName)
            && JobTitle.ValueEquals(other.JobTitle)
            && JobFunction.ValueEquals(other.JobFunction)
            && JobLevel.ValueEquals(other.JobLevel)
            && JobSeniority.ValueEquals(other.JobSeniority)
            && Phone.ValueEquals(other.Phone)
            && MobilePhone.ValueEquals(other.MobilePhone)
            && LinkedinUrl.ValueEquals(other.LinkedinUrl)
            && LinkedinId.ValueEquals(other.LinkedinId)
            && TwitterHandle.ValueEquals(other.TwitterHandle)
            && Location.ValueEquals(other.Location)
            && Skills.ValueEquals(other.Skills)
            && Education.ValueEquals(other.Education)
            && Company.ValueEquals(other.Company)
            && ReferenceKeys.ValueEquals(other.ReferenceKeys)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Id);
        hash.AddValue(Email);
        hash.AddValue(EmailConfidence);
        hash.AddValue(FullName);
        hash.AddValue(FirstName);
        hash.AddValue(LastName);
        hash.AddValue(JobTitle);
        hash.AddValue(JobFunction);
        hash.AddValue(JobLevel);
        hash.AddValue(JobSeniority);
        hash.AddValue(Phone);
        hash.AddValue(MobilePhone);
        hash.AddValue(LinkedinUrl);
        hash.AddValue(LinkedinId);
        hash.AddValue(TwitterHandle);
        hash.AddValue(Location);
        hash.AddValue(Skills);
        hash.AddValue(Education);
        hash.AddValue(Company);
        hash.AddValue(ReferenceKeys);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
