using Sense6.Core;
using Sense6.Core.Authentication;
using Sense6.Core.Authentication.ApiKey;

namespace Sense6;

internal sealed class AuthSchemes
{
    public IAuthScheme TokenAuth { get; }
    public IAuthScheme ApiKey { get; }

    public AuthSchemes(Sense6ClientOptions options)
    {
        TokenAuth =
            ApiKeyHeaderScheme.Create(
                "TokenAuth",
                "Authorization",
                options.TokenAuthProvider,
                options.TokenAuth ?? EnvironmentVariables.Get("SENSE6_TOKEN_AUTH"));
        ApiKey =
            ApiKeyHeaderScheme.Create(
                "ApiKey",
                "Authorization",
                options.ApiKeyProvider,
                options.ApiKey ?? EnvironmentVariables.Get("SENSE6_API_KEY"));
    }
}
