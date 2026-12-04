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

namespace Sense6.Api;

public sealed class Scoring
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Scoring(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Score
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ScribeResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ScoreError"/> when the server returns an error response.</exception>
    public Task<ScribeResponse> Score(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.DefaultScribeScoringApi("/v1/scoring/people"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<ScribeResponse>(),
            ScoreError.Response,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);
}
