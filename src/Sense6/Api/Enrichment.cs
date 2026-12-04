using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Sense6.Core;
using Sense6.Core.Exceptions;
using Sense6.Core.Models;
using Sense6.Core.Request;
using Sense6.Core.Response;
using Sense6.Errors;
using Sense6.Models;
using Sense6.Requests.Enrichment;

namespace Sense6.Api;

public sealed class Enrichment
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Enrichment(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Company firmographics
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScribeEnrichmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="CompanyFirmographicsError"/> when the server returns an error response.</exception>
    public Task<ScribeEnrichmentResponse> CompanyFirmographics(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default6SenseEnrichmentApi("/v1/enrichment/company"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ScribeEnrichmentResponse>(),
            CompanyFirmographicsError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Enrich People Records
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EnrichmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EnrichPeopleError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Batch enrich up to 25 contacts per request.
    /// </remarks>
    public Task<EnrichmentResponse> EnrichPeople(EnrichPeopleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default6SenseEnrichmentApi("/v2/enrichment/people"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<EnrichmentResponse>(),
            EnrichPeopleError.Response,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);
}
