using System;
using System.Text.Json.Serialization;
using Sense6.Core.Enum;

namespace Sense6.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<CompanyMatch>))]
public sealed class CompanyMatch : OpenStringEnum<CompanyMatch>
{
    private CompanyMatch(string value) : base(value)
    {
    }

    public static readonly CompanyMatch MatchMember = new("Match");

    public static readonly CompanyMatch NonActionableMatch = new("Non-actionable Match");

    public static readonly CompanyMatch NoMatch = new("No Match");

    public TResult Match<TResult>(Func<TResult> onMatchMember,
        Func<TResult> onNonActionableMatch,
        Func<TResult> onNoMatch,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == MatchMember => onMatchMember(),
            _ when this == NonActionableMatch => onNonActionableMatch(),
            _ when this == NoMatch => onNoMatch(),
            _ => otherwise(Value)
        };

    public void Match(Action onMatchMember, Action onNonActionableMatch, Action onNoMatch, Action<string> otherwise)
    {
        if (this == MatchMember) onMatchMember();
        else if (this == NonActionableMatch) onNonActionableMatch();
        else if (this == NoMatch) onNoMatch();
        else otherwise(Value);
    }
}
