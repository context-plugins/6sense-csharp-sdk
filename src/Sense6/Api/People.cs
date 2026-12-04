using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Sense6.Core;
using Sense6.Core.ErrorResponse;
using Sense6.Core.Exceptions;
using Sense6.Core.Models;
using Sense6.Core.Request;
using Sense6.Core.Response;
using Sense6.Errors;
using Sense6.Models;
using Sense6.Requests.People;

namespace Sense6.Api;

public sealed class People
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal People(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get enrichment
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScribeEnrichmentResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetEnrichmentError"/> when the server returns an error response.</exception>
    public Task<ScribeEnrichmentResponse> GetEnrichment(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default6SenseEnrichmentApi("/v2/people/enrichment"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ScribeEnrichmentResponse>(),
            GetEnrichmentError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get score
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScribeScoreResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetScoreError"/> when the server returns an error response.</exception>
    public Task<ScribeScoreResponse> GetScore(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default6SenseEnrichmentApi("/v2/people/score"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ScribeScoreResponse>(),
            GetScoreError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get score and enrichment
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScribeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetScoreAndEnrichmentError"/> when the server returns an error response.</exception>
    public Task<ScribeResponse> GetScoreAndEnrichment(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default6SenseEnrichmentApi("/v2/people/full"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ScribeResponse>(),
            GetScoreAndEnrichmentError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get People Search Filter Dictionary
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyDictionary{TKey, TValue}"/> of <see cref="JsonElement"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns valid filter values for job title, function, level, industry, and other facets.
    /// </remarks>
    public Task<IReadOnlyDictionary<string, JsonElement>> GetSearchDictionary(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default6SenseEnrichmentApi("/v2/people/search/dictionary"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyDictionary<string, JsonElement>>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Score V2
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScribeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ScoreV2Error"/> when the server returns an error response.</exception>
    public Task<ScribeResponse> ScoreV2(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default6SenseEnrichmentApi("/v2/people"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ScribeResponse>(),
            ScoreV2Error.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Search People By Company
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PeopleSearchResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="RawError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns contact profiles matching the supplied domain and filters.
    /// </remarks>
    public Task<PeopleSearchResponse> SearchPeople(SearchPeopleRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default6SenseEnrichmentApi("/v2/people/search"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PeopleSearchResponse>(),
            RawErrorResponse.Instance,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);
}
