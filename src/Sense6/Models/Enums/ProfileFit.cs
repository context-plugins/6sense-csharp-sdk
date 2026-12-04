using System;
using System.Text.Json.Serialization;
using Sense6.Core.Enum;

namespace Sense6.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ProfileFit>))]
public sealed class ProfileFit : OpenStringEnum<ProfileFit>
{
    private ProfileFit(string value) : base(value)
    {
    }

    public static readonly ProfileFit Strong = new("Strong");

    public static readonly ProfileFit Moderate = new("Moderate");

    public static readonly ProfileFit Weak = new("Weak");

    public TResult Match<TResult>(Func<TResult> onStrong,
        Func<TResult> onModerate,
        Func<TResult> onWeak,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Strong => onStrong(),
            _ when this == Moderate => onModerate(),
            _ when this == Weak => onWeak(),
            _ => otherwise(Value)
        };

    public void Match(Action onStrong, Action onModerate, Action onWeak, Action<string> otherwise)
    {
        if (this == Strong) onStrong();
        else if (this == Moderate) onModerate();
        else if (this == Weak) onWeak();
        else otherwise(Value);
    }
}
