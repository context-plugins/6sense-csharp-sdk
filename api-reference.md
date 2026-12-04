# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [Sense6Client](src/Sense6/Sense6Client.cs)

## CompanyApi

> Source: [CompanyApi](src/Sense6/Api/CompanyApi.cs)

<details>
<summary><code>Task&lt;SegmentAccountsResponse&gt; GetAccountsList(GetAccountsListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompanyApi.GetAccountsList(new GetAccountsListRequest { SegmentId = 1 });
    // TODO: Handle 'response' of type SegmentAccountsResponse
}
catch (ApiException<GetAccountsListError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountsListRequest](src/Sense6/Requests/CompanyApi/GetAccountsListRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SegmentAccountsResponse](src/Sense6/Models/SegmentAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[GetAccountsListError](src/Sense6/Errors/GetAccountsListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;SegmentAccountsResponse&gt; GetAccountsList1(GetAccountsList1Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompanyApi.GetAccountsList1(new GetAccountsList1Request { SegmentId = 1 });
    // TODO: Handle 'response' of type SegmentAccountsResponse
}
catch (ApiException<GetAccountsList1Error> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetAccountsList1Request](src/Sense6/Requests/CompanyApi/GetAccountsList1Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[SegmentAccountsResponse](src/Sense6/Models/SegmentAccountsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[GetAccountsList1Error](src/Sense6/Errors/GetAccountsList1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CompanyDetailsResponse&gt; GetCompanyDetails(GetCompanyDetailsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Identify a company from an IP address. Returns firmographics, scoring, buying stage, profile fit, and segment membership.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompanyApi.GetCompanyDetails(new GetCompanyDetailsRequest
    {
        Ip = "some example string",
    });
    // TODO: Handle 'response' of type CompanyDetailsResponse
}
catch (ApiException<GetCompanyDetailsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[GetCompanyDetailsRequest](src/Sense6/Requests/CompanyApi/GetCompanyDetailsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CompanyDetailsResponse](src/Sense6/Models/CompanyDetailsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[GetCompanyDetailsError](src/Sense6/Errors/GetCompanyDetailsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ProductResponse&gt; GetProductsList(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompanyApi.GetProductsList();
    // TODO: Handle 'response' of type ProductResponse
}
catch (ApiException<GetProductsListError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ProductResponse](src/Sense6/Models/ProductResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[GetProductsListError](src/Sense6/Errors/GetProductsListError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;OrgToSegmentsResponse&gt; GetSegments(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompanyApi.GetSegments();
    // TODO: Handle 'response' of type OrgToSegmentsResponse
}
catch (ApiException<GetSegmentsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[OrgToSegmentsResponse](src/Sense6/Models/OrgToSegmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[GetSegmentsError](src/Sense6/Errors/GetSegmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;OrgToSegmentsResponse&gt; GetSegments1(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.CompanyApi.GetSegments1();
    // TODO: Handle 'response' of type OrgToSegmentsResponse
}
catch (ApiException<GetSegments1Error> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[OrgToSegmentsResponse](src/Sense6/Models/OrgToSegmentsResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[GetSegments1Error](src/Sense6/Errors/GetSegments1Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ValidateSegment(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CompanyApi.ValidateSegment();
}
catch (ApiException<ValidateSegmentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[ValidateSegmentError](src/Sense6/Errors/ValidateSegmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Enrichment

> Source: [Enrichment](src/Sense6/Api/Enrichment.cs)

<details>
<summary><code>Task&lt;ScribeEnrichmentResponse&gt; CompanyFirmographics(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enrichment.CompanyFirmographics();
    // TODO: Handle 'response' of type ScribeEnrichmentResponse
}
catch (ApiException<CompanyFirmographicsError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScribeEnrichmentResponse](src/Sense6/Models/ScribeEnrichmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[CompanyFirmographicsError](src/Sense6/Errors/CompanyFirmographicsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;EnrichmentResponse&gt; EnrichPeople(EnrichPeopleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Batch enrich up to 25 contacts per request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Enrichment.EnrichPeople(new EnrichPeopleRequest { Body = [new EnrichmentRequest()] });
    // TODO: Handle 'response' of type EnrichmentResponse
}
catch (ApiException<EnrichPeopleError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[EnrichPeopleRequest](src/Sense6/Requests/Enrichment/EnrichPeopleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[EnrichmentResponse](src/Sense6/Models/EnrichmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[EnrichPeopleError](src/Sense6/Errors/EnrichPeopleError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## People

> Source: [People](src/Sense6/Api/People.cs)

<details>
<summary><code>Task&lt;ScribeEnrichmentResponse&gt; GetEnrichment(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.People.GetEnrichment();
    // TODO: Handle 'response' of type ScribeEnrichmentResponse
}
catch (ApiException<GetEnrichmentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScribeEnrichmentResponse](src/Sense6/Models/ScribeEnrichmentResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[GetEnrichmentError](src/Sense6/Errors/GetEnrichmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScribeScoreResponse&gt; GetScore(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.People.GetScore();
    // TODO: Handle 'response' of type ScribeScoreResponse
}
catch (ApiException<GetScoreError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScribeScoreResponse](src/Sense6/Models/ScribeScoreResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[GetScoreError](src/Sense6/Errors/GetScoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScribeResponse&gt; GetScoreAndEnrichment(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.People.GetScoreAndEnrichment();
    // TODO: Handle 'response' of type ScribeResponse
}
catch (ApiException<GetScoreAndEnrichmentError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScribeResponse](src/Sense6/Models/ScribeResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[GetScoreAndEnrichmentError](src/Sense6/Errors/GetScoreAndEnrichmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; GetSearchDictionary(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns valid filter values for job title, function, level, industry, and other facets.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.People.GetSearchDictionary();
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Sense6/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ScribeResponse&gt; ScoreV2(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.People.ScoreV2();
    // TODO: Handle 'response' of type ScribeResponse
}
catch (ApiException<ScoreV2Error> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScribeResponse](src/Sense6/Models/ScribeResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[ScoreV2Error](src/Sense6/Errors/ScoreV2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;PeopleSearchResponse&gt; SearchPeople(SearchPeopleRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns contact profiles matching the supplied domain and filters.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.People.SearchPeople(new SearchPeopleRequest
    {
        Body = new PeopleSearchRequest { Domain = "some example string" },
    });
    // TODO: Handle 'response' of type PeopleSearchResponse
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[SearchPeopleRequest](src/Sense6/Requests/People/SearchPeopleRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[PeopleSearchResponse](src/Sense6/Models/PeopleSearchResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Sense6/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Scoring

> Source: [Scoring](src/Sense6/Api/Scoring.cs)

<details>
<summary><code>Task&lt;ScribeResponse&gt; Score(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Scoring.Score();
    // TODO: Handle 'response' of type ScribeResponse
}
catch (ApiException<ScoreError> ex)
{
    if (ex.Error.TryGetErrorResponseModel(out var error))
    {
        // TODO: Handle 'error' of type ErrorResponseModel
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ScribeResponse](src/Sense6/Models/ScribeResponse.cs)</code>

**OnError**: <code>[ApiException](src/Sense6/Core/Exceptions/ApiException.cs)&lt;[ScoreError](src/Sense6/Errors/ScoreError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

