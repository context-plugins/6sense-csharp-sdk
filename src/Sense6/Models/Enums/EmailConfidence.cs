using System;
using System.Text.Json.Serialization;
using Sense6.Core.Enum;

namespace Sense6.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<EmailConfidence>))]
public sealed class EmailConfidence : OpenStringEnum<EmailConfidence>
{
    private EmailConfidence(string value) : base(value)
    {
    }

    public static readonly EmailConfidence A = new("A+");

    public static readonly EmailConfidence A2 = new("A");

    public static readonly EmailConfidence B = new("B");

    public static readonly EmailConfidence C = new("C");

    public TResult Match<TResult>(Func<TResult> onA,
        Func<TResult> onA2,
        Func<TResult> onB,
        Func<TResult> onC,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == A => onA(),
            _ when this == A2 => onA2(),
            _ when this == B => onB(),
            _ when this == C => onC(),
            _ => otherwise(Value)
        };

    public void Match(Action onA, Action onA2, Action onB, Action onC, Action<string> otherwise)
    {
        if (this == A) onA();
        else if (this == A2) onA2();
        else if (this == B) onB();
        else if (this == C) onC();
        else otherwise(Value);
    }
}
