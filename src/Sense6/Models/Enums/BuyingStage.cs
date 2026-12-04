using System;
using System.Text.Json.Serialization;
using Sense6.Core.Enum;

namespace Sense6.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BuyingStage>))]
public sealed class BuyingStage : OpenStringEnum<BuyingStage>
{
    private BuyingStage(string value) : base(value)
    {
    }

    public static readonly BuyingStage Purchase = new("Purchase");

    public static readonly BuyingStage Decision = new("Decision");

    public static readonly BuyingStage Consideration = new("Consideration");

    public static readonly BuyingStage Awareness = new("Awareness");

    public static readonly BuyingStage Target = new("Target");

    public TResult Match<TResult>(Func<TResult> onPurchase,
        Func<TResult> onDecision,
        Func<TResult> onConsideration,
        Func<TResult> onAwareness,
        Func<TResult> onTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Purchase => onPurchase(),
            _ when this == Decision => onDecision(),
            _ when this == Consideration => onConsideration(),
            _ when this == Awareness => onAwareness(),
            _ when this == Target => onTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onPurchase,
        Action onDecision,
        Action onConsideration,
        Action onAwareness,
        Action onTarget,
        Action<string> otherwise)
    {
        if (this == Purchase) onPurchase();
        else if (this == Decision) onDecision();
        else if (this == Consideration) onConsideration();
        else if (this == Awareness) onAwareness();
        else if (this == Target) onTarget();
        else otherwise(Value);
    }
}
