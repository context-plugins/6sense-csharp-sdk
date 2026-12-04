using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Sense6.Core.ErrorResponse;
using Sense6.Core.Models;

namespace Sense6.Errors;

public sealed class GetCompanyDetailsError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private GetCompanyDetailsError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static GetCompanyDetailsError AsNoContent(RawError value) => new(Optional<RawError>.Some(value), default);

    private static GetCompanyDetailsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(GetCompanyDetailsError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(GetCompanyDetailsError)} holds no value.");
    }

    private static Task<GetCompanyDetailsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            401 or 404 or 429 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<GetCompanyDetailsError> Response { get; } = new(Create);
}
