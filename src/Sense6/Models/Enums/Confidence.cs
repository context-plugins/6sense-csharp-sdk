using System;
using System.Text.Json.Serialization;
using Sense6.Core.Enum;

namespace Sense6.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Confidence>))]
public sealed class Confidence : OpenStringEnum<Confidence>
{
    private Confidence(string value) : base(value)
    {
    }

    public static readonly Confidence VeryHigh = new("Very High");

    public static readonly Confidence High = new("High");

    public static readonly Confidence Moderate = new("Moderate");

    public static readonly Confidence Low = new("Low");

    public TResult Match<TResult>(Func<TResult> onVeryHigh,
        Func<TResult> onHigh,
        Func<TResult> onModerate,
        Func<TResult> onLow,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == VeryHigh => onVeryHigh(),
            _ when this == High => onHigh(),
            _ when this == Moderate => onModerate(),
            _ when this == Low => onLow(),
            _ => otherwise(Value)
        };

    public void Match(Action onVeryHigh, Action onHigh, Action onModerate, Action onLow, Action<string> otherwise)
    {
        if (this == VeryHigh) onVeryHigh();
        else if (this == High) onHigh();
        else if (this == Moderate) onModerate();
        else if (this == Low) onLow();
        else otherwise(Value);
    }
}
