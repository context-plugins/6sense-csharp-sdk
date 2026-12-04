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
using Sense6.Requests.CompanyApi;

namespace Sense6.Api;

public sealed class CompanyApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal CompanyApi(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get accounts list
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SegmentAccountsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccountsListError"/> when the server returns an error response.</exception>
    public Task<SegmentAccountsResponse> GetAccountsList(GetAccountsListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/company/v1/segment/{segment_id}"),
            [new TemplateParam("segment_id", request.SegmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SegmentAccountsResponse>(),
            GetAccountsListError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get accounts list 1
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SegmentAccountsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccountsList1Error"/> when the server returns an error response.</exception>
    public Task<SegmentAccountsResponse> GetAccountsList1(GetAccountsList1Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/segment/{segment_id}"),
            [new TemplateParam("segment_id", request.SegmentId)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SegmentAccountsResponse>(),
            GetAccountsList1Error.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get Company Details By IP
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CompanyDetailsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCompanyDetailsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Identify a company from an IP address. Returns firmographics, scoring, buying stage, profile fit, and segment membership.
    /// </remarks>
    public Task<CompanyDetailsResponse> GetCompanyDetails(GetCompanyDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v3/company/details"),
            [],
            [new Param("ip", request.Ip)],
            [
                new HeaderParam("EpsilonCookie", request.EpsilonCookie),
                new HeaderParam("X-6s-CustomID", request.X6SCustomId),
            ],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CompanyDetailsResponse>(),
            GetCompanyDetailsError.Response,
            _auth.TokenAuth,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get products list
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ProductResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetProductsListError"/> when the server returns an error response.</exception>
    public Task<ProductResponse> GetProductsList(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/products"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ProductResponse>(),
            GetProductsListError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get segments
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="OrgToSegmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSegmentsError"/> when the server returns an error response.</exception>
    public Task<OrgToSegmentsResponse> GetSegments(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/company/v1/segments"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<OrgToSegmentsResponse>(),
            GetSegmentsError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get segments 1
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="OrgToSegmentsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSegments1Error"/> when the server returns an error response.</exception>
    public Task<OrgToSegmentsResponse> GetSegments1(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/segments"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<OrgToSegmentsResponse>(),
            GetSegments1Error.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Validate segment
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="ValidateSegmentError"/> when the server returns an error response.</exception>
    public Task ValidateSegment(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/v1/company/validate_access/segments"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            ValidateSegmentError.Response,
            _auth.ApiKey,
            requestOptions,
            cancellationToken);
}
