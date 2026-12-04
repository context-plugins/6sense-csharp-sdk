using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using Sense6.Core.ErrorResponse;
using Sense6.Core.Models;
using Sense6.Models;

namespace Sense6.Errors;

public sealed class CompanyFirmographicsError : ApiError
{
    private readonly Optional<ErrorResponseModel> _errorResponseModelValue;

    private CompanyFirmographicsError(Optional<ErrorResponseModel> errorResponseModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _errorResponseModelValue = errorResponseModelValue;
    }

    private static CompanyFirmographicsError AsErrorResponseModel(ErrorResponseModel value) =>
        new(Optional<ErrorResponseModel>.Some(value), default);

    private static CompanyFirmographicsError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetErrorResponseModel([NotNullWhen(true)] out ErrorResponseModel? value) =>
        _errorResponseModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ErrorResponseModel, TResult> onErrorResponseModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetErrorResponseModel(out var errorResponseModelValue) => onErrorResponseModel(
                errorResponseModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CompanyFirmographicsError)} holds no value.")
        };

    public void Match(Action<ErrorResponseModel> onErrorResponseModel, Action<RawError> otherwise)
    {
        if (TryGetErrorResponseModel(out var errorResponseModelValue)) onErrorResponseModel(errorResponseModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CompanyFirmographicsError)} holds no value.");
    }

    private static Task<CompanyFirmographicsError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 401 or 402 or 403 => response.Json<ErrorResponseModel>().As(AsErrorResponseModel),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CompanyFirmographicsError> Response { get; } = new(Create);
}
