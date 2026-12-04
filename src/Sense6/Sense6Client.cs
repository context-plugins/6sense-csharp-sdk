using System.Net.Http;
using Sense6.Api;
using Sense6.Core;
using Sense6.Core.Configuration;
using Sense6.Core.Logging;
using Sense6.Core.Models;

namespace Sense6;

/// <summary>
/// Operations tagged Company across 2 of this provider's published API definitions: 6sense-company-identification-api-openapi.yml, 6sense-scribe-openapi.json. Each path carries the servers of the definition it was published in.
/// </summary>
public sealed class Sense6Client
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public Sense6Client(HttpClient httpClient, Sense6ClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "Sense6Client/1.0 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "1.0"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("SENSE6_LOG"),
            "Sense6Client",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public CompanyApi CompanyApi => field ??= new CompanyApi(_rawClient, _server, _auth);

    public Enrichment Enrichment => field ??= new Enrichment(_rawClient, _server, _auth);

    public People People => field ??= new People(_rawClient, _server, _auth);

    public Scoring Scoring => field ??= new Scoring(_rawClient, _server, _auth);
}
